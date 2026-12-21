using System;

[Serializable]
public class Shop {
    public const int Owner=0,MaxBays=3,RefreshSeconds=600;
    public static readonly string[] Names={"Owner","Jo","Ari","Kai","Mae","Sol","Mira","Ben","Rio","Lea"};
    public static readonly string[] Uniform={"FF9830","387ECB","D87057","44A595","9773CD","D89533","5289A7","B64F65","45875D","E86B33"};
    public static readonly string[] Grades={"Common","Skilled","Expert","Master"};
    public static readonly string[] Equipment={"Floor jacks","Air jacks","Two-post lift","Four-post lift"};
    public static readonly string[] Difficulty={"Easy","Medium","Hard","Unique"};
    public static readonly string[] Jobs={"Oil service","Battery test","Tire change","Brake pads","Suspension","Panel repair","Alternator","Engine swap","Classic overhaul"};
    // The last two tiers need specialist equipment. The owner can train on simpler work.
    static readonly int[] Tier={0,0,0,1,1,2,0,2,3};
    static readonly int[] Skill={0,0,0,18,25,40,22,52,68};
    static readonly int[] Class={0,0,0,1,1,2,1,2,3};
    static readonly int[] Seconds={14,18,22,42,48,78,36,92,128};
    static readonly int[] Fees={85,105,130,380,480,1100,240,1550,3600};
    static readonly int[] Base={20,12,16,21,29,36,43,54,66,78};
    static readonly int[] Rates={0,8,10,12,16,20,25,32,42,56};
    public int[] levels={1,0,0},offers={0,1,2},xp=new int[10],applicants=new int[3];
    public double cash=160,rating=1;
    public int employees,done,lastPay,seed=137;
    public long clock,refreshAt,rareAt;
    public bool stillWeather,quiet;
    [Serializable] public class Order {
        public int job,worker,slot,duration;
        public long end;
    }
    public Order[] orders=new Order[MaxBays];
    public int Bays=>levels[2]>0?3:levels[1]>0?2:1;
    public int BayCost=>Bays==1?550:2400;
    public int Gear(int bay)=>Math.Min(3,levels[bay]/100);
    public int Layout=>Bays+4*Gear(0)+16*Gear(1)+64*Gear(2);
    static readonly int[] Models={0,1,2,3,4,2,1,4,5};
    public static int Customer(int job)=>Models[job];
    public static int Rank(int job)=>Class[job];
    public static int Pay(int job)=>Fees[job];
    public static int Wage(int w)=>Rates[w];
    public static int Grade(int w)=>w<=3?0:w<=6?1:w<=8?2:3;
    public int Expertise(int w)=>Math.Min(100,Base[w]+xp[w]);
    public bool Hired(int w)=>w>0&&(employees&(1<<w))!=0;
    public int Count{get{int count=0;for(int i=1;i<Names.Length;i++)if(Hired(i))count++;return count;}}
    public int Payroll{get{int n=0;for(int i=1;i<Names.Length;i++)if(Hired(i))n+=Rates[i];return n;}}
    public bool Hiring=>done>=3&&levels[0]>1;
    public int Assignment(int w){
        for(int i=0;i<Bays;i++)if(orders[i]!=null&&orders[i].worker==w)return i;
        return -1;
    }
    public bool Free(int w)=>(w==Owner||Hired(w))&&Assignment(w)<0;
    public int BayFor(int job){
        int best=-1;
        for(int i=0;i<Bays;i++)
            if(orders[i]==null&&Gear(i)>=Tier[job]&&(best<0||levels[i]>levels[best]))best=i;
        return best;
    }
    public bool Eligible(int job,int w)=>w>=0&&w<Names.Length&&Free(w)&&Expertise(w)>=Skill[job]&&BayFor(job)>=0;
    public int TimeFor(int job,int w){
        int b=BayFor(job);
        if(b<0||!Eligible(job,w))return 0;
        double speed=(1+.011*Expertise(w))*(1+.0025*(levels[b]-1)+.23*Gear(b));
        return Math.Max(6,(int)Math.Ceiling(Seconds[job]/speed));
    }
    public int Estimate(int job){
        int slow=-1;
        for(int i=0;i<Names.Length;i++)
            if(Eligible(job,i)&&(slow<0||Expertise(i)<Expertise(slow)))slow=i;
        return slow<0?0:TimeFor(job,slow);
    }
    public string Blocked(int job){
        if(BayFor(job)<0)return "Bay busy";
        for(int w=0;w<Names.Length;w++)if(Free(w))return "Need "+Skill[job]+" expertise";
        return "No free mechanic";
    }
    int Roll(int n){seed=(int)((48271L*seed)%2147483647);return seed%n;}
    void Refill(int slot){
        int max=0;
        for(int i=0;i<Bays;i++)max=Math.Max(max,Gear(i));
        // Always keep a viable job in the first slot, even if a specialist leaves.
        int pick=Roll(3);
        if(slot>0&&rating>=2&&Expertise(0)>=22){
            pick=6;
            if(max>=1&&Expertise(0)>=25)pick=3+Roll(2);
            if(max>=2&&rating>=3&&Expertise(0)>=40&&(slot==2||Roll(3)==0))
                pick=Expertise(0)>=52&&Roll(2)==0?7:5;
            if(slot==2&&max==3&&rating>=4&&clock>=rareAt&&Expertise(0)>=68)pick=8;
        }
        for(int i=0;i<3;i++)if(i!=slot&&offers[i]==pick){
            pick=offers[slot]<3?offers[slot]:0;
            for(int j=0;j<3;j++)if(Array.IndexOf(offers,j)<0){pick=j;break;}
            break;
        }
        offers[slot]=pick;
    }
    public bool Start(int slot,int w){
        if(slot<0||slot>=3)return false;
        int j=offers[slot];
        if(!Eligible(j,w))return false;
        int b=BayFor(j),duration=TimeFor(j,w);
        orders[b]=new Order{slot=slot,job=j,worker=w,duration=duration,end=clock+duration};
        if(j==8)rareAt=clock+1800;
        Refill(slot);
        return true;
    }
    public int Stars(Order o)=>Expertise(o.worker)>=Skill[o.job]+20?5:4;
    void Finish(Order o){
        lastPay=Pay(o.job);cash+=lastPay;done++;
        rating=Math.Min(5,rating+(done<=3?.35:.06)+(Stars(o)==5?.01:0));
        xp[o.worker]+=2+Rank(o.job);
    }
    public int Price(int b,int steps=1){
        if(b<0||b>=Bays||steps<1||steps>10)return -1;
        return steps*(5+levels[b])+steps*(steps-1)/2;
    }
    public bool Upgrade(int b,int steps=1){
        int price=Price(b,steps);
        if(price<0||cash<price)return false;
        cash-=price;levels[b]+=steps;return true;
    }
    public bool Expand(){
        if(Bays>=MaxBays||cash<BayCost)return false;
        int b=Bays;cash-=BayCost;levels[b]=1;return true;
    }
    void Recruiters(){
        Array.Clear(applicants,0,applicants.Length);
        int top=Math.Min(9,3+(int)rating+((int)rating>=4?1:0));
        for(int k=0;k<3;k++){
            int best=0,bestScore=-1;
            for(int w=1;w<Names.Length;w++){
                if(Hired(w)||Array.IndexOf(applicants,w)>=0)continue;
                int score=Roll(100)+(w<=top?120:0)+(int)((rating-1)*w*4);
                if(score>bestScore){best=w;bestScore=score;}
            }
            applicants[k]=best;
        }
        refreshAt=clock+RefreshSeconds;
    }
    public bool CanHire(int w)=>Hiring&&w>0&&w<Names.Length&&!Hired(w)&&Count<6&&
        Array.IndexOf(applicants,w)>=0&&cash>=Payroll+Rates[w];
    public bool Hire(int w){
        if(!CanHire(w))return false;
        employees|=1<<w;
        // Replace only the filled vacancy. An hour's payroll must be affordable.
        int slot=Array.IndexOf(applicants,w);
        for(int i=1;i<Names.Length;i++)if(!Hired(i)&&Array.IndexOf(applicants,i)<0){applicants[slot]=i;break;}
        return true;
    }
    public bool Fire(int w){
        if(w<=0||w>=Names.Length||!Hired(w))return false;
        int b=Assignment(w);
        if(b>=0)orders[b]=null;
        employees&=~(1<<w);return true;
    }
    public void NormalizeOrders(){
        // Unity serializes null inline orders as zero-filled instances.
        for(int b=0;b<orders.Length;b++)if(orders[b]!=null&&orders[b].duration<=0)orders[b]=null;
    }
    public void Tick(long now){
        NormalizeOrders();
        if(clock==0)clock=now;
        if(now<clock)return;
        cash-=(now-clock)*Payroll/3600.0;clock=now;
        for(int i=0;i<Bays;i++)if(orders[i]!=null&&orders[i].end<=clock){
            Finish(orders[i]);orders[i]=null;
        }
        if(Hiring&&clock>=refreshAt)Recruiters();
    }
}
