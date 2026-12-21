using System;

public class Sprint {
    public const int Length=1200;
    public float meters,speed=19,lane,side,angle,charge,boost,time,penalty;
    public int hits;
    public readonly float rival;
    readonly float engine,grip,nitro;
    public Sprint(Shop shop){
        engine=shop.selected*.65f+shop.Mod(0)*1.15f;
        grip=shop.Mod(1)*.14f;
        nitro=shop.Mod(2)*.15f;
        rival=24+Math.Min(10,shop.wins)*.7f;
    }
    public static float Center(float z)=>(float)(13*Math.Sin(z*.037)+6*Math.Sin(z*.064));
    public static float Slope(float z)=>(float)(.481*Math.Cos(z*.037)+.384*Math.Cos(z*.064));
    public static float Bend(float z)=>(float)(-.017797*Math.Sin(z*.037)-.024576*Math.Sin(z*.064));
    public bool Won=>meters>=Length&&time*rival<Length;
    public void Step(float dt,bool held){
        if(meters>=Length)return;
        time+=dt;
        float bend=Bend(meters+5);
        bool corner=Math.Abs(bend)>.011f;
        if(!held&&charge>.24f){boost=charge*(1.65f+nitro);charge=0;}
        if(held&&corner)charge=Math.Min(1,charge+dt*.75f);
        boost=Math.Max(0,boost-dt);penalty=Math.Max(0,penalty-dt);
        float target=29+engine+(boost>0?8:0)-(held?(corner?2:10):0);
        speed+=(target-speed)*dt*1.45f;
        float force=speed*speed*bend;
        side+=dt*(force*(held?.17f:-.83f)-lane*(2+grip)-side*(2.8f+grip));
        lane+=side*dt;
        angle+=((held?bend*730:0)+side*2-angle)*dt*7;
        if(Math.Abs(lane)>4){
            lane=Math.Sign(lane)*4;side*=-.4f;
            if(penalty<=0){speed*=.46f;penalty=.55f;hits++;}
        }
        meters+=speed*dt;
    }
}
