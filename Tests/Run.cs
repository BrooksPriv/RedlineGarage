using System;
class Run {
    static int count;
    static void Check(bool b,string label){
        if(!b)throw new Exception(label);
        Console.WriteLine("PASS "+label);count++;
    }
    static void Main(){
        var s=new Shop();s.Tick(100);
        Check(s.Count==0&&!s.Hired(0)&&s.Free(0)&&s.Payroll==0&&!s.Fire(0),"unpaid owner");
        Check(s.Bays==1&&s.Gear(0)==0&&!s.Hiring&&!s.Hire(1),"one bay and hiring locked");
        for(int i=0;i<3;i++){
            int j=s.offers[i],t=s.Estimate(j),xp=s.Expertise(0);
            double cash=s.cash;
            Check(Shop.Rank(j)==0&&s.Start(i,0)&&s.orders[0].duration==t,"starting job "+i);
            Check(!s.Start(0,0)&&s.Estimate(j)==0,"occupied");
            s.Tick(s.clock+t);
            Check(s.Expertise(0)>xp&&s.cash==cash+Shop.Pay(j),"payout and experience");
        }
        Check(s.rating>=2&&!s.Hiring,"rating before hiring");
        Check(s.Upgrade(0)&&s.Hiring,"upgrade milestone");
        s.Tick(s.clock+1);
        Check(s.applicants[0]>0&&s.applicants[0]!=s.applicants[1]&&s.applicants[0]!=s.applicants[2]&&s.applicants[1]!=s.applicants[2],"three unique applicants");
        int a=s.applicants[0];
        s.cash=Shop.Wage(a)-1;
        Check(!s.Hire(a),"insufficient payroll");
        s.cash=50000;
        Check(s.Hire(a)&&!s.Hire(a)&&!s.Hired(0)&&s.Count==1,"hiring");
        double old=s.cash;long refresh=s.refreshAt;
        s.Tick(s.clock+3600);
        Check(s.refreshAt>refresh&&s.cash==old-Shop.Wage(a),"continuous hourly wage and applicant timer");
        s.Tick(s.clock-120);Check(s.cash==old-Shop.Wage(a),"no clock rollback earnings");
        Check(s.Expand()&&s.Expand()&&!s.Expand(),"expansion limit");
        s.xp[0]=62;
        Check(s.Estimate(1)==s.TimeFor(1,a)&&s.Estimate(1)>s.TimeFor(1,0),"least skilled free estimate");
        Check(s.Start(1,a)&&s.Estimate(1)==s.TimeFor(1,0),"busy workers excluded");
        old=s.cash;
        Check(s.Fire(a)&&s.orders[0]==null&&s.Payroll==0,"fire cancels assigned job");
        s.Tick(s.clock+100);
        Check(s.cash==old,"no cancelled payout or wage");
        s.orders[0]=new Shop.Order();s.Tick(s.clock+1);
        Check(s.done==3&&s.orders[0]==null,"serialized empty orders");
        for(int i=1;i<=3;i++){
            s.levels[0]=i*100-1;
            int benchmark=i==1?2:i==2?4:7;
            int prev=s.Price(0),t=s.Estimate(benchmark),j=i==1?3:i==2?7:8;
            Check(s.Gear(0)==i-1&&s.Estimate(j)==0,"equipment eligibility before "+i);
            Check(s.Upgrade(0)&&s.Price(0)>prev&&s.Gear(0)==i&&s.Estimate(j)>0&&s.Estimate(benchmark)<t,"equipment milestone "+i);
        }
        s.cash=0;
        Check(!s.Upgrade(0)&&!s.Upgrade(0,10)&&!s.Upgrade(-1),"upgrade affordability and bounds");
        s.rating=5;
        s.Tick(s.clock+600);s.cash=5000;
        s.offers[2]=8;s.Start(2,0);
        Check(s.rareAt==s.clock+1800&&s.offers[2]!=8,"unique cooldown");
        for(int i=0;i<6;i++)Check(s.Hire(s.applicants[0]),"hire vacancy "+i);
        Check(s.Count==6&&!s.Hire(s.applicants[1]),"roster cap");
        var high=new Shop{done=3,rating=5};var low=new Shop{done=3,rating=2};
        high.Upgrade(0);low.Upgrade(0);
        int hi=0,lo=0;
        for(int i=1;i<=100;i++){
            high.Tick(i*600);low.Tick(i*600);
            for(int k=0;k<3;k++){hi+=Shop.Grade(high.applicants[k]);lo+=Shop.Grade(low.applicants[k]);}
        }
        Check(hi>lo,"higher rating attracts better candidates");
        Console.WriteLine(count+" checks passed");
    }
}
