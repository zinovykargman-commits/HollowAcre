using System.Collections.Generic;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
// Portable survey, north up. This is one indexed draw while the wrist is up.
// No omniscient markers for creatures, supplies, or hidden machinery.
public sealed class SurveyMeter {
    readonly Mesh mesh;
    readonly List<Vector3> verts=new List<Vector3>(476);
    readonly List<Color32> cols=new List<Color32>(476);
    readonly List<int> tris=new List<int>(768);
    float scale;
    const string deck="273e42",edge="73908d",grid="26373a",black="101b20";
    public SurveyMeter(Transform parent){
        var holder=Node("Survey trace",parent,new Vector3(-.097f,0,-.004f));
        mesh=new Mesh{name="Area plan and squad"};
        mesh.MarkDynamic();
        Draw(holder,mesh,polish);Glass(holder,40);
    }
    void V(float x,float z,Color32 c){verts.Add(new Vector3(x*scale,z*scale,0));cols.Add(c);}
    void Quad(float x,float y,float u,float v,string color){
        int k=verts.Count;Color32 c=Hex(color);
        V(x,y,c);V(x,v,c);V(u,v,c);V(u,y,c);
        tris.Add(k);tris.Add(k+1);tris.Add(k+2);tris.Add(k);tris.Add(k+2);tris.Add(k+3);
    }
    void Rect(float x,float z,float w,float h,string c)=>Quad(x-w*.5f,z-h*.5f,x+w*.5f,z+h*.5f,c);
    void Room(float x,float z,float w,float h){
        Rect(x,z,w,h,edge);Rect(x,z,w-1.18f,h-1.18f,deck);
    }
    void Building(bool deep){
        scale=deep?.00292f:.00258f;
        float bound=deep?26.4f:30.3f;
        Rect(0,0,bound*2,bound*2,black);
        for(int i=-2;i<3;i++){
            Rect(i*10,0,.246f,2*bound,grid);Rect(0,i*10,2*bound,.246f,grid);
        }
        if(deep){
            Room(0,-19.5f,14,7.2f);Room(0,-13,43.91f,6);
            Room(0,1,18,22);Room(0,18.5f,18,13);
            Rect(0,-15,4,6,deck);
            for(int s=-1;s<=1;s+=2){
                Room(15.5f*s,1,13,22);Room(15.5f*s,18.5f,13,13);
                Rect(9*s,-6,2,3.5f,deck);Rect(9*s,7,2,3.5f,deck);Rect(9*s,19.65f,2,3.5f,deck);
                Rect(14*s,-10,3.5f,2,deck);Rect(14*s,12,3.5f,2,deck);
                Rect(5*s,1,1.85f,12,"15262b");
            }
            Rect(0,-10,3.5f,2,deck);Rect(0,12,3.5f,2,deck);
        }else{
            Rect(25.7f,1,2.21f,49,"2a4c59");
            Rect(0,-6.05f,3,29,deck);Rect(0,-2,33,2.82f,deck);
            Room(-18.1f,-1.9f,10.61f,14.05f);Room(18.1f,-1.91f,10.6f,14.06f);
            Room(-17.5f,-17.8f,8,8);Room(0,20.25f,16.8f,12.5f);
            Rect(0,14,4.27f,2.1f,deck);
            Rect(-12.78f,-1.91f,2.1f,2.82f,deck);Rect(12.78f,-1.91f,2.1f,2.82f,deck);
            Room(0,6.78f,7.2f,7.75f);Rect(0,3.13f,3.7f,1.2f,deck);
        }
    }
    void Marker(Vector3 p,string ink,float w=3){
        Rect(p.x,p.z,w+1,w+1,black);Rect(p.x,p.z,w,w,ink);
    }
    void Wedge(Vector3 p,float angle,float span,string ink){
        int k=verts.Count;Color32 c=Hex(ink);float a=angle*Mathf.Deg2Rad;
        float x=Mathf.Sin(a)*span,z=Mathf.Cos(a)*span;
        V(p.x+x,p.z+z,c);V(p.x+z*.669f-.62f*x,p.z-x*.669f-.62f*z,c);
        V(p.x-x*.246f,p.z-z*.246f,c);V(p.x-z*.669f-.62f*x,p.z+x*.669f-.62f*z,c);
        tris.Add(k);tris.Add(k+1);tris.Add(k+2);tris.Add(k);tris.Add(k+2);tris.Add(k+3);
    }
    public static string Area(Mission w,Vector3 p){
        if(w.deep)return LowWater.Zone(p);
        int b=Plan.Building(p);
        if(b>=1&&b<=3)return Plan.Names[b-1];
        if(b==6)return "WORKSHOP";
        if(p.x>23.5f)return "RUNOFF";
        if(p.z< -16.5f)return "TRUCK BAY";
        if(Mission.InsidePen(p,-.61f))return "PEN";
        return p.z>10?"NORTH YARD":"SOUTH YARD";
    }
    internal static float WarningBeat(float left){
        if(left<=0||left>=2)return 0;
        float pulse=Mathf.Sin(Mathf.PI*left);
        return pulse*pulse;
    }
    public void Update(Mission w,PlayerPose[] team,int id){
        verts.Clear();cols.Clear();tris.Clear();
        Building(w.deep);
        if(w.deep){
            for(int k=0;k<2;k++){
                Marker(LowWater.Pumps[k],w.Cold(k)?Mint:Amber,2.55f);
                int bit=1<<k;
                if(w.pumps==3&&(w.boarded&bit)==0){
                    bool holding=w.Waiting(k);
                    float size=holding?3.11f:2.5f;
                    if(holding)size+=1.823f*WarningBeat(w.quietUntil[k]-w.time);
                    Marker(w.evac[k],holding?Amber:(w.aided&bit)!=0?Mint:Amber,size);
                }
            }
        }else{
            for(int k=0;k<3;k++)Marker(Plan.Stations[k],w.Cold(k)?Mint:Amber);
            if(w.ice==7&&!w.trapped)Marker(w.AdultDown?w.beings[0].pos:Plan.Switch,Amber);
        }
        if(w.deep?w.aided!=0:w.trapped)Marker(Plan.Truck,Amber);
        for(int k=0;k<4;k++)if(k!=id&&w.Here(k)&&Mathf.Abs(team[k].root.z)<32)
            Marker(w.DownAt(k,team),w.health[k]>0?"83bdff":Red,2.3f);
        for(int k=0;k<4;k++){
            if(w.signals[k].Live(w.time))Marker(w.signals[k].at,"fa7035",1.59f);
            var mark=w.marks[k];
            if(!w.Here(k)||!mark.Visible(w.time)||Mathf.Abs(mark.point.x)>30||Mathf.Abs(mark.point.z)>30)continue;
            string hue=Mission.Bits(mark.seen)>1?Mint:mark.type==1?Red:Amber;
            Rect(mark.point.x,mark.point.z,4,.78f,hue);
            Rect(mark.point.x,mark.point.z,.78f,4,hue);
        }
        var me=team[id];
        float yaw=Kinetics.Angle(me.headRot,me.yaw);
        Wedge(me.root,yaw,4.66f,"040808");Wedge(me.root,yaw,3.41f,White);
        mesh.Clear();mesh.SetVertices(verts);mesh.SetColors(cols);mesh.SetTriangles(tris,0);
    }
}
}
