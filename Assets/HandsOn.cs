using UnityEngine;

public partial class Redline {
    // Bolts, pressure, part fitting, cleaning, timing and tool selection.
    static readonly int[,] Tasks={
        {0,0,0},{1,0,0},{0,0,0},{2,0,0},{0,1,0},{3,2,4},
        {5,1,0},{2,0,4},{0,2,4},{5,3,4},{3,0,4}
    };
    static readonly int[] Sequence={0,3,1,4,2};
    int TaskId(Shop.Order o)=>Tasks[o.job,o.stage];
    float heldAt;
    bool holding;
    Vector2 finger;
    int wiped;
    float Tray=>H-223;
    float Cursor(Shop.Order o){
        if(TaskId(o)==1)return holding?Mathf.PingPong((Time.unscaledTime-heldAt)*.27f,1):0;
        float phase=Mathf.PingPong((s.clock-o.begin)*(.047f+.009f*Shop.Rank(o.job)),1);
        return Shop.Rank(o.job)==3?1-phase:phase;
    }
    float Tolerance(Shop.Order o)=>.22f-.035f*Shop.Rank(o.job);
    void RepairInput(Shop.Order o){
        if(s.clock<o.begin||s.clock<o.retry){holding=false;return;}
        var raw=Input.mousePosition;
        finger=(new Vector2(raw.x,Screen.height-raw.y)-screenOrigin)/Scale-new Vector2(0,Tray);
        if(s.Dyno){TuneInput(o);return;}
        int task=TaskId(o);
        if(Input.GetMouseButtonDown(0)){
            holding=new Rect(27,72,336,137).Contains(finger);
            if(task==2)holding&=Vector2.Distance(finger,new Vector2(78,136))<43;
            if(task==0||task==5)holding&=finger.y>=96&&finger.y<=174;
            heldAt=Time.unscaledTime;wiped=0;
        }
        if(!holding)return;
        if(task==3)for(int i=0;i<5;i++)
            if(Vector2.Distance(finger,new Vector2(71+62*i,136))<37)wiped|=1<<i;
        if(!Input.GetMouseButtonUp(0))return;
        bool ok;
        switch(task){
            case 0:ok=Vector2.Distance(finger,new Vector2(71+62*Sequence[o.taps],136))<31;break;
            case 2:ok=Vector2.Distance(finger,new Vector2(312,136))<47;break;
            case 3:ok=wiped==31;break;
            case 5:ok=Mathf.Abs(finger.x-(o.job==6?195:301))<51;break;
            default:ok=Mathf.Abs(Cursor(o)-.64f)<=Tolerance(o);break;
        }
        holding=false;wiped=0;
        bool accepted=s.Repair(ok,task==0);
        if(accepted)Play(task==0?Fx.Ratchet:Fx.Impact);
        Click();
        if(!accepted)Notify("Try again • Full payment protected",.85f);
        else if(!o.NeedsInput){
            if(s.pending==0)Notify("Paid "+Money(s.lastPay)+" including your bonus");
            scene.Center();
        }
        Save();
    }
    void WorkTray(Shop.Order o){
        float y=Tray;
        Box(13,y,364,212,Ink,24,.98f);
        Text(s.Job(o.job),31,y+9,235,28,18);
        Text((o.stage+1)+" / "+o.Stages,274,y+9,78,28,15,Gold,2);
        if(s.clock<o.begin){
            Text("Moving into Bay "+(s.Assignment(0)+1),30,y+70,330,40,18,White,1);
            Text("Your controls will appear when parked.",30,y+116,330,33,14,Faint,1);
            return;
        }
        if(s.Dyno){Instruments(o,y);return;}
        int task=TaskId(o);
        string instruction=task==0?"Tap the glowing bolts in order":task==1?(s.Dyno?"Hold throttle and release in green":"Hold pressure and release in green"):
            task==2?(s.Dyno?"Drag the sensor into the socket":"Drag the part into the socket"):task==3?"Wipe across all five oil spots":
            task==4?(Shop.Rank(o.job)==3?"Reverse sweep • Stop in green":"Stop the needle in green"):
            o.job==6?"Select the tool for a voltage check":"Select the tool for a paint touch-up";
        Text(instruction,30,y+39,330,31,15,Gold,1);
        if(task==0||task==3){
            for(int k=0;k<5;k++){
                float x=71+62*k;
                int index=System.Array.IndexOf(Sequence,k);
                bool done=task==0?index<o.taps:(wiped&(1<<k))!=0;
                bool on=task==0&&index==o.taps&&s.clock>=o.retry;
                Box(x-27,y+109,54,54,on?Gold:done?Green:Slate,27);
                Box(x-19,y+117,38,38,task==3&&!done?"83502A":Surface,task==3?19:8);
                if(done)Icon("check",x-12,y+124,24,Green);
                else if(task==0)Text((index+1).ToString(),x-22,y+115,44,42,20,on?Gold:Faint,1);
            }
        }else if(task==2){
            Box(74,y+133,240,6,Slate,3);
            Box(277,y+101,70,70,Green,15);Box(281,y+105,62,62,Ink,13);
            Icon("bolt",295,y+119,34,Green);
            var p=holding?finger:new Vector2(78,136);
            Box(p.x-28,y+p.y-28,56,56,Orange,11);Icon("bolt",p.x-17,y+p.y-17,34,Ink);
        }else if(task==5){
            for(int i=0;i<3;i++){
                Box(39+i*106,y+105,100,62,Card,14);
                Text(i==0?"Socket":i==1?"Meter":"Brush",39+i*106,y+105,100,62,15,White,1);
            }
        }else{
            Box(45,y+91,300,20,Slate,10);
            float width=Tolerance(o)*300;
            Box(237-width,y+91,width*2,20,Green,6);
            Box(42+300*Cursor(o),y+84,6,34,White,3);
            Box(46,y+132,298,46,holding?Gold:Orange,15);
            Text(task==1?(holding?"Release in green":"Hold"):"Stop",46,y+132,298,46,17,Ink,1);
        }
        Text("Personal payout   "+Money(s.PersonalFee(o.job))+"   •   +10%",26,y+181,338,24,13,Green,1);
    }
}
