using UnityEditor;
using UnityEngine;
public static class BlockCheck {
    public static void Run(){
        GarageBuild.Setup();
        var camera=new GameObject("Inspection").AddComponent<Camera>();
        var scene=new Diorama(camera,Shader.Find("Universal Render Pipeline/Lit"));
        var s=new Shop{cash=200000,tutorial=3};
        Shop Reload(){
            var copy=JsonUtility.FromJson<Shop>(JsonUtility.ToJson(s));
            copy.Migrate();copy.Tick(s.clock);
            if(copy.tutorial!=s.tutorial||copy.managerAt!=s.managerAt)throw new System.Exception("Save reload");
            return copy;
        }
        s.Tick(100);scene.Show(s);
        if(!s.Start(0,0))throw new System.Exception("Owner dispatch");
        s=Reload();
        while(s.pending==0){s.Repair(true,true);s.Tick(s.clock+1);scene.Show(s);}
        s=Reload();s.Collect();s.Upgrade(0);s.tutorial=0;
        s.Tick(s.clock+100);
        s.rating=3;s.successes=3;s.Tick(s.clock+1);s=Reload();
        if(!s.Hire(s.applicants[0])||!s.Expand())throw new System.Exception("Second bay");
        s.Tick(s.clock+25);if(!s.Expand())throw new System.Exception("Expansion");
        s.Tick(s.clock+25);for(int i=0;i<3;i++)s.levels[i]=100*(i+1);
        s.xp[0]=80;s.offers[0]=7;s.parked[0]=s.clock;
        if(!s.Start(0,0))throw new System.Exception("Engine service");
        s=Reload();scene.Show(s);
        if(s.orders[2]?.job!=7||s.orders[0]!=null||s.Count!=1)throw new System.Exception("Save reload");
        for(int i=0;i<700;i++){s.Tick(s.clock+1);scene.Show(s);}
        Routes(scene);
        FranchiseCheck(scene);
        var campus=new Shop{tutorial=0,cash=2000000000,employees=126,rating=5};
        campus.Tick(500);
        for(int k=1;k<20;k++){
            if(!campus.Expand())throw new System.Exception("Build "+k);
            campus.Tick(campus.clock+25);
        }
        campus.Tick(campus.clock+5000);
        for(int k=0;k<24;k++){campus.offers[k]=k%3;campus.parked[k]=0;}
        campus.levels[19]=310;
        if(!campus.Start(21,1)||campus.Assignment(1)!=19)throw new System.Exception("Far bay route");
        for(int i=0;i<380;i+=3){campus.Tick(campus.clock+3);scene.Show(campus);}
        Debug.Log("Flagship checked");
        Debug.Log("Block check complete");
    }
    // Separating-axis check for the customer and passing-traffic footprints.
    static bool Overlap(Transform a,Transform b){
        var delta=b.position-a.position;
        if(delta.sqrMagnitude>25)return false;
        float Half(Transform t,Vector3 n)=>1.09f*Mathf.Abs(Vector3.Dot(t.right,n))+2.12f*Mathf.Abs(Vector3.Dot(t.forward,n));
        bool Separate(Vector3 n)=>Mathf.Abs(Vector3.Dot(delta,n))>=Half(a,n)+Half(b,n);
        return !Separate(a.forward)&&!Separate(a.right)&&!Separate(b.right)&&!Separate(b.forward);
    }
    static void Routes(Diorama scene){
        var s=new Shop{tutorial=0,employees=6,rating=5,levels=new[]{300,300,300},offers=new[]{2,8,5}};
        s.Tick(500);scene.Show(s);
        var root=GameObject.Find("Dock 17").transform;
        var cars=new System.Collections.Generic.List<Transform>();
        int crossed=0;
        for(int t=0;t<2000;t++){
            for(int w=0;w<3;w++)s.Start((w+1)%3,w);s.Repair(true);
            s.Tick(501+t);scene.Show(s);
            cars.Clear();
            foreach(Transform child in root){
                if(!child.gameObject.activeSelf)continue;
                if(child.name=="Customer"||child.name.StartsWith("Shell"))cars.Add(child);
            }
            foreach(var a in cars){
                if(a.name!="Customer")continue;
                if(a.position.z>5)throw new System.Exception("Route left service zone");
                if(Mathf.Abs(a.position.x+15)<4)crossed++;
                foreach(var b in cars)if(a!=b&&Overlap(a,b))
                    throw new System.Exception("Contact at "+t+" between "+a.position+" and "+b.position);
            }
        }
        if(crossed==0||s.done<6)throw new System.Exception("Traffic stopped");
        Debug.Log("Route check completed "+s.done+" jobs");
    }
    static void FranchiseCheck(Diorama scene){
        var c=new Company(new Shop{tutorial=0,rating=5});
        c.Tick(100);
        if(!c.Redeem(" broOKs ")||!c.Visit(6,500000))throw new System.Exception("Purchase");
        var dyno=c.Active;
        dyno.levels[0]=300;
        dyno.offers[0]=8;
        if(!dyno.Start(0,0))throw new System.Exception("Owner dyno");
        c.Tick(250);dyno.Repair(true);
        c=JsonUtility.FromJson<Company>(JsonUtility.ToJson(c));
        c.Tick(9999);
        if(c.Active.Manual?.stage!=1||c.Redeem("BROOKS")||c.Active.cash!=99999500160L||c.sites.Length!=2)
            throw new System.Exception("Franchise restore");
        scene.Show(c.Active);
        c.Active.Repair(true);c.Tick(10009);c.Active.Repair(true);c.Tick(10200);
        scene.Show(c.Active);
        if(c.Active.done!=1||!c.Visit(0,0)||c.Active.done!=0||c.Active.levels[0]!=1)
            throw new System.Exception("Independent sites");
        Debug.Log("Franchise restore complete");
    }
    public static void Linux(){
        GarageBuild.Setup();
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/Dock17.unity"},"Build/Preview.x86_64",BuildTarget.StandaloneLinux64,BuildOptions.None);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Failed");
    }
}
