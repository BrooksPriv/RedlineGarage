using UnityEngine;
using System;
public partial class Redline {
    // Synthesized harmonic engines and short filtered-noise transients. All sources are reused.
    enum Fx {Ignition,Reverse,Brake,DoorOpen,DoorClose,HoodOpen,HoodClose,Lift,Impact,Ratchet,Air,Pop,Tires}
    enum Voice {CompactFour,LargeFour,Six,V8,Truck,Exotic,Electric}
    AudioClip[] motors=new AudioClip[7],samples=new AudioClip[13];
    AudioSource[] motorLoops=new AudioSource[7];
    AudioSource tools,tires;
    Shop.Order[] tracked=new Shop.Order[20];
    int[] phases=new int[20];
    float[] lastPower=new float[20];
    int[] lastTicket=new int[24];
    float lastShock;
    static AudioClip Wave(string name,int count,Func<float,float> sample){
        var data=new float[count];
        for(int i=0;i<count;i++)data[i]=sample(i/22050f);
        var clip=AudioClip.Create(name,count,1,22050,false);
        clip.SetData(data,0);return clip;
    }
    AudioSource Loop(AudioClip clip){
        var a=gameObject.AddComponent<AudioSource>();a.volume=0;a.clip=clip;a.loop=true;a.Play();return a;
    }
    void GarageSound(){
        int[] fundamental={74,62,94,53,43,116,236};
        for(int i=0;i<7;i++){
            float w=2*Mathf.PI*fundamental[i];int v=i;
            motors[i]=Wave(((Voice)i).ToString(),22050,t=>{
                float a=t*w;
                if(v==6)return .08f*Mathf.Sin(a)+.025f*Mathf.Sin(3*a);
                float beat=1+.2f*Mathf.Sin((v+2)*6.283185f*t);
                return beat*(.19f*Mathf.Sin(a)+.085f*Mathf.Sin(a*2)+.052f*Mathf.Sin((3+v)*a)+.036f*Mathf.Sin(a*7));
            });
            motorLoops[i]=Loop(motors[i]);
        }
        var noise=new System.Random(861);
        for(int k=0;k<13;k++){
            Fx sound=(Fx)k;
            float seconds=sound==Fx.Tires?1:sound==Fx.Lift?.8f:sound==Fx.Ignition?.55f:.31f;
            float filtered=0;
            samples[k]=Wave(sound.ToString(),(int)(seconds*22050),t=>{
                float n=(float)noise.NextDouble()*2-1;
                filtered+=.13f*(n-filtered);
                float f=t/seconds,a=t*6.283185f;
                float env=Mathf.Min(t*250,1)*Mathf.Min((1-f)*15,1);
                switch(sound){
                    case Fx.Ignition:return env*(filtered*.45f+.18f*Mathf.Sin(a*(53+68*f)));
                    case Fx.Reverse:return env*.1f*Mathf.Sin(a*855);
                    case Fx.Brake:return env*(filtered*.3f+.045f*Mathf.Sin(a*(720-330*f)));
                    case Fx.Lift:return env*(.09f*Mathf.Sin(a*173)+filtered*.27f);
                    case Fx.Ratchet:return env*n*.3f*Mathf.Exp(-Mathf.Repeat(t*22,1)*8);
                    case Fx.Air:return env*(n*.1f+filtered*.43f)*Mathf.Abs(Mathf.Sin(a*19));
                    case Fx.Pop:return env*(n*.42f+Mathf.Sin(a*86)*.55f)*Mathf.Exp(-30*t);
                    case Fx.Tires:return .27f*filtered;
                    default:
                        float pitch=sound==Fx.DoorClose?95:sound==Fx.HoodClose?150:sound==Fx.Impact?780:sound==Fx.DoorOpen?331:465;
                        return env*(.35f*Mathf.Sin(a*pitch)+filtered)*Mathf.Exp(-19*t);
                }
            });
        }
        tires=Loop(samples[(int)Fx.Tires]);tools=gameObject.AddComponent<AudioSource>();
    }
    void Play(Fx cue){
        if(Time.unscaledTime-lastShock<.04f)return;
        lastShock=Time.unscaledTime;tools.PlayOneShot(samples[(int)cue],.17f*company.effects);
    }
    static int Category(int j,int style){
        int rank=Shop.Rank(j);
        return style%11==7?6:rank==3?5:rank==2?3:rank==1?4:style%3;
    }
    void Vehicles(){
        float speed=0,rolling=0;
        int voice=0;
        void Mix(int job,int style,float rpm,bool road){
            if(rpm>speed){speed=rpm;voice=Category(job,style);}
            if(road)rolling=Mathf.Max(rolling,rpm);
        }
        for(int i=0;i<s.Capacity;i++){
            if(s.offers[i]<0)continue;
            long left=s.parked[i]-s.clock;
            if(left<=0||left>51)continue;
            Mix(s.offers[i],s.styles[i],.2f+.38f*Mathf.Clamp01(left/19f),true);
            if(left<7&&lastTicket[i]!=s.tickets[i]){Play(Fx.Brake);lastTicket[i]=s.tickets[i];}
        }
        for(int b=0;b<s.Bays;b++){
            var o=s.orders[b];
            if(tracked[b]!=o){tracked[b]=o;phases[b]=0;lastPower[b]=0;}
            if(o==null)continue;
            int phase=phases[b],next;
            if(s.clock<o.begin){
                long left=o.begin-s.clock;
                if(left>s.Travel(o.slot,b))continue;
                next=left>18?1:2;
                Mix(o.job,o.style,.22f+.32f*Mathf.Clamp01(left/20f),true);
                if(phase==0)Play(Fx.Ignition);else if(phase==1&&left<s.Travel(o.slot,b)-7){Play(Fx.Reverse);next=2;}
                if(phase==2&&left>18)next=2;
            }else if(o.exit>0){
                next=11;
                float accel=Mathf.Clamp01((s.clock-o.exit+62+4*b)/23f);
                Mix(o.job,o.style,.18f+.6f*accel,accel>0);
                if(phase!=next)Play(Fx.Ignition);
            }else if(s.Dyno){
                next=3;
                float power=o.manual?scene.throttle:scene.load;
                Mix(o.job,o.style,power,false);
                if(lastPower[b]>.8f&&power<lastPower[b]&&phase!=4&&Category(o.job,o.style)!=6){Play(Fx.Pop);next=4;}
                else if(power>.65f&&phase==4)next=4;
                lastPower[b]=power;
            }else{
                float p=o.manual?.18f+.62f*o.Progress:1-(o.end-s.clock)/(float)o.duration;
                next=p<.025f?3:p<.06f?4:p<.1f?5:p<.19f?6:p<.58f?7:p<.69f?8:p<.79f?9:10;
                Mix(o.job,o.style,.1f,false);
                bool lift=o.job==0||o.job==2||o.job==3||o.job==4;
                if(next!=phase){
                    if(next==3)Play(Fx.Brake);
                    if(next==4)Play(Fx.DoorOpen);
                    if(next==5)Play(Fx.DoorClose);
                    if(next==6)Play(lift?Fx.Lift:Fx.HoodOpen);
                    if(next==8)Play(lift?Fx.Lift:Fx.HoodClose);
                    if(next==9)Play(Fx.DoorOpen);
                    if(next==10)Play(Fx.DoorClose);
                }
                if(next==7&&Time.unscaledTime-lastShock>.83f)Play(o.job==2?Fx.Air:o.job==5?Fx.Impact:Fx.Ratchet);
            }
            phases[b]=next;
        }
        float blend=1-Mathf.Exp(-6*Time.unscaledDeltaTime);
        for(int i=0;i<7;i++){
            AudioSource a=motorLoops[i];
            a.volume=Mathf.Lerp(a.volume,i==voice?company.effects*(speed>0?.042f+.11f*speed:0):0,blend);
            a.pitch=Mathf.Lerp(a.pitch,.72f+speed*1.87f,blend);
        }
        tires.volume=Mathf.Lerp(tires.volume,rolling*company.effects*.12f,blend);
    }
}
