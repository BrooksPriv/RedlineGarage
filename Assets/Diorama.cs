using UnityEngine;
using System.Collections.Generic;

public class Diorama {
    public static readonly string[] Paint={"FF563B","2AE2C0","FFBE37","9682FF","E7F3FF","369BFF"};
    public static Color Tint(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}
    const string Dark="151D2B", Steel="556984", Light="DDEAF5", Gold="FFBB38", Red="F54937", Glass="213955";
    readonly Dictionary<string,Material> mats=new Dictionary<string,Material>();
    readonly Camera cam;
    readonly Shader shader;
    Transform world,player,ghost;
    Transform[] mechanics=new Transform[3],cars=new Transform[3];
    int layout=-1;
    string display="";
    public Diorama(Camera camera,Shader lit){
        cam=camera;shader=lit;
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=Tint("101826");cam.orthographic=true;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=Tint("CDD7EB");
        var sun=new GameObject("Afternoon").AddComponent<Light>();
        sun.type=LightType.Directional;sun.intensity=1.2f;
        sun.transform.rotation=Quaternion.Euler(49,-32,0);
    }
    Transform Group(string name,Transform parent,float x=0,float y=0,float z=0){
        Transform t=new GameObject(name).transform;
        t.SetParent(parent,false);t.localPosition=new Vector3(x,y,z);return t;
    }
    Transform Box(Transform p,string color,float x,float y,float z,float w,float h,float d,bool round=false){
        GameObject go=GameObject.CreatePrimitive(round?PrimitiveType.Cylinder:PrimitiveType.Cube);
        Object.Destroy(go.GetComponent<Collider>());
        Transform t=go.transform;t.SetParent(p,false);
        t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(w,h,d);
        if(!mats.TryGetValue(color,out Material mat)){
            mat=new Material(shader);mat.color=Tint(color);mat.SetFloat("_Smoothness",.24f);mats.Add(color,mat);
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
        foreach(Transform child in root){child.gameObject.SetActive(false);Object.Destroy(child.gameObject);}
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
            if(f.name=="Batch")Object.Destroy(f.sharedMesh);
        t.gameObject.SetActive(false);Object.Destroy(t.gameObject);
    }
    Transform Car(int model,string paint,int level){
        var t=Group(Shop.Cars[model],world);
        float roof=model<2?.62f:.43f;
        Box(t,Dark,0,.28f,0,1.85f,.22f,4.16f);
        Box(t,paint,0,.59f,0,1.91f,.51f,4.08f);
        Box(t,paint,0,.87f,1.34f,1.8f,.12f,1.24f);
        Box(t,Glass,0,.86f+roof*.46f,-.24f,1.66f,roof,model==0?2.68f:2.17f);
        Box(t,paint,0,.88f+roof,-.34f,1.61f,.09f,model==0?2.28f:1.46f);
        Box(t,Glass,0,1.02f,.83f,1.64f,.12f,.81f).localRotation=Quaternion.Euler(32,0,0);
        Box(t,Dark,0,.46f,2.055f,1.06f,.24f,.05f);
        Box(t,Light,0,.48f,-2.06f,.48f,.2f,.04f);
        for(int i=-1;i<=1;i+=2){
            Box(t,Light,i*.65f,.71f,2.05f,.47f,.14f,.06f);
            Box(t,Red,i*.62f,.67f,-2.05f,.64f,.17f,.06f);
            Box(t,paint,i*.84f,1.06f,-.52f,.06f,roof,.095f);
            Box(t,paint,i*1.01f,.96f,.51f,.24f,.13f,.19f);
            Box(t,Dark,i*.97f,.38f,0,.07f,.14f,1.84f);
            for(int k=-1;k<=1;k+=2){
                Box(t,"10131C",i*.91f,.38f,k*1.32f,.76f,.146f,.76f,true).localRotation=Quaternion.Euler(0,0,90);
                Box(t,level>0?Gold:Steel,i*1.066f,.38f,k*1.32f,.49f,.018f,.49f,true).localRotation=Quaternion.Euler(0,0,90);
                Box(t,Dark,i*1.09f,.38f,k*1.32f,.23f,.02f,.23f,true).localRotation=Quaternion.Euler(0,0,90);
            }
            if(model>=3||level>=2)Box(t,Dark,i*.64f,1,-1.87f,.08f,.38f,.1f);
        }
        if(model>=3||level>=2)Box(t,Dark,0,1.22f,-1.87f,2,.09f,.3f);
        if(level>0||model==5)Box(t,Dark,0,.945f,1.53f,.52f,.04f,.82f);
        Bake(t);return t;
    }
    void Garage(Shop s){
        Clear(world);world=Group("Dock 17",null);layout=s.tools;display="";
        var room=Group("Workshop",world);
        float width=6*s.Bays+2;
        Box(room,Dark,0,-.38f,0,width,.62f,10);
        for(int i=0;i<(int)width;i++)for(int k=0;k<10;k++)
            Box(room,(i+k)%2==0?"63758B":"697C92",i-width/2+.5f,-.05f,k-4.5f,.99f,.1f,.99f);
        Box(room,"30435A",0,1.86f,4.87f,width,3.8f,.24f);
        Box(room,"27364A",-width/2,1.86f,0,.22f,3.8f,10);
        for(int i=0;i<2;i++)Box(room,i==0?Red:Gold,0,2.62f+i*.28f,4.71f,width,.19f,.05f);
        for(int i=0;i<s.Bays;i++){
            float x=6*i-3*(s.Bays-1);
            Box(room,Dark,x,.04f,0,3.38f,.07f,5.62f);
            Box(room,"A8EDFF",x,3.45f,4.61f,4.8f,.13f,.14f);
            Box(room,Red,x-1.46f,.64f,4,1.66f,1.27f,.9f);
            for(int k=0;k<5;k++)Box(room,Light,x-1.46f,.26f+k*.21f,3.54f,1.28f,.043f,.04f);
            Box(room,Steel,x+.73f,.6f,4,2.42f,1.2f,.87f);
            Box(room,Dark,x+.73f,1.28f,4,2.54f,.16f,1);
            for(int j=0;j<7;j++)Box(room,s.Has(j)?Gold:Steel,x-.95f+j*.33f,2.04f,4.54f,.13f,.42f+j%3*.14f,.1f);
            for(int a=-1;a<=1;a+=2){
                Box(room,Gold,x+a*1.87f,.022f,0,.075f,.04f,6.45f);
                Box(room,s.Has(0)?Red:Gold,x+a*.74f,.12f,0,.39f,.15f,4.62f);
                if(s.Has(1)||s.Has(3))for(int j=0;j<(s.Has(3)?2:1);j++){
                    float z=s.Has(3)?j*3.6f-1.8f:0;
                    Box(room,"227DC2",x+a*1.44f,1.38f,z,.28f,2.76f,.33f);
                    Box(room,Gold,x+a*1.44f,2.8f,z,.32f,.14f,.37f);
                }
            }
            for(int j=0;j<3;j++)Box(room,Dark,x+2.32f,.17f+j*.33f,3.73f,.96f,.16f,.96f,true);
            for(int j=0;j<12;j++)Box(room,j%2==0?Gold:Dark,x-2.75f+j*.5f,.028f,-4.61f,.49f,.05f,.48f);
        }
        Bake(room);
        for(int i=0;i<s.Bays;i++){
            var m=mechanics[i]=Group("Mechanic",world);
            for(int a=-1;a<=1;a+=2){
                Box(m,Dark,a*.14f,.32f,0,.22f,.64f,.32f);
                Box(m,Gold,a*.31f,.86f,-.17f,.14f,.21f,.54f);
            }
            Box(m,"2583BC",0,.86f,0,.53f,.63f,.42f);
            Box(m,"CF9068",0,1.38f,0,.45f,.44f,.44f);
            Box(m,Gold,0,1.61f,-.06f,.51f,.18f,.6f);
            Bake(m);
        }
    }
    public void Show(Shop s,int preview,bool collection,float centerY){
        if(layout!=s.tools)Garage(s);
        string key=collection+"."+preview+"."+s.selected+"."+s.paint+"."+s.Mod(0)+"."+s.Mod(1)+"."+s.Mod(2);
        foreach(var o in s.orders)key+=o==null?"-":"."+o.job;
        if(key!=display){
            display=key;
            for(int i=0;i<s.Bays;i++){
                Clear(cars[i]);
                bool focus=collection&&i==0;
                int model=focus?s.selected:Shop.Model(s.orders[i]?.job??preview);
                cars[i]=Car(model,Paint[focus?s.paint:model],focus?s.Mod(0)+s.Mod(1)+s.Mod(2):0);
                cars[i].localRotation=Quaternion.Euler(0,180,0);
                cars[i].gameObject.SetActive(i==0||s.orders[i]!=null);
            }
        }
        for(int i=0;i<s.Bays;i++){
            float x=6*i-3*(s.Bays-1),t=Time.time+i;
            bool active=s.orders[i]!=null&&!(collection&&i==0);
            float lift=active?(s.Has(1)||s.Has(3)?1.1f:.26f)*(.5f+.5f*Mathf.Sin(t*.72f)):0;
            cars[i].localPosition=new Vector3(x,.2f+lift,0);
            mechanics[i].localPosition=new Vector3(x+1.45f,.04f,active?-1.36f+Mathf.Sin(t)*.65f:2.58f);
            mechanics[i].localRotation=Quaternion.Euler(active?14+Mathf.Sin(t*6)*9:0,active?90:0,0);
        }
        cam.transform.rotation=Quaternion.Euler(34,-32,0);
        cam.orthographicSize=Mathf.Max((6.8f+2.5f*(s.Bays-1))/cam.aspect,14);
        cam.transform.position=Vector3.up*1.2f-cam.transform.forward*45+cam.transform.up*((.5f-centerY)*2*cam.orthographicSize);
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
                    Box(seg,"328F79",a*8,2.64f,0,2.26f,2.86f,2.26f);
                }
            }
            if(z==1200)for(int i=0;i<10;i++)Box(seg,i%2==0?Light:Dark,i-4.5f,.035f,0,1,.055f,1);
        }
        Bake(road);
        player=Car(s.selected,Paint[s.paint],s.Mod(0)+s.Mod(1)+s.Mod(2));
        ghost=Car(4,s.paint==3?Paint[1]:Paint[3],1);
        cam.orthographicSize=Mathf.Max(14,8.2f/cam.aspect);
    }
    public void Drive(Sprint r){
        float z=r.meters,g=r.time*r.rival;
        float yaw=Mathf.Atan(Sprint.Slope(z))*Mathf.Rad2Deg;
        player.position=new Vector3(Sprint.Center(z)+r.lane,.1f,z);
        player.rotation=Quaternion.Euler(0,yaw+r.angle,0);
        ghost.position=new Vector3(Sprint.Center(g)-2,.1f,g);
        ghost.rotation=Quaternion.Euler(0,Mathf.Atan(Sprint.Slope(g))*Mathf.Rad2Deg,0);
        cam.transform.rotation=Quaternion.Euler(61,yaw*.84f,0);
        cam.transform.position=new Vector3(Sprint.Center(z),0,z)-cam.transform.forward*42+cam.transform.up*cam.orthographicSize*.42f;
    }
}
