using UnityEngine;
using System.Collections.Generic;

public partial class Diorama {
    public static readonly string[] Paint={"FF563B","2AE2C0","FFBE37","9682FF","E7F3FF","369BFF"};
    public static Color Tint(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}
    const string Dark="151D2B", Steel="556984", Light="DDEAF5", Gold="FFBB38", Red="F54937", Glass="213955";
    readonly Dictionary<string,Material> mats=new Dictionary<string,Material>();
    readonly Camera cam;
    readonly Shader shader;
    Transform world,player,ghost;
    Light sun;
    readonly List<Material> lamps=new List<Material>();
    Vehicle racer,rival;
    int layout=-1;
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
    public void Track(Shop s){
        Clear(world);layout=-1;world=Group("Salt Flats",null);
        var road=Group("Asphalt",world);
        Box(road,"225A60",0,-.4f,600,200,.5f,1450);
        for(int z=-60;z<1300;z+=3){
            float x=Sprint.Center(z),slope=Sprint.Slope(z);
            var seg=Group("Turn",road,x,0,z);seg.localRotation=Quaternion.Euler(0,Mathf.Atan(slope)*Mathf.Rad2Deg,0);
            float length=3*Mathf.Sqrt(1+slope*slope);
            Box(seg,"394354",0,-.09f,0,11,.18f,length+1.1f);
            if(z%9==0)Box(seg,Light,0,.021f,0,.11f,.03f,2);
            for(int a=-1;a<=1;a+=2){
                Box(seg,z%6==0?Light:Red,a*5.3f,.07f,0,.5f,.17f,length+.18f);
                if(z%12==0){
                    Box(seg,Dark,a*8,1,0,.43f,2,.43f);
                    Box(seg,"328F79",a*8,2.64f,0,2.26f,2.86f,2.26f).GetComponent<MeshFilter>().sharedMesh=Foliage();
                }
            }
            if(z==1200)for(int i=0;i<10;i++)Box(seg,i%2==0?Light:Dark,i-4.5f,.035f,0,1,.055f,1);
        }
        Bake(road);
        racer=MakeCar(s.selected,Paint[s.paint]);player=racer.root;racer.Tune(s.Mod(0),s.Mod(1),s.Mod(2));
        rival=MakeCar(4,s.paint==3?Paint[1]:Paint[3]);ghost=rival.root;
        sun.intensity=.71f;sun.color=Color.white;RenderSettings.ambientLight=Tint("818796");
        foreach(var m in lamps)m.SetColor("_EmissionColor",Color.black);
        cam.orthographicSize=Mathf.Max(14,8.2f/cam.aspect);
    }
    public void Drive(Sprint r){
        float z=r.meters,g=r.time*r.rival;
        float yaw=Mathf.Atan(Sprint.Slope(z))*Mathf.Rad2Deg;
        racer.Roll(z*147,r.angle*.5f);rival.Roll(g*147);
        player.position=new Vector3(Sprint.Center(z)+r.lane,.1f,z);
        player.rotation=Quaternion.Euler(0,yaw+r.angle,0);
        ghost.position=new Vector3(Sprint.Center(g)-2,.1f,g);
        ghost.rotation=Quaternion.Euler(0,Mathf.Atan(Sprint.Slope(g))*Mathf.Rad2Deg,0);
        cam.transform.rotation=Quaternion.Euler(61,yaw*.84f,0);
        cam.transform.position=new Vector3(Sprint.Center(z),0,z)-cam.transform.forward*42+cam.transform.up*cam.orthographicSize*.42f;
    }
}
