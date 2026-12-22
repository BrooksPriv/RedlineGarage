using UnityEngine;

public partial class Redline {
    float rpmTargetTime,mixture=.5f,shiftElapsed;
    Shop.Order tuning;
    float Required(Shop.Order o)=>2.4f+.45f*Shop.Rank(o.job);
    float TuneWidth(Shop.Order o)=>.16f-.025f*Shop.Rank(o.job);
    float Zone(Shop.Order o)=>o.stage==0?.55f+.105f*Mathf.Sin(Time.unscaledTime*1.2f):
        o.stage==1?.29f+.09f*(o.job%5):.73f;
    void ResetTuning(){
        tuning=null;rpmTargetTime=0;mixture=.5f;shiftElapsed=0;
        scene.throttle=.12f;holding=false;
    }
    void TuneInput(Shop.Order o){
        if(o!=tuning){ResetTuning();tuning=o;}
        float dt=Mathf.Min(.1f,Time.unscaledDeltaTime);
        bool down=Input.GetMouseButtonDown(0),up=Input.GetMouseButtonUp(0);
        if(down&&new Rect(25,68,340,120).Contains(finger))holding=true;
        bool finish=false,attempt=false;
        float band=TuneWidth(o);
        if(o.stage==0){
            float target=holding?Mathf.Clamp01((finger.x-45)/300):.12f;
            scene.throttle=Mathf.MoveTowards(scene.throttle,target,dt*1.4f);
            bool green=holding&&Mathf.Abs(scene.throttle-Zone(o))<=band;
            rpmTargetTime=Mathf.Max(0,rpmTargetTime+dt*(green?1:-.55f));
            finish=rpmTargetTime>=Required(o);
        }else if(o.stage==1){
            scene.throttle=.45f+.08f*Mathf.Sin(Time.time*6);
            if(holding)mixture=Mathf.Clamp01((finger.x-45)/300);
            attempt=holding&&up;finish=attempt&&Mathf.Abs(mixture-Zone(o))<=band;
        }else{
            shiftElapsed+=dt;
            scene.throttle=Mathf.Repeat(shiftElapsed*(.36f+.05f*Shop.Rank(o.job)),1);
            attempt=holding&&up;finish=attempt&&Mathf.Abs(scene.throttle-Zone(o))<=band;
        }
        if(up)holding=false;
        if(!attempt&&!finish)return;
        s.Repair(finish);Click();ResetTuning();
        if(!finish)Notify("Outside target • Try again",.8f);
        else if(!o.NeedsInput){Notify("Power test paid "+Money(s.lastPay));scene.Center();}
        Save();
    }
    void Instruments(Shop.Order o,float y){
        float v=o.stage==1?mixture:scene.throttle;
        string caption=o.stage==0?"Slide to keep RPM in green":o.stage==1?"Slide to the target air/fuel ratio and release":"Shift inside the green RPM band";
        Text(caption,27,y+38,336,27,15,Blue,1);
        Box(45,y+75,300,52,"233547",12);
        float zone=45+300*Zone(o),width=300*TuneWidth(o);
        Box(zone-width,y+75,width*2,52,Green,6,.67f);
        for(int k=0;k<=24;k++){
            float h=k%4==0?19:10;
            Box(45+k*12.5f,y+126-h,2,h,White,1,.55f);
        }
        Box(42+300*v,y+73,6,56,White,3);
        if(o.stage==0){
            Box(45,y+139,300,8,Slate,4);
            Box(45,y+139,Mathf.Clamp(300*rpmTargetTime/Required(o),1,300),8,Green,4);
            Text(Mathf.RoundToInt(v*8000)+" RPM   •   "+Mathf.Max(0,Required(o)-rpmTargetTime).ToString("0.0")+" s left",32,y+151,326,27,15,White,1);
        }else if(o.stage==1){
            Text("AFR "+(10+8*v).ToString("0.0")+"   /   Target "+(10+8*Zone(o)).ToString("0.0"),32,y+140,326,38,16,Gold,1);
        }else{
            Box(45,y+135,300,45,Orange,14);
            Text("SHIFT   •   "+Mathf.RoundToInt(v*8000)+" RPM",45,y+135,300,45,16,Ink,1);
        }
        Text("Personal payout   "+Money(s.PersonalFee(o.job)),26,y+181,338,24,13,Green,1);
    }
}
