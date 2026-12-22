using UnityEngine;

public partial class Diorama {
    public static readonly Vector3 ExitPoint=new Vector3(-6,3.8f,9.55f);
    const string Neon="54DBFF",Cobalt="225CB2";
    public float load,throttle=.12f;
    public bool franchiseOpen;
    Transform barrier;
    void Interchange(Transform t){
        site.Place(-6,9.5f,3,.9f);
        var road=Group("Highway exit",t,-6,0,9.55f);
        Box(road,Asphalt,0,.01f,1.9f,5.2f,.12f,6);
        for(int side=-1;side<=1;side+=2){
            Box(road,Dark,2.23f*side,1.67f,0,.33f,3.35f,.5f);
            Box(road,Neon,2.23f*side,1.67f,-.27f,.14f,3.2f,.09f);
            Box(road,Cream,2.1f*side,.08f,2.1f,.13f,.02f,4.1f);
        }
        barrier=Group("Exit arm",world,-8.1f,1.3f,9.53f);
        for(int k=0;k<8;k++)Box(barrier,k%2==0?Neon:Cobalt,.255f+.51f*k,0,0,.51f,.19f,.2f);
        if(franchiseOpen)barrier.localRotation=Quaternion.Euler(0,0,83);
        Box(road,Cobalt,0,3.5f,0,5.12f,1.2f,.44f);
        Sign(road,"EXIT",Cobalt,0,3.5f,-.26f,.154f);
        Box(road,Neon,0,2.89f,0,4.7f,.09f,.53f);
        var glow=mats[Neon];glow.EnableKeyword("_EMISSION");glow.SetColor("_EmissionColor",Tint(Neon)*.75f);
    }
    void Cell(Transform b,int grade){
        Box(b,Dark,0,1.96f,3.74f,6.6f,3.92f,.3f);
        Box(b,Cobalt,0,.13f,0,6.49f,.09f,7.3f);
        Box(b,Dark,0,.19f,0,3.3f,.12f,5.2f);
        Sign(b,"DYNO",Cobalt,0,4.36f,3.5f,.21f);
        Box(b,Glass,0,2.38f,3.46f,4.3f,2.03f,.2f);
        for(int a=-1;a<=1;a+=2){
            Box(b,Steel,a*2.91f,1.47f,1.82f,.29f,3,3.53f);
            Box(b,Neon,a*2.91f,3.04f,1.82f,.29f,.12f,3.53f);
            Box(b,Neon,a*1.79f,.24f,0,.11f,.05f,5.2f);
            Box(b,Dark,a*2.13f,.79f,-2.4f,1.19f,1.42f,.72f);
            Box(b,Steel,a*2.13f,.85f,-2.77f,1.04f,.14f,1.04f,true).localRotation=Quaternion.Euler(90,0,0);
            if(grade>0)Box(b,Gold,a*1.38f,.42f,1.33f,.38f,.52f,.28f);
            if(grade==3)Box(b,Neon,a*1.37f,.45f,-1.34f,.38f,.62f,.53f);
        }
    }
    void Bench(Station b,Transform t,int gear){
        b.rotors=new Transform[gear>=2?4:2];
        b.chart=new Transform[10];
        for(int k=0;k<b.rotors.Length;k++){
            var drum=b.rotors[k]=Group("Dynamometer drum",t,0,0,(k/2==0?1:-1)*1.32f+(k%2==0?-.28f:.28f));
            Box(drum,Steel,0,0,0,.53f,1.58f,.53f,true).localRotation=Quaternion.Euler(0,0,90);
            Box(drum,Gold,0,.25f,0,3.12f,.05f,.075f);
        }
        for(int i=0;i<10;i++)b.chart[i]=Box(t,i<8?Neon:Gold,-1.73f+.38f*i,1.5f,3.23f,.25f,.21f,.12f);
        b.straps=Group("Ratchet straps",t);
        for(int side=-1;side<=1;side+=2)for(int axle=-1;axle<=1;axle+=2){
            Box(b.straps,Gold,side*1.34f,.33f,axle*1.34f,.87f,.064f,.095f).localRotation=Quaternion.Euler(0,0,-side*27);
            Box(b.straps,Dark,side*1.67f,.18f,axle*1.34f,.23f,.12f,.21f);
        }
        b.fans=new Transform[2];
        for(int i=0;i<2;i++){
            var fan=b.fans[i]=Group("Cooling fan",t,i==0?-2.13f:2.13f,.72f,-2.96f);
            for(int k=0;k<3;k++)Box(fan,Dark,0,0,0,.139f,.92f,.08f).localRotation=Quaternion.Euler(0,0,60*k);
        }
    }
    void RunCell(Shop s,Station b,int i,float time,int job){
        var o=b.order;
        b.straps.gameObject.SetActive(job>=0);
        float rpm=job<0?0:o.manual?throttle:.28f+.71f*Mathf.PingPong(time*(.31f+.04f*job),1);
        load=Mathf.Max(load,rpm);
        b.spin+=rpm*Time.deltaTime*950;
        foreach(var r in b.rotors)r.localRotation=Quaternion.Euler(b.spin,0,0);
        foreach(var fan in b.fans)fan.localRotation=Quaternion.Euler(0,0,-b.spin);
        for(int n=0;n<10;n++){
            float h=.13f+rpm*(.44f+n*.115f);
            b.chart[n].localScale=V(.25f,h,.12f);
            b.chart[n].localPosition=V(-1.73f+.38f*n,1.36f+h*.5f,3.23f);
        }
        for(int k=0;k<b.particles.Length;k++){
            var p=b.particles[k];
            p.gameObject.SetActive(job>=0&&k<4+s.quality*4);
            if(job<0)continue;
            float u=Mathf.Repeat(time*1.7f+.157f*k,1);
            p.localPosition=V((k%2==0?-1:1)*(.39f+u*.4f),.38f+u*(.85f+rpm),2+u);
            p.localScale=Vector3.one*(.22f*rpm*(1-u));
            p.GetComponent<Renderer>().sharedMaterial=mats[rpm>.85f&&k%3==0?Gold:k%2==0?Steel:Light];
        }
        if(o==null)return;
        var center=V(i*6.6f,.30f,2.44f);
        Drive(s,o,i,b.car,center,0);
        if(job>=0){
            b.car.Roll(-b.spin);
            b.car.body.localPosition=V(0,.027f*Mathf.Sin(time*39)*rpm,0);
        }
        if(!o.canceled)staff[o.worker].Pose(WalkIn(b,center,V(-2.12f,0,1.58f),o,i,s),60,job<0?Mathf.Sin(time*10):0,false,rpm);
    }
}
