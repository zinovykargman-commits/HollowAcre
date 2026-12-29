using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class Yard {
    public static bool InChannel(Vector3 p)=>!Underground&&p.x>23.64f&&p.x<27.37f&&p.z> -23.1f&&p.z<24.83f&&Grade(p.x,p.z)<-.085f;
    internal void MudRing(Vector3 p){if(InChannel(p))drainWater?.Strike(p);}
}

// One small mesh for all active water strikes, shared by loose kit and both weapons.
// Each elbow of the crown separates into two drops with different speeds and lifetimes.
internal sealed class Splashes {
    const int count=6,step=13,per=step*12;
    struct Travel {
        internal float age,scale,spin;
        internal Vector3 origin,throwAlong;
    }
    readonly Travel[] strikes=new Travel[count];
    readonly MeshRenderer display;
    readonly Mesh mesh;
    readonly Vector3[] points=new Vector3[count*per];
    readonly Vector3[] spokes=new Vector3[step*2];
    readonly float[] toss=new float[step*2];
    int who;
    static readonly Vector3 U=Vector3.up;
    public Splashes(Transform holder){
        mesh=new Mesh{name="Breaker"};mesh.MarkDynamic();
        var triangles=new int[points.Length*3];
        var colors=new Color32[points.Length];var normals=new Vector3[points.Length];
        var mapping=new Vector3[points.Length];
        for(int j=0;j<spokes.Length;j++){
            float angle=j*PI*2/step+.121f*Sin(13.26f*j);
            spokes[j]=new Vector3(Cos(angle),0,Sin(angle));
            toss[j]=.43f+.57f*(.5f+.5f*Sin(j*5.604f+.628f+Cos(j*2.48f)*1.9f));
        }
        for(int i=0;i<points.Length;i++){
            int off=i%4;
            bool wall=(i/4)%3==0;
            var turn=spokes[(i/12)%step];
            normals[i]=(turn+U*(wall?.25f:.66f)).normalized;
            colors[i]=wall?new Color32(112,132,128,255):new Color32(157,176,169,255);
            mapping[i]=new Vector3(off==0||off==3?-1:1,off>=2?1:0,wall?5:6);
            if(off!=0)continue;
            int v=i*3;
            triangles[v]=i;triangles[v+1]=i+1;triangles[v+2]=i+2;
            triangles[v+3]=i;triangles[v+4]=i+2;triangles[v+5]=i+3;
            for(int k=0;k<6;k++)triangles[v+6+k]=triangles[v+5-k];
        }
        mesh.vertices=points;mesh.normals=normals;mesh.colors32=colors;mesh.SetUVs(0,mapping);mesh.triangles=triangles;
        mesh.bounds=new Bounds(Vector3.zero,new Vector3(64,7,64));
        display=Draw(Node("Water thrown clear",holder),mesh,Art.Material("Runoff"));
        display.enabled=false;
    }
    public void Clear(){
        display.enabled=false;
        System.Array.Clear(strikes,0,count);System.Array.Clear(points,0,points.Length);
    }
    public void Hit(Vector3 surfacePoint,Vector3 direction,float scale){
        strikes[who]=new Travel {origin=surfacePoint+U*.002f,scale=scale,
            spin=who*1.628f+surfacePoint.x,throwAlong=Flat(direction)*.643f};
        who=(who+1)%count;
    }
    void Drop(int offset,Vector3 source,Vector3 velocity,float t,float width,Vector3 across){
        var point=source+(velocity-4.905f*t*U)*t;
        if(t<=0||point.y<=source.y){for(int j=0;j<4;j++)points[offset+j]=source;return;}
        Vector3 tail=(velocity-U*(9.81f*t))*.0137f;
        Vector3 n=across*width;
        points[offset]=point-n-tail;points[offset+1]=point+n-tail;
        points[offset+2]=point+n*.563f+tail*.166f;points[offset+3]=point-n*.563f+tail*.166f;
    }
    public void Tick(float dt,Vector3 side){
        bool active=false;
        for(int index=0;index<count;index++){
            ref Travel travel=ref strikes[index];if(travel.scale<=0)continue;
            float t=travel.age+=dt,scale=travel.scale;
            float launch=3.07f*scale;
            if(t>.016f+launch*.21f){
                travel.scale=0;System.Array.Clear(points,index*per,per);continue;
            }
            active=true;
            float span=.013f*scale+Min(.123f,1.21f*t)*scale;
            float height=Min(1,12*t)*Max(0,1-5.03f*t/scale)*.318f*scale;
            Vector3 foot=travel.origin;
            float a=Cos(travel.spin),b=Sin(travel.spin);
            Vector3 Orient(int i)=>new Vector3(a*spokes[i].x-b*spokes[i].z,0,b*spokes[i].x+a*spokes[i].z);
            var p=Orient(0);
            for(int j=0;j<step;j++){
                int off=index*per+j*12;
                Vector3 q=j==step-1?Orient(0):Orient(j+1);
                float weight=toss[j],next=toss[(j+1)%step];
                points[off]=foot+p*span*.34f;points[off+1]=foot+q*span*.34f;
                points[off+2]=foot+q*span+U*height*next+travel.throwAlong*(height*.53f);
                points[off+3]=foot+p*span+U*height*weight+travel.throwAlong*(height*.53f);
                Vector3 spray=(p*(.369f+.501f*(1-weight))+travel.throwAlong)*scale;
                Drop(off+4,foot,U*(weight*launch)+spray,t-.013f,.0071f*scale,side);
                Drop(off+8,foot,U*(next*launch*.769f)+spray*1.686f,t-.007f,.0047f*scale,side);
                p=q;
            }
        }
        if(display.enabled!=active)display.enabled=active;
        if(active)mesh.SetVertices(points,0,points.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
    }
}

public sealed partial class Atmosphere {
    public System.Action<Vector3,Vector3> remoteSurface;
    Splashes spray;
    LowWater water;
    Yard channel;
    public void WaterSurface(Yard farm,LowWater station){channel=farm;water=station;}
    bool Surface(Vector3 p,out float height){
        height=0;
        if(Yard.Underground){
            if(water==null||water.DepthAt(p)<.014f)return false;
            height=water.SurfaceAt(p);return true;
        }
        if(!Yard.InChannel(p))return false;
        height=Yard.Grade(p.x,p.z)+.007f;return true;
    }
    void Strike(Vector3 p,Vector3 direction,float force,string cue){
        if(Yard.Underground)water.Wake(p,force);
        else {force*=.74f;channel?.MudRing(p);}
        spray.Hit(p,direction,force);
        audio.Play(cue,p,.181f+.241f*force,.942f+.138f*Sin(p.x*13.129f+p.z*2.354f),10);
    }
    public bool SurfaceShot(Vector3 from,Vector3 d,float range){
        if(d.y>=-.017f||from.y<.014f&&Yard.Underground)return false;
        float h=Yard.Underground&&water!=null?water.WaterHeight:0;
        Vector3 p=from;
        for(int i=0;i<3;i++){
            float t=(h-from.y)/d.y;
            if(t<.005f||t>Min(range+.047f,11.7f))return false;
            p=from+d*t;
            if(!Surface(p,out h))return false;
        }
        if(Abs(h-p.y)>.052f)return false;
        p.y=h;
        Strike(p,d,1.026f,"waterStrike");return true;
    }
    public void EquipmentSplash(Vector3 p,bool heavy){
        if(!Surface(p,out float h)||p.y>h+.121f)return;
        p.y=h;Strike(p,Vector3.zero,heavy?.679f:.49f,heavy?"waterStrike":"waterTick");
    }
    bool WetCase(int i,Vector3 p){
        if(p.y>.151f||!Surface(p,out float h)||p.y>h+.009f)return false;
        if(!immersed[i]){
            immersed[i]=true;landed[i]=true;
            var hit=p;hit.y=h;
            Strike(hit,Vector3.zero,.262f,"waterTick");
            shellV[i]*=.186f;
        }
        return true;
    }
    readonly bool[] immersed=new bool[18];
}
}
