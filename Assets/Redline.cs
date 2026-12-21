using System;
using System.IO;
using UnityEngine;

public class Redline : MonoBehaviour {
    public Shader paintShader;
    Shop s;
    Diorama scene;
    Sprint race;
    int page,slot,worker,quality=1,list,market,sell=-1;
    bool inspected,paused,held;
    float h,scale,until,saveAt;
    string note="",result="",draft="Redline";
    string path;
    static readonly string[] Tabs={"JOBS","CREW","SHOP","CARS","RACE"};
    static readonly string[] Parts={"Budget","Street","Premium"};
    static readonly string[] Marks={"//","RG","X"};
    static readonly string[] Skills={"Repair","Performance","Body","Diagnostics"};
    const string Ink="101826",Panel="192639",Tile="27384F",Text="F3F7FF",Muted="A9BED4",Orange="FF633F",Mint="51E9C2",Gold="FFC95B";
    long Now=>DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    void Awake(){
        Application.targetFrameRate=60;
        path=Path.Combine(Application.persistentDataPath,"garage-v1.json");
        foreach(string file in new[]{path,path+".bak"}){
            if(!File.Exists(file))continue;
            try{
                var loaded=JsonUtility.FromJson<Shop>(File.ReadAllText(file));
                if(loaded!=null&&loaded.seed>0&&loaded.orders?.Length==3&&loaded.offers?.Length==3){s=loaded;break;}
            }catch(Exception e){Debug.LogWarning(e.Message);}
        }
        if(s==null)s=new Shop();
        market=s.selected;
        scene=new Diorama(GetComponent<Camera>(),paintShader);
        Resume();
    }
    void Resume(){
        int old=s.done;double cash=s.cash;
        s.Tick(Now);
        if(old!=s.done)Toast("Away  /  "+(s.done-old)+" jobs    "+(s.cash-cash).ToString("+0;-0;0")+" USD net",6);
        Save();
    }
    void Save(){
        if(s==null)return;
        try{
            File.WriteAllText(path+".new",JsonUtility.ToJson(s));
            if(File.Exists(path))File.Replace(path+".new",path,path+".bak");
            else File.Move(path+".new",path);
            saveAt=Time.unscaledTime+10;
        }catch(Exception e){Debug.LogError(e);Toast("Save failed • check device storage");saveAt=Time.unscaledTime+15;}
    }
    void OnApplicationPause(bool p){
        if(s==null)return;
        if(p){paused=race!=null;held=false;Save();}else Resume();
    }
    void OnApplicationQuit()=>Save();
    void Toast(string msg,float duration=3){note=msg;until=Time.unscaledTime+duration;}
    void Update(){
        int n=s.done;
        s.Tick(Now);
        if(n!=s.done){if(s.auto&&slot==0)inspected=false;Toast("Delivered   /   "+s.lastStars+" stars     +$"+s.lastPay+"     +XP");Save();}
        if(Time.unscaledTime>saveAt)Save();
        scale=Mathf.Min(Screen.safeArea.width/390f,Screen.safeArea.height/680f);
        h=Screen.safeArea.height/scale;
        if(race==null){
            scene.Show(s,s.offers[slot],page>=3,(h+335)/(2*h));return;
        }
        held=!paused&&(Input.GetMouseButton(0)||Input.touchCount>0||Input.GetKey(KeyCode.Space));
        scene.Drive(race);
    }
    void FixedUpdate(){
        if(race==null||paused)return;
        race.Step(Time.fixedDeltaTime,held);
        if(race.meters<Sprint.Length)return;
        bool won=race.Won;
        result=(won?"1st":"2nd")+"   /   "+race.time.ToString("0.00")+"s    +$"+s.Prize(won);
        inspected=false;
        race=null;held=false;Save();
    }
    void Fill(float x,float y,float w,float height,string color){
        GUI.color=Diorama.Tint(color);GUI.DrawTexture(new Rect(x,y,w,height),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    GUIStyle Style(int size,string color,TextAnchor align){
        var st=new GUIStyle(GUI.skin.label){fontSize=size,alignment=align,fontStyle=FontStyle.Bold,clipping=TextClipping.Clip,wordWrap=false};
        st.normal.textColor=Diorama.Tint(color);return st;
    }
    void Label(string msg,float x,float y,int size=14,string color=Text,float w=360,TextAnchor align=TextAnchor.MiddleLeft){
        GUI.Label(new Rect(x,y,w,size+10),msg,Style(size,color,align));
    }
    bool Btn(string msg,float x,float y,float w,float height=42,string bg=Tile,bool enabled=true){
        Rect r=new Rect(x,y,w,height);
        Fill(x,y,w,height,enabled?bg:Ink);
        GUI.Label(r,msg,Style(13,enabled?(bg==Mint||bg==Gold?Ink:Text):Muted,TextAnchor.MiddleCenter));
        if(!enabled||!GUI.Button(r,GUIContent.none,GUIStyle.none))return false;
        saveAt=0;return true;
    }
    string Money(double amount)=>"$"+amount.ToString("N0");
    void OnGUI(){
        if(scene==null||scale<=0)return;
        Rect safe=Screen.safeArea;
        GUI.matrix=Matrix4x4.TRS(new Vector3(safe.center.x-195*scale,Screen.height-safe.yMax,0),Quaternion.identity,new Vector3(scale,scale,1));
        if(race!=null){RaceHUD();return;}
        Fill(0,0,390,83,Ink);
        Label("REDLINE",14,3,23,Orange);Label("GARAGE",124,4,22);
        Label(Money(s.cash),218,4,20,Mint,158,TextAnchor.MiddleRight);
        Label(s.rating.ToString("0.0")+" / 5    RATING",14,45,13,Gold);
        Label(s.done+" JOBS",159,45,13,Muted);
        Label(s.fans+" FANS",258,45,13,Muted,118,TextAnchor.MiddleRight);
        float y=h-373;
        for(int i=0;i<s.Bays;i++){
            Shop.Order o=s.orders[i];
            float w=358f/s.Bays,x=16+i*w;
            Fill(x,y-45,w-4,38,Panel);
            Label(o==null?"BAY 0"+(i+1)+"   /   FREE":Shop.Crew[o.worker]+"   "+(o.end-s.clock)+"s",x+8,y-39,12,o==null?Muted:Mint,w-12);
            if(o!=null)Fill(x,y-10,(w-4)*(1-(o.end-s.clock)/(float)o.duration),3,Mint);
        }
        if(Time.unscaledTime<until){Fill(16,89,358,35,Panel);Label(note,23,94,13,Mint,344,TextAnchor.MiddleCenter);}
        Fill(0,y,390,373,Panel);
        Fill(16,y,54,3,Orange);
        switch(page){
            case 0:Jobs(y);break;
            case 1:Crew(y);break;
            case 2:Tools(y);break;
            case 3:Cars(y);break;
            case 4:Team(y);break;
        }
        Fill(0,h-58,390,58,Ink);
        for(int i=0;i<5;i++)if(Btn(Tabs[i],4+i*77,h-54,74,48,i==page?Orange:Ink)){page=i;list=0;sell=-1;}
    }
    int NextCrew(int w){
        for(int i=1;i<=6;i++)if(s.Hired((w+i)%6))return (w+i)%6;
        return 0;
    }
    void Jobs(float y){
        for(int i=0;i<3;i++){
            int id=s.offers[i];
            if(Btn((id>=16?"RARE ":id>=7?"PRO ":"")+Shop.Cars[Shop.Model(id)],16+i*121,y+12,116,42,i==slot?Orange:Tile)){slot=i;inspected=false;}
        }
        int j=s.offers[slot];
        if(!inspected){
            Label(Shop.Cars[Shop.Model(j)],16,y+68,24);
            Label((j>=16?"Collector commission":j>=7?"Performance request":"Local customer")+"   /   "+Skills[s.Field(j)],16,y+111,15,Gold);
            Label("Inspect to see parts, payout and target time.",16,y+148,14,Muted);
            Label(s.auto?"Service desk handles the first slot.":"Build your rating to 3.0 for performance jobs.",16,y+187,14,Mint);
            if(Btn(s.auto&&slot==0?"STOP AUTO INTAKE":"DIAGNOSE",16,y+241,358,54,Orange)){
                if(s.auto&&slot==0)s.auto=false;
                else inspected=true;
            }
            return;
        }
        Label(Shop.Jobs[j],16,y+59,19);
        Label("~"+Money(s.Revenue(j,4)),256,y+58,19,Mint,118,TextAnchor.MiddleRight);
        Label("Target "+s.Target(j)+"s     /     Estimate "+s.TimeFor(j,worker)+"s    /    "+Skills[s.Field(j)],16,y+89,13,Muted);
        if(Btn(Shop.Crew[worker]+"    •    Skill "+s.Skill(worker,s.Field(j))+"    /    "+Shop.Traits[worker]+"     >",16,y+120,358))worker=NextCrew(worker);
        for(int i=0;i<3;i++)if(Btn(Parts[i]+" "+Money(s.Fee(j,i)),16+i*121,y+170,116,42,quality==i?Mint:Tile))quality=i;
        string block=s.Block(j,worker,quality);
        Label(block==""?"Better parts improve reviews. Wages apply.":block,16,y+215,13,Gold);
        if(Btn("DECLINE",16,y+247,106,51)){s.Refresh(slot);inspected=false;return;}
        if(Btn("START JOB",131,y+247,243,51,Orange,block=="")&&s.Start(slot,worker,quality)){
            inspected=false;worker=NextCrew(worker);Save();
        }
    }
    void Crew(float y){
        Label("Workshop crew",16,y+12,20);Label(Money(s.Wages)+" / hour",218,y+12,17,Gold,156,TextAnchor.MiddleRight);
        for(int i=0;i<6;i++)if(Btn(Shop.Crew[i],16+i*60,y+56,56,43,i==list?Orange:Tile))list=i;
        int w=list;
        Label(Shop.Grades[w]+"   /   "+Shop.Traits[w]+"   /   "+(int)s.stamina[w]+"% energy",16,y+108,14,Mint);
        for(int i=0;i<4;i++)Label(Skills[i]+"   "+s.Skill(w,i),16+i%2*184,y+146+i/2*31,14);
        Label("Wage "+Money(Shop.Pay[w])+"/hr   •   Paid online and offline",16,y+208,13,Muted);
        if(Btn(s.Hired(w)?s.Free(w)?"ASSIGN TO NEXT JOB":"WORKING":w==5&&s.wins==0?"WIN A RACE FIRST":"HIRE  "+Money(Shop.Hire[w]),16,y+247,358,51,Orange)){
            if(s.Free(w)){worker=w;page=0;}
            else if(!s.Hired(w)&&!s.Recruit(w))Toast("Check hiring cost and race wins");
        }
    }
    void Tools(float y){
        Label("Expand your shop",16,y+10,20);
        if(Btn(list==0?"More   >":"<   Back",272,y+6,102,40))list=1-list;
        for(int r=0;r<5;r++){
            int i=r+5*list;float top=y+52+r*51;
            Label(Shop.Tools[i],16,top+8,15);
            if(Btn(s.Has(i)?i==9?s.auto?"AUTO ON":"AUTO OFF":"Installed":Money(Shop.Prices[i]),237,top,137,43,s.Has(i)?Mint:Tile)){
                if(i==9&&s.Has(i)){s.auto=!s.auto;inspected=false;}
                else if(!s.Has(i)&&!s.Unlock(i))Toast(i==8&&!s.Has(7)?"Buy the second bay first":"Need more cash");
            }
        }
    }
    void Cars(float y){
        Label("Used market",16,y+9,20);Label(s.parts+" PARTS",238,y+13,14,Gold,136,TextAnchor.MiddleRight);
        if(Btn("<",16,y+49,46))market=(market+5)%6;
        if(Btn(">",328,y+49,46))market=(market+1)%6;
        bool own=(s.owned&(1<<market))!=0;
        if(Btn(Shop.Cars[market]+(own?"    /    Select":"    /    Buy "+Money(Shop.Cost[market])),70,y+49,250,42,Orange)&&!s.Select(market))Toast("Need more cash");
        Label(s.owned==0?"Buy a project car to install upgrades.":"Active   /   "+Shop.Cars[s.selected],16,y+99,16,Mint);
        if(own&&Btn(sell==market?"Confirm sale":"Sell "+Money(s.Resale(market)),233,y+94,141,34)){
            if(sell==market){s.Sell(market);sell=-1;Save();}else sell=market;
        }
        for(int i=0;i<3;i++){
            int n=s.Mod(i);
            Label(new[]{"Motor","Grip","Boost"}[i]+"   "+n+"/5",16,y+139+i*56,15);
            if(Btn(n==5?"MAX":"+"+(n+1)+" parts   /   "+Money(120*(n+1)),155,y+131+i*56,219,46,Tile,s.owned!=0&&n<5)&&!s.Tune(i))Toast("Need more parts or cash");
        }
    }
    void Team(float y){
        if(s.brand==""||s.owned==0){
            Label("Launch a race team",16,y+12,21);
            draft=GUI.TextField(new Rect(16,y+61,358,48),draft,18,Style(19,Mint,TextAnchor.MiddleLeft));
            Fill(16,y+108,358,1,Muted);
            for(int i=0;i<6;i++)if(Btn(i==s.paint?"X":"",16+i*60,y+132,54,43,Diorama.Paint[i]))s.paint=i;
            for(int i=0;i<3;i++)if(Btn(Marks[i],16+i*121,y+187,116,43,i==s.logo?Orange:Tile))s.logo=i;
            bool ready=s.owned!=0&&s.rating>=2&&draft.Trim()!="";
            if(Btn(ready?"CREATE TEAM":"Need 2.0 rating, a car and team name",16,y+249,358,49,Orange,ready))s.brand=draft.Trim();
            return;
        }
        Label(Marks[s.logo]+"   "+s.brand,16,y+10,20,Diorama.Paint[s.paint]);
        Label("Salt Flats   /   1.2 km   /   "+s.wins+" wins",16,y+54,18);
        Label(Shop.Cars[s.selected]+"    vs    Vanta R   •   ghost rival",16,y+91,14,Muted);
        Label("Hold through bends. Release to boost.",16,y+130,15);
        Label("Win fans to increase shop payouts.",16,y+160,14,Muted);
        Label(result,16,y+199,18,Mint);
        if(Btn("START SPRINT",16,y+247,358,51,Orange)){
            race=new Sprint(s);paused=false;scene.Track(s);scene.Drive(race);
        }
    }
    void RaceHUD(){
        Fill(0,0,390,82,Ink);
        Label((int)(race.speed*3.6f)+" KM/H",14,5,20,Mint);
        Label(race.time.ToString("0.00")+"s",160,6,18);
        if(Btn(paused?"RESUME":"PAUSE",285,7,90,42))paused=!paused;
        Fill(15,60,360,6,Tile);Fill(15,60,360*race.meters/Sprint.Length,6,Orange);
        Fill(15+357*Mathf.Clamp01(race.time*race.rival/Sprint.Length),56,3,14,Text);
        Fill(12,h-95,366,81,Ink);
        bool turn=Mathf.Abs(Sprint.Bend(race.meters+5))>.011f;
        Label(paused?"PAUSED":race.penalty>0?"BARRIER HIT":turn?"HOLD   /   DRIFT":race.boost>0?"BOOST":"RELEASE   /   STRAIGHT",17,h-85,19,turn?Gold:Mint,356,TextAnchor.MiddleCenter);
        Fill(30,h-42,330,8,Tile);Fill(30,h-42,race.charge*330,8,Mint);
        if(paused&&Btn("RETURN TO GARAGE",64,h*.5f,262,53,Orange)){race=null;paused=false;}
    }
}
