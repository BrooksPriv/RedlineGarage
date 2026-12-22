using UnityEngine;

public partial class Diorama {
    public void Show(Shop s){
        if(layout!=s.Layout)Reset(s);
        ShowPreview(s);
        float t=Time.time;
        barrier.localRotation=Quaternion.Euler(0,0,Mathf.MoveTowards(barrier.localEulerAngles.z,franchiseOpen?83:0,Time.deltaTime*92));
        if(second!=s.clock){second=s.clock;tick=t;}
        load=0;Customers(s,t);Idle(s,t);
        for(int i=0;i<s.Bays;i++)if(!s.Building||s.construction!=i)Service(s,i,t);
        for(int i=0;i<traffic.Length;i++){
            // Separate through lanes. The westbound frontage lane is customer-only.
            bool north=i>=5;
            float x=Mathf.Repeat(t*8+(i%5)*56,280)-140;
            traffic[i].position=V((north?-x:x)+60,.025f,north?17.61f:-14.72f);
            traffic[i].rotation=Quaternion.Euler(0,north?-90:90,0);
        }
        float front=Mathf.Repeat(t*12,320)-88;
        float closed=Pulse(front,-43,-26,14,29);
        for(int k=0;k<2;k++)gates[k].localRotation=Quaternion.Euler(0,0,(k==0?1:-1)*84*(1-closed));
        for(int i=0;i<walkers.Length;i++){
            int a=i%2==0?1:-1;
            walkers[i].Pose(V(a*(Mathf.Repeat(t*1.33f+12*i,60)-30),.1f,i<3?-17.51f:11.4f),90*a,Mathf.Sin(t*8+i));
        }
        for(int i=0;i<3;i++)train[i].position=V(front-9.33f*i,0,31);
        float phase=Mathf.Repeat(t/210f,1),day=.5f+.5f*Mathf.Cos(phase*Mathf.PI*2);
        bool wet=Mathf.Repeat(t,126)>96;
        sun.transform.rotation=Quaternion.Euler(29+day*24,-41+Mathf.Sin(phase*6.283f)*61,0);
        sun.intensity=(.36f+.355f*day)*(wet?.56f:1);
        sun.color=Color.Lerp(Tint("829BF8"),Tint("FFE9BD"),Mathf.Clamp01(day*1.6f));
        RenderSettings.ambientLight=Color.Lerp(Tint("576995"),Tint("818796"),day);
        foreach(var light in lamps){
            light.SetColor("_EmissionColor",Tint("FFD593")*(1-day)*.85f);
        }
        rain.gameObject.SetActive(wet);
        if(wet)for(int i=0;i<drops.Length;i++){
            var p=drops[i];
            p.position=pan+V(Mathf.Repeat(17.42f*i+t*2,25)-12,Mathf.Repeat(i*.733f-t*11,8),Mathf.Repeat(11.29f*i,36)-18);
            p.rotation=Quaternion.Euler(0,0,12);
        }
        cam.transform.rotation=Quaternion.Euler(42,-30,0);
        float half=zoom*(9.2f+Mathf.Min(3,s.Bays-1)*2.76f);
        cam.orthographicSize=half/Mathf.Min(cam.aspect,1);
        Vector3 look=V(-1.17f+3.14f*Mathf.Min(3,s.Bays-1),.24f,-1.06f)+pan;
        if(preview)look-=Vector3.Cross(cam.transform.right,Vector3.up)*half*.91f;
        cam.transform.position=look-cam.transform.forward*Mathf.Max(36,cam.orthographicSize*1.22f);
    }
    public void Focus(Shop s,int bay){
        pan=V(1.17f+6.6f*bay-3.14f*Mathf.Min(3,s.Bays-1),0,3.4f);
        zoom=.52f;
    }
    public void Pan(Vector2 delta){
        var forward=Vector3.Cross(cam.transform.right,Vector3.up);
        pan-=(cam.transform.right*delta.x+forward*(delta.y/.67f))*(2*cam.orthographicSize/Screen.height);
        pan=V(Mathf.Clamp(pan.x,-10,apronEnd),0,Mathf.Clamp(pan.z,-9,14));
    }
    public int Pick(Vector2 point,Shop s,out int index){
        var ray=cam.ScreenPointToRay(point);
        index=0;
        bool Hit(Vector3 p,Vector3 size)=>new Bounds(p,size).IntersectRay(ray);
        if(Hit(V(-6,2,9.55f),V(5.1f,4.6f,1.5f)))return 3;
        for(int w=1;w<staff.Length;w++)if(s.Hired(w)&&Hit(staff[w].root.position+Vector3.up,V(1.23f,2.2f,1.18f))){index=w;return 1;}
        if(Hit(V(-5.85f,1.7f,2.6f),V(4.97f,3.5f,6.53f)))return 1;
        if(s.Bays<Shop.MaxBays&&Hit(V(5.62f+6.6f*(s.Bays-1),1.42f,.58f),V(4.27f,3,1.35f))){index=s.Bays;return 2;}
        for(int i=0;i<s.Capacity;i++)if(queue[i]!=null&&queue[i].root.gameObject.activeSelf&&Hit(queue[i].root.position+Vector3.up,V(2,2,4.3f))){index=i;return 0;}
        for(int i=0;i<s.Bays;i++)if(Hit(V(6.6f*i,1,2.43f),V(6.58f,2.6f,7.72f))){index=i;return 2;}
        if(Hit(V(64,0,-12),V(282,.42f,10))||Hit(V(-15,0,0),V(10,.41f,100)))return 0;
        return -1;
    }
}
