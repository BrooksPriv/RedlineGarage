using UnityEngine;

public partial class Diorama {
    class Station {
        public Shop.Order order;
        public Vehicle car;
        public Person owner;
        public Transform jack,arms,crane,cable,oil,battery,pad,rag,pan,can,booth;
        public Vector3 workerStart;
        public bool painted;public float spin;public Transform[] rotors,chart,fans;public Transform straps;
        public Transform[] particles=new Transform[14];
    }
    Station[] bays=new Station[Shop.MaxBays];
    Vehicle[] queue=new Vehicle[24];
    float tick;
    long second;
    public float zoom=1;
    public Vector3 pan;
    public void Center(){pan=Vector3.zero;zoom=1;}
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    static float Ramp(float t,float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
    static float Pulse(float t,float a,float b,float c,float d)=>Ramp(t,a,b)-Ramp(t,c,d);
    static Vector3 Parking(int i)=>V(Shop.Stall(i),.05f,-3.94f);
    Vehicle CustomerCar(Shop s,int j,int style){
        int rank=Shop.Rank(j);
        var v=MakeCar(s.Dyno?4+style%2:Shop.Customer(j,style),rank==3?Gold:Paint[(style+j)%6]);
        v.wing.gameObject.SetActive(s.Dyno||rank>=2);
        if(s.Dyno){
            v.body.localScale=V(1.04f,.86f,1);
            v.turbo.gameObject.SetActive(true);
            for(int a=-1;a<=1;a+=2){
                Box(v.body,Neon,a*.99f,.53f,0,.042f,.18f,3.71f);
                Box(v.body,Dark,a*.59f,1.39f,-.2f,.21f,.14f,1.35f);
            }
            return v;
        }
        if(rank==1){
            // Tall estate and panel van silhouettes share a chassis.
            Box(v.body,v.paint,0,1.38f,-.58f,1.77f,.69f,2.53f);
            Box(v.body,Glass,0,1.38f,.7f,1.57f,.53f,.064f);
            if(style%2==0)Box(v.body,Glass,0,1.41f,-.57f,1.79f,.41f,2.26f);
            else Box(v.body,Cream,0,1.24f,-.72f,1.79f,.14f,2.04f);
        }
        if(rank>=2){
            v.body.localScale=V(1.03f,.91f,1);
            for(int a=-1;a<=1;a+=2)Box(v.hood,style%2==0?Dark:Cream,a*.24f,.036f,.64f,.14f,.028f,1.07f);
        }
        return v;
    }
    // Absolute route time reprojects a stalled vehicle onto its reserved path.
    // No integration drift or waiting in the middle of a junction.
    float fraction;
    void Place(Vehicle v,Vector3 target,float yaw,float spin,float steering=0){
        if((target-v.root.position).sqrMagnitude>.04f&&Time.time-v.progressAt>3){
            v.root.position=v.safePoint;
            v.progressAt=Time.time;
        }
        v.root.SetPositionAndRotation(target,Quaternion.Euler(0,yaw,0));
        if((v.root.position-v.safePoint).sqrMagnitude>.04f){
            v.safePoint=v.root.position;v.progressAt=Time.time;
        }
        v.Roll(spin,steering);
    }
    void Customers(Shop s,float time){
        fraction=Mathf.Min(.999f,(time-tick)*10);
        for(int i=0;i<s.Capacity;i++){
            int job=s.offers[i];
            var v=queue[i];
            if(job<0){if(v!=null)v.root.gameObject.SetActive(false);continue;}
            if(v==null||v.ticket!=s.tickets[i]){
                if(v!=null)Clear(v.root);
                queue[i]=v=CustomerCar(s,job,s.styles[i]);v.ticket=s.tickets[i];
            }
            float u=51+(s.clock-s.parked[i])+fraction;
            if(s.parked[i]==0)u=51;
            v.root.gameObject.SetActive(u>=0);
            Vector3 stall=Parking(i);
            var corner=V(stall.x,.05f,-11.05f);
            float turn=Ramp(u,37,42);
            var p=u<39?Vector3.Lerp(V(Mathf.Max(72,apronEnd+52),0,-11.05f),corner,u/39):Vector3.Lerp(corner,stall,Ramp(u,39,51));
            Place(v,p,-90+90*turn,Mathf.Min(51,u)*163,24*Mathf.Sin(turn*Mathf.PI));
        }
    }
    void Drive(Shop s,Shop.Order o,int i,Vehicle car,Vector3 center,float high){
        float left=o.begin-s.clock-fraction;
        if(left>0){
            var start=Parking(o.slot);
            var a=V(start.x,.08f,-9.23f);
            var b=V(center.x,.08f,-9.23f);
            int travel=s.Travel(o.slot,i);float d=travel-left;
            float turn=Ramp(d,6,10);
            float straighten=Ramp(18-left,0,5);
            var p=d<8?Vector3.Lerp(start,a,d/8):left>16?Vector3.Lerp(a,b,(d-8)/(travel-24)):Vector3.Lerp(b,center,1-left/16);
            Place(car,p,(start.x<b.x?-90:90)*(turn+straighten),-Mathf.Max(0,d)*101,22*Mathf.Sin(turn*Mathf.PI));
        }else if(o.exit>0){
            float d=62+4*i+(s.clock-o.exit)+fraction;
            var bend=V(center.x,.04f,-11.05f);
            var p=d<18?Vector3.Lerp(center,bend,d/18):Vector3.Lerp(bend,V(-72,0,-11.05f),(d-18)/(44+4*i));
            Place(car,p,180+90*Ramp(d,16,20),Mathf.Max(0,d)*165);
        }else Place(car,center+V(0,high,0),180,0);
    }
    void BuildStation(int i,Shop s){
        var b=bays[i]=new Station();
        b.owner=Actor("C45791");
        var t=Group("Service station",world,i*6.6f,.14f,2.44f);
        if(s.Dyno){
            b.owner.root.gameObject.SetActive(false);
            Bench(b,t,s.Gear(i));
            for(int k=0;k<b.particles.Length;k++)b.particles[k]=Box(t,Light,0,0,0,.1f,.1f,.1f);
            return;
        }
        b.arms=Group("Lift arms",t);
        for(int a=-1;a<=1;a+=2){
            Box(b.arms,Gold,0,0,a*.81f,2.98f,.14f,.21f);
            Box(b.arms,Steel,a*1.35f,0,0,.16f,.18f,2);
        }
        b.jack=Group(Shop.Equipment[s.Gear(i)],t);
        Part(b.jack,s.Gear(i)==1?"Bellows":"Trolley",s.Gear(i)==1?Teal:Red);
        if(s.Gear(i)==3)for(int a=-1;a<=1;a+=2)
            Box(b.arms,Steel,a*.83f,0,0,.6f,.15f,4.78f);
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
        b.rag=Box(t,"7BD6ED",0,0,0,.42f,.13f,.44f);
        for(int j=0;j<b.particles.Length;j++)b.particles[j]=Box(t,j%2==0?Gold:Cream,0,0,0,.06f,.1f,.06f);
    }
    void Reset(Shop s){
        Clear(world);world=Group("Dock 17",null);layout=s.Layout;
        apronEnd=Mathf.Max(17,Shop.Stall(s.Capacity-1)+2,6.6f*s.Bays+4);
        Neighborhood();Lot(s);
        for(int i=0;i<s.Bays;i++)BuildStation(i,s);
        for(int i=0;i<staff.Length;i++)staff[i]=Actor(Shop.Uniform[Shop.Portrait(i)]);
        System.Array.Clear(queue,0,queue.Length);
        BuildPreview();
    }
    void Idle(Shop s,float t){
        int position=0;
        for(int w=0;w<staff.Length;w++){
            var a=staff[w];
            a.root.gameObject.SetActive(w==Shop.Owner||s.Hired(w));
            if(!s.Free(w))continue;
            float u=Mathf.PingPong(t*.125f+w*.41f,1);
            float x=w==0?-2.47f:w==1?2.56f:-7.4f+position++*Mathf.Min(5.5f,(s.Bays*6.6f+2)/s.CrewLimit);
            Vector3 start=w<2?V(x,.11f,4.41f):V(x,0,-1.13f);
            Vector3 end=w<2?V(x,.11f,-.45f):V(x+Mathf.Min(2.2f,s.Bays*.68f),0,-1.18f);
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
                b.car=CustomerCar(s,o.job,o.style);
                b.painted=false;
                b.workerStart=staff[o.worker].root.position;
            }
        }
        int j=o==null||o.canceled||s.clock<o.begin||o.exit>0?-1:o.job;
        if(s.Dyno){RunCell(s,b,i,time,j);return;}
        bool swap=j==7||j==8,paint=j==5||j>=8;
        bool wheels=j==2||j==3||j==4;
        float t=j<0?0:o.manual?.32f+.44f*o.Progress:.19f+.8f*Mathf.Clamp01(1-(o.end-s.clock-fraction)/o.duration);
        float lift=Pulse(t,.20f,.29f,.66f,.73f);
        float high=lift*(s.Gear(i)>=2?1.02f:s.Gear(i)==1?.58f:.38f)*(wheels||j==0?1:0);
        b.arms.gameObject.SetActive(s.Gear(i)>=2);
        b.arms.localPosition=V(0,.07f+high,0);
        b.arms.localScale=V(1,1,s.Gear(i)==3?1:.16f+.84f*lift);
        b.jack.localScale=V(1,1+high*(s.Gear(i)==1?1.6f:.5f),1);
        b.jack.gameObject.SetActive(s.Gear(i)<2);
        b.jack.localPosition=Vector3.Lerp(V(-2.23f,0,-2.49f),V(0,0,-1.83f),Pulse(t,.16f,.23f,.72f,.77f));
        b.crane.gameObject.SetActive(swap);
        b.crane.localPosition=V(0,0,swap?-1.37f:1.58f);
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
        int budget=5+4*s.quality;
        bool movingCar=o!=null&&(o.exit>0||s.clock<o.begin);
        for(int k=0;k<b.particles.Length;k++){
            var p=b.particles[k];
            bool spray=paint&&t>.48f&&t<.69f;
            bool dust=lift>0&&lift<1;
            bool impact=t>.29f&&t<.47f&&(paint||wheels&&Mathf.Repeat(time*3,1)<.32f);
            bool steam=t>.75f&&t<.82f;
            bool cheer=o!=null&&!o.failed&&t>.90f;
            bool shine=j>=0&&Shop.Rank(j)==3&&k<3;
            bool emit=k<budget&&(dust||impact||spray||steam||cheer||shine||movingCar&&k<5);
            p.gameObject.SetActive(emit);
            if(!emit)continue;
            float f=Mathf.Repeat(time*2.38f+k*.317f,1);
            float side=k%2==0?-1:1;
            if(movingCar)p.position=b.car.root.TransformPoint(V(side*.83f,.17f+f*.6f,-1.66f-f));
            else p.localPosition=spray?V(1.65f-f,.52f+k*.071f,Mathf.Sin(time*4)*1.34f):
                dust?V(side*(1+f),.11f+f*.25f,Mathf.Sin(k)*1.3f):
                steam?V(1-f,1+f,-1.44f+Mathf.Sin(k)*.5f):
                cheer?V(side*f*2,1.7f+f*3-2*f*f,Mathf.Sin(k*7)):
                impact?V(1+f,high+.67f+f*(k%5)-4*f*f,-.79f+Mathf.Sin(k*7)*f):
                V(side*.8f,1.2f+f,Mathf.Sin(time+k)*1.4f);
            p.localScale=Vector3.one*((spray||dust||movingCar||steam?.19f:.102f)*(1-f));
            p.GetComponent<Renderer>().sharedMaterial=mats[spray?Coral:steam||movingCar&&k<2?Light:dust||movingCar?Cream:k%2==0?Gold:Cream];
        }
        if(o==null)return;
        var car=b.car;
        if(paint&&Shop.Rank(j)!=3&&!b.painted&&t>=.598f){
            b.painted=true;
            foreach(var renderer in car.body.GetComponentsInChildren<MeshRenderer>(true))
                renderer.sharedMaterial=Enamel(Paint[(car.model+2)%6]);
        }
        Vector3 center=V(i*6.6f,.164f,2.44f);
        Drive(s,o,i,car,center,high);
        if(o.canceled)return;
        car.body.localPosition=V(0,Mathf.Sin(time*22)*.026f*(Pulse(t,.13f,.16f,.19f,.25f)),0);
        float open=Pulse(t,.216f,.289f,.67f,.738f);
        car.hood.localRotation=Quaternion.Euler(wheels||paint&&!swap?0:-66*open,0,0);
        car.door.localRotation=Quaternion.Euler(0,68*(Pulse(t,.198f,.22f,.24f,.27f)+Pulse(t,.79f,.818f,.83f,.86f)),0);
        car.other.localRotation=Quaternion.Euler(0,paint?-53*open:0,0);
        car.trunk.localRotation=Quaternion.Euler(paint?58*open:0,0,0);
        float detach=wheels?Pulse(t,.32f,.41f,.57f,.66f):0;
        car.wheel.localPosition=V(-.922f-detach*1.17f,.392f-detach*high,1.32f-.53f*detach);
        b.pad.localPosition=V(1.08f+.47f*detach,.47f+high,-1.31f);
        b.oil.localPosition=V(.3f,high*.5f,-1.2f);b.oil.localScale=V(.077f,high+.24f,.077f);
        b.battery.localPosition=V(-.12f+Pulse(t,.33f,.47f,.53f,.66f)*1.41f,1.11f+.42f*Pulse(t,.28f,.34f,.66f,.69f),-1.25f);
        float pull=swap?Pulse(t,.31f,.451f,.54f,.65f):0;
        car.InstallMotor(swap&&t>.5f);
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
        var next=WalkIn(b,center,path,o,i,s);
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
