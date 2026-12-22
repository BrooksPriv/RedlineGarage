using UnityEngine;
using System.Collections.Generic;

public partial class Diorama {
    public static readonly string[] Paint={"FF563B","2AE2C0","FFBE37","9682FF","E7F3FF","369BFF"};
    public static Color Tint(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}
    const string Dark="151D2B", Steel="556984", Light="DDEAF5", Gold="FFBB38", Red="F54937", Glass="213955";
    readonly Dictionary<string,Material> mats=new Dictionary<string,Material>();
    readonly Camera cam;
    readonly Shader shader;
    Transform world;
    Light sun;
    readonly List<Material> lamps=new List<Material>();
    long layout=-1;
    public Diorama(Camera camera,Shader lit){
        cam=camera;shader=lit;
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=Tint("101826");cam.orthographic=true;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=Tint("CDD7EB");
        LoadParts();
        sun=new GameObject("Afternoon").AddComponent<Light>();
        sun.shadows=LightShadows.Soft;sun.shadowStrength=.58f;sun.shadowBias=.055f;sun.shadowNormalBias=.22f;
        sun.type=LightType.Directional;sun.intensity=1.2f;
        sun.transform.rotation=Quaternion.Euler(49,-32,0);
    }
    static void Remove(Object obj){
        if(Application.isPlaying)Object.Destroy(obj);
        else Object.DestroyImmediate(obj);
    }
    Transform Group(string name,Transform parent,float x=0,float y=0,float z=0){
        Transform t=new GameObject(name).transform;
        t.SetParent(parent,false);t.localPosition=new Vector3(x,y,z);return t;
    }
    Transform Box(Transform p,string color,float x,float y,float z,float w,float h,float d,bool round=false){
        GameObject go=GameObject.CreatePrimitive(round?PrimitiveType.Cylinder:PrimitiveType.Cube);
        Remove(go.GetComponent<Collider>());
        Transform t=go.transform;t.SetParent(p,false);
        t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(w,h,d);
        if(!mats.TryGetValue(color,out Material mat)){
            mat=new Material(shader);mat.color=Tint(color);mat.SetFloat("_Smoothness",.24f);mats.Add(color,mat);
            if(color==Light||color==Cream||color=="79B7BB"||color=="85CACE"){
                mat.EnableKeyword("_EMISSION");lamps.Add(mat);
            }
        }
        go.GetComponent<Renderer>().sharedMaterial=mat;
        return t;
    }
    // Merge fixed scenery by material to reduce draw calls.
    void Bake(Transform root){
        var batches=new Dictionary<Material,List<CombineInstance>>();
        foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
            var m=f.GetComponent<Renderer>().sharedMaterial;
            if(!batches.ContainsKey(m))batches[m]=new List<CombineInstance>();
            batches[m].Add(new CombineInstance{mesh=f.sharedMesh,transform=root.worldToLocalMatrix*f.transform.localToWorldMatrix});
        }
        for(int i=root.childCount-1;i>=0;i--){var child=root.GetChild(i);child.gameObject.SetActive(false);Remove(child.gameObject);}
        foreach(var pair in batches){
            var t=Group("Batch",root);
            Mesh mesh=new Mesh();mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.CombineMeshes(pair.Value.ToArray());
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
        }
    }
    void Clear(Transform t){
        if(!t)return;
        foreach(var f in t.GetComponentsInChildren<MeshFilter>(true))
            if(f.name=="Batch")Remove(f.sharedMesh);
        t.gameObject.SetActive(false);Remove(t.gameObject);
    }
}
