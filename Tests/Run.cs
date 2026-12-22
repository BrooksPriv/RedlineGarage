using System;
class Run {
    static int count;
    static void Check(bool ok,string label){
        if(!ok)throw new Exception(label);
        count++;
    }
    static Shop Ready(){
        var s=new Shop{tutorial=0,cash=500000};
        s.Tick(100);return s;
    }
    static void Service(Shop s,int j,int worker=0,bool fail=false){
        s.offers[0]=j;s.parked[0]=0;
        Check(s.Start(0,worker),"dispatch "+j);
        var o=s.orders[0];o.failed=fail;
        s.Tick(o.end);
        while(o.NeedsInput){s.Repair(true);s.Tick(s.clock+5);}
        s.Tick(o.exit);
    }
    static void Main(){
        var s=new Shop();s.Tick(100);
        Check(s.Count==0&&!s.Hired(0)&&s.Free(0)&&s.Payroll==0&&!s.Fire(0),"unpaid owner");
        Check(s.Bays==1&&s.Gear(0)==0&&!s.Hiring&&!s.Hire(1),"starting shop");
        s.tutorial=3;
        Check(s.Start(0,0)&&s.tutorial==4&&!s.Start(0,0),"first repair");
        s.Tick(s.orders[0].end);
        Check(s.pending==0&&s.Manual!=null&&s.done==0,"manual cannot time out");
        Check(!s.Repair(false)&&!s.Repair(true),"retry delay");
        for(int bolt=0;bolt<5;bolt++){s.Tick(s.clock+10);s.Repair(true,true);}
        Check(s.pending==94&&s.cash==160&&s.tutorial==5,"payment held");
        s.Collect();s.Collect();Check(s.cash==254&&s.tutorial==7&&s.Upgrade(0),"collect once");
        s.tutorial=0;s.Tick(s.orders[0].exit);
        Service(s,1);Service(s,2);
        Check(s.rating==1&&s.Hiring&&s.Count==0,"easy and hiring");
        int w=s.applicants[0];
        s.cash=0;Check(!s.Hire(w),"affordability");s.cash=500000;
        Check(s.Hire(w)&&s.applicants[0]==0,"no replacement");
        var before=s.cash;
        s.Tick(s.clock+10);Check(s.applicants[0]==0,"refresh delay");
        s.Tick(s.clock+35990);Check(s.applicants[0]!=0&&Math.Abs(before-s.cash-s.Payroll)<.001,"payroll");
        for(int k=0;k<=5;k++){
            int eta=s.TimeFor(1,w),learned=s.learned[w];
            s.learned[w]=5;Check(eta-s.TimeFor(1,w)==(k<5?100:0),"learning ETA");
            s.learned[w]=learned;Service(s,1,w);
        }
        Check(s.Start(1,w)&&s.Fire(w)&&s.Assignment(w)<0,"cancel and fire");
        s=Ready();
        for(int k=0;k<40;k++){
            Service(s,6);Check(s.rating==Math.Round(1+.1*(k+1),2),"rating steps");
        }
        Service(s,6);Check(s.rating==5,"rating ceiling");
        for(int i=0;i<4;i++){
            int j=new[]{1,6,9,10}[i];
            s.rating=3;s.employees=2;int old=s.xp[1];
            Service(s,j,1,true);
            Check(s.rating==new[]{2.98,2.95,2.9,2.85}[i]&&s.xp[1]>old&&s.lastPay<Shop.Pay(j)&&s.failure!=null,"failure");
        }
        s.rating=1;Service(s,10,1,true);Check(s.rating==1,"floor");
        int[,] odds={{80,20,0,0},{75,24,1,0},{60,35,5,0},{40,50,10,0},{20,50,20,10}};
        for(int r=1;r<=5;r++){
            s=new Shop{rating=r,tutorial=0};s.Tick(100);
            int interval=150-(r-1)*35;
            Check(s.Interval*10==interval,"interval");
            s.Tick(99+interval);Check(s.serial==0,"early");
            s.Tick(100+interval);Check(s.serial==1,"due");
            s.Tick(100+interval*2);Check(s.serial==2,"second arrival");
            s.Tick(10000);Check(s.WaitingCount==3&&s.serial==2,"capacity");
            var results=new int[4];
            for(int k=0;k<200000;k++){
                s.levels[0]=Math.Max(1,(k%4)*100);
                int j=s.Draw();Check(s.BayFor(j)>=0,"equipment");results[Shop.Rank(j)]++;
            }
            for(int j=0;j<4;j++){
                int target=odds[r-1,j];
                Check(target==0?results[j]==0:Math.Abs(results[j]/2000.0-target)<.45,"odds");
            }
            Console.WriteLine(r+" stars "+string.Join(", ",results));
        }
        s=Ready();s.rating=3;s.Tick(105);
        long at=s.managerAt;
        s.Tick(at-1);Check(s.candidate==0&&at==18105,"manager wait");
        s.Tick(at);Check(s.candidate>=2,"candidate");s.candidate=0;
        s.Tick(at+17999);Check(s.candidate==0,"reject wait");
        s.Tick(at+18000);s.HireManager();
        Check(s.manager>0&&s.candidate==0&&s.automatic,"manager hired");
        s.employees=2;s.automatic=false;s.Tick(s.clock+1);Check(s.Free(0),"manual mode");
        s.offers=new[]{10,10,10};s.automatic=true;s.Tick(s.clock+1);
        Check(s.Free(1),"no risky dispatch");
        s.offers[0]=1;s.Tick(s.clock+60);Check(!s.Free(1)&&s.Free(0),"auto dispatch");
        s=Ready();
        s.cash=10000000000000000L;s.employees=2;long price=0;
        for(int l=1;l<400;l++){
            int eta=s.TimeFor(10,1);
            long next=s.Price(0);Check(next>=price,"price curve");price=next;
            Check(s.Upgrade(0)&&eta-s.TimeFor(10,1)==1,"0.1 second");
            Check(s.Gear(0)==Math.Min(3,(l+1)/100)&&s.TimeFor(0,1)>=60,"safe floor and gear");
        }
        var c=new Company(Ready());
        long initial=c.Active.cash;
        Check(!c.Redeem("not it")&&c.Redeem(" bRoOkS  ")&&!c.Redeem("BROOKS")&&c.Active.cash==initial+100000000000L,"single reward");
        Check(!c.Visit(5,250000),"locked");
        c.Active.rating=5;c.Tick(120);
        Check(c.unlocked&&!c.Visit(10,1000000),"racing locked");
        var home=c.Active;
        long[] expected={250000,500000,750000,1500000,2250000,6750000,4500000,20250000,13500000};
        int[] ids={4,7,2,9,3,5,8,1,6};
        decimal[] multipliers={1.50m,2m,2.75m,3.75m,5m,5.75m,6.5m,7.25m,8m};
        for(int k=0;k<9;k++){
            long balance=c.Active.cash;
            int id=ids[k];
            Check(c.Price(id)==expected[k]&&!c.Visit(id,1)&&c.Visit(id,expected[k]),"price by type");
            Check(c.Active.Multiplier==multipliers[k]&&c.Active.Price(0)==(long)Math.Ceiling(6m*multipliers[k]),"scaling");
            Check(c.Active.cash==balance-expected[k]&&c.Active.levels[0]==1&&c.Active.employees==0,"independent property");
            Check(c.Active.Dyno==(id>=6)&&c.Active.Job(0)==(id>=6?"Baseline power test":"Oil service"),"job catalog");
            c.Active.Upgrade(0);c.Active.employees=2;c.Active.Start(0,1);
        }
        Check(c.Visit(0,0)&&home==c.Active&&home.levels[0]==1&&home.Count==0,"return home");
        c.Tick(1000);
        Check(c.Find(4).earned>0&&home.earned==0&&c.Find(7).earned>c.Find(4).earned,"background income");
        var site=new SitePlan();
        Check(!site.Place(30,-13,1,1)&&!site.Place(5,31,1,1)&&!site.Place(4,-6,1,1),"reserves");
        Check(site.Place(26,2,4,4)&&!site.Place(29,2,1,1),"structure overlap");
        Console.WriteLine(count+" checks passed");
    }
}
