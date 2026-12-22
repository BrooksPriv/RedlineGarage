using UnityEngine;
using System;
using System.Collections.Generic;

public partial class Redline {
    const string Ink="171A20",Surface="22262E",Card="30353F",Stroke="464E59",Faint="ACB5C1",
        White="FFF8E9",Orange="FFAB39",Gold="FFD475",Green="70DFB4",Rose="FF8780",Slate="414854";
    static readonly string[] hues={Green,"79BFFF","D3A1FF",Gold};
    static readonly string[] tips={"Check tire pressure when tires are cold.","Check the dipstick on level ground.","Let the engine cool before checking coolant."};
    readonly Dictionary<int,GUIStyle> fonts=new Dictionary<int,GUIStyle>();
    readonly Dictionary<string,Color> colors=new Dictionary<string,Color>();
    bool inside;
    float top,alpha=1,displayProgress;
    string Money(long n)=>Company.Money(n);
    Color ColorOf(string hex,float opacity=1){
        if(!colors.TryGetValue(hex,out Color c))colors[hex]=c=Diorama.Tint(hex);
        c.a=opacity*alpha;return c;
    }
    Rect R(float x,float y,float w,float h){
        var off=inside?Vector2.zero:screenOrigin;
        return new Rect(off.x+x*Scale,off.y+y*Scale,w*Scale,h*Scale);
    }
    void Box(float x,float y,float w,float h,string color,float radius=0,float opacity=1){
        GUI.DrawTexture(R(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,ColorOf(color,opacity),0,radius*Scale);
    }
    void Text(string msg,float x,float y,float w,float h,int size=15,string color=White,int align=0,bool bold=true){
        int pixels=Mathf.RoundToInt(Scale*size),key=pixels*10+align+(bold?3:0);
        if(!fonts.TryGetValue(key,out GUIStyle style)){
            fonts[key]=style=new GUIStyle(GUI.skin.label){fontSize=pixels,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,
                alignment=(TextAnchor)(3+align),wordWrap=false,clipping=TextClipping.Clip,padding=new RectOffset()};
            style.normal.textColor=Color.white;
        }
        if(style.CalcSize(new GUIContent(msg)).x>w*Scale){
            if(size>11){Text(msg,x,y,w,h,size-1,color,align,bold);return;}
            while(msg.Length>1&&style.CalcSize(new GUIContent(msg+"…")).x>w*Scale)msg=msg.Substring(0,msg.Length-1);
            msg+="…";
        }
        GUI.color=ColorOf(color);GUI.Label(R(x,y,w,h),msg,style);GUI.color=Color.white;
    }
    void Icon(string id,float x,float y,float size,string color="FFFFFF"){
        GUI.color=ColorOf(color);GUI.DrawTexture(R(x,y,size,size),images[id]);GUI.color=Color.white;
    }
    void Hit(float x,float y,float w,float h,Action act){
        if(inside){
            x+=clip.x;y+=clip.y;
            float end=Mathf.Min(clip.yMax,y+h);
            y=Mathf.Max(clip.yMin,y);h=end-y;
        }
        if(h>0)targets.Add(new Target{rect=new Rect(x,y,w,h),press=act});
    }
    void Button(string label,float x,float y,float w,Action act,bool active=true,string color=Orange,float h=46){
        Box(x,y+2,w,h,Ink,13,.55f);
        Box(x,y,w,h,active?color:Slate,13);
        Text(label,x,y,w,h,15,!active?Faint:color==Slate?White:Ink,1);
        if(active)Hit(x,y,w,h,act);
    }
    void Plate(float y,float h,bool selected=false){
        Box(1,y+3,338,h,Ink,18,.55f);
        Box(1,y,338,h,selected?Orange:Stroke,18);
        Box(2.3f,y+1.3f,335.4f,h-2.6f,selected?"443929":Card,17);
    }
    void OnGUI(){
        if(Event.current.type!=EventType.Repaint||Scale<=0)return;
        targets.Clear();alpha=1;inside=false;
        if(scene!=null&&progress>=.88f){
            WorldUI();
            if(page!=ScreenId.World)Modal();
            if(Time.unscaledTime<toastEnd){
                float toastY=page==ScreenId.World?83:Mathf.Max(4,top-49);
                Box(22,toastY,346,42,Ink,16,.98f);Text(note,26,toastY,338,42,14,Green,1);
            }
            painted=true;
        }
        if(fade>0)Loading();
    }
    void Loading(){
        GUI.color=new Color(1,1,1,fade);
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),images["Launch"],ScaleMode.ScaleAndCrop);
        GUI.color=Color.white;alpha=fade;
        float t=Time.realtimeSinceStartup-boot;
        displayProgress=Mathf.Min(progress,Mathf.MoveTowards(displayProgress,progress,Time.unscaledDeltaTime*.69f));
        float y=H-133;
        Box(24,y-14,342,133,Ink,21,.97f);
        GUIUtility.RotateAroundPivot(t*152,R(44,y,24,24).center);
        Icon("bolt",44,y,24,Orange);GUI.matrix=Matrix4x4.identity;
        Text(displayProgress>=.999f?"Shop ready":"Opening the shop",78,y,206,25,16);
        Text(Mathf.RoundToInt(displayProgress*100)+"%",260,y,84,25,15,Orange,2);
        Box(45,y+38,300,8,Slate,4);
        Box(45,y+38,Mathf.Max(8,300*displayProgress),8,Orange,4);
        Text(tips[Math.Abs(DateTime.Now.DayOfYear%tips.Length)],37,y+55,316,45,13,Faint,1,false);
        alpha=1;
    }
    static string Seconds(long ticks)=>(ticks/10.0).ToString("0.#")+" s";
    static string Timer(long ticks){
        long n=(Math.Max(0,ticks)+9)/10;
        return (n/60)+":"+(n%60).ToString("00");
    }
    void WorldUI(){
        Box(10,11,370,65,"080A10",20,.38f);
        Box(10,7,370,65,Ink,20,.98f);
        Text(s.Name,26,12,187,27,18);
        Icon("star",26,43,16,Orange);Text(s.rating.ToString("0.0#")+" / 5 Stars",47,39,99,24,13,Gold);
        Icon("crew",151,43,17,Faint);Text((s.Count+(s.manager>0?1:0)).ToString(),172,39,28,24,14);
        Text(Money(s.cash),198,10,116,57,21,Green,2);
        Box(325,17,44,44,Card,14);Icon("settings",335,27,24);
        if(page==ScreenId.World&&s.Manual==null)Hit(322,14,51,51,()=>Open(ScreenId.Settings));
        if(page==ScreenId.World){
            if(s.Manual!=null){WorkTray(s.Manual);return;}
            Gateway();
            if(Time.unscaledTime>=toastEnd)Guide();
        }
        if(page==ScreenId.World){
            float last=-100;bool stagger=false;
            for(int b=0;b<s.Bays;b++){
                var o=s.orders[b];
                Vector3 p=GetComponent<Camera>().WorldToScreenPoint(new Vector3(b*6.6f,3.85f,2.7f));
                float x=(p.x-screenOrigin.x)/Scale,y=(Screen.height-p.y-screenOrigin.y)/Scale;
                if(x<32||x>358||y<151||y>H-111)continue;
                if(o==null&&!s.Ready(b))continue;
                stagger=x-last<62&&!stagger;last=x;
                if(stagger)y+=46;
                Box(x-30,y,60,24,Ink,11,.94f);
                Text(o==null?"READY":o.exit>0?"Exit":s.clock<o.begin?"Arrival":Seconds(o.end-s.clock),x-29,y,58,24,12,o==null?Green:White,1);
                if(o==null)Hit(x-30,y-11,60,46,()=>Open(ScreenId.Jobs));
            }
        }
        float bar=H-82;
        Box(12,bar+4,366,73,"05070D",22,.36f);Box(12,bar,366,73,Ink,22,.96f);
        for(int i=0;i<4;i++){
            float x=15+i*90;
            string name=i==0?"Jobs":i==1?"Crew":i==2?"Shop":"Activities";
            bool guide=i==0&&(s.tutorial==1||s.tutorial==2||s.tutorial==10||s.tutorial==3||s.tutorial==11)||i==2&&s.tutorial==6||i==1&&company.managerLesson==2;
            if(guide)Box(x+3,bar+6,84,61,"463624",17);
            Icon(name.ToLowerInvariant(),x+32,bar+10,26,Orange);
            Text(name,x,bar+38,90,25,14,guide?Gold:White,1);
            if(page==ScreenId.World){
                ScreenId target=i==0?ScreenId.Jobs:i==1?ScreenId.Crew:i==2?ScreenId.Shop:ScreenId.Activities;
                if(s.tutorial!=9)Hit(x,bar,90,73,()=>Open(target));
            }
        }
    }
    void Modal(){
        float ease=1-Mathf.Pow(1-reveal,3);
        GUI.color=new Color(0,0,0,.54f*ease);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=Color.white;
        alpha=ease;
        bool crew=page==ScreenId.Crew||page==ScreenId.Hire;
        float height=page==ScreenId.Raise?425:page==ScreenId.Offline?506:page==ScreenId.Managers?432:
            page==ScreenId.Activities?514:page==ScreenId.Purchase?283:page==ScreenId.Franchise?(company.unlocked?610:310):page==ScreenId.Credits?382:page==ScreenId.Settings?528:page==ScreenId.Fire?284:page==ScreenId.Jobs?(s.tutorial>0&&s.tutorial<=3?505:481):page==ScreenId.Assign?Mathf.Min(616,296+70*Available()):crew?(page==ScreenId.Hire||s.Count==0||s.manager>0?613:Mathf.Min(610,188+s.Count*150)):Mathf.Min(636,152+s.Bays*161+(s.Bays<Shop.MaxBays?81:0));
        height=Mathf.Min(H-42,height);
        top=(page==ScreenId.Purchase&&scene.preview?H-height-18:(H-height)/2)+(1-ease)*75;
        panel=new Rect(11,top,368,height);
        Box(11,top+7,368,height,"08090B",28,.56f);
        Box(11,top,368,height,Stroke,28);
        Box(12,top+1,366,height-2,Surface,27);
        string title=page==ScreenId.Offline?"Offline Earnings":page==ScreenId.Raise?"Raise request":page==ScreenId.Purchase?"Confirm purchase":crew?"Crew":page==ScreenId.Assign?"Assign mechanic":page==ScreenId.Fire?"Fire "+(dismiss==0?"manager":Shop.Names[dismiss])+"?":page==ScreenId.Shop?(s.Dyno?"Dyno cells":"Service bays"):page==ScreenId.Franchise?"Franchise map":page.ToString();
        bool back=page==ScreenId.Assign||page==ScreenId.Fire;
        if(back){
            Icon("back",25,top+23,22,Orange);Hit(16,top+9,46,49,()=>Open(page==ScreenId.Assign?ScreenId.Jobs:ScreenId.Crew));
        }else Icon(crew?"crew":page==ScreenId.Shop?"shop":page==ScreenId.Settings?"settings":"jobs",30,top+21,26,Orange);
        Text(title,back?54:68,top+9,259,50,23);
        if(page!=ScreenId.Raise&&page!=ScreenId.Offline){
            Box(320,top+12,44,44,Card,15);Icon("close",330,top+22,24);
            Hit(319,top+10,48,48,Close);
        }
        switch(page){
            case ScreenId.Activities:Activities();break;
            case ScreenId.Purchase:Purchase();break;
            case ScreenId.Offline:Offline();break;
            case ScreenId.Raise:Raise();break;
            case ScreenId.Managers:ManagerGuide();break;
            case ScreenId.Jobs:Jobs();break;
            case ScreenId.Assign:Assign();break;
            case ScreenId.Crew:case ScreenId.Hire:Crew();break;
            case ScreenId.Shop:ShopView();break;
            case ScreenId.Fire:ConfirmFire();break;
            case ScreenId.Settings:Settings();break;
            case ScreenId.Franchise:Franchise();break;
            case ScreenId.Credits:Credits();break;
        }
        alpha=1;
    }
    void ListStart(float offset,float content,float footer=18){
        clip=new Rect(25,top+offset,340,panel.height-offset-footer);
        maxScroll=Mathf.Max(0,content-clip.height);scroll=Mathf.Clamp(scroll,0,maxScroll);
        if(maxScroll>1){
            float thumb=clip.height*clip.height/content;
            Box(369,clip.y+scroll/maxScroll*(clip.height-thumb),3,thumb,Faint,1.5f,.6f);
        }
        GUI.BeginGroup(R(clip.x,clip.y,clip.width,clip.height));inside=true;
    }
    void ListEnd(){GUI.EndGroup();inside=false;}
    void Jobs(){
        bool intro=s.tutorial==2||s.tutorial==10||s.tutorial==3||s.tutorial==11;
        if(intro)Text(s.tutorial==2?"Tap the Easy repair to select it":"Press Assign on the highlighted repair",31,top+63,321,25,14,Gold);
        ListStart(intro?94:72,387);
        if(s.WaitingCount==0)Text("Waiting for the next customer",0,100,338,45,16,Faint,1);
        int row=0;
        for(int k=0;k<s.Capacity&&row<3;k++){
            int i=(k+firstSlot)%s.Capacity;
            if(!s.Waiting(i))continue;
            int j=s.offers[i],rank=Shop.Rank(j),time=s.Estimate(j);
            float y=1+row++*131-scroll;
            Plate(y,121,intro&&i==0);
            Text(s.Job(j),16,y+10,215,32,19);
            Box(241,y+12,82,27,hues[rank],12,.14f);
            Text(Shop.Difficulty[rank],241,y+12,82,27,13,hues[rank],1);
            Icon("clock",17,y+50,16,Faint);
            Text(time>0?Seconds(time):s.Blocked(j),39,y+44,165,28,14,Faint);
            Text(Money(s.Fee(j)),16,y+72,160,37,21,Green);
            if(intro&&i==0&&s.tutorial==2){
                Hit(2,y,336,121,()=>s.tutorial=10);
                Box(202,y+59,121,46,Orange,14);Text("Select",202,y+59,121,46,16,Ink,1);
                continue;
            }
            Button("Assign",202,y+59,121,()=>{slot=i;ticket=s.tickets[i];chosen=s.tutorial==11?0:-1;if(intro&&s.tutorial!=11)s.tutorial=3;Open(ScreenId.Assign);},time>0&&(!intro||i==0)&&s.tutorial!=4&&s.tutorial!=5&&s.tutorial!=7);
        }
        ListEnd();
    }
    int Available(){
        int count=0;
        for(int w=0;w<Shop.Names.Length;w++)if(s.Eligible(s.offers[slot],w))count++;
        return count;
    }
    void Assign(){
        int j=s.offers[slot];
        if(j<0||ticket!=s.tickets[slot])return;
        Text(s.Job(j),31,top+70,220,34,18);
        Text(Money(s.Fee(j)),254,top+70,100,34,18,Green,2);
        bool teach=s.Count>0&&!company.assignTip;
        Text(teach?"Select a hired mechanic, then confirm":s.Count>0?"Available mechanics":"Select Do It Myself, then confirm",31,top+113,325,24,14,teach?Gold:Faint);
        ListStart(146,Available()*74,130);
        float y=1-scroll;
        for(int k=0;k<Shop.Names.Length;k++){
            int w=k;
            if(!s.Eligible(j,w))continue;
            Plate(y,66,chosen==w||teach&&chosen<0&&w>0);Icon("person"+Shop.Portrait(w),12,y+9,48);
            Text(w==0?"Do It Myself":Shop.Names[w],73,y+7,146,26,17);
            Text(w==0?"Interactive   +10%":s.Learning(w)>0?"Learning shop +10 s":"Expertise "+s.Expertise(w),73,y+34,140,21,13,Faint);
            Text(Seconds(s.TimeFor(j,w)),199,y,92,66,16,chosen==w?Gold:White,2);
            Box(303,y+22,22,22,chosen==w?Orange:Slate,11);
            if(chosen==w)Icon("check",305,y+24,18,Ink);
            Hit(2,y,336,66,()=>{chosen=w;if(s.tutorial==3)s.tutorial=11;});
            y+=74;
        }
        ListEnd();
        float bottom=panel.yMax;
        bool valid=s.Eligible(j,chosen);
        bool warn=valid&&s.Warning(j,chosen);
        Text(!valid?"Choose a mechanic":chosen==0?"Hands-on   •   "+Money(s.PersonalFee(j))+" including bonus":(warn?"Underqualified":Shop.Names[chosen])+"  •  "+Seconds(s.TimeFor(j,chosen))+"  •  "+(s.tutorial==3?0:s.Risk(j,chosen))+"% failure risk",25,bottom-114,340,36,16,warn?Rose:Gold,1);
        Button("Confirm assignment",26,bottom-70,338,()=>{
            if(ticket==s.tickets[slot]&&s.Start(slot,chosen)){
                if(chosen>0)company.assignTip=true;
                holding=false;wiped=0;Close();if(s.Bays>3)scene.Focus(s,s.Assignment(chosen));else scene.Center();
            }
        },s.Eligible(j,chosen),Orange,50);
    }
    void Crew(){
        bool hire=page==ScreenId.Hire;
        Button("Current crew",26,top+71,165,()=>Open(ScreenId.Crew),true,hire?Slate:Orange);
        Button("Hire",199,top+71,165,()=>Open(ScreenId.Hire),true,hire?Orange:Slate);
        if(hire){
            Box(68,top+129,254,32,Ink,13);
            Box(managers?195:70,top+131,125,28,"425674",11);
            for(int k=0;k<2;k++){
                bool m=k==1;
                Text(m?"Managers":"Mechanics",69+126*k,top+122,126,46,13,m==managers?White:Faint,1);
                Hit(69+126*k,top+122,126,46,()=>{managers=m;scroll=0;});
            }
            if(managers){ManagerView();return;}
        }
        if(!s.Hiring||!hire&&s.Count==0&&s.manager==0){
            Icon("crew",150,top+187,90,Orange);
            Text(s.Hiring?"Your first hire":"Owner-operated",27,top+305,336,37,22,White,1);
            Text(company.managerLesson==2?"Select Hire, then Managers.":s.Hiring?"Meet the applicants in Hire.":"Complete 3 jobs and upgrade Bay 1 once.",25,top+352,340,27,15,Faint,1,false);
            Text(company.managerLesson==2?"Compare hourly wages and expertise.":s.Hiring?"The owner works without a wage.":Math.Min(3,s.successes)+" / 3 jobs     •     "+(s.levels[0]>1?"Bay upgraded":"Upgrade needed"),25,top+389,340,30,15,Gold,1);
            if(s.Hiring)Button(company.managerLesson==2?"Hire":"View applicants",45,top+451,300,()=>Open(ScreenId.Hire));
            return;
        }
        Text(hire?"New applicants in "+Timer(s.refreshAt-s.clock):"Payroll   "+Money(s.Payroll)+" / hour",30,top+(hire?171:124),330,31,14,Faint);
        ListStart(hire?207:163,(hire?3:s.Count)*150+(!hire&&s.manager>0?138:0),hire?32:18);
        float y=1-scroll;
        if(!hire&&s.manager>0){
            ManagerCard(s.manager,y,false);y+=138;
        }
        if(hire&&Array.TrueForAll(s.applicants,n=>n==0))Text("All applicants hired",0,60,340,30,16,Faint,1);
        for(int k=0;k<(hire?3:Shop.Names.Length);k++){
            int w=hire?s.applicants[k]:k;
            if(w==0||!hire&&!s.Hired(w))continue;
            int grade=Shop.Grade(w),b=s.Assignment(w);
            Plate(y,140);
            Icon("person"+Shop.Portrait(w),13,y+13,64);
            Box(56,y+57,25,25,Ink,13);Icon("star",60,y+61,17,hues[grade]);
            Text(Shop.Names[w],90,y+10,96,28,18);
            Text(Shop.Grades[grade],179,y+12,139,23,13,hues[grade],2);
            Text("Expertise "+s.Expertise(w)+"    •    "+Money(s.Wage(w))+" / hr",90,y+39,232,26,14,Faint);
            string state=hire?(s.Count>=s.CrewLimit?"Crew full":s.CanHire(w)?"Available":"Need "+Money(s.Payroll+s.Wage(w))+" cash"):b<0?"Available":s.Job(s.orders[b].job);
            Text(state,15,y+78,180,28,14,b>=0?Gold:hire&&!s.CanHire(w)?Faint:Green);
            if(!hire&&s.Learning(w)>0){
                Icon("bolt",15,y+115,16,Gold);
                Text("Learning shop: "+s.Learning(w)+" jobs remaining",35,y+111,287,23,12,Gold);
            }
            if(hire)Button("Hire",210,y+70,113,()=>{
                if(s.Hire(w))Notify(Shop.Names[w]+" joined the crew.");
            },s.CanHire(w));
            else Button("Fire",210,y+62,113,()=>{dismiss=w;Open(ScreenId.Fire);},true,Slate);
            y+=150;
        }
        ListEnd();
        if(hire)Text("Keep one hour of payroll available to hire.",25,panel.yMax-29,340,21,12,Faint,1,false);
    }
    void ManagerView(){
        if(!s.Managers){Text("Reach 2 stars at Redline Garage",25,top+275,340,45,18,Gold,1);return;}
        if(s.manager>0){Text("Manage automation in Current crew",25,top+275,340,45,16,Gold,1);return;}
        Text("Hire for all bays   •   Next in "+Timer(s.managerAt-s.clock),31,top+175,320,28,14,Faint);
        int count=Array.FindAll(s.leads,n=>n>0).Length;
        ListStart(209,count*138);
        float y=1-scroll;
        for(int k=0;k<3;k++)if(s.leads[k]>0){ManagerCard(s.leads[k],y,true,k);y+=138;}
        if(count==0)Text("No manager available yet",2,42,336,37,16,Faint,1);
        ListEnd();
    }
    static readonly string[] Supervisors={"","Sam","Ivy","Alex","Quinn","Max"};
    void ManagerCard(int grade,float y,bool hire,int k=-1){
        Plate(y,128);Icon("person"+(grade+4),14,y+12,52);
        Icon("star",50,y+48,18,Gold);
        Text(Supervisors[grade]+"   •   Expertise "+grade+"/5",80,y+8,240,29,16);
        Text(Money(s.ManagerRate(grade))+" / hr    •    Dispatch every "+(6-grade)+" s",80,y+37,238,26,14,Faint);
        Button(hire?"Reject":"Fire",13,y+73,118,()=>{
            if(hire)s.leads[k]=0;else{dismiss=0;Open(ScreenId.Fire);}
        },true,Slate);
        Button(hire?(s.CanManage(k)?"Hire":"Need "+Money(s.Payroll+s.ManagerRate(grade))):s.automatic?"Auto assign on":"Auto assign off",142,y+73,182,()=>{
            if(!hire){s.automatic=!s.automatic;return;}
            s.HireManager(k);
            if(s.manager>0){company.managerLesson=3;Open(ScreenId.Managers);}
        },!hire||s.CanManage(k));
    }
    void ConfirmFire(){
        int b=dismiss==0?-1:s.Assignment(dismiss);
        Text(b<0?"Their hourly pay will stop immediately.":"This cancels "+s.Job(s.orders[b].job)+" in Bay "+(b+1)+".",29,top+81,332,33,15,b<0?White:Rose,1);
        Text(b<0?"They may apply again later.":"Progress and payment will be lost.",29,top+119,332,30,14,Faint,1);
        Button("Keep",26,top+196,156,()=>Open(ScreenId.Crew),true,Slate);
        Button("Confirm fire",193,top+196,171,()=>{if(dismiss==0){s.manager=0;s.automatic=false;}else s.Fire(dismiss);Open(ScreenId.Crew);},true,Rose);
    }
    void ShopView(){
        Button("1 level",26,top+69,164,()=>steps=1,true,steps==1?Orange:Slate);
        Button("10 levels",199,top+69,165,()=>steps=10,true,steps==10?Orange:Slate);
        ListStart(129,161*s.Bays+(s.Bays<Shop.MaxBays?81:0));
        float y=1-scroll;
        for(int i=0;i<s.Bays;i++){
            int b=i,g=s.Gear(b);long price=s.Price(b,steps);
            var order=s.orders[b];
            Plate(y,151,s.tutorial==6&&i==0);
            if(s.Dyno)RigIcon(g,y);else Icon("bay"+g,13,y+12,74);
            Text("Bay "+(b+1)+"    /    Lv. "+s.levels[b],100,y+9,223,26,18);
            Text(s.GearName(g),100,y+36,224,24,14,Gold);
            Text(order==null?"Unassigned   •   No job":order.exit>0||order.canceled?"Customer leaving":Shop.Names[order.worker]+"   •   "+s.Job(order.job),100,y+59,229,24,13,Faint);
            if(g<3)Text(s.GearName(g+1)+" at Lv. "+(g+1)*100,14,y+99,150,35,12,Faint);
            else Text("Top equipment",15,y+99,163,35,13,Gold);

            Button(price<0?"Level limit":"Upgrade "+Money(price),174,y+93,151,()=>{
                Confirm("Upgrade",b,price);
            },price>0&&s.cash>=price&&(s.tutorial==0||s.tutorial==6));
            y+=161;
        }
        if(s.Bays<Shop.MaxBays)
            Button("Add Bay "+(s.Bays+1)+"    •    "+Money(s.BayCost),2,y+5,336,()=>{
                Confirm("Expand",s.Bays,s.BayCost);
            },!s.Building&&s.cash>=s.BayCost,Orange,52);
        ListEnd();
    }
}
