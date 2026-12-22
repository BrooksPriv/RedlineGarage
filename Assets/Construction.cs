using UnityEngine;
public partial class Diorama {
    Transform frame;
    public bool preview;
    Material blueprint;
    void BuildPreview(){
        frame=Group("Expansion frame",world);
        if(!blueprint){
            blueprint=new Material(shader);
            blueprint.SetFloat("_Surface",1);
            blueprint.SetFloat("_SrcBlend",5);blueprint.SetFloat("_DstBlend",10);
            blueprint.SetFloat("_ZWrite",0);
            blueprint.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            blueprint.renderQueue=3000;
            blueprint.color=new Color(.23f,.82f,1,.38f);
        }
        Box(frame,Steel,0,.05f,0,6.57f,.12f,7.54f).GetComponent<Renderer>().sharedMaterial=blueprint;
        for(int i=-3;i<=3;i++)
            Box(frame,Steel,0,4,i,6.4f,.04f,.23f).GetComponent<Renderer>().sharedMaterial=blueprint;
        for(int a=-1;a<=1;a+=2){
            Box(frame,Neon,a*3.17f,4,0,.12f,.12f,7);
            Box(frame,Neon,0,4,3.45f*a,6.34f,.13f,.13f);
            for(int b=-1;b<=1;b+=2)Box(frame,Neon,a*3.17f,2,b*3.45f,.13f,4,.13f);
        }
    }
    void ShowPreview(Shop s){
        frame.gameObject.SetActive(s.Building||preview);
        frame.position=V((s.Building?s.construction:s.Bays)*6.6f,.08f,2.44f);
        frame.localScale=V(1,s.Building?Mathf.Clamp01(1-(s.builtAt-s.clock)/25f):1,1);
    }
    Vector3 WalkIn(Station b,Vector3 center,Vector3 task,Shop.Order o,int bay,Shop s){
        if(o.exit>0||s.clock>=o.begin)return center+task;
        // Cross the row on the pedestrian strip between the parking stops and bay thresholds.
        float p=Mathf.Clamp01(1-(o.begin-s.clock-fraction)/s.Travel(o.slot,bay));
        var a=V(b.workerStart.x,.14f,-1.22f);
        var c=V(center.x-2.07f,.14f,-1.22f);
        return p<.15f?Vector3.Lerp(b.workerStart,a,p/.15f):p<.83f?Vector3.Lerp(a,c,(p-.15f)/.68f):Vector3.Lerp(c,center+task,(p-.83f)/.17f);
    }
}
