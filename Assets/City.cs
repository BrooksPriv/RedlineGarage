using UnityEngine;
using System.Collections.Generic;

public partial class Diorama {
    const string Cream="FFE7B3", Coral="EF4934",Teal="168784",Pine="237263",Grass="87B864",Asphalt="465262",Pave="B8B8A7";
    readonly Dictionary<string,string> glyphs=new Dictionary<string,string>{
        {"A","25575"},{"B","65656"},{"C","74447"},{"D","65556"},{"E","74647"},{"F","74644"},
        {"G","34753"},{"H","55755"},{"I","72227"},{"J","11152"},{"K","55655"},{"L","44447"},
        {"M","57755"},{"N","57775"},{"O","75557"},{"P","75744"},{"Q","75573"},{"R","65655"},
        {"S","74717"},{"T","72222"},{"U","55557"},{"V","55552"},{"W","55775"},{"X","55255"},
        {"Y","55222"},{"Z","71247"},{"1","26227"},{"7","71122"},{"+","02720"},{" ","00000"}
    };
    void Sign(Transform t,string words,string bg,float x,float y,float z,float u){
        float width=(words.Length*4+1)*u;
        Box(t,Dark,x,y,z,width+.13f,7*u+.14f,.21f);
        Box(t,bg,x,y,z-.12f,width,7*u,.09f);
        for(int i=0;i<words.Length;i++){
            var bits=glyphs[words[i].ToString()];
            for(int j=0;j<5;j++)for(int k=0;k<3;k++)
                if(((bits[j]-48)&(4>>k))!=0)Box(t,Cream,x+u*(4*i+k-words.Length*2+1),y+(2-j)*u,z-.18f,u*1.005f,u*1.005f,.065f);
        }
    }
    Transform[] traffic=new Transform[10],train=new Transform[3],drops=new Transform[70];
    Person[] walkers=new Person[5],staff=new Person[Shop.Names.Length];
    Transform rain;
    Mesh crown;
    Mesh Foliage(){
        if(crown)return crown;
        var points=new List<Vector3>();
        var triangles=new List<int>();
        Vector3 Ring(int j,int k){
            float a=(k+(j%2)*.5f)*Mathf.PI/4;
            float radius=j==0||j==4?0:j==2?.55f:.432f;
            return new Vector3(Mathf.Cos(a)*radius,(j-2)*.25f,Mathf.Sin(a)*radius);
        }
        void Face(Vector3 a,Vector3 b,Vector3 c){
            triangles.Add(points.Count);points.Add(a);
            triangles.Add(points.Count);points.Add(b);
            triangles.Add(points.Count);points.Add(c);
        }
        for(int j=0;j<4;j++)for(int k=0;k<8;k++){
            if(j>0)Face(Ring(j,k),Ring(j+1,k),Ring(j,k+1));
            if(j<3)Face(Ring(j,k+1),Ring(j+1,k),Ring(j+1,k+1));
        }
        crown=new Mesh{vertices=points.ToArray(),triangles=triangles.ToArray()};
        crown.RecalculateNormals();return crown;
    }
    SitePlan site;
    Transform[] gates=new Transform[2];
    void Tree(Transform t,float x,float z,float size){
        if(!site.Place(x,z,2*size,1.6f*size))return;
        Box(t,"724C3C",x,1*size,z,.39f*size,2*size,.39f*size);
        for(int i=0;i<3;i++){
            float r=(i==0?2.62f:1.97f)*size;
            var leaf=Box(t,i==0?Pine:i==1?"449754":"77B946",x+(i-1)*.55f*size,(2.1f+.54f*i)*size,z+.35f*(i%2),r,r*.94f,r);
            leaf.GetComponent<MeshFilter>().sharedMesh=Foliage();
            leaf.localRotation=Quaternion.Euler(8,28+i*23,12);
        }
    }
    void House(Transform t,float x,float z,int id){
        if(!site.Place(x,z,4.6f,4.65f))return;
        if(id%4==2){
            var flat=Part(t,"CityFlat",Teal);flat.localPosition=V(x,0,z);flat.localScale=Vector3.one*1.5f;
            return;
        }
        string paint=new[]{Cream,"E38A59","68BAB0","D2A4A5","F8BD53"}[id%5];
        float h=id%3==0?6:3.6f;
        Box(t,paint,x,h/2,z,8,h,7);
        Box(t,Dark,x,h,z,8.45f,.33f,7.45f);
        Box(t,"839194",x,h+.19f,z,7.97f,.19f,6.96f);
        Box(t,Steel,x-1,h+.52f,z,1.8f,.72f,1.55f);
        Box(t,Dark,x-1,h+.95f,z,1.26f,.1f,1.26f,true);
        for(int i=-1;i<=1;i++){
            Box(t,Glass,x+i*2.43f,1.42f,z-3.53f,2,2.59f,.08f);
            Box(t,"79B7BB",x+i*2.43f,1.76f,z-3.59f,1.78f,1.52f,.06f);
            Box(t,Light,x+i*2.43f,1.8f,z-3.63f,.085f,1.64f,.06f);
            if(h>4)Box(t,Glass,x+i*2.43f,4.64f,z-3.53f,1.53f,1.4f,.13f);
        }
        for(int k=0;k<14;k++)
            Box(t,k%2==0?Cream:(id%2==0?Coral:Teal),x-3.575f+k*.55f,2.87f,z-4,.55f,.22f,1.13f).localRotation=Quaternion.Euler(-17,0,0);
        if(id<5)Sign(t,new[]{"COFFEE","MOTEL","CAFE","MARKET","FUEL"}[id],Teal,x,h+.32f,z-3.54f,.19f);
        else for(int a=-1;a<=1;a+=2)
            Box(t,id%2==0?"A95440":Teal,x+a*2.01f,h+.98f,z,4.97f,.25f,7.7f).localRotation=Quaternion.Euler(0,0,-a*21);
    }
    void Street(Transform t,float x,float z,bool across){
        var r=Group("Avenue",t,x,0,z);
        if(!across)r.localRotation=Quaternion.Euler(0,90,0);
        Box(r,Pave,across?75:0,-.15f,0,across?320:165,.24f,11);
        Box(r,Asphalt,across?75:0,-.047f,0,across?320:165,.068f,7.36f);
        for(int i=-17;i<(across?49:18);i++){
            Box(r,Cream,i*4.8f,.004f,0,2,.014f,.123f);
            for(int a=-1;a<=1;a+=2){
                float q=i*4.8f;
                if(across?(Mathf.Abs(q+15)<6||z<0&&a>0&&q>=-9.6f&&q<apronEnd):
                    Mathf.Abs(q-13)<6||Mathf.Abs(q+16)<6||Mathf.Abs(q+31)<4)continue;
                Box(r,Pave,i*4.8f,.034f,a*4.56f,4.76f,.121f,1.82f);
                Box(r,Cream,i*4.8f,.068f,a*3.68f,4.76f,.13f,.18f);
            }
        }
    }
    float apronEnd;
    void Neighborhood(){
        var t=Group("Harbor district",world);
        Box(t,Grass,72,-.45f,0,340,.58f,180);
        Street(t,0,-13,true);Street(t,-15,0,false);Street(t,0,16,true);
        for(int k=0;k<8;k++)Box(t,Light,-10,.023f,-16.12f+.89f*k,1.81f,.03f,.45f);
        site=new SitePlan();Interchange(t);
        int id=0;
        for(int i=-4;i<=Mathf.CeilToInt(apronEnd/11)+3;i++){
            float x=i*11;
            House(t,x,38,id++);
            House(t,x,-26,6+id);
        }
        for(int i=-1;i<2;i++){
            House(t,-27,i*10,1+i);House(t,156,i*10,3+i);
        }
        if(site.Place(20,25,2,2))Part(t,"Tower",Cream).localPosition=V(20,0,25);
        for(int k=-13;k<=Mathf.CeilToInt(apronEnd/3.36f)+8;k++){
            Tree(t,k*3.36f,8.97f,.76f);
            Tree(t,k*3.36f,-19.92f,.79f);
            Tree(t,k*3.36f,25,.96f);
        }
        for(int k=0;k<2;k++){
            int a=k==0?-1:1;
            float x=-15+5.7f*a,z=31+3*a;
            Box(t,Dark,x,.75f,z,.28f,1.5f,.28f);
            var arm=gates[k]=Group("Crossing barrier",world,x,1.44f,z);
            for(int j=0;j<11;j++)Box(arm,j%2==0?Red:Cream,-a*(j+.5f)*.87f,0,0,.87f,.15f,.14f);
        }
        for(int a=-1;a<=1;a+=2)Box(t,Steel,70,.17f,31+a*.88f,310,.16f,.16f);
        for(int i=-50;i<151;i++)Box(t,"765346",i*1.4f,.022f,31,.32f,.2f,3);
        for(int i=-3;i<=Mathf.CeilToInt(apronEnd/12)+2;i++){
            float x=5+12*i;
            if(!site.Place(x,-18.75f,.12f,.14f))continue;
            Box(t,Dark,x,2.44f,-18.75f,.14f,4.88f,.14f);
            Box(t,Dark,x,4.84f,-18.16f,.16f,.16f,1.49f);
            Box(t,Light,x,4.72f,-17.4f,.53f,.16f,1.08f);
        }
        Bake(t);
        for(int i=0;i<traffic.Length;i++)traffic[i]=Part(world,"Shell"+i%6+"_1",Paint[(i+2)%6]);
        for(int i=0;i<walkers.Length;i++)walkers[i]=Actor(Paint[(i+2)%6]);
        for(int i=0;i<3;i++){
            var car=train[i]=Group("Harbor line",world);
            Box(car,Teal,0,1.65f,0,9,2.55f,2.7f);
            Box(car,Cream,0,2.95f,0,9.16f,.22f,2.85f);
            Box(car,Gold,0,.97f,0,9.1f,.18f,2.78f);
            for(int w=0;w<6;w++)Box(car,Glass,w*1.38f-3.4f,2, -1.37f,1.13f,1.13f,.06f);
            Bake(car);
        }
        rain=Group("Drizzle",world);
        for(int i=0;i<drops.Length;i++)drops[i]=Box(rain,"BEDEED",0,0,0,.028f,.52f,.028f);
    }
    void Workshop(Transform t,Shop s,int i){
        float x=6.6f*i;
        var b=Group("Bay",t,x,0,2.44f);
        Box(b,Steel,0,.01f,0,6.58f,.16f,7.6f);
        // Cutaway steel structure, with a rear roof strip over the tool wall.
        Box(b,Steel,0,4.08f,3.08f,6.59f,.22f,1.68f);
        for(int side=-1;side<=1;side+=2){
            Box(b,Dark,side*3.17f,2.02f,-3.28f,.14f,4,.17f);
            Box(b,s.Dyno?Cobalt:Teal,side*3.17f,4,-.42f,.16f,.22f,5.98f);
            Box(b,Gold,side*3.17f,.42f,-3.28f,.18f,.72f,.2f);
        }
        if(s.Dyno){Cell(b,s.Gear(i));return;}
        for(int j=0;j<8;j++)for(int k=0;k<9;k++)
            Box(b,(j+k)%2==0?"AEBABC":"BAC3BF",-2.87f+j*.82f,.084f,-3.36f+k*.84f,.811f,.055f,.83f);
        Box(b,Teal,0,1.93f,3.76f,6.6f,3.86f,.23f);
        Box(b,Cream,0,2.75f,3.6f,6.55f,2.12f,.12f);
        Box(b,Coral,0,1.7f,3.5f,6.55f,.23f,.13f);
        Box(b,"235063",0,3.95f,3.56f,6.73f,.27f,.77f);
        for(int a=-1;a<=1;a+=2){
            Box(b,Dark,a*3.13f,1.98f,3.43f,.21f,4,.24f);
            Box(b,Gold,a*1.46f,.14f,0,.071f,.03f,5.24f);
            Box(b,Steel,a*.77f,.142f,0,.43f,.07f,4.78f);
            Box(b,Light,a*1.64f,3.71f,3.24f,2.49f,.11f,.13f);
            if(s.Gear(i)>=2)for(int j=0;j<(s.Gear(i)==3?2:1);j++){
                float z=s.Gear(i)==3?j*3.62f-1.81f:0;
                Box(b,"2873AB",a*1.53f,1.55f,z,.27f,3.1f,.31f);
                Box(b,Gold,a*1.53f,3.12f,z,.34f,.18f,.42f);
            }
        }
        for(int k=0;k<14;k++)Box(b,k%2==0?Dark:Gold,-2.99f+k*.46f,.131f,-3.54f,.46f,.04f,.35f);
        Box(b,Red,-1.94f,.73f,2.95f,1.54f,1.23f,.79f);
        for(int j=0;j<5;j++)Box(b,Cream,-1.94f,.36f+j*.202f,2.54f,1.22f,.063f,.068f);
        Box(b,Dark,.2f,.71f,3,2.37f,1.27f,.78f);
        Box(b,"C6814C",.2f,1.4f,3,2.48f,.14f,.92f);
        for(int j=0;j<8;j++)Box(b,j%2==0?Steel:Red,-.8f+j*.29f,2.25f,3.36f,.126f,.46f+.14f*(j%3),.12f);
        for(int j=0;j<4;j++)Box(b,Dark,2.32f,.305f+j*.32f,2.87f,.934f,.151f,.934f,true);
        if(i==0)Sign(b,s.location==0?"REDLINE":s.Name.Split(' ')[0].ToUpperInvariant(),s.location==0?Coral:Paint[s.location],0,4.56f,3.41f,.206f);
        if(s.Gear(i)>=2)Box(b,"9FE6F4",2.94f,1.6f,1.3f,.19f,3.2f,3.86f);
        if(s.Gear(i)==3)Box(b,Teal,-2.62f,1,1,.96f,1.94f,1.42f);
    }
    void Lot(Shop s){
        var t=Group("Dock 17",world);
        float edge=3.4f+6.6f*(s.Bays-1);
        Box(t,"D7B98B",(apronEnd-9)/2,-.084f,-.25f,apronEnd+9,.156f,15.05f);
        Box(t,"B39872",(apronEnd-9)/2,-.043f,2.9f,apronEnd+9,.085f,8.37f);
        for(int i=0;i<325;i++){
            float x=Mathf.Repeat(3.512f*i+.035f*i*i,24.87f)-8.78f,z=Mathf.Repeat(5.834f*i,13.86f)-7.15f;
            Box(t,i%2==0?"BD9E78":"E3C899",x,.007f,z,.08f+i%4*.048f,.019f,.105f);
        }
        for(int j=0;j<3;j++){
            float x=-8.28f+j*.68f;
            Box(t,Coral,x,.38f,-.96f,.55f,.374f,.55f,true);
            Box(t,Cream,x,.48f,-.96f,.573f,.052f,.573f,true);
            Box(t,Dark,x,.76f,-.96f,.32f,.022f,.32f,true);
        }
        for(int i=0;i<4;i++)Box(t,Cream,-9.025f+i*2.65f,.031f,-3.94f,.105f,.045f,4.66f);
        for(int i=0;i<3;i++)Box(t,Steel,-7.7f+i*2.65f,.106f,-1.58f,1.69f,.21f,.26f);
        for(int i=3;i<s.Capacity;i++){
            float x=Shop.Stall(i);
            for(int a=-1;a<=1;a+=2)Box(t,Cream,x+a*1.34f,.031f,-3.94f,.1f,.045f,4.66f);
            Box(t,Steel,x,.106f,-1.58f,1.69f,.21f,.26f);
        }
        Box(t,"9C927F",(apronEnd-9)/2,-.016f,-8.05f,apronEnd+9,.031f,2.6f);
        for(int i=0;i<s.Bays;i++){
            if(s.Building&&i==s.construction)continue;
            Workshop(t,s,i);
        }
        for(int i=0;i<2;i++){
            float x=i==0?-8.76f:edge;
            for(int j=0;j<7;j++)Box(t,"936045",x,.66f,7-j*1.12f,.16f,1.39f,.16f);
            for(int j=0;j<2;j++)Box(t,"C48452",x,.4f+j*.58f,3.66f,.144f,.21f,6.81f);
        }
        for(int j=0;j<2;j++)Box(t,"95614C",(edge-8.76f)/2,.41f+j*.55f,7.12f,edge+8.76f,.24f,.14f);
        if(s.Bays<Shop.MaxBays){
            Sign(t,"+ BAY",Pine,edge+2.22f,1.62f,.58f,.146f);
            Box(t,"79503A",edge+2.22f,.55f,.66f,.16f,1.3f,.18f);

        }

        Box(t,"F7C771",-5.85f,1.56f,2.61f,4.74f,3.15f,5.92f);
        Box(t,Teal,-5.85f,.43f,2.61f,4.8f,.82f,6.01f);
        Box(t,Glass,-5.17f,1.34f,-.416f,1.27f,2.63f,.12f);
        Box(t,"99D9DF",-5.17f,1.83f,-.496f,.94f,1.23f,.09f);
        Box(t,Glass,-6.99f,1.82f,-.42f,1.78f,1.53f,.11f);
        Box(t,"85CACE",-6.99f,1.82f,-.52f,1.5f,1.28f,.1f);
        Box(t,Dark,-5.82f,3.23f,2.57f,5.1f,.24f,6.49f);
        for(int k=0;k<16;k++)Box(t,k%2==0?"317E84":"3E9497",-8.2f+k*.317f,3.4f,2.62f,.32f,.105f,6.49f);
        Box(t,Light,-6.72f,3.7f,4,1.54f,.57f,1.5f);
        Box(t,Steel,-6.72f,4.03f,4,1.16f,.055f,1.16f,true);
        Sign(t,s.Dyno?"LAB":"OFFICE",s.Dyno?Cobalt:Teal,-5.91f,3.05f,-.74f,.153f);
        Box(t,Dark,-9.14f,1.88f,-6.16f,.19f,3.76f,.19f);
        Sign(t,"D17",Coral,-9.14f,3.56f,-6.16f,.203f);
        Bake(t);
    }
}
