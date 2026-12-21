using UnityEngine;

public partial class Diorama {
    public void Show(Shop s,int preview,bool collection,float centerY){
        if(layout!=s.tools+(s.lots<<10))Reset(s);
        float t=Time.time;
        if(second!=s.clock){second=s.clock;tick=t;}
        Customers(s,t);Idle(s,t);
        for(int i=0;i<s.Bays;i++)Service(s,i,t);
        raceSign.gameObject.SetActive(!collection);
        if(collection){
            if(project==null||project.model!=preview||project.paint!=Paint[s.paint]){
                if(project!=null)Clear(project.root);
                project=MakeCar(preview,Paint[s.paint]);
            }
            bool owned=preview==s.selected&&s.owned!=0;
            project.Tune(owned?s.Mod(0):0,owned?s.Mod(1):0,owned?s.Mod(2):0);
            project.root.position=V(1,.07f,-4.55f);
            project.root.rotation=Quaternion.Euler(0,193+15*Mathf.Sin(t*.53f),0);
            project.hood.localRotation=Quaternion.Euler(owned&&s.Mod(0)+s.Mod(2)>0?-61:0,0,0);
        }
        if(project!=null)project.root.gameObject.SetActive(collection);
        for(int i=0;i<traffic.Length;i++){
            bool cross=i>=6;
            int a=i%2==0?1:-1;
            float distance=Mathf.Repeat(t*(cross?6:8)+i*(cross?24:16),96)-48;
            traffic[i].position=cross?V(-15+a*1.64f,.025f,a*distance):V(a*distance,0,-13-a*1.61f);
            traffic[i].rotation=Quaternion.Euler(0,cross?a==1?0:180:90*a,0);
        }
        for(int i=0;i<walkers.Length;i++){
            int a=i%2==0?1:-1;
            walkers[i].Pose(V(a*(Mathf.Repeat(t*1.33f+12*i,60)-30),.1f,i<3?-17.51f:-7.76f),90*a,Mathf.Sin(t*8+i));
        }
        for(int i=0;i<3;i++)train[i].position=V(Mathf.Repeat(t*12,214)-60-9.33f*i,0,31);
        float phase=Mathf.Repeat(t/210f,1),day=.5f+.5f*Mathf.Cos(phase*Mathf.PI*2);
        bool wet=Mathf.Repeat(t,126)>96;
        weather=wet?"RAIN":day<.25f?"NIGHT":day<.57f?phase<.5f?"DUSK":"DAWN":"SUNNY";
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
        float half=collection?4.68f:zoom*(9.2f+(s.Bays-1)*2.76f);
        cam.orthographicSize=half/Mathf.Min(cam.aspect,1);
        Vector3 look=collection?V(1,.8f,-4.55f):V(-1.17f+3.14f*(s.Bays-1),.24f,-1.06f)+pan;
        cam.transform.position=look-cam.transform.forward*Mathf.Max(36,cam.orthographicSize*1.22f)+cam.transform.up*((.5f-centerY)*2*cam.orthographicSize);
    }
    public void Focus(Shop s,int bay){
        pan=V(1.17f+6.6f*bay-3.14f*(s.Bays-1),0,3.4f);
        zoom=.52f;
    }
    public void Pan(Vector2 delta){
        var forward=Vector3.Cross(cam.transform.right,Vector3.up);
        pan-=(cam.transform.right*delta.x+forward*(delta.y/.67f))*(2*cam.orthographicSize/Screen.height);
        pan=V(Mathf.Clamp(pan.x,-14,46),0,Mathf.Clamp(pan.z,-12,22));
    }
    public int Pick(Vector2 point,Shop s,out int index){
        var ray=cam.ScreenPointToRay(point);
        index=0;
        bool Hit(Vector3 p,Vector3 size)=>new Bounds(p,size).IntersectRay(ray);
        for(int i=0;i<9;i++)if(Hit(Plot(i)+V(0,1,0),V(9.34f,2.75f,6.7f))){index=i;return 6;}
        for(int w=0;w<6;w++)if(s.Hired(w)&&Hit(staff[w].root.position+Vector3.up,V(1.23f,2.2f,1.18f))){index=w;return 1;}
        if(Hit(V(-5.85f,1.7f,2.6f),V(4.97f,3.5f,6.53f)))return 1;
        if(Hit(V(2.5f,1.5f,-6.88f),V(2.66f,3.27f,.51f)))return 4;
        if(s.Bays<3&&Hit(V(5.62f+6.6f*(s.Bays-1),1.42f,.58f),V(4.27f,3,1.35f))){index=1;return 2;}
        for(int i=0;i<5;i++)if(queue[i].root.gameObject.activeSelf&&Hit(queue[i].root.position+Vector3.up,i<2?V(2,2,4.3f):V(4.3f,2,2))){index=i;return 0;}
        for(int i=0;i<s.Bays;i++)if(Hit(V(6.6f*i,1,2.43f),V(6.58f,2.6f,7.72f))){index=i;return 5;}
        if(Hit(V(0,0,-12),V(100,.42f,10))||Hit(V(-15,0,0),V(10,.41f,100)))return 0;
        return -1;
    }
}
