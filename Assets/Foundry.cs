using UnityEngine;
using System.IO;
using System.Collections.Generic;

// Flat triangles share one small palette texture per paint, including trim and glass.
public partial class Diorama {
    readonly Dictionary<string,Mesh> meshes=new Dictionary<string,Mesh>();
    readonly Dictionary<string,Vector3> pivots=new Dictionary<string,Vector3>();
    readonly Dictionary<string,Material> paints=new Dictionary<string,Material>();
    Vector3 ReadPoint(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
    void LoadParts(){
        using(var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Foundry").bytes))){
            if(r.ReadInt32()!=1)throw new InvalidDataException("Unknown Foundry version");
            int count=r.ReadInt32();
            while(count-->0){
                string name=r.ReadString();
                pivots[name]=ReadPoint(r);
                Vector3[] src=new Vector3[r.ReadInt32()];
                int n=r.ReadInt32()*3;
                var vertices=new Vector3[n];var uv=new Vector2[n];var indices=new int[n];
                for(int i=0;i<src.Length;i++)src[i]=ReadPoint(r);
                for(int i=0;i<n;){
                    int end=i+3;
                    for(int k=i;k<end;k++)vertices[k]=src[r.ReadUInt16()];
                    float u=(r.ReadByte()+.5f)/16;
                    for(;i<end;i++){uv[i]=new Vector2(u,.5f);indices[i]=i;}
                }
                var mesh=new Mesh{name=name,vertices=vertices,uv=uv,triangles=indices};
                mesh.RecalculateNormals();meshes[name]=mesh;
            }
        }
    }
    Material Enamel(string paint){
        if(paints.TryGetValue(paint,out Material m))return m;
        var tex=new Texture2D(16,1,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
        var colors=(paint+" 172238 334568 94D2DA F9EFD7 FFA938 121725 8799AC FB4331 31BCC3 B97850 25508A 77422D D1DAE1 463246 6AEEE1").Split(' ');
        for(int i=0;i<16;i++)tex.SetPixel(i,0,Tint(colors[i]));
        tex.Apply(false,true);
        m=new Material(shader);m.SetTexture("_BaseMap",tex);m.SetFloat("_Smoothness",.24f);
        return paints[paint]=m;
    }
    Transform Part(Transform parent,string name,string paint){
        var t=Group(name,parent);t.localPosition=pivots[name];
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=meshes[name];
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Enamel(paint);
        return t;
    }
    class Vehicle {
        public Transform root,body,hood,trunk,door,other,motor,upgrade,turbo,wing,wheel,brake;
        public Transform[] wheels=new Transform[4];
        public int model;
        public string paint;
        public void Roll(float spin,float turn=0){
            for(int i=0;i<4;i++)wheels[i].localRotation=Quaternion.Euler(spin,i<2?turn:0,0);
        }
        public void Tune(int engine,int grip,int boost){
            motor.gameObject.SetActive(engine==0);
            upgrade.gameObject.SetActive(engine>0);
            turbo.gameObject.SetActive(boost>0);
            wing.gameObject.SetActive(model>=3||boost>0);
            foreach(var w in wheels)w.localScale=new Vector3(1+.06f*grip,1,1);
        }
    }
    Vehicle MakeCar(int model,string paint){
        var v=new Vehicle{model=model,paint=paint,root=Group(Shop.Cars[model],world)};
        v.body=Group("Suspension",v.root);
        Transform Add(string key)=>Part(v.body,key,paint);
        Add("Shell"+model+"_0");v.hood=Add("Hood");v.trunk=Add("Trunk");
        v.door=Add("Door-1");v.other=Add("Door1");
        v.motor=Add("Engine0");v.upgrade=Add("Engine1");
        v.wing=Add("Wing");v.turbo=Add("Turbo");Add("Bumper");
        for(int i=0;i<4;i++){
            int a=i%2==0?-1:1;
            var w=v.wheels[i]=Part(v.root,"Wheel",paint);
            w.localPosition=new Vector3(a*.922f,.392f,i<2?1.32f:-1.32f);
            var disc=Part(v.root,"Brake",paint);disc.localPosition=w.localPosition;
            if(i==0){v.brake=disc;v.wheel=w;}
            if(i<2)Add("Seat").localPosition=new Vector3(.42f*a,.908f,-.23f);
        }
        v.Tune(0,0,0);
        return v;
    }
    class Person {
        public Transform root,chest,head,tool,parcel;
        public Transform[] legs=new Transform[2],arms=new Transform[2];
        public void Pose(Vector3 pos,float yaw,float stride,bool carry=false,float work=0,float cheer=0){
            root.position=pos+Vector3.up*(.03f+.065f*Mathf.Abs(stride));
            root.rotation=Quaternion.Euler(0,yaw,0);
            chest.localRotation=Quaternion.Euler(work*19+3*stride,work*Mathf.Sin(Time.time*8)*14,0);
            head.localRotation=Quaternion.Euler(work*12,12*Mathf.Sin(Time.time*2+pos.x),cheer*14);
            parcel.gameObject.SetActive(carry);tool.gameObject.SetActive(work>0);
            for(int i=0;i<2;i++){
                float swing=stride*(i==0?1:-1);
                legs[i].localRotation=Quaternion.Euler(swing*35,0,0);
                arms[i].localRotation=Quaternion.Euler(carry?-78:work>0?-69+Mathf.Sin(Time.time*12+i)*24:-30*swing-136*cheer,0,0);
            }
        }
    }
    Person Actor(string color){
        var p=new Person{root=Group("Crew",world)};
        p.chest=Part(p.root,"Torso",color);p.head=Part(p.chest,"Head",color);
        p.head.localPosition-=pivots["Torso"];
        for(int i=0;i<2;i++){
            int a=i==0?-1:1;
            p.legs[i]=Part(p.root,"Leg",color);
            p.legs[i].localPosition=new Vector3(.15f*a,.665f,0);
            p.arms[i]=Part(p.chest,"Arm",color);
            p.arms[i].localPosition=new Vector3(.35f*a,.438f,0);
        }
        p.tool=Part(p.arms[0],"Spanner",color);p.tool.localPosition=new Vector3(0,-.554f,.06f);
        p.parcel=Part(p.chest,"Parcel",color);p.parcel.localPosition=new Vector3(0,.327f,.48f);
        return p;
    }
}
