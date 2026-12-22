using UnityEngine;

public partial class Redline {
    const string Blue="62D7FF";
    float unlockAt=-20;
    void Guide(){
        int t=s.tutorial;
        if(t==9){
            Box(22,85,346,112,Ink,19);
            Text("Welcome to your garage",34,91,322,24,17,Gold,1);
            Text("Track stars, paid staff and cash at the top.",29,115,332,25,14,White,1);
            Button("Take your first job",43,143,304,()=>s.tutorial=1);
        }else if(t==5)Button("Collect "+Money(s.pending),65,84,260,s.Collect);
        else if(t==7)Button("Medium or harder earns 0.1 stars    ›",23,84,344,()=>s.tutorial=s.levels[0]>1?0:6);
        else if(t>0){
            string help=t==6?"Open Shop and upgrade Bay 1.":t==4?"Finishing your first service…":"Tap Jobs to assign the first repair.";
            Box(35,85,320,39,Ink,18,.94f);Text(help,39,85,312,39,13,Gold,1);
        }else if(company.unlocked&&!company.mapTip)
            Button("Five stars! Open your franchise map",28,84,334,()=>{company.mapTip=true;Open(ScreenId.Franchise);},true,Blue);
        else if(s.Managers&&!company.managerTip)
            Button("Managers unlocked • View recruitment",28,84,334,()=>{company.managerTip=true;managers=true;Open(ScreenId.Hire);});
        else if(s.Hiring&&!company.hireTip&&s.Count==0)
            Button("Hiring unlocked • Choose a mechanic",28,84,334,()=>{company.hireTip=true;managers=false;Open(ScreenId.Hire);});
        else if(s.Count>0&&!company.assignTip&&s.WaitingCount>0)
            Button("Jobs › Assign › Choose your mechanic",28,84,334,()=>Open(ScreenId.Jobs));
    }
    void Gateway(){
        Vector3 p=GetComponent<Camera>().WorldToScreenPoint(Diorama.ExitPoint);
        float x=Mathf.Clamp((p.x-screenOrigin.x)/Scale-44,12,290);
        float y=Mathf.Clamp((Screen.height-p.y-screenOrigin.y)/Scale-40,s.tutorial==9?203:136,H-139);
        float pulse=Mathf.Clamp01(1-(Time.unscaledTime-unlockAt)/3)*Mathf.Abs(Mathf.Sin(Time.unscaledTime*6))*9;
        Box(x-pulse,y+6-pulse,88+2*pulse,34+2*pulse,Blue,13+pulse*.5f,.9f);
        Box(x+2,y+8,84,30,"112D43",11);
        if(!company.unlocked){
            Box(x+12,y+15,11,13,Blue,5);Box(x+14,y+17,7,10,Ink,3);Box(x+10,y+21,15,10,Blue,2);
        }
        Text(company.unlocked?"Map  ›":"Locked",x+(company.unlocked?0:22),y,company.unlocked?88:62,46,13,Blue,1);
        Hit(x,y,88,82,()=>{if(company.unlocked)company.mapTip=true;Open(ScreenId.Franchise);});
    }
    static readonly int[,] Nodes={{59,35},{168,51},{77,112},{279,102},{57,183},{288,180},{285,33},{182,106},{172,169},{81,255},{210,255}};
    void Franchise(){
        if(!company.unlocked){
            Icon("shop",164,top+79,62,Blue);
            Text("Requires a 5-star auto shop.",25,top+152,340,33,18,Blue,1);
            Text("Run multiple shops and dyno facilities.",25,top+190,340,25,14,White,1);
            Text("Each has its own crew and shares company cash.",25,top+216,340,25,13,Faint,1);
            Button("Back to work",35,top+248,320,Close);return;
        }
        Text("Own multiple businesses with shared cash",25,top+63,340,25,14,Faint,1);
        int id=company.selected;
        GUI.DrawTexture(R(23,top+93,344,290),images["Coast"]);
        for(int n=0;n<11;n++){
            int key=n;
            float x=23+Nodes[n,0],y=top+93+Nodes[n,1];
            bool owned=company.Find(key)!=null;
            string tint=key==id?Blue:owned?Green:key==10?Faint:key>=6?"C9A3FF":Orange;
            Box(x-15,y-15,30,30,Ink,15);Box(x-13,y-13,26,26,tint,13);
            Icon(key>=6?"bolt":"shop",x-9,y-9,18,Ink);
            string label=key==0?"Redline":key==10?"Racing • $1M":Company.Places[key];
            Box(x-48,y+11,96,21,key==id?Blue:Ink,8);
            Text(label,x-46,y+11,92,21,12,key==id?Ink:White,1);
            Hit(x-48,y-15,96,47,()=>company.selected=key);
        }
        var shop=company.Find(id);
        float bottom=panel.yMax;
        Box(25,top+390,340,bottom-top-406,Card,18);
        Text(Company.Places[id],39,top+398,308,30,19);
        long price=company.Price(id);
        string line=shop!=null?shop.rating.ToString("0.0#")+" stars   •   "+shop.Bays+(shop.Bays==1?" bay":" bays")+"   •   "+shop.Count+(shop.Count==1?" mechanic":" mechanics"):
            id==10?"Locked   •   "+Money(price):id>=6?"Dyno facility   •   "+Money(price):"Auto shop   •   "+Money(price);
        Text(line,39,top+431,310,25,15,Gold);
        Text(shop!=null?"Earned here   "+Money(shop.earned):id==10?"Coming in a future update.":"Available   "+Money(s.cash),39,top+462,310,24,14,Faint);
        Button(shop!=null?(s==shop?"Current property":"Visit property"):id==10?"Locked":s.cash<price?"Insufficient cash":"Buy for "+Money(price),38,bottom-82,314,()=>{
            if(company.Visit(id,price)){
                s=company.Active;scene.Center();steps=1;managers=false;Close();
            }
        },id!=10&&s!=shop&&(shop!=null||price<=s.cash),Blue,50);
    }
    void RigIcon(int level,float y){
        Box(12,y+14,74,69,Ink,12);
        for(int k=0;k<2;k++){
            Box(21,y+26+k*30,56,14,Blue,6);
            for(int n=0;n<5;n++)Box(26+n*11,y+27+k*30,3,12,Slate);
        }
        Icon("bolt",34,y+31,32,Gold);
    }
}
