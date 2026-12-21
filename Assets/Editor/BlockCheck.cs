using UnityEditor;
using UnityEngine;
public static class BlockCheck {
    public static void Run(){
        GarageBuild.Setup();
        var camera=new GameObject("Inspection").AddComponent<Camera>();
        var scene=new Diorama(camera,Shader.Find("Universal Render Pipeline/Lit"));
        var s=new Shop{cash=200000};
        Shop Reload(){
            var copy=JsonUtility.FromJson<Shop>(JsonUtility.ToJson(s));
            copy.Migrate();copy.Tick(s.clock);
            if(copy.tutorial!=s.tutorial||copy.managerAt!=s.managerAt)throw new System.Exception("Save reload");
            return copy;
        }
        s.Tick(100);scene.Show(s);
        if(!s.Start(0,0))throw new System.Exception("Owner dispatch");
        s=Reload();
        while(s.pending==0){s.Tick(s.clock+1);scene.Show(s);}
        s=Reload();s.Collect();s.Upgrade(0);s.tutorial=0;
        s.Tick(s.clock+100);
        s.rating=3;s.successes=3;s.Tick(s.clock+1);s=Reload();
        if(!s.Hire(s.applicants[0])||!s.Expand()||!s.Expand())throw new System.Exception("Expansion");
        for(int i=0;i<3;i++)s.levels[i]=100*(i+1);
        s.xp[0]=80;s.offers[0]=7;s.parked[0]=s.clock;
        if(!s.Start(0,0))throw new System.Exception("Engine service");
        s=Reload();scene.Show(s);
        if(s.orders[2]?.job!=7||s.orders[0]!=null||s.Count!=1)throw new System.Exception("Save reload");
        for(int i=0;i<700;i++){s.Tick(s.clock+1);scene.Show(s);}
        Debug.Log("Block check complete");
    }
    public static void Linux(){
        GarageBuild.Setup();
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/Dock17.unity"},"Build/Preview.x86_64",BuildTarget.StandaloneLinux64,BuildOptions.None);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Failed");
    }
}
