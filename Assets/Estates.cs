using UnityEngine;

public partial class Diorama {
    static Vector3 Plot(int i)=>V(23+10*(i%3),0,-5.5f+7.36f*(i/3));
    public void Visit(Shop s,int i){
        pan=Plot(i)-V(-1.17f+3.14f*(s.Bays-1),0,-1.06f);
        zoom=.85f;
    }
    void Estates(Shop s){
        string[] signs={"PAINT","DYNO","MILL","CARS","PARTS","WASH","BARN","HQ","TEST"};
        var sites=Group("East yards",world);
        for(int i=0;i<9;i++){
            var p=Plot(i);
            var t=Group(signs[i],sites,p.x,0,p.z);
            Box(t,s.Land(i)?Pave:"B6B26D",0,-.08f,0,9.57f,.17f,6.98f);
            if(!s.Land(i)){
                Box(t,"855840",0,.86f,0,.154f,1.72f,.16f);
                Sign(t,"+ "+signs[i],Pine,0,1.77f,0,.15f);
                Tree(t,3.55f,1.92f,.76f);
                continue;
            }
            if(i==8){
                Box(t,Dark,0,.054f,0,9,.1f,6);
                Box(t,Grass,0,.13f,0,5,.13f,2);
                for(int j=0;j<8;j++)Box(t,j%2==0?Light:Dark,.1f,.13f,1.1f+.24f*j,.34f,.04f,.24f);
                Sign(t,"TEST",Red,0,1.61f,2.86f,.15f);
                continue;
            }
            float h=i==7?5.2f:3.15f;
            Box(t,i==6?Red:i==7?Dark:Teal,0,h/2,1,8.47f,h,4.57f);
            Box(t,Dark,0,h,1,8.88f,.18f,4.98f);
            for(int j=-1;j<2;j++){
                Box(t,Glass,2.68f*j,1.27f,-1.33f,2.31f,2.53f,.11f);
                for(int k=1;k<=4;k++)Box(t,Steel,2.68f*j,.54f*k,-1.42f,2.3f,.064f,.07f);
                if(i==7)Box(t,"8CD9EE",2.68f*j,3.84f,-1.35f,2.31f,1.52f,.13f);
            }
            Sign(t,signs[i],i%2==0?Coral:Pine,0,h+.35f,-1.46f,.21f);
            if(i==6)for(int a=-1;a<=1;a+=2)
                Box(t,"673F3A",a*2.17f,h+.77f,1,4.75f,.17f,4.96f).localRotation=Quaternion.Euler(0,0,-a*18);
            if(i==3||i==7)for(int k=-1;k<2;k+=2){
                var demo=Part(world,"Shell"+(i==7?4:1)+"_1",Paint[k+2]);
                demo.position=p+V(k*2.17f,.05f,-2.44f);demo.rotation=Quaternion.Euler(0,90,0);
            }
        }
        Bake(sites);
    }
}
