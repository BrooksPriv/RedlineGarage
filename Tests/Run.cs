using System;
class Run {
    static void Check(bool b,string name){if(!b)throw new Exception(name);Console.WriteLine("PASS "+name);}
    static Sprint Race(Shop s,int mode){
        Sprint r=new Sprint(s);
        for(int i=0;i<8000&&r.meters<Sprint.Length;i++)
            r.Step(.02f,mode==1||mode==2&&Math.Abs(Sprint.Bend(r.meters+5))>.011f);
        Console.WriteLine("Race "+mode+" "+r.time+"s / "+r.hits+" impacts");return r;
    }
    static void Main(){
        var old=new Shop{offers=new[]{7,14,0}};
        old.UpgradeSave();
        Check(old.offers.Length==5&&old.offers[1]==14&&old.offers[4]==5,"legacy offers");
        var block=new Shop{employees=7,cash=50000};block.Tick(1);
        Check(!block.BuyLot(7)&&!block.BuyLot(8)&&!block.BuyLot(9),"HQ and track gates");
        Check(block.BuyLot(0)&&block.Has(2)&&!block.BuyLot(0),"paint property");
        for(int i=0;i<5;i++){
            int j=block.offers[i];
            Check(block.Start(i,i%3,1)&&block.orders[0].slot==i&&block.orders[0].job==j,"service slot "+i);
            int stars=block.Stars(block.orders[0]);
            block.Tick(block.orders[0].end);
            Check(block.lastStars==stars&&block.done==i+1,"inspection and delivery "+i);
        }
        Check(block.BuyLot(3)&&block.BuyPrice(0)==210,"dealer benefit");
        Check(block.BuyLot(5)&&block.Revenue(0,4)==95,"detailing fee");
        Check(block.Unlock(7)&&block.Unlock(8)&&block.BuyLot(7)&&block.BuyLot(8)&&block.Prize(true)==600,"race property");
        Check(block.Start(0,0,0,2)&&block.orders[2]!=null&&!block.Start(1,1,0,2),"reserve a specific lift");
        Shop s=new Shop();s.Tick(100);
        Check(s.Start(0,0,2)&&!s.Start(1,0,0),"assignment lock");
        s.Tick(160);Check(s.done==1&&s.xp[0]>0&&s.lastStars==5,"job payout and XP");
        s.Tick(120);Check(s.clock==160&&s.done==1,"clock rollback");
        s.offers[2]=9;Check(!s.Start(2,0,0),"swap requires lift and crane");
        s.cash=20000;Check(s.Unlock(1)&&s.Unlock(4)&&s.Start(2,0,2),"engine swap");
        s.Tick(300);Check(s.done==2,"offline completion");
        Check(!s.Unlock(8)&&s.Unlock(7)&&s.Recruit(1)&&s.Unlock(9),"expansion");
        s.auto=true;s.Tick(301);Check(s.Empty==-1,"automatic dispatch");
        s.Tick(100000);int n=s.done;s.Tick(100000);Check(n>500&&n<10000&&s.done==n,"offline cap and no duplicate payouts");
        s.rating=5;s.offers[2]=18;s.Refresh(2);Check(s.offers[2]<16,"rare cooldown");
        s.Tick(107201);s.Refresh(2);Check(s.offers[2]>=16,"rare return");
        var idle=new Shop();idle.Tick(1);idle.Tick(36001);
        Check(Math.Abs(idle.cash-224)<.001,"8 hours of payroll");
        idle.orders[0]=new Shop.Order();idle.Tick(36002);
        Check(idle.done==0&&idle.Empty==0,"empty order after deserialization");
        var live=new Shop();var away=new Shop();
        foreach(var item in new[]{live,away}){
            item.cash=2000;item.Unlock(9);item.auto=true;item.Tick(1);
        }
        for(int t=2;t<=3601;t++)live.Tick(t);
        away.Tick(3601);
        Check(live.done==away.done&&Math.Abs(live.cash-away.cash)<.01&&live.xp[0]==away.xp[0],"online and offline parity");
        Check(away.stamina[0]==0,"worker fatigue");
        var a=Race(s,0);var b=Race(s,1);var c=Race(s,2);
        Check(c.time>30&&c.time<90&&c.Won&&c.time<a.time&&c.time<b.time,"timing beats passive driving");
        Check(s.Select(3)&&s.Tune(0)&&Race(s,2).time<c.time,"car upgrade");
        int basePay=s.Revenue(9,5);s.offers[1]=1;
        s.Prize(true);
        Check(s.Revenue(9,5)>basePay&&s.offers[1]==14&&s.wins==1,"race fame changes shop demand and income");
        Check(s.Sell(3)&&!s.Sell(3)&&s.owned==0&&s.mods[9]==0,"resale prevents double credit");
    }
}
