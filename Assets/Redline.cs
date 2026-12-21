using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class Redline : MonoBehaviour {
    public Shader paintShader;
    Shop s;
    Diorama scene;
    string path,note;
    float saveAt,toastEnd,progress,fade=1,boot;
    bool ready,painted;
    long Now=>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()/100;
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
                var candidate=JsonUtility.FromJson<Shop>(File.ReadAllText(file));
                if(candidate!=null&&candidate.orders?.Length==3&&candidate.levels?.Length==3&&candidate.offers?.Length==3&&candidate.xp?.Length==10&&candidate.applicants?.Length==3&&candidate.levels[0]>0){
                    s=candidate;if(!File.ReadAllText(file).Contains("\"version\""))s.version=3;s.Migrate();break;
                }
            }catch(Exception e){Debug.LogWarning(e.Message);}
        }
        if(s==null){
            s=new Shop();
            if(File.Exists(path)||File.Exists(path+".bak")||File.Exists(Path.Combine(Application.persistentDataPath,"garage-v1.json")))s.tutorial=0;
        }
        Advance();progress=.25f;
        yield return null;
        foreach(var image in Resources.LoadAll<Texture2D>("Interface"))images[image.name]=image;
        progress=.43f;
        yield return null;
        scene=new Diorama(GetComponent<Camera>(),paintShader);
        progress=.61f;
        yield return null;
        scene.Show(s);progress=.88f;
        while(!painted)yield return null;
        // Keep the cover up until a complete frame of the ready interface has rendered.
        yield return new WaitForEndOfFrame();
        progress=1;
        while(Time.realtimeSinceStartup-boot<2.35f||displayProgress<.999f)yield return null;
        ready=true;Save();
    }
    void Save(){
        if(!ready)return;
        saveAt=Time.unscaledTime+12;
        try{
            File.WriteAllText(path+".new",JsonUtility.ToJson(s));
            if(File.Exists(path))File.Replace(path+".new",path,path+".bak");
            else File.Move(path+".new",path);
        }catch(Exception e){Debug.LogError(e);Notify("Could not save. Check device storage.");}
        finally{s.NormalizeOrders();}
    }
    void OnApplicationPause(bool paused){
        if(!ready)return;
        if(paused){drag=false;Save();}else Advance();
    }
    void OnApplicationQuit()=>Save();
    void Advance(){
        int lost=s.failures,old=s.done;double money=s.cash;
        s.Tick(Now);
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

    enum ScreenId {World,Jobs,Assign,Crew,Hire,Shop,Fire,Settings}
    ScreenId page;
    float reveal,scroll,maxScroll;
    bool closing,drag,moved;
    int ticket;
    bool managers;
    int slot,chosen=-1,dismiss,steps=1;
    Vector2 origin,previous;
    Rect panel,clip;
    struct Target {public Rect rect;public Action press;}
    readonly List<Target> targets=new List<Target>();
    float Scale=>Mathf.Min(Screen.safeArea.width/390f,Screen.safeArea.height/640f);
    float H=>Screen.safeArea.height/Scale;
    Vector2 screenOrigin=>new Vector2(Screen.safeArea.center.x-195*Scale,Screen.height-Screen.safeArea.yMax);
    void Open(ScreenId next){
        if(next==ScreenId.Jobs&&s.tutorial==1){s.tutorial=2;Save();}
        page=next;closing=false;scroll=0;maxScroll=0;
    }
    void Close(){closing=true;}
    void Update(){
        if(!ready)return;
        fade=Mathf.MoveTowards(fade,0,Time.unscaledDeltaTime*2.8f);
        if(Now!=s.clock)Advance();
        if(page==ScreenId.Assign&&!closing&&(!s.Waiting(slot)||ticket!=s.tickets[slot]))Open(ScreenId.Jobs);
        if(Time.unscaledTime>=saveAt)Save();
        scene.Show(s);
        reveal=Mathf.MoveTowards(reveal,closing||page==ScreenId.World?0:1,Time.unscaledDeltaTime*5.7f);
        if(closing&&reveal==0){page=ScreenId.World;closing=false;}
        if(fade==0&&!closing)InputStep();
    }
    void InputStep(){
        Vector2 raw=Input.mousePosition;
        var pos=(new Vector2(raw.x,Screen.height-raw.y)-screenOrigin)/Scale;
        bool modal=page!=ScreenId.World;
        if(modal&&reveal<1)return;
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
            if(modal&&clip.Contains(origin))scroll=Mathf.Clamp(scroll+previous.y-pos.y,0,maxScroll);
            if(!modal&&origin.y>75&&origin.y<H-87)scene.Pan(new Vector2(pos.x-previous.x,previous.y-pos.y)*Scale);
        }
        previous=pos;
        if(!Input.GetMouseButtonUp(0))return;
        drag=false;
        if(moved)return;
        for(int i=targets.Count-1;i>=0;i--){
            var hit=targets[i];
            if(hit.rect.Contains(origin)&&hit.rect.Contains(pos)){
                hit.press();Save();return;
            }
        }
        if(modal){if(!panel.Contains(pos))Close();return;}
        if(pos.y<75||pos.y>H-87)return;
        int kind=scene.Pick(raw,s,out int item);
        if(kind==0){Open(ScreenId.Jobs);slot=item;}
        if(kind==1)Open(ScreenId.Crew);
        if(kind==2){Open(ScreenId.Shop);scroll=item*161;}
    }
}
