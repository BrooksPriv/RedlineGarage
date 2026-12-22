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
        current=Array.IndexOf(sites,next);
        return true;
    }
    public void Tick(long now){
        long balance=Active.cash;
        foreach(var shop in sites){
            shop.cash=balance;
            if(!shop.Dyno&&shop.rating>=5)unlocked=true;
            shop.Tick(now);
            if(!shop.Dyno&&shop.rating>=5)unlocked=true;
            balance=shop.cash;
        }
        Active.cash=balance;
    }
}
