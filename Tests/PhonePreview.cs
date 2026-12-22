// Linux player fixture only. Copy into a disposable project, replace Screen.safeArea
// with PhoneArea and run StartCoroutine(PhoneScreens()) immediately after ready.
using UnityEngine;
using System.Collections;
using System.IO;
public partial class Redline {
    Rect PhoneArea=>Screen.width==375?new Rect(0,0,375,647):new Rect(0,34,Screen.width,Screen.height-93);
    IEnumerator PhoneScreens(){
        while(fade>0)yield return null;
        s.tutorial=0;s.employees=126;s.cash=150000;
        s.levels=new[]{100,200,300};s.rating=5;s.successes=15;
        s.Tick(s.clock+1);company.managerAccess=true;s.offers[0]=8;s.offers[1]=6;s.offers[2]=2;s.styles[0]=1;
        s.parked=new long[s.Capacity];chosen=1;dismiss=1;slot=0;ticket=s.tickets[0];
        Shop.Names[1]="Alexandria Fernández-Williams";
        IEnumerator Snap(ScreenId id,string name,bool bottom=false){
            Open(id);reveal=1;yield return new WaitForEndOfFrame();
            if(bottom)scroll=maxScroll;
            yield return new WaitForEndOfFrame();
            if(panel.y<0||panel.yMax>H||panel.x<0||panel.xMax>390)Debug.LogError("QA outside "+name);
            foreach(var hit in targets){
                if(hit.rect.yMin<0||hit.rect.yMax>H||hit.rect.xMin<0||hit.rect.xMax>390)Debug.LogError("QA hit outside "+name);
                if(hit.rect.width*Scale<44||hit.rect.height*Scale<44&&hit.rect.yMax!=clip.yMax&&hit.rect.yMin!=clip.yMin)Debug.LogError("QA small "+name);
            }
            var capture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            capture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
            File.WriteAllBytes(Path.Combine(System.Environment.GetEnvironmentVariable("HOME"),name+".png"),capture.EncodeToPNG());
            Destroy(capture);
        }
        yield return Snap(ScreenId.Jobs,"jobs");
        yield return Snap(ScreenId.Assign,"assign");
        yield return Snap(ScreenId.Assign,"assignBottom",true);
        yield return Snap(ScreenId.Hire,"hire");
        managers=true;yield return Snap(ScreenId.Hire,"managers");
        s.HireManager();s.automatic=false;
        yield return Snap(ScreenId.Crew,"crew");
        yield return Snap(ScreenId.Crew,"crewBottom",true);
        yield return Snap(ScreenId.Shop,"shop");
        yield return Snap(ScreenId.Fire,"fire");
        yield return Snap(ScreenId.Settings,"settings");
        editing=true;yield return Snap(ScreenId.Settings,"keypad");editing=false;
        yield return Snap(ScreenId.Credits,"credits");
        company.unlocked=false;s.rating=4;yield return Snap(ScreenId.Franchise,"locked");
        company.unlocked=true;yield return Snap(ScreenId.Franchise,"map");
        yield return Snap(ScreenId.Activities,"activities");
        company.managerLesson=1;celebration=Time.unscaledTime-2;yield return Snap(ScreenId.Managers,"unlock");
        company.managerLesson=3;yield return Snap(ScreenId.Managers,"managerLesson");
        company.managerLesson=0;
        reviewSite=s;reviewer=1;yield return Snap(ScreenId.Raise,"raise");
        company.away=144000;company.counted=72000;company.completed=235;company.gross=1234567;company.wages=990;company.delta=1.5;
        yield return Snap(ScreenId.Offline,"offline");
        Confirm("Expand",s.Bays,s.BayCost);yield return Snap(ScreenId.Purchase,"preview");
        Debug.Log("QA complete "+Screen.width+"x"+Screen.height);Application.Quit();
    }
}
