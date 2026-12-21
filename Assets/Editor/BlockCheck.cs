using UnityEngine;
using UnityEditor;
using System.IO;

public static class BlockCheck {
    public static void Run(){
        GarageBuild.Setup();
        var cam=new GameObject("Inspection").AddComponent<Camera>();
        bool graphics=SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null;
        var rt=graphics?new RenderTexture(720,1440,24):null;
        cam.targetTexture=rt;
        var scene=new Diorama(cam,Shader.Find("Universal Render Pipeline/Lit"));
        var s=new Shop{employees=7,cash=50000};
        s.Tick(100);
        void Capture(string name){
            scene.Show(s,0,false,.5f);
            if(!graphics)return;
            cam.Render();
            RenderTexture.active=rt;
            var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
            File.WriteAllBytes("Build/"+name+".png",tex.EncodeToPNG());
            RenderTexture.active=null;
            Object.DestroyImmediate(tex);
        }
        Capture("day");
        scene.zoom=.55f;scene.pan=new Vector3(1.17f,0,3.4f);
        for(int i=0;i<5;i++){
            if(i==4)s.Unlock(2);
            if(!s.Start(i,i%3,2))throw new System.Exception("Start failed "+i);
            int n=s.orders[0].duration;
            s.Tick(s.clock+n/2);
            Capture("repair"+i);
            s.Tick(s.clock+n);
        }
        for(int i=0;i<10;i++)s.Unlock(i);
        s.offers=new[]{9,13,5,3,2};
        for(int i=0;i<3;i++)s.Start(i,i,2);
        scene.Center();Capture("expanded");
        var restored=JsonUtility.FromJson<Shop>(JsonUtility.ToJson(s));
        restored.Tick(s.clock);
        if(restored.orders[2]?.slot!=2||restored.Bays!=3)throw new System.Exception("Bad saved state");
        for(int i=0;i<9;i++)s.BuyLot(i);
        for(int i=0;i<75;i++){
            s.Tick(s.clock+1);
            scene.Show(s,0,false,.5f);
        }
        scene.Track(s);scene.Drive(new Sprint(s));scene.Show(s,3,true,.6f);
        Debug.Log("Block check complete");

    }
}
