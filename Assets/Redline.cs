using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class Redline : MonoBehaviour {
    public Shader paintShader;
    Shop s;
    Company company;
    [Serializable] class Legacy {public double cash;}
    bool Valid(Shop shop)=>shop!=null&&shop.levels?.Length>=1&&shop.levels[0]>0&&shop.offers?.Length>=3&&shop.xp?.Length>=10&&shop.orders?.Length>=3&&shop.applicants?.Length==3;
    Diorama scene;
    string path,note;
    float saveAt,toastEnd,progress,fade=1,boot;
    bool ready,painted;

    readonly Dictionary<string,Texture2D> images=new Dictionary<string,Texture2D>();
    void Awake(){
        Application.targetFrameRate=60;
        boot=Time.realtimeSinceStartup;
        images["Launch"]=Resources.Load<Texture2D>("Interface/Launch");
        images["bolt"]=Resources.Load<Texture2D>("Interface/bolt");
        GetComponent<Camera>().backgroundColor=Diorama.Tint("161A23");
        path=Path.Combine(Application.persistentDataPath,"shop-v3.json");
        StartCoroutine(Load());
    }
#if UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    static extern void GaragePresented();
#endif
    IEnumerator Load(){
        progress=.06f;
#if UNITY_IOS && !UNITY_EDITOR
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        GaragePresented();
#endif
        yield return null;
        foreach(var file in new[]{path,path+".bak"}){
            if(!File.Exists(file))continue;
            try{
                string json=File.ReadAllText(file);
                if(json.Contains("\"sites\"")){
                    var c=JsonUtility.FromJson<Company>(json);
                    if(c?.sites==null||c.current<0||c.current>=c.sites.Length||!Array.TrueForAll(c.sites,Valid))continue;
                    company=c;s=c.Active;
                }else{
                    var old=JsonUtility.FromJson<Shop>(json);
                    if(!Valid(old))continue;
                    if(!json.Contains("\"version\""))old.version=3;
                    old.cash=(long)Math.Floor(JsonUtility.FromJson<Legacy>(json).cash);
                    old.Migrate();s=old;
                }
                break;
            }catch(Exception e){Debug.LogWarning(e.Message);}
        }
        if(s==null){
            s=new Shop();
            if(File.Exists(path)||File.Exists(path+".bak")||File.Exists(Path.Combine(Application.persistentDataPath,"garage-v1.json")))s.tutorial=0;
        }
        if(company==null)company=new Company(s);
        SoundSetup();
        yield return SyncTime();progress=.25f;
        yield return null;
        foreach(var image in Resources.LoadAll<Texture2D>("Interface"))images[image.name]=image;
        progress=.43f;
        yield return null;
        scene=new Diorama(GetComponent<Camera>(),paintShader);
        progress=.61f;
        yield return null;
        scene.franchiseOpen=company.unlocked;scene.Show(s);progress=.88f;
        while(!painted)yield return null;
        // Keep the cover up until a complete frame of the ready interface has rendered.
        yield return new WaitForEndOfFrame();
        progress=1;
        while(Time.realtimeSinceStartup-boot<2.35f||displayProgress<.999f)yield return null;
        if(s.tutorial==2||s.tutorial==10)Open(ScreenId.Jobs);
        if((s.tutorial==3||s.tutorial==11)&&s.Waiting(0)){
            slot=0;ticket=s.tickets[0];chosen=s.tutorial==11?0:-1;Open(ScreenId.Assign);
        }
        ready=true;Save();
    }
    void Save(){
        if(!ready)return;
        saveAt=Time.unscaledTime+12;
        try{
            File.WriteAllText(path+".new",JsonUtility.ToJson(company));
            if(File.Exists(path))File.Replace(path+".new",path,path+".bak");
            else File.Move(path+".new",path);
        }catch(Exception e){Debug.LogError(e);Notify("Could not save. Check device storage.");}
        finally{foreach(var property in company.sites)property.NormalizeOrders();}
    }
    void OnApplicationPause(bool paused){
        if(!ready)return;
        if(paused){drag=false;holding=false;Save();}else if(!settling)StartCoroutine(SyncTime());
    }
    void OnApplicationQuit()=>Save();
    void Advance(){
        int lost=s.failures,old=s.done;long money=s.cash;bool open=company.unlocked;
        company.Tick(Now);
        if(!open&&company.unlocked){unlockAt=Time.unscaledTime;Save();}
        if(s.done>old){
            string earned=s.done-old==1?Money(s.lastPay):Money(s.cash-money);
            if(s.failures>lost)Notify(s.failure+" • 25% paid",6);
            else if(!s.quiet&&s.pending==0)Notify("Paid "+earned+"    •    Rating "+s.rating.ToString("0.0#")+" / 5",3);
            Save();
        }
    }
    void Notify(string text,float seconds=3){
        note=text;toastEnd=Time.unscaledTime+seconds;
    }

    enum ScreenId {World,Jobs,Assign,Crew,Hire,Shop,Fire,Settings,Franchise,Credits,Purchase,Managers,Raise,Activities,Offline}
    ScreenId page;
    float reveal,scroll,maxScroll;
    bool closing,drag,moved;
    int ticket;
    bool managers;
    int firstSlot,slot,chosen=-1,dismiss,steps=1;
    Vector2 origin,previous;
    Rect panel,clip;
    struct Target {public Rect rect;public Action press;}
    readonly List<Target> targets=new List<Target>();
    float Scale=>Mathf.Min(Screen.safeArea.width/390f,Screen.safeArea.height/640f);
    float H=>Screen.safeArea.height/Scale;
    Vector2 screenOrigin=>new Vector2(Screen.safeArea.center.x-195*Scale,Screen.height-Screen.safeArea.yMax);
    void Open(ScreenId next){
        if(next==ScreenId.Jobs)firstSlot=0;
        if(next==ScreenId.Jobs&&s.tutorial==1){s.tutorial=2;Save();}
        if(next==ScreenId.Franchise)InitMap();
        page=next;closing=false;scroll=0;maxScroll=0;
    }
    void Close(){
        if(page==ScreenId.Offline&&company.pendingReport||page==ScreenId.Raise&&reviewSite.RaiseDue(reviewer))return;
        if(page==ScreenId.Managers||page==ScreenId.Hire&&managers)company.managerLesson=0;
        if(page==ScreenId.Purchase&&scene.preview&&!s.Building)scene.Center();
        scene.preview=false;closing=true;editing=false;
    }
    void Update(){
        if(!ready||settling)return;
        fade=Mathf.MoveTowards(fade,0,Time.unscaledDeltaTime*2.8f);
        if(Now!=s.clock)Advance();
        if(page==ScreenId.Assign&&!closing&&(!s.Waiting(slot)||ticket!=s.tickets[slot]))Open(ScreenId.Jobs);
        if(Time.unscaledTime>=saveAt)Save();
        scene.franchiseOpen=company.unlocked;scene.Show(s);
        reveal=Mathf.MoveTowards(reveal,closing||page==ScreenId.World?0:1,Time.unscaledDeltaTime*5.7f);
        if(closing&&reveal==0){page=ScreenId.World;closing=false;}
        Prompts();
        SoundStep();
        if(fade==0&&!closing){
            if(editing)CodeInput();
            if(s.Manual!=null&&page==ScreenId.World)RepairInput(s.Manual);
            else InputStep();
        }
    }
    void InputStep(){
        Vector2 raw=Input.mousePosition;
        var pos=(new Vector2(raw.x,Screen.height-raw.y)-screenOrigin)/Scale;
        bool modal=page!=ScreenId.World;
        if(modal&&reveal<1)return;
        bool map=page==ScreenId.Franchise&&company.unlocked;
        if(map&&MapInput(pos))return;
        if(!modal&&Input.touchCount==2){
            Touch a=Input.GetTouch(0),b=Input.GetTouch(1);
            scene.zoom=Mathf.Clamp(scene.zoom*Vector2.Distance(a.position-a.deltaPosition,b.position-b.deltaPosition)/Mathf.Max(1,Vector2.Distance(a.position,b.position)),.46f,1.46f);
            drag=false;return;
        }
        float wheel=Input.mouseScrollDelta.y;
        if(modal)scroll=Mathf.Clamp(scroll-wheel*36,0,maxScroll);
        else scene.zoom=Mathf.Clamp(scene.zoom-wheel*.08f,.46f,1.46f);
        if(Input.GetMouseButtonDown(0)){drag=true;origin=previous=pos;moved=false;}
        if(!drag)return;
        if((pos-origin).sqrMagnitude>49)moved=true;
        if(moved){
            if(map&&mapRect.Contains(origin))MoveMap(pos-previous);
            else if(modal&&clip.Contains(origin))scroll=Mathf.Clamp(scroll+previous.y-pos.y,0,maxScroll);
            if(!modal&&origin.y>75&&origin.y<H-87)scene.Pan(new Vector2(pos.x-previous.x,previous.y-pos.y)*Scale);
        }
        previous=pos;
        if(!Input.GetMouseButtonUp(0))return;
        drag=false;
        if(moved)return;
        for(int i=targets.Count-1;i>=0;i--){
            var hit=targets[i];
            if(hit.rect.Contains(origin)&&hit.rect.Contains(pos)){
                hit.press();Click();Save();return;
            }
        }
        if(modal){if(!panel.Contains(pos)){Close();Save();}return;}
        if(s.tutorial==9)return;
        if(pos.y<75||pos.y>H-87)return;
        int kind=scene.Pick(raw,s,out int item);
        if(kind==0){Open(ScreenId.Jobs);if(s.tutorial==0)firstSlot=item;}
        if(kind==3)Open(ScreenId.Franchise);
        if(kind==1)Open(ScreenId.Crew);
        if(kind==2){Open(ScreenId.Shop);scroll=item*161;}
    }
}
