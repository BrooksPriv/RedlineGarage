using UnityEngine;

public partial class Diorama {
    class Station {
        public Shop.Order order;
        public Vehicle car;
        public Person owner;
        public Transform jack,arms,crane,cable,oil,battery,pad,dyno,rag,pan,can,booth;
        public Vector3 workerStart;
        public bool painted;
        public Transform[] particles=new Transform[14];
    }
    Station[] bays=new Station[3];
    Vehicle[] queue=new Vehicle[5];
    float[] arrivals=new float[5];
    Vehicle project;
    float tick;
    long second;
    public string weather;
    public float zoom=1;
    public Vector3 pan;
    public void Center(){pan=Vector3.zero;zoom=1;}
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    static float Ramp(float t,float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
    static float Pulse(float t,float a,float b,float c,float d)=>Ramp(t,a,b)-Ramp(t,c,d);
    static Vector3 Parking(int i)=>i<2?V(-6.51f+2.86f*i,.05f,-4.36f):V(5.42f+(i-2)*5.24f,.14f,-8.46f);
    void BuildStation(int i,Shop s){
        var b=bays[i]=new Station();
        b.owner=Actor("C45791");
        var t=Group("Service station",world,i*6.6f,.14f,2.44f);
        b.arms=Group("Lift arms",t);
        for(int a=-1;a<=1;a+=2){
            Box(b.arms,Gold,0,0,a*.81f,2.98f,.14f,.21f);
            Box(b.arms,Steel,a*1.35f,0,0,.16f,.18f,2);
        }
        b.jack=Group("Floor jack",t);
        Box(b.jack,s.Has(0)?Teal:Red,0,.126f,0,.56f,.2f,1.03f);
        Box(b.jack,Dark,0,.51f,-.59f,.073f,.93f,.074f).localRotation=Quaternion.Euler(-19,0,0);
        b.oil=Box(t,"784228",0,0,-1.34f,.041f,.3f,.041f);
        b.pan=Box(t,Dark,.3f,.08f,-1.23f,.72f,.063f,.72f,true);
        b.can=Box(t,Gold,0,0,0,.288f,.462f,.32f);
        b.booth=Group("Spray rails",t);
        for(int a=-1;a<=1;a+=2){
            Box(b.booth,Teal,a*1.79f,1.16f,0,.12f,2.31f,.156f);
            Box(b.booth,Light,a*1.79f,2.31f,0,.38f,.16f,.36f);
            Box(b.booth,Red,a*1.63f,1.16f,0,.22f,.16f,.14f);
        }
        b.battery=Box(t,Gold,0,0,0,.44f,.33f,.36f);
        b.pad=Box(t,Red,0,0,0,.17f,.34f,.2f);
        b.crane=Group("Hoist",t);
        Box(b.crane,Red,2,1.64f,0,.226f,3.27f,.25f);
        Box(b.crane,Red,1,3.22f,0,2.46f,.19f,.21f);
        Box(b.crane,Dark,1.76f,.12f,0,1.08f,.18f,1.39f);
        b.cable=Box(b.crane,Dark,0,2,0,.06f,2,.06f);
        b.dyno=Group("Rollers",t,0,.05f,-1.31f);
        for(int a=-1;a<=1;a+=2){
            Box(b.dyno,Steel,a*.93f,0,0,.44f,.382f,.44f,true).localRotation=Quaternion.Euler(0,0,90);
            Box(b.dyno,Gold,a*.93f,.21f,0,.75f,.06f,.094f);
        }
        b.rag=Box(t,"7BD6ED",0,0,0,.42f,.13f,.44f);
        for(int j=0;j<b.particles.Length;j++)b.particles[j]=Box(t,j%2==0?Gold:Cream,0,0,0,.06f,.1f,.06f);
    }
    void Reset(Shop s){
        Clear(world);world=Group("Dock 17",null);layout=s.tools+(s.lots<<10);
        Neighborhood();Lot(s);Estates(s);
        for(int i=0;i<s.Bays;i++)BuildStation(i,s);
        for(int i=0;i<6;i++)staff[i]=Actor(new[]{"FFAC23","298BCA","E65B42","76B85A","874F91","FAE8CC"}[i]);
        for(int i=0;i<5;i++){queue[i]=null;arrivals[i]=Time.time+(i<2||i==3?-10:i==2?-1.05f:.12f);}
        project=null;
    }
    public void Replace(int slot){arrivals[slot]=Time.time+2.4f;}
    void Customers(Shop s,float time){
        for(int i=0;i<5;i++){
            int model=Shop.Customer(s.offers[i],i);
            var v=queue[i];
            if(v==null||v.model!=model){
                if(v!=null)Clear(v.root);
                queue[i]=v=MakeCar(model,Paint[model]);
            }
            float t=(time-arrivals[i])/4.8f;
            v.root.gameObject.SetActive(t>=0);
            var p=Parking(i);
            float turn=Ramp(t,.62f,1);
            v.root.position=Vector3.Lerp(V(p.x+27,.08f,-10.31f),V(p.x+1.8f,.1f,-10.31f),Mathf.Clamp01(t/.66f));
            if(t>.66f)v.root.position=Vector3.Lerp(V(p.x+1.8f,.1f,-10.31f),p,Ramp(t,.66f,1));
            v.root.rotation=Quaternion.Euler(0,-90+(i<2?90:0)*turn,0);
            v.Roll(Mathf.Min(t,1)*4350,25*Mathf.Sin(turn*Mathf.PI));
        }
    }
    void Idle(Shop s,float t){
        for(int w=0;w<6;w++){
            var a=staff[w];
            a.root.gameObject.SetActive(s.Hired(w));
            if(!s.Free(w))continue;
            float u=Mathf.PingPong(t*.125f+w*.41f,1);
            float x=w==0?-2.47f:w==1?2.56f:w==2?-4.38f:(w-3)*2.31f-2;
            Vector3 start=w<2?V(x,.11f,4.41f):V(x,0,-1.13f);
            Vector3 end=w<2?V(x,.11f,-.45f):V(x+2.2f,0,-1.18f);
            float f=Ramp(u,.14f,.76f);
            bool walking=f>0&&f<1;
            a.Pose(Vector3.Lerp(start,end,f),walking?(w<2?180:90)+(Mathf.Repeat(t*.125f+w*.41f,2)>1?180:0):0,
                walking?Mathf.Sin(t*9):0,w==2||w==1&&walking,w==0&&!walking?1:0);
        }
    }
    void Service(Shop s,int i,float time){
        var b=bays[i];var o=s.orders[i];
        if(b.order!=o){
            if(b.car!=null)Clear(b.car.root);
            b.order=o;b.car=null;
            if(o!=null){
                int model=Shop.Customer(o.job,o.slot);
                b.car=MakeCar(model,Paint[model]);
                b.painted=false;
                b.workerStart=staff[o.worker].root.position;
                if(o.end-s.clock>=o.duration-1)Replace(o.slot);
            }
        }
        int j=o?.job??-1;
        bool swap=j==9||j==16,paint=j==5||j==16||j==21,dyno=j==13||j==17||j==20;
        bool wheels=j==2||j==3||j==4||j==11||j==15||j==18||j==19;
        float t=o==null?0:Mathf.Clamp01(1-(o.end-s.clock-Mathf.Min(.999f,time-tick))/o.duration);
        float lift=Pulse(t,.20f,.29f,.66f,.73f);
        float high=lift*(s.Has(1)||s.Has(3)?1.02f:.38f)*(wheels||j==0||j==10||j==14?1:0);
        b.arms.gameObject.SetActive(s.Has(1)||s.Has(3));
        b.arms.localPosition=V(0,.07f+high,0);
        b.arms.localScale=V(1,1,.16f+.84f*lift);
        b.jack.localPosition=Vector3.Lerp(V(-2.23f,0,-2.49f),V(0,0,-1.83f),Pulse(t,.16f,.23f,.72f,.77f));
        b.crane.gameObject.SetActive(swap||s.Has(4));
        b.crane.localPosition=V(0,0,swap?-1.37f:1.58f);
        b.dyno.gameObject.SetActive(dyno||s.Has(5));
        b.dyno.localRotation=Quaternion.Euler(dyno?time*500:0,0,0);
        b.owner.root.gameObject.SetActive(t>.70f&&t<.939f);
        b.rag.gameObject.SetActive(t>.735f&&t<.823f);
        b.oil.gameObject.SetActive(j==0&&t>.315f&&t<.53f);
        b.pan.gameObject.SetActive(j==0&&t>.29f&&t<.56f);
        b.can.gameObject.SetActive(j==0&&t>.54f&&t<.674f);
        b.can.localPosition=V(.61f,1.44f+high,-1.385f);
        b.can.localRotation=Quaternion.Euler(0,0,90*Pulse(t,.54f,.59f,.639f,.67f));
        b.booth.gameObject.SetActive(paint&&t>.47f&&t<.7f);
        b.booth.localPosition=V(0,0,Mathf.Sin(time*4)*1.34f);
        b.battery.gameObject.SetActive((j==1||j==6)&&t>.24f&&t<.71f);
        b.pad.gameObject.SetActive(j==3&&t>.37f&&t<.62f);
        bool sparks=j==5||j==14||j==10||j==16||j==12;
        for(int k=0;k<b.particles.Length;k++){
            var p=b.particles[k];
            bool spray=paint&&t>.48f&&t<.69f;
            bool emit=sparks&&t>.29f&&t<.47f||spray||t>.75f&&t<.82f||dyno&&lift>.99f;
            p.gameObject.SetActive(emit);
            if(!emit)continue;
            float f=Mathf.Repeat(time*2.38f+k*.317f,1);
            p.localPosition=spray?V(1.65f-f,.52f+k*.071f,Mathf.Sin(time*4)*1.34f):
                dyno?V(.69f+f,.4f+f,2.16f+f):
                t>.74f?V(1-f,1+f,-1.44f+Mathf.Sin(k)*.5f):
                V(1+f,high+.67f+f*(k%5)-4*f*f,-.79f+Mathf.Sin(k*7)*f);
            p.localScale=Vector3.one*((spray||dyno?.245f:.106f)*(1-f));
            p.GetComponent<Renderer>().sharedMaterial=mats[spray?Coral:dyno||t>.74f?Light:k%2==0?Gold:Cream];
        }
        if(o==null)return;
        var car=b.car;
        if(paint&&!b.painted&&t>=.598f){
            b.painted=true;
            foreach(var renderer in car.body.GetComponentsInChildren<MeshRenderer>(true))
                renderer.sharedMaterial=Enamel(Paint[(car.model+2)%6]);
        }
        Vector3 center=V(i*6.6f,.164f,2.44f),start=Parking(o.slot);
        var approach=V(center.x,.06f,-3.63f);
        if(t<.103f&&queue[o.slot].root.gameObject.activeSelf)
            queue[o.slot].root.gameObject.SetActive(false);
        float inTurn=Ramp(t,0,.101f);
        var corner=V(start.x,.06f,approach.z);
        if(o.slot>=2)corner=V(approach.x,.06f,start.z);
        var entry=Vector3.Lerp(Vector3.Lerp(start,corner,inTurn),Vector3.Lerp(corner,approach,inTurn),inTurn);
        car.root.position=Vector3.Lerp(entry,center,Ramp(t,.1f,.2f))
            +V(0,high,0)-V(0,0,19*Ramp(t,.862f,1));
        car.root.rotation=Quaternion.Euler(0,o.slot<2?180*inTurn:Mathf.Lerp(-90,-180,inTurn),0);
        float rev=dyno?lift*time*1070:0;
        car.Roll(rev+Ramp(t,0,.2f)*1780+Ramp(t,.862f,1)*2700,Mathf.Sin(inTurn*Mathf.PI)*28);
        car.body.localPosition=V(0,Mathf.Sin(time*22)*.026f*(dyno?lift:Pulse(t,.13f,.16f,.19f,.25f)),0);
        float open=Pulse(t,.216f,.289f,.67f,.738f);
        car.hood.localRotation=Quaternion.Euler(wheels||paint&&!swap||dyno?0:-66*open,0,0);
        car.door.localRotation=Quaternion.Euler(0,68*(Pulse(t,.198f,.22f,.24f,.27f)+Pulse(t,.79f,.818f,.83f,.86f)),0);
        car.other.localRotation=Quaternion.Euler(0,paint?-53*open:0,0);
        car.trunk.localRotation=Quaternion.Euler(paint||j==12?58*open:0,0,0);
        float detach=wheels?Pulse(t,.32f,.41f,.57f,.66f):0;
        car.wheel.localPosition=V(-.922f-detach*1.17f,.392f-detach*high,1.32f-.53f*detach);
        b.pad.localPosition=V(1.08f+.47f*detach,.47f+high,-1.31f);
        b.oil.localPosition=V(.3f,high*.5f,-1.2f);b.oil.localScale=V(.077f,high+.24f,.077f);
        b.battery.localPosition=V(-.12f+Pulse(t,.33f,.47f,.53f,.66f)*1.41f,1.11f+.42f*Pulse(t,.28f,.34f,.66f,.69f),-1.25f);
        float pull=swap?Pulse(t,.31f,.451f,.54f,.65f):0;
        car.Tune(swap&&t>.5f?1:0,0,(j==7||j==8)&&t>.5f?1:0);
        car.motor.localPosition=car.upgrade.localPosition=V(0,.81f+pull*1.74f,1.37f);
        float chain=2.26f-1.74f*pull;
        b.cable.localPosition=V(0,3.18f-chain*.5f,0);b.cable.localScale=V(.065f,chain,.065f);
        var walk=V(-2.07f,0,2.06f);
        var task=V(1.56f,0,paint?Mathf.Sin(time*4)*1.33f:-1.45f);
        float reach=Ramp(t,.13f,.3f)-Ramp(t,.81f,.958f);
        var path=Vector3.Lerp(walk,V(-1.93f,0,-2.64f),Mathf.Clamp01(reach*2));
        path=Vector3.Lerp(path,V(1.64f,0,-2.64f),Mathf.Clamp01((reach-.5f)*3));
        path=Vector3.Lerp(path,task,Mathf.Clamp01((reach-.833f)*6));
        var tech=staff[o.worker];
        var next=Vector3.Lerp(b.workerStart,center+path,Ramp(t,0,.128f));
        Vector3 heading=next-tech.root.position;
        bool moving=t<.128f||reach>0&&reach<.999f;
        float yaw=moving?Mathf.Atan2(heading.x,heading.z)*Mathf.Rad2Deg:reach>.99f?-90:0;
        tech.Pose(next,yaw,moving?Mathf.Sin(time*12):0,
            reach>0&&reach<1&&t<.3f,reach>=.99f&&t<.74f?1:0);
        b.rag.localPosition=V(1.014f,1.029f,-1.36f+.38f*Mathf.Sin(16*time));
        float inspect=Ramp(t,.7f,.79f)-Ramp(t,.85f,.94f);
        b.owner.Pose(center+Vector3.Lerp(V(-3,0,-3.35f),V(-1.63f,0,-1.17f),inspect),90,
            inspect<1?Mathf.Sin(time*11):0,false,0,t>.806f?(s.Stars(o)>=4?1:-.27f):0);
    }
}
