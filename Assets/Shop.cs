using System;

[Serializable]
public class Shop {
    public const int Owner=0,MaxBays=20,RefreshSeconds=600;
    public static readonly string[] Names={"Owner","Jo","Ari","Kai","Mae","Sol","Mira","Ben","Rio","Lea",
        "Drew","Tess","Sam","Anya","Finn","Lina","Omar","Ash","Zoe","Eli","Dev"};
    public static int Portrait(int w)=>w==0?0:1+(w-1)%9;
    public int CrewLimit=>Math.Max(6,Bays);
    public static readonly string[] Uniform={"FF9830","387ECB","D87057","44A595","9773CD","D89533","5289A7","B64F65","45875D","E86B33"};
    public static readonly string[] Grades={"Common","Skilled","Expert","Master"};
    public static readonly string[] Equipment={"Floor jacks","Air jacks","Two-post lift","Four-post lift"};
    public static readonly string[] Difficulty={"Easy","Medium","Hard","Unique"};
    public static readonly string[] Jobs={"Oil service","Battery test","Tire change","Brake pads","Suspension","Panel repair","Alternator","Engine swap","Gold overhaul","Bodywork","Gold finish"};
    // Each difficulty includes work compatible with entry-level equipment.
    static readonly int[] Tier={0,0,0,1,1,2,0,2,3,0,0};
    static readonly int[] Skill={0,0,0,18,25,40,22,52,68,40,68};
    static readonly int[] Class={0,0,0,1,1,2,1,2,3,2,3};
    static readonly int[] Seconds={14,18,22,42,48,78,36,92,128,74,117};
    static readonly int[] Fees={85,105,130,380,480,1100,240,1550,3600,890,2900};
    static readonly int[] Base={20,12,16,21,29,36,43,54,66,78};
    static readonly int[] Rates={0,8,10,12,16,20,25,32,42,56};
    public int[] levels={1,0,0},offers={0,-1,-1},xp=new int[Names.Length],applicants=new int[3];
    public long cash=160,earned,wageRemainder;
    public double rating=1;
    public int location,order;
    public bool Dyno=>location>=6;
    public string Name=>Company.Places[location];
    static readonly string[] Tests={"Baseline power test","Sensor sweep","Torque check","ECU tuning","Turbo calibration","Performance tuning","Fuel-map adjustment","Boost mapping","Prototype calibration","Power curve tuning","Prototype sweep"};
    static readonly string[] Rigs={"Inertia rollers","Load cell dyno","Twin drum AWD","Active hub lab"};
    public string Job(int j)=>Dyno?Tests[j]:Jobs[j];
    public string GearName(int g)=>Dyno?Rigs[g]:Equipment[g];
    public decimal Multiplier=>order==0?1m:order==1?1.5m:order==2?2m:order==3?2.75m:order==4?3.75m:5m+.75m*(order-5);
    public int Fee(int j)=>Fees[j]*(1+order*3)*(Dyno?2:1);
    public int PersonalFee(int j)=>Fee(j)+(Fee(j)+5)/10;
    public int employees,done,lastPay,seed=137;
    // Absolute times and durations use deciseconds, including across suspend.
    public long clock,refreshAt,managerAt,dispatchAt,nextArrival,lane;
    public int version=6,tutorial=9,pending,manager,candidate,quality=1,serial;
    public int[] learned=new int[Names.Length],styles=new int[3],tickets=new int[3];
    public long[] parked=new long[3];
    public bool automatic;
    public string failure;
    public int successes,failures;
    public const int ManagerPeriod=18000;
    public bool Managers=>managerAt>0;
    public int ManagerRate(int grade)=>30+10*grade;
    public int Learning(int w)=>w==0?0:Math.Max(0,5-learned[w]);
    public int[] leads=new int[3],raises=new int[Names.Length],reviewed=new int[Names.Length];
    public int construction=-1;
    public long builtAt;
    public bool incomeReady;
    public void Migrate(){
        Legacy();
        if(version<6){
            version=6;construction=-1;
            raises=new int[Names.Length];reviewed=new int[Names.Length];leads=new int[3];
            if(candidate>0)leads[0]=candidate;
            for(int i=1;i<10;i++)reviewed[i]=Expertise(i)/10;
        }
        Resize();
    }
    void Resize(){
        Array.Resize(ref xp,Names.Length);Array.Resize(ref learned,Names.Length);
        Array.Resize(ref reviewed,Names.Length);Array.Resize(ref raises,Names.Length);
        Array.Resize(ref orders,MaxBays);
        Array.Resize(ref levels,MaxBays);
        int old=offers.Length;
        Array.Resize(ref offers,Capacity);
        for(int i=old;i<offers.Length;i++)offers[i]=-1;
        Array.Resize(ref parked,Capacity);Array.Resize(ref styles,Capacity);Array.Resize(ref tickets,Capacity);
    }
    void Legacy(){
        if(version>=5)return;
        if(version==4){
            version=5;
            if(tutorial==7||tutorial==8)tutorial=0;
            return;
        }
        version=5;tutorial=0;clock*=10;refreshAt*=10;quality=1;
        learned=new int[Names.Length];styles=new int[3];tickets=new int[3];parked=new long[3];
        for(int w=1;w<10;w++)if(Hired(w))learned[w]=5;
        NormalizeOrders();
        foreach(var o in orders)if(o!=null){o.duration*=10;o.end*=10;o.begin=o.end-o.duration;}
        successes=done;
    }
    public bool quiet;
    [Serializable] public class Order {
        public int job,worker,slot,duration;
        public long begin,end,exit;
        public int style,risk;
        public bool failed,canceled,manual;
        public int stage,taps,misses;
        public long retry;
        public int Stages=>Math.Min(3,1+Rank(job));
        public bool NeedsInput=>manual&&stage<Stages;
        public float Progress=>(stage+taps/5f)/Stages;
    }
    public Order Manual{
        get{foreach(var o in orders)if(o!=null&&o.NeedsInput)return o;return null;}
    }
    public bool Repair(bool correct,bool bolt=false){
        var o=Manual;
        if(o==null||clock<o.begin||clock<o.retry)return false;
        if(!correct){o.misses++;o.retry=clock+6;return false;}
        if(bolt&&++o.taps<5){o.retry=clock+7;return true;}
        o.taps=0;o.stage++;o.retry=clock+4;
        if(!o.NeedsInput){o.end=clock;Tick(clock);}
        return true;
    }
    public Order[] orders=new Order[MaxBays];
    public int Bays{get{int b=0;while(b<levels.Length&&levels[b]>0)b++;return b;}}
    public static int Spaces(int bays)=>bays<=2?3:bays<=4?6:bays<=8?10:bays<=12?16:24;
    public int Capacity=>Spaces(Bays);
    public static float Stall(int i)=>i<3?-7.7f+i*2.65f:(i-2.5f)*6.6f;
    public int Travel(int slot,int b)=>26+(int)Math.Ceiling(Math.Abs(Stall(slot)-6.6*b)*1.2);
    public bool Ready(int b)=>b>=0&&b<Bays&&orders[b]==null&&(construction!=b||clock>=builtAt);
    public bool Building=>clock<builtAt;
    public int BayCost=>(int)Math.Ceiling((Bays==1?550:2400*(decimal)Math.Pow(1.6,Bays-2))*Multiplier);
    public int Gear(int bay)=>Math.Min(3,levels[bay]/100);
    public long Layout{
        get{long n=((location+1)*32+Bays)*2+(Building?1:0);for(int i=0;i<MaxBays;i++)n=n*4+(i<Bays?Gear(i):0);return n;}
    }
    public static int Customer(int job,int style){
        int d=Rank(job);
        return d==0?style%2:d==1?3:d==2?2+2*(style%2):4+style%2;
    }
    public static int Rank(int job)=>Class[job];
    public static int Pay(int job)=>Fees[job];
    public int Wage(int w)=>Rates[Portrait(w)]+raises[w]*100;
    public bool RaiseDue(int w)=>Hired(w)&&reviewed[w]>0&&Expertise(w)/10>reviewed[w];
    public int Request{
        get{for(int w=1;w<Names.Length;w++)if(RaiseDue(w)&&Assignment(w)<0)return w;return 0;}
    }
    public bool Answer(int w,bool accept){
        if(!RaiseDue(w)||Assignment(w)>=0)return false;
        reviewed[w]=Expertise(w)/10;
        if(accept)raises[w]++;
        else employees&=~(1<<w);
        return true;
    }
    public static int Grade(int w)=>Portrait(w)<=3?0:Portrait(w)<=6?1:Portrait(w)<=8?2:3;
    public int Expertise(int w)=>Math.Min(100,Base[Portrait(w)]+xp[w]);
    public bool Hired(int w)=>w>0&&(employees&(1<<w))!=0;
    public int Count{get{int count=0;for(int i=1;i<Names.Length;i++)if(Hired(i))count++;return count;}}
    public int Payroll{get{int n=manager>0?ManagerRate(manager):0;for(int i=1;i<Names.Length;i++)if(Hired(i))n+=Wage(i);return n;}}
    public bool Hiring=>Managers||location>0||successes>=3&&levels[0]>1;
    public int Assignment(int w){
        for(int i=0;i<Bays;i++)if(orders[i]!=null&&!orders[i].canceled&&orders[i].worker==w)return i;
        return -1;
    }
    public bool Free(int w)=>(w==Owner||Hired(w)&&!RaiseDue(w))&&Assignment(w)<0;
    public int BayFor(int job){
        int best=-1;
        for(int i=0;i<Bays;i++)
            if(Ready(i)&&Gear(i)>=Tier[job]&&(best<0||levels[i]>levels[best]))best=i;
        return best;
    }
    public bool Eligible(int job,int w)=>job>=0&&w>=0&&w<Names.Length&&Free(w)&&BayFor(job)>=0;
    public int TimeFor(int job,int w){
        if(!Eligible(job,w))return 0;
        if(w==Owner)return 50+30*Rank(job);
        int raw=(int)Math.Ceiling(10*Seconds[job]/(1+.011*Expertise(w)));
        return Math.Max(60,raw-levels[BayFor(job)]+1)+(Learning(w)>0?100:0);
    }
    static readonly int[] Target={1,2,4,6},Loss={2,5,10,15};
    public bool Warning(int job,int w)=>w!=Owner&&Expertise(w)<Skill[job];
    public int Risk(int j,int w){
        if(w==Owner)return 0;
        int gap=Skill[j]-Expertise(w);
        return Math.Max(1,Target[Rank(j)]+Math.Max(0,(gap+4)/5)+
            (Learning(w)>0?1:0)-(Gear(BayFor(j))-Tier[j])/2-manager/3-Math.Max(0,-gap/40));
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
    static readonly int[,] Weights={{80,20,0,0},{75,24,1,0},{60,35,5,0},{40,50,10,0},{20,50,20,10}};
    public double Interval=>Math.Max(1,Math.Min(15,15-3.5*(rating-1)));
    public int Draw(){
        int roll=Roll(100),row=Math.Min(4,Math.Max(0,(int)rating-1)),rank=0;
        while(roll>=Weights[row,rank]){roll-=Weights[row,rank];rank++;}
        int gear=0;
        for(int b=0;b<Bays;b++)gear=Math.Max(gear,Gear(b));
        if(rank==0)return Roll(3);
        if(rank==1)return gear>=1?3+Roll(2):6;
        if(rank==2)return gear>=2?5+2*Roll(2):9;
        return gear==3?8:10;
    }
    public bool Waiting(int i)=>offers[i]>=0&&clock>=parked[i];
    public int WaitingCount{get{int n=0;for(int i=0;i<Capacity;i++)if(Waiting(i))n++;return n;}}
    public bool Start(int slot,int w){
        if(slot<0||slot>=Capacity||!Waiting(slot))return false;
        int j=offers[slot];
        if(!Eligible(j,w))return false;
        if(tutorial!=0&&tutorial!=6){
            bool guided=(tutorial==3||tutorial==11)&&slot==0&&w==Owner;
            if(!guided)return false;
        }
        int b=BayFor(j),duration=TimeFor(j,w),risk=Risk(j,w);
        long begin=Reserve(Travel(slot,b));
        orders[b]=new Order{slot=slot,style=styles[slot],job=j,worker=w,duration=duration,
            begin=begin,end=begin+duration,manual=w==Owner,risk=risk,failed=w!=Owner&&Roll(100)<risk};
        offers[slot]=-1;parked[slot]=begin;
        if(tutorial==3||tutorial==11)tutorial=4;
        return true;
    }
    // Reserve the entire single lane before moving. Cars always wait at a safe endpoint.
    long Reserve(int ticks){lane=Math.Max(clock,lane)+ticks;return lane;}
    public int Stars(Order o)=>o.failed?2:5;
    void Finish(Order o){
        int rank=Rank(o.job);
        lastPay=o.manual?PersonalFee(o.job):Fee(o.job)/(o.failed?4:1);done++;earned+=lastPay;
        if(o.failed){
            failures++;
            failure=Job(o.job)+(Warning(o.job,o.worker)?" • Skill gap":" • Failed inspection")+" • "+o.risk+"% risk";
        }else successes++;
        if(tutorial==4){pending=lastPay;tutorial=5;}
        else cash+=lastPay;
        rating=Math.Round(Math.Min(5,Math.Max(1,rating+(o.failed?-.01*Loss[rank]:rank==0?0:location==0?.5:.1))),2);
        if(o.worker>0)reviewed[o.worker]=Math.Max(reviewed[o.worker],Expertise(o.worker)/10);
        xp[o.worker]+=o.failed?1:2+rank;
        learned[o.worker]++;
    }
    public void Collect(){
        if(tutorial!=5)return;
        cash+=pending;pending=0;tutorial=7;
    }
    public long Price(int b,int steps=1){
        if(b<0||b>=Bays||Building&&b==construction||steps<1||steps>10||levels[b]+steps>400)return -1;
        long sum=0;
        for(int l=levels[b];l<levels[b]+steps;l++)
            sum+=(long)Math.Ceiling(6m*(decimal)Math.Pow(1.08,l-1)*Multiplier);
        return sum;
    }
    public bool Upgrade(int b,int steps=1){
        long price=Price(b,steps);
        if(price<0||cash<price)return false;
        cash-=price;levels[b]+=steps;if(b==0&&tutorial==6)tutorial=0;return true;
    }
    public bool Expand(){
        if(Building||Bays>=MaxBays||cash<BayCost)return false;
        int b=Bays;cash-=BayCost;
        Array.Resize(ref levels,MaxBays);levels[b]=1;Resize();
        construction=b;builtAt=clock+24;return true;
    }
    void Recruiters(){
        Array.Clear(applicants,0,applicants.Length);
        int top=Math.Min(9,3+(int)rating+((int)rating>=4?1:0));
        for(int k=0;k<3;k++){
            int best=0,bestScore=-1;
            for(int w=1;w<Names.Length;w++){
                if(w>9&&CrewLimit==6||Hired(w)||Array.IndexOf(applicants,w)>=0)continue;
                int skill=Portrait(w);
                int score=Roll(100)+(skill<=top?120:0)+(int)((rating-1)*skill*4);
                if(score>bestScore){best=w;bestScore=score;}
            }
            applicants[k]=best;
        }
        refreshAt=clock+10*RefreshSeconds;
    }
    public bool CanHire(int w)=>Hiring&&w>0&&w<Names.Length&&!Hired(w)&&Count<CrewLimit&&
        Array.IndexOf(applicants,w)>=0&&cash>=Payroll+Wage(w);
    public bool Hire(int w){
        if(!CanHire(w))return false;
        employees|=1<<w;reviewed[w]=Expertise(w)/10;
        applicants[Array.IndexOf(applicants,w)]=0;
        return true;
    }
    public bool Fire(int w){
        if(w<=0||w>=Names.Length||!Hired(w))return false;
        int b=Assignment(w);
        if(b>=0){orders[b].canceled=true;orders[b].end=Math.Max(clock,orders[b].begin);}
        employees&=~(1<<w);return true;
    }
    public void NormalizeOrders(){
        // Unity serializes null inline orders as zero-filled instances.
        for(int b=0;b<orders.Length;b++)if(orders[b]!=null&&orders[b].duration<=0)orders[b]=null;
    }
    public void UnlockManagers(){
        if(Managers)return;
        int start=Math.Max(1,Math.Min(3,(int)rating-1));
        for(int k=0;k<3;k++)leads[k]=start+k;
        managerAt=clock+ManagerPeriod;
    }
    public bool CanManage(int k)=>manager==0&&Managers&&k>=0&&k<3&&leads[k]>0&&cash>=Payroll+ManagerRate(leads[k]);
    public void HireManager(int k=0){
        if(!CanManage(k))return;
        manager=leads[k];leads[k]=0;automatic=false;
    }
    void Recruitment(){
        if(Hiring&&clock>=refreshAt)Recruiters();
        if(location==0&&rating>=2)UnlockManagers();
        if(Managers&&clock>=managerAt){
            int vacancy=Array.IndexOf(leads,0);
            if(vacancy>=0&&manager==0)leads[vacancy]=Math.Max(1,Math.Min(5,(int)rating-1+Roll(2)));
            managerAt+=((clock-managerAt)/ManagerPeriod+1)*ManagerPeriod;
        }
    }
    // Move the service timeline forward without fabricating work during downtime.
    public void PauseWork(long now){
        long gap=now-clock;if(gap<=0)return;
        foreach(var o in orders)if(o!=null){
            o.begin+=gap;o.end+=gap;if(o.exit>0)o.exit+=gap;if(o.retry>0)o.retry+=gap;
        }
        for(int i=0;i<parked.Length;i++)if(parked[i]>0)parked[i]+=gap;
        lane+=gap;nextArrival+=gap;dispatchAt+=gap;
        clock=now;Recruitment();
    }
    public void PayrollFor(long elapsed){
        long due=elapsed*Payroll+wageRemainder;
        cash-=due/36000;wageRemainder=due%36000;
    }
    void Dispatch(){
        dispatchAt=clock+60-10*manager;
        int best=-1,slot=-1,score=int.MinValue;
        for(int i=0;i<Capacity;i++)if(Waiting(i)){
            int j=offers[i];
            for(int w=1;w<Names.Length;w++){
                if(!Eligible(j,w)||Warning(j,w)||Risk(j,w)>Target[Rank(j)]+1)continue;
                int priority=Fee(j)*manager-TimeFor(j,w);
                if(priority>score){best=w;slot=i;score=priority;}
            }
        }
        if(slot>=0)Start(slot,best);
    }
    public void Tick(long now){
        if(levels.Length!=MaxBays||offers.Length!=Capacity)Resize();
        NormalizeOrders();
        rating=Math.Max(1,Math.Min(5,rating));
        if(clock==0){clock=now;nextArrival=now+(long)Math.Ceiling(10*Interval);}
        if(now<clock)return;
        PayrollFor(now-clock);clock=now;
        for(int i=0;i<Bays;i++){
            var o=orders[i];
            if(o==null||o.NeedsInput||o.end>clock)continue;
            if(o.exit==0){
                if(!o.canceled){
                    Finish(o);
                    nextArrival=Math.Min(nextArrival,clock+(long)Math.Ceiling(10*Interval));
                }
                o.exit=Reserve(62+4*i);
            }
            if(clock>=o.exit)orders[i]=null;
        }
        Recruitment();
        if(clock>=nextArrival){
            int i=0;while(i<Capacity&&(offers[i]>=0||parked[i]>clock))i++;
            if(i<Capacity){
                offers[i]=Draw();styles[i]=Roll(30);tickets[i]=++serial;
                parked[i]=Reserve(51);
                nextArrival=clock+(long)Math.Ceiling(10*Interval);
            }
        }
        if(manager>0&&automatic&&clock>=dispatchAt)Dispatch();
    }
}
