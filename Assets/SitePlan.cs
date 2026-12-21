using System;
using System.Collections.Generic;

// Metres in the XZ plane, with sidewalks included in each road reserve.
public class SitePlan {
    struct Area { public float x,z,w,d; }
    readonly List<Area> occupied=new List<Area>();
    public SitePlan(){
        Mark(0,-13,84,5.5f);Mark(0,16,84,5.5f);Mark(-15,0,5.5f,84);
        Mark(0,31,84,1.65f);
        Mark(4,-.25f,13,7.6f); // includes future bays and apron
        Mark(3,-8,12,4);       // turns, parking and driveway
    }
    void Mark(float x,float z,float w,float d)=>occupied.Add(new Area{x=x,z=z,w=w,d=d});
    public bool Place(float x,float z,float w,float d){
        foreach(var a in occupied)
            if(Math.Abs(x-a.x)<a.w+w&&Math.Abs(z-a.z)<a.d+d)return false;
        Mark(x,z,w,d);return true;
    }
}
