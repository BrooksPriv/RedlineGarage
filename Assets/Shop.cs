using System;

[Serializable]
public class Shop {
    public static readonly string[] Jobs={"Oil service","Battery test","Tires","Brake pads","Suspension","Body repairs","Engine scan","Turbo kit","Supercharger","Engine swap","Gearbox","Coilovers","Weight reduction","ECU tune","Exhaust","Drift conversion","Barn restoration","Night street build","Drift special","Race rescue","Prototype","Collector spec"};
    public static readonly string[] Cars={"Nori Q","Vale 4","Kestrel GT","Mako S","Vanta R","Arc Zero"};
    public static readonly string[] Tools={"Air jack","Two-post lift","Paint booth","Four-post lift","Crane","Dyno","CNC mill","Second bay","Third bay","Service desk"};
    public static readonly int[] Prices={220,580,650,1250,1100,1800,2600,900,3300,480};
    static readonly int[] Needs={0,0,0,0,2,4,0,2,2,18,2,8,8,32,1,10,20,34,10,8,96,64};
    static readonly int[] Fields={0,3,0,0,0,2,3,1,1,1,0,1,2,3,1,1,2,1,1,0,3,2};
    public static readonly string[] Crew={"Jo","Ari","Kai","Mae","Sol","Rio"};
    public static readonly string[] Traits={"Mentor","Speed demon","Turbo specialist","Perfectionist","Fabricator","Former racer"};
    public static readonly string[] Grades={"Common","Common","Skilled","Expert","Master","Legendary"};
    public static readonly int[] Pay={12,18,28,45,75,115};
    public static readonly int[] Hire={0,280,600,1200,2600,4200};
    public static readonly int[] Cost={280,470,720,1200,2300,4500};
    public double cash=320,rating=1;
    public int tools,employees=1,done,fans,wins,parts,owned,selected,paint,logo,seed=107,lastStars,lastPay;
    public int[] xp=new int[24],mods=new int[18],offers={0,2,1,3,5};
    public long clock,rareAt;
    public double[] stamina={100,100,100,100,100,100};
    public int Revenue(int j,int stars)=>(Land(5)?25:0)+(int)((Land(6)&&j>=16?1.2:1)*Quote(j)*(.52+.12*stars)*(1+Math.Min(.5,fans*.0005)));
    public string brand="";
    public bool auto;
    [Serializable] public class Order {
        public int job,worker,quality,duration,slot;
        public long end;
    }
    public Order[] orders=new Order[3];
    public bool Has(int i)=> (tools & (1<<i))!=0;
    public int Bays=>1+(Has(7)?1:0)+(Has(8)?1:0);
    public bool Hired(int w)=> (employees & (1<<w))!=0;
    public int Wages { get {int p=0;for(int w=0;w<6;w++)if(Hired(w))p+=Pay[w];return p;} }
    public int Skill(int w,int f)=>Math.Min(100,35+w*7+(w%4==f?12:0)+xp[w*4+f]);
    public int Field(int j)=>Fields[j];
    public bool Free(int w) {
        foreach(var o in orders)if(o!=null&&o.worker==w)return false;
        return Hired(w);
    }
    public int Empty {get{for(int i=0;i<Bays;i++)if(orders[i]==null)return i;return -1;}}
    public string Missing(int j){
        for(int i=0;i<7;i++)if((Needs[j]&(1<<i))!=0&&!Has(i))return Tools[i];
        return "";
    }
    int Roll(int n){seed=(int)((48271L*seed)%2147483647);return seed%n;}
    public static int Customer(int j,int slot)=>j==3?3:j==5?4:Model(j);
    public void UpgradeSave(){
        if(offers.Length==3)offers=new[]{offers[0],offers[1],offers[2],3,5};
    }
    public static int Model(int j)=>j>=16?5:j>=7?3+j%3:j%3;
    public void Refresh(int i){
        if(offers[i]>=16)rareAt=clock+7200;
        int j=Roll(7);
        if(i==2&&rating>=4&&clock>=rareAt)j=16+Roll(6);
        else if(i>0&&rating>=3&&Roll(100)<(i==2?100:40)+Math.Min(40,fans/10))j=7+Roll(9);
        if(i>=3&&rating<3)j=i==3?3:5;
        if(i==0&&j>=4)j=Roll(4);
        offers[i]=j;
    }
    public int Fee(int j,int q)=>(q==0?0:q==1?15:42)*(j>=16?6:j>=7?3:1);
    public int Quote(int j)=>j>=16?1900+100*(j-16):j>=7?420+30*(j-7):70+j*14;
    public int Target(int j)=>j>=16?76:j>=7?60:18+4*j;
    public int TimeFor(int j,int w){
        double t=(j>=16?140:j>=7?80:14+j*5)*100.0/(65+Skill(w,Field(j))+w*4);
        if(Has(0)&&j<=3)t*=.72;
        if(Has(1))t*=.87;
        if(Has(3))t*=.85;
        if(w==1||w==2&&(j==7||j==8)||w==5&&j>=15)t*=.75;
        if(w==3)t*=1.15;
        t*=1+(100-stamina[w])*.004;
        return Math.Max(6,(int)Math.Ceiling(t));
    }
    public string Block(int j,int w,int q){
        if(Missing(j)!="")return "Needs "+Missing(j);
        if(!Free(w))return "Select a free mechanic";
        if(Empty<0)return "All bays busy";
        if(j>=16&&Skill(w,Field(j))<60)return "Requires skill 60";
        if(q>0&&cash<Fee(j,q))return "Short on cash";
        return "";
    }
    public bool Start(int slot,int w,int q,int bay=-1){
        if(bay>=Bays||bay>=0&&orders[bay]!=null)return false;
        int j=offers[slot];
        if(Block(j,w,q)!="")return false;
        cash-=Fee(j,q);
        int t=TimeFor(j,w);
        orders[bay<0?Empty:bay]=new Order{slot=slot,job=j,worker=w,quality=q,duration=t,end=clock+t};
        Refresh(slot);return true;
    }
    public int Stars(Order o){
        int j=o.job,w=o.worker,f=Field(j);
        int score=Skill(w,f)+o.quality*16+(o.duration<=Target(j)?18:-8)+(w==3?12:w==1?-8:0)+(Has(5)&&f==1?8:0);
        return Math.Max(1,Math.Min(j>=16&&o.duration>Target(j)?2:5,score/18));
    }
    void Finish(Order o){
        int j=o.job,w=o.worker,f=Field(j);
        lastStars=Stars(o);
        rating=Math.Max(1,Math.Min(5,rating+Math.Max(-.25,Math.Min(.35,(lastStars-rating)*.24))));
        lastPay=Revenue(j,lastStars);
        cash+=lastPay; done++; parts+=(w==4?3:1)+(Land(4)?1:0);
        xp[w*4+f]+=w!=0&&!Free(0)?3:2;
    }
    public void Tick(long now){
        // Unity may deserialize a null inline class as a default instance.
        for(int i=0;i<orders.Length;i++)if(orders[i]!=null&&orders[i].duration<=0)orders[i]=null;
        if(clock==0){clock=now;return;}
        if(now<clock)return;
        long stop=Math.Min(now,clock+28800);
        while(true){
            for(int i=0;i<Bays;i++)if(orders[i]!=null&&orders[i].end<=clock){Finish(orders[i]);orders[i]=null;}
            if(auto&&Has(9))for(int w=0;w<6&&Empty>=0;w++)if(Free(w))Start(0,w,cash>=15?1:0);
            if(clock>=stop)break;
            long next=stop;
            foreach(var o in orders)if(o!=null)next=Math.Min(next,o.end);
            for(int w=0;w<6;w++)if(Hired(w))
                stamina[w]=Math.Max(0,Math.Min(100,stamina[w]+(next-clock)*(Free(w)?.32:-.12)));
            cash-=(next-clock)*Wages/3600.0;clock=next;
        }
        foreach(var o in orders)if(o!=null)o.end+=now-stop;
        clock=now;
    }
    public bool Unlock(int i){
        if(Has(i)||cash<Prices[i]||i==8&&!Has(7))return false;
        tools|=1<<i;cash-=Prices[i];return true;
    }
    public bool Recruit(int i){
        if(Hired(i)||cash<Hire[i]||i==5&&wins<1)return false;
        employees|=1<<i;cash-=Hire[i];return true;
    }
    public bool Select(int i){
        if((owned&(1<<i))==0){
            if(cash<BuyPrice(i))return false;
            cash-=BuyPrice(i);owned|=1<<i;
        }
        selected=i;return true;
    }
    public int Resale(int i)=>Cost[i]/2+40*(mods[i*3]+mods[i*3+1]+mods[i*3+2]);
    public bool Sell(int i){
        if((owned&(1<<i))==0)return false;
        cash+=Resale(i);owned&=~(1<<i);
        for(int j=0;j<3;j++)mods[i*3+j]=0;
        if(selected==i){
            selected=0;
            while(owned!=0&&(owned&(1<<selected))==0)selected++;
        }
        return true;
    }
    public int Mod(int i)=>mods[selected*3+i];
    public bool Tune(int i){
        int n=Mod(i)+1;
        if(n>5||parts<n||cash<120*n)return false;
        parts-=n;cash-=120*n;mods[selected*3+i]++;return true;
    }
    public int Prize(bool win){
        int amount=win?450+Math.Min(10,wins)*60:85;
        if(win&&Land(8))amount+=150;
        cash+=amount;fans+=(win?75:8)*(Land(7)?3:2)/2;
        if(win){
            wins++;parts+=4;
            if(offers[1]<7)offers[1]=14;
        }
        return amount;
    }
    public int lots;
    public static readonly string[] Titles={"Body & paint","Tuning & dyno","Machine shop","Used-car dealer","Parts warehouse","Detail center","Restoration barn","Racing HQ","Test track"};
    public static readonly string[] Benefits={"Includes the paint booth","Includes a dyno","Includes the crane and CNC mill","25% off car purchases","One extra part per job","$25 detailing fee per job","20% more for rare commissions","50% more fans per race","$150 bonus for winning a sprint"};
    public static readonly int[] LandCost={950,2300,4350,1250,1700,1450,5100,7200,9600};
    public bool Land(int i)=>(lots&(1<<i))!=0;
    public int BuyPrice(int i)=>Land(3)?Cost[i]*3/4:Cost[i];
    public string Stage=>Land(7)?"Racing headquarters":Bays==3?"Auto complex":Has(5)||Land(2)?"Performance garage":Bays>1||Has(1)?"Neighborhood shop":"Backyard mechanic";
    public bool BuyLot(int i){
        if(i<0||i>=Titles.Length||Land(i)||cash<LandCost[i]||i==7&&Bays<3||i==8&&!Land(7))return false;
        lots|=1<<i;cash-=LandCost[i];
        if(i==0)tools|=4;
        if(i==1)tools|=32;
        if(i==2)tools|=80;
        return true;
    }
}

