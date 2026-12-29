using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
// The host traces the same shell, mandibles and blades the clients animate.
// These local poses are reconstructed from the normal four creature snapshots.
internal struct SurgeonPose {
    internal static readonly Vector3 Up=Vector3.up,Forward=Vector3.forward;
    internal const float Pinch=.211f,JumpTime=.433f;
    internal static float Ease(float a,float b,float x){
        x=Clamp01((x-a)/(b-a));return x*x*(3-2*x);
    }
    internal static float Size(int i)=>i==0?1.065f:i==1?.868f:i==2?.954f:1.015f;
    // Use the same arm on the windup and the immediately following cut,
    // including a remote frame reconstructed halfway through the action.
    internal static bool LowCut(Creature f,int index){
        if(f.state!=BehaviourState.Windup&&f.state!=BehaviourState.Strike)return false;
        int onset=f.eventId-(f.state==BehaviourState.Strike?1:0);
        return ((onset+(onset>>2)+index*3)&3)==1;
    }
    static readonly Collider[] obstacles=new Collider[12];
    // A console edge or pipe can force only one chela to fold. Use rigid
    // rotations against the nearest support plane, never squash the segment.
    internal struct Guard {
        internal Vector3 axis,wall;
        internal float range;
        internal bool Valid=>range>.0001f;
        internal float Excess(Vector3 point,float margin)=>Vector3.Dot(axis,point-wall)+margin;
        internal Vector3 FixTip(Vector3 foot){
            if(!Valid)return foot;
            return foot-axis*Max(0,Excess(foot,.025f));
        }
        internal Quaternion Turn(Vector3 from,Vector3 extension,float clearance){
            float extra=Excess(from+extension,clearance);
            if(extra<.00001f)return Quaternion.identity;
            float old=Vector3.Dot(axis,extension);
            float length=Max(.001f,extension.magnitude);
            float travel=Clamp(old-extra,-length*.982f,length*.982f);
            var slide=extension-axis*old;
            if(slide.sqrMagnitude<.000005f)slide=Vector3.Cross(axis,Forward);
            if(slide.sqrMagnitude<.000005f)slide=Up;
            var target=axis*travel+slide.normalized*Sqrt(Max(.00001f,length*length-travel*travel));
            return Quaternion.FromToRotation(extension,target);
        }
    }
    internal Guard left,right;
    Guard aftLeft,aftRight;
    internal Guard LegPlane(Vector3 at){
        Guard best=default;
        float room=1.45f;
        for(int k=0;k<4;k++){
            var test=k==0?left:k==1?right:k==2?aftLeft:aftRight;
            if(!test.Valid)continue;
            float distance=-test.Excess(at,0);
            if(distance<room){room=distance;best=test;}
        }
        return best;
    }
    void Clearances(){
        int count=Physics.OverlapSphereNonAlloc(center,.94f*scale,obstacles,Walls,QueryTriggerInteraction.Ignore);
        var across=plane*Vector3.right;
        var front=plane*Forward;
        float frontL=2,frontR=2,backL=2,backR=2;
        for(int i=0;i<count;i++){
            var c=obstacles[i];obstacles[i]=null;
            if(!(c is BoxCollider))continue;
            var nearest=c.ClosestPoint(center);
            var toward=nearest-center;
            float width=toward.magnitude;
            if(width<.01f||Abs(toward.y)>width*.834f)continue;
            var g=new Guard{axis=toward/width,range=width,wall=nearest};
            float fraction=Vector3.Dot(across,g.axis);
            // A narrow passage can have a wall behind the knees and a
            // cabinet in front of the cutting edge at the same time.
            float length=Vector3.Dot(front,g.axis);
            float port=width+fraction*.35f,starboard=width-fraction*.35f;
            float nose=length*.546f,back=length*.324f;
            if(port-nose<frontL){left=g;frontL=port-nose;}
            if(starboard-nose<frontR){right=g;frontR=starboard-nose;}
            if(port+back<backL){aftLeft=g;backL=port+back;}
            if(starboard+back<backR){aftRight=g;backR=starboard+back;}
        }
    }
    internal static float Mount(Creature f){
        bool pipe=f.victim==-2;
        if(f.state==BehaviourState.Falling)return f.hitHeight*(1-Ease(.036f,.586f,f.age));
        if(f.state==BehaviourState.Lured)return pipe?180:90;
        return pipe?180*(1-Ease(1.22f,1.877f,f.age)):90*(1-Ease(.776f,1.255f,f.age));
    }
    internal static Quaternion Plane(Creature f){
        var facing=Quaternion.Euler(0,f.yaw,0);
        bool suspended=f.state==BehaviourState.Lured||f.state==BehaviourState.Emerging||
            f.state==BehaviourState.Falling&&f.victim<=-2;
        if(!suspended)return facing;
        // A short rolling recovery during the free fall puts the legs beneath the armor.
        float mount=Mount(f);
        return facing*(f.victim==-2?Quaternion.AngleAxis(mount,Forward):Quaternion.Euler(mount,0,0));
    }
    internal static float Jump(float age){
        float u=Clamp01(age/JumpTime);
        return u>0&&u<1?4*u*(1-u):0;
    }
    internal static float Landing(float age){
        float u=Clamp01(age/.348f);return Sin(u*PI)*(1-.28f*u);
    }
    internal Vector3 origin,center;
    internal Quaternion plane,carapace;
    internal float scale,coil,jump,cut,recovery,fall,shock,pitch,arrival,open,feed,gnaw;
    internal float display,clap,dart,low;
    internal int id;
    internal struct Arm {
        internal Vector3 socket,elbow,wrist,hinge,tip,edge;
        internal Quaternion upper,fore,palm,blade;
    }
    internal Vector3 Point(Vector3 local){
        return center+carapace*((local-Up*.323f)*scale);
    }
    internal Arm MakeArm(int s){
        float r=s;
        bool major=s>0;
        var guard=major?right:left;
        float sweep=r*(1.65f+coil*22.5f+open*4.3f-jump*4.2f-cut*8f+9*recovery+9.5f*fall+feed*(8.31f-gnaw*5));
        float raise=(major?1:0)*2.8f+coil*26+open*6.4f+jump*5.8f+cut*10.2f-13.2f*recovery+shock*16.1f+feed*(16.3f+gnaw*(major?7.18f:-6.77f));
        // A threat display fans the cutting arm alone. The other chela
        // folds against the mouth before the sidestep, never a second leap.
        sweep+=r*(display*(major?21.4f:-5.1f)-clap*(major?9.7f:2.2f)-dart*5.2f);
        raise+=display*(major?30.3f:3.2f)-clap*(major?17f:2f)+dart*6.3f;
        sweep+=low*(major?17.3f:9.4f)-cut*low*24;
        raise+=low*(major?-12f:6.5f);
        float sag=fall*(major?85:76);
        var a=new Arm();
        a.upper=carapace*Quaternion.Euler(-raise*.54f+sag*.23f,sweep*.87f,r*(raise*.46f+sag*.12f));
        a.fore=carapace*Quaternion.Euler(-raise*.95f+sag*.56f,r*(-13*cut+1.22f)+sweep*.58f,r*(raise*.36f+sag*.32f));
        a.palm=carapace*Quaternion.Euler(-raise*.47f+sag*.39f,r*(7.9f*cut+5.1f*coil)+sweep*.624f,r*(-3.4f+raise*.35f+sag*.43f));
        float gape=21*coil+20.6f*open+13.2f*jump-38*cut-12*recovery-22.6f*fall+feed*(18.5f*gnaw-7.82f);
        gape+=display*(major?28.4f:8.6f)-clap*(major?41.3f:10f)-dart*14.5f;
        a.blade=a.palm*Quaternion.Euler(-.284f*gape,0,-r*gape*.8f);
        var h=new Vector3(r*.19f,.275f,.141f);
        var k=new Vector3(r*.409f,major?.196f:.234f,.305f);
        var w=new Vector3(r*.461f,major?.25f:.27f,.464f);
        var p=new Vector3(r*.351f,major?.293f:.321f,.615f);
        var start=p+new Vector3(r*.026f,.044f*(major?1:.837f),-.026f);
        var edge=p+new Vector3(-r*.283f,-.027f*(major?1:.837f),.089f);
        var tip=new Vector3(-r*.382f,-.03f,.169f)*(major?1:.88f)+new Vector3(r*.052f,0,-.021f);
        a.socket=Point(h);
        if(guard.Valid)a.upper=guard.Turn(a.socket,a.upper*((k-h)*scale),.086f)*a.upper;
        a.elbow=a.socket+a.upper*((k-h)*scale);
        if(guard.Valid)a.fore=guard.Turn(a.elbow,a.fore*((w-k)*scale),.079f)*a.fore;
        a.wrist=a.elbow+a.fore*((w-k)*scale);
        if(guard.Valid){
            for(int q=0;q<2;q++){
                var lead=a.palm*((start-w)*scale);
                var horn=lead+a.blade*(tip*scale);
                var thumb=a.palm*((edge-w)*scale);
                var reach=Vector3.Dot(lead-horn,guard.axis)<0?horn:lead;
                if(Vector3.Dot(thumb-reach,guard.axis)>0)reach=thumb;
                if(guard.Excess(a.wrist+reach,.047f)<=0)break;
                var turn=guard.Turn(a.wrist,reach,.049f);
                a.palm=turn*a.palm;a.blade=turn*a.blade;
            }
        }
        a.hinge=a.wrist+a.palm*((start-w)*scale);
        a.tip=a.hinge+a.blade*(tip*scale);
        a.edge=a.wrist+a.palm*((edge-w)*scale);
        return a;
    }
    internal static SurgeonPose Get(Creature f,int index,bool physical=true){
        var p=new SurgeonPose {origin=f.pos,plane=Plane(f),scale=Size(index),id=index};
        // The navigation plane is flat. Bring the shell, sight and shot
        // geometry up together when the animal steps onto the freight deck.
        if(f.pos.y<.04f)p.origin.y+=LowWater.Grade(f.pos.x,f.pos.z);
        float t=f.age;
        var act=f.state;
        bool active=act==BehaviourState.Strike;
        bool ready=act==BehaviourState.Windup;
        bool still=act==BehaviourState.Listen||act==BehaviourState.Stalk;
        p.coil=ready?Ease(0,.426f,t):active?1-Ease(0,.153f,t):0;
        p.jump=active?Jump(t):0;
        p.low=LowCut(f,index)?(active?1-Ease(.247f,JumpTime,t):p.coil):0;
        p.cut=active?Ease(.113f,.218f,t)*(1-Ease(.26f,.403f,t)):0;
        p.recovery=act==BehaviourState.Recover?Landing(t):0;
        p.fall=act==BehaviourState.Falling?Ease(.036f,.586f,t):0;
        p.shock=f.flinch;
        p.feed=act==BehaviourState.Retch?(f.victim==-1?1:1-Ease(.021f,.251f,t)):0;
        p.gnaw=Sin(5.3f*t+index)*.71f+Sin(17.35f*t)*.276f;
        p.open=still?(Ease(.23f,.667f,t)-Ease(.755f,1.193f,t))*.93f:0;
        if(act==BehaviourState.Retch&&f.victim!=-1)p.open=.81f*Sin(Clamp01(t/.536f)*PI);
        if(act==BehaviourState.Watch){
            p.display=Ease(0,.174f,t)*(1-Ease(.383f,.617f,t));
            p.clap=Ease(.175f,.24f,t)*(1-Ease(.257f,.346f,t))+.69f*Ease(.341f,.405f,t)*(1-Ease(.425f,.522f,t));
        }
        if(SurgeonPack.AtGate(f)){
            float beat=Repeat(t,2.76f+index*.413f);
            p.display=Ease(.158f,.466f,beat)*(1-Ease(.784f,1.14f,beat));
            p.clap=Ease(.482f,.557f,beat)*(1-Ease(.605f,.712f,beat));
            p.open=.786f*p.display;
        }
        if(act==BehaviourState.Withdraw)p.dart=Sin(PI*Clamp01(t/.492f));
        float run=Clamp01(f.speed/2.8f);
        p.arrival=act==BehaviourState.Emerging&&f.victim==-2?Landing(t-1.902f):0;
        float lift=p.jump*Lerp(Clamp((f.gaze.y-.35f)*.39f,.255f,.592f),.141f,p.low);
        float walk=run*(.006f*Sin(f.age*18f+.47f*index)-.011f);
        float h=.323f-.096f*p.coil-.052f*p.recovery-.045f*p.shock-.074f*p.arrival-.157f*p.fall+.141f*Sin(PI*p.fall)+walk-p.feed*(.044f+.011f*p.gnaw);
        h-=.048f*p.display+.039f*p.dart;
        p.center=p.origin+p.plane*(Up*(h*p.scale+lift)+Forward*((.059f*p.jump-.058f*p.coil)*p.scale));
        p.pitch=p.coil*(-9.8f)-p.jump*12.8f+7.1f*p.cut+7*p.recovery+10*p.shock-8*p.open+p.feed*(10.264f+3.31f*p.gnaw);
        p.pitch+=-6.8f*p.display+4.13f*p.clap-3.2f*p.dart+7.44f*p.low;
        bool dropped=act==BehaviourState.Falling&&f.victim<=-2;
        float roll=(dropped&&f.victim==-2?1:index%2==1?-1:1)*(3.6f*p.coil+4.9f*p.jump+176*p.fall)-9*f.hitSide*p.shock;
        if(dropped)roll+=21*Sin(p.fall*PI);
        roll+=p.feed*(3.79f*p.gnaw)+p.display*8.1f-4*p.clap-4.5f*p.low;
        float twist=1.6f*run*Sin(15*t)-7*f.hitSide*p.shock;
        twist+=p.low*(12.24f-22.3f*p.cut)-5.51f*p.display+3.76f*p.clap;
        p.carapace=p.plane*Quaternion.Euler(p.pitch+8*p.fall,twist,roll);
        if(physical&&act!=BehaviourState.Lured&&act!=BehaviourState.Emerging&&act!=BehaviourState.Falling)p.Clearances();
        return p;
    }
}
}
