using UnityEngine;
public partial class Redline {
    string promo="",result="";
    bool editing;

    AudioSource music,engine,click;
    AudioSource Tone(int kind){
        var source=gameObject.AddComponent<AudioSource>();
        int count=kind==0?176400:kind==1?22050:1764;
        var samples=new float[count];
        int[] notes={110,165,220,165,98,147,196,147,87,130,174,130,98,147,196,147};
        for(int i=0;i<count;i++){
            float time=i/22050f;
            if(kind==0){
                float p=Mathf.Repeat(time,.5f),a=6.283185f*notes[(int)(time*2)]*p;
                samples[i]=(.19f*Mathf.Sin(a)+.08f*Mathf.Sin(a*2)+.04f*Mathf.Sin(a*3))*Mathf.Exp(-6*p)*Mathf.Min(1,p*90);
            }else if(kind==1)samples[i]=.19f*Mathf.Sin(time*2*Mathf.PI*77)+.09f*Mathf.Sin(time*2*Mathf.PI*155);
            else samples[i]=.24f*Mathf.Sin(time*3200)*Mathf.Exp(-55*time);
        }
        source.clip=AudioClip.Create("Garage "+kind,count,1,22050,false);
        source.clip.SetData(samples,0);source.loop=kind!=2;
        if(source.loop){source.volume=0;source.Play();}
        return source;
    }
    void SoundSetup(){music=Tone(0);engine=Tone(1);click=Tone(2);}
    void SoundStep(){
        music.volume=company.music*.2f;
        engine.volume=s.Dyno?scene.load*company.effects*.16f:0;engine.pitch=.8f+scene.load*1.7f;
        click.volume=company.effects*.2f;
    }
    void Click(){
        click.Play();
#if UNITY_IOS && !UNITY_EDITOR
        if(company.haptics)GarageTap();
#endif
    }
#if UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    static extern void GarageTap();
#endif
    void CodeInput(){
        foreach(char ch in Input.inputString){
            if(ch=='\b'){if(promo.Length>0)promo=promo.Substring(0,promo.Length-1);}
            else if(ch=='\n'||ch=='\r')editing=false;
            else if(!char.IsControl(ch)&&promo.Length<32)promo+=ch;
        }
    }
    void Redeem(){
        editing=false;
        if(company.Redeem(promo)){
            result="Success! +"+Money(Company.Reward);
            Save();
        }else result=company.redeemed?"Already redeemed on this save.":"Code not recognized.";
    }
    void Keypad(){
        Text("Promo code",30,top+62,330,24,14,Gold);
        Box(30,top+94,214,46,Ink,12);
        Text(promo+"|",40,top+94,193,46,19,Blue);
        Button("Delete",252,top+94,106,()=>{if(promo.Length>0)promo=promo.Substring(0,promo.Length-1);},true,Slate);
        const string keys="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        for(int i=0;i<36;i++){
            string ch=keys[i].ToString();
            Button(ch,31+55*(i%6),top+149+50*(i/6),51,()=>{if(promo.Length<32)promo+=ch;},true,Slate);
        }
        Button("Back",31,top+458,107,()=>editing=false,true,Slate);
        Button("Redeem",145,top+458,211,Redeem,promo.Trim().Length>0);
    }
    void Settings(){
        if(editing){Keypad();return;}
        void Row(string name,int y,string value,System.Action press){
            Text(name,32,top+y,180,46,15);
            Button(value,225,top+y,134,press,true,Slate);
        }
        Row("Music volume",67,(company.music*20)+"%",()=>company.music=(company.music+1)%6);
        Row("Sound effects",119,(company.effects*20)+"%",()=>company.effects=(company.effects+1)%6);
        Row("Haptics",171,company.haptics?"On":"Off",()=>company.haptics=!company.haptics);
        Row("Payment notifications",223,s.quiet?"Off":"On",()=>s.quiet=!s.quiet);
        Row("Graphics quality",275,s.quality==0?"Low":s.quality==1?"Medium":"High",()=>s.quality=(s.quality+1)%3);
        Button("Privacy and credits",31,top+329,328,()=>{editing=false;Open(ScreenId.Credits);},true,Slate);
        Text("Promo code",32,top+383,325,24,14,Gold);
        Box(30,top+411,204,46,editing?"274961":Ink,12);
        Text(promo.Length>0?promo:editing?"Type code…":"Enter code",41,top+411,180,46,15,editing?Blue:White);
        Hit(30,top+411,204,46,()=>{editing=true;result="";promo="";});
        Button("Redeem",241,top+411,118,()=>{if(promo.Length==0)editing=true;else Redeem();});
        Text(result,30,top+468,330,32,14,Green,1);
    }
    void Credits(){
        Text("Redline Garage",33,top+77,320,34,20,Gold);
        Text("Your progress and promo history are stored",33,top+125,324,25,14);
        Text("in your game save on this device.",33,top+151,324,25,14);
        Text("Payment alerts appear inside the game.",33,top+177,324,25,14);
        Text("City Builder Bits by Kay Lousberg • CC0",33,top+227,324,28,14,Faint);
        Text("Built with Blender and Unity",33,top+254,324,28,14,Faint);
        Button("Back to settings",31,top+307,328,()=>Open(ScreenId.Settings));
    }
}
