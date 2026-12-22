using System;
using System.Collections;
using UnityEngine;
public partial class Redline {
    long epoch;
    double anchor;
    bool settling;
    long Now=>epoch+(long)((Time.realtimeSinceStartupAsDouble-anchor)*10);
    IEnumerator SyncTime(){
        settling=true;
        long utc=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()/100;
#if UNITY_IOS && !UNITY_EDITOR
        // Read only a TLS-protected Date header. No player data is included.
        using(var request=UnityEngine.Networking.UnityWebRequest.Head("https://www.apple.com/")){
            request.timeout=3;request.redirectLimit=0;
            request.SetRequestHeader("Cache-Control","no-cache");
            yield return request.SendWebRequest();
            if(request.result==UnityEngine.Networking.UnityWebRequest.Result.Success&&
               DateTimeOffset.TryParse(request.GetResponseHeader("Date"),System.Globalization.CultureInfo.InvariantCulture,
               System.Globalization.DateTimeStyles.AssumeUniversal,out var stamp))utc=stamp.ToUnixTimeSeconds()*10;
        }
#endif
        epoch=Math.Max(s.clock,utc);anchor=Time.realtimeSinceStartupAsDouble;
        company.Resume(epoch);
        settling=false;
        if(ready){Save();if(company.pendingReport)Open(ScreenId.Offline);}
        yield break;
    }
    Shop reviewSite;
    int reviewer;
    float celebration=-10;
    void Prompts(){
        if(closing||page!=ScreenId.World||fade>0)return;
        if(company.pendingReport){Open(ScreenId.Offline);return;}
        if(s.Manual!=null)return;
        if(company.managerLesson==1){
            celebration=Time.unscaledTime;
            Open(ScreenId.Managers);return;
        }
        foreach(var shop in company.sites){
            if(shop.Request==0)continue;
            reviewer=shop.Request;reviewSite=shop;
            Open(ScreenId.Raise);return;
        }
    }
    void ManagerGuide(){
        bool intro=company.managerLesson==1;
        float y=top;
        if(intro){
            float burst=Mathf.Clamp01((Time.unscaledTime-celebration)*1.12f);
            for(int i=0;i<12;i++){
                float a=i*Mathf.PI/6;
                Icon("star",188+Mathf.Cos(a)*104*burst,y+119+Mathf.Sin(a)*50*burst,14,Gold);
            }
            Icon("crew",165,y+94,60,Orange);
            Text("Managers unlocked at 2 stars!",24,y+186,342,32,19,Gold,1);
            Text("Open Crew, tap Hire, then Managers.",25,y+230,340,32,15,White,1);
            Text("Compare dispatch speed and hourly pay.",25,y+271,340,26,14,Faint,1);
            Text("Hire when your shop can cover payroll.",25,y+305,340,26,14,Faint,1);
            Button("Open Crew",29,y+363,332,()=>{company.managerLesson=2;managers=false;Open(ScreenId.Crew);});
        }else{
            Text("One manager per property",30,y+83,330,32,19,Gold);
            Text("A manager covers every bay here.",30,y+131,330,26);
            Text("Higher expertise means faster dispatch.",30,y+166,330,26);
            Text("Wages continue while automation is off.",30,y+201,330,26);
            Text("Turn it off in Current crew to assign",30,y+248,330,24,14,Faint);
            Text("jobs manually. Only hired mechanics",30,y+274,330,24,14,Faint);
            Text("take automatic jobs, including offline.",30,y+300,330,24,14,Faint);
            Button("Enable automatic assignment",29,y+363,332,()=>{s.automatic=true;company.managerLesson=0;Open(ScreenId.Crew);});
        }
    }
    void Raise(){
        var site=reviewSite;int w=reviewer;
        float y=top;
        Icon("person"+Shop.Portrait(w),36,y+77,76);
        Icon("star",90,y+130,21,hues[Shop.Grade(w)]);
        Text(Shop.Names[w]+" • "+Shop.Grades[Shop.Grade(w)],125,y+78,215,31,18);
        Text(site.Name,125,y+110,215,24,14,Faint);
        Text("Expertise "+site.Expertise(w),125,y+135,215,23,14,Gold);
        Text("Current pay",35,y+187,156,28);
        Text(Full(site.Wage(w))+" / hr",193,y+187,157,28,17,White,2);
        Text("Requested pay",35,y+228,156,28);
        Text(Full(site.Wage(w)+100)+" / hr",193,y+228,157,28,17,Green,2);
        Text("If you decline, "+Shop.Names[w]+" will quit.",30,y+283,330,33,15,Rose,1);
        Button("Decline",28,y+351,126,()=>{
            if(site.Answer(w,false))Notify(Shop.Names[w]+" got angry and quit "+site.Name+".",5);
            Close();
        },true,Slate);
        Button("Accept Raise",164,y+351,196,()=>{site.Answer(w,true);Close();});
    }
    static string Duration(long ticks){
        long secs=ticks/10;
        return (secs/3600)+"h "+secs/60%60+"m "+secs%60+"s";
    }
    void Offline(){
        int n=0;
        void Row(string label,string amount,string color=White){
            float y=top+78+43*n++;
            Text(label,31,y,160,31,14,Faint);
            Text(amount,181,y,173,31,16,color,2);
        }
        Row("Time away",Duration(company.away));
        Row("Counted • 2h cap",Duration(company.counted));
        Row("Jobs completed",company.completed.ToString());
        Row("Gross revenue",Full(company.gross));
        Row("Wages",Full(company.wages));
        Row("Total star change",company.delta.ToString("+0.0#;-0.0#;0.0"));
        Row("Net earnings",Full(company.gross-company.wages),company.gross>=company.wages?Green:Rose);
        Text("Only automated properties worked while away.",27,top+389,336,27,13,Faint,1);
        Button("Collect",28,top+437,334,()=>{company.Claim();Close();});
    }
    void Activities(){
        Text("Future activities can temporarily boost ratings.",26,top+66,338,30,14,Faint,1);
        ListStart(110,384);
        for(int i=0;i<3;i++){
            float y=i*128+1-scroll;
            Plate(y,116);
            Icon(i==0?"activities":i==1?"jobs":"crew",16,y+29,50,Faint);
            Text(i==0?"Car Show":i==1?"Community Repair Day":"Local Auto Meet",79,y+12,247,30,18,Faint);
            Text(i==0?"Show off your presentation":i==1?"Take on timed repairs":"Meet local drivers and judges",79,y+46,245,21,13,Faint);
            Text("Coming Soon",79,y+76,225,24,14,"8993A1");
        }
        ListEnd();
    }
    static string Full(long value)=>Company.Money(value,true);
    string purchase;
    long quote;
    int purchaseId,purchaseSteps;
    void Confirm(string kind,int id,long cost){
        purchase=kind;purchaseId=id;quote=cost;purchaseSteps=steps;
        if(kind=="Expand"){scene.preview=true;scene.Focus(s,s.Bays);}
        Open(ScreenId.Purchase);
    }
    void Purchase(){
        bool expansion=purchase=="Expand",travel=purchase=="Visit";
        string label=travel?Company.Places[purchaseId]:expansion?"Build Bay "+(purchaseId+1):"Bay "+(purchaseId+1)+" • +"+purchaseSteps+" levels";
        Text(label,30,top+76,330,33,20,Gold,1);
        Text("Price   "+Full(quote),27,top+120,336,34,19,White,1);
        Text("Cash   "+Full(s.cash),27,top+158,336,27,15,Faint,1);
        Button("Cancel",28,top+212,121,Close,true,Slate);
        Button("Confirm",159,top+212,201,()=>{
            bool ok=travel?company.Visit(purchaseId,quote):expansion?s.Bays==purchaseId&&s.BayCost==quote&&s.Expand():
                s.Price(purchaseId,purchaseSteps)==quote&&s.Upgrade(purchaseId,purchaseSteps);
            if(!ok){Notify("Price or balance changed.");Close();return;}
            if(travel){s=company.Active;scene.Center();steps=1;managers=false;}
            Close();
        },s.cash>=quote);
    }
}
