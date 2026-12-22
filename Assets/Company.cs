using System;

[Serializable]
public class Company {
    public const long Reward=100000000000L;
    public static readonly string[] Places={"Redline Garage","Harbor Auto","Canyon Auto","Summit Auto","Bayside Auto","Metro Auto","Pier Dyno","Mesa Dyno","Peak Dyno","Metro Dyno","Racing Company"};
    public Shop[] sites;
    public int current,music=2,effects=4,selected;
    public bool redeemed,unlocked,haptics=true,managerTip,mapTip,hireTip,assignTip;
    public Shop Active=>sites[current];
    public Company(Shop home){sites=new[]{home};}
    public Shop Find(int id)=>Array.Find(sites,x=>x.location==id);
    public bool managerAccess;
    public int managerLesson;
    public long away,counted,gross,wages;
    public int completed;
    public double delta;
    public bool pendingReport;
    public const long Limit=72000;
    public void Resume(long now){
        foreach(var shop in sites){shop.Migrate();shop.NormalizeOrders();}
        if(Active.clock==0){Tick(now);return;}
        long gap=now-Active.clock;
        if(gap<=0)return;
        long total=0,payroll=0;
        int jobs=0;
        double stars=0;
        foreach(var shop in sites){
            long span=Math.Min(Limit,Math.Max(0,now-shop.clock));
            long balance=shop.cash,old=shop.earned;
            int previous=shop.done;
            double rating=shop.rating;
            if(shop.manager>0&&shop.automatic){
                long end=shop.clock+span;
                // The same event boundaries as live service, including shared driveway reservations.
                while(shop.clock<end){
                    long next=end;
                    void Due(long at){if(at>shop.clock&&at<next)next=at;}
                    Due(shop.nextArrival);Due(shop.dispatchAt);Due(shop.builtAt);
                    foreach(var at in shop.parked)Due(at);
                    foreach(var job in shop.orders)if(job!=null&&!job.NeedsInput)Due(job.exit>0?job.exit:job.end);
                    if(shop.dispatchAt<=shop.clock)next=shop.clock+1;
                    shop.Tick(next);
                }
            }else shop.PayrollFor(span);
            shop.PauseWork(now);
            long amount=shop.earned-old;
            total+=amount;payroll+=amount-(shop.cash-balance);
            shop.cash=balance;jobs+=shop.done-previous;stars+=shop.rating-rating;
            if(amount>0&&shop!=Active)shop.incomeReady=true;
        }
        if(total!=0||payroll!=0||pendingReport||gap>=600&&Array.Exists(sites,x=>x.Payroll>0)){
            away+=gap;counted+=Math.Min(gap,Limit);gross+=total;wages+=payroll;completed+=jobs;delta+=stars;
            pendingReport=true;
        }
        Unlock();
    }
    public void Claim(){
        if(!pendingReport)return;
        Active.cash+=gross-wages;
        away=counted=gross=wages=0;completed=0;delta=0;pendingReport=false;
    }
    void Unlock(){
        if(sites[0].Managers&&!managerAccess){
            managerAccess=true;
            if(sites[0].manager==0)managerLesson=1;
        }
        if(managerAccess)foreach(var shop in sites)shop.UnlockManagers();
        if(sites[0].rating>=5)unlocked=true;
    }
    public static string Money(long value,bool exact=false){
        decimal v=Math.Abs((decimal)value);
        int power=0;
        while(!exact&&v>=1000&&power<4){v/=1000;power++;}
        if(power>0&&power<4&&Math.Round(v,1)>=1000){v=1;power++;}
        return (value<0?"-$":"$")+v.ToString(power==0?"N0":"0.#",System.Globalization.CultureInfo.InvariantCulture)+(power==0?"":"KMBT"[power-1].ToString());
    }
    public bool Redeem(string input){
        if(redeemed||!string.Equals(input?.Trim(),"Brooks",StringComparison.OrdinalIgnoreCase))return false;
        Active.cash=checked(Active.cash+Reward);redeemed=true;
        return true;
    }
    public long Price(int id){
        if(id==10)return 1000000;
        long price=id>=6?500000:250000;
        foreach(var other in sites)if(other.location!=0&&other.Dyno==(id>=6))price*=3;
        return price;
    }
    public bool Visit(int id,long quote){
        if(!unlocked||id<0||id>=10||Active.Manual!=null)return false;
        var next=Find(id);
        var here=Active;
        if(next==null){
            var cost=Price(id);
            if(cost!=quote||here.cash<cost)return false;
            here.cash-=cost;
            next=new Shop{location=id,order=sites.Length,tutorial=0,seed=137+id*7919,quality=here.quality};
            next.Tick(here.clock);
            Array.Resize(ref sites,sites.Length+1);sites[sites.Length-1]=next;
        }
        next.cash=here.cash;next.quality=here.quality;next.quiet=here.quiet;
        current=Array.IndexOf(sites,next);next.incomeReady=false;Unlock();
        return true;
    }
    public void Tick(long now){
        long balance=Active.cash;
        foreach(var shop in sites){
            shop.cash=balance;
            if(!shop.Dyno&&shop.rating>=5)unlocked=true;
            long previous=shop.earned;shop.Tick(now);
            if(shop!=Active&&shop.earned>previous)shop.incomeReady=true;
            if(!shop.Dyno&&shop.rating>=5)unlocked=true;
            balance=shop.cash;
        }
        Active.cash=balance;Unlock();
    }
}
