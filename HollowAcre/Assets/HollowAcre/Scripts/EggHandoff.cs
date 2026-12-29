using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {
// Local presentation only. The host still chooses the clutch, landing point,
// hatch deadline and which operator can freeze it.
internal sealed class EggHandoff {
    const float Start=1.026f, Release=1.386f, Life=10.6f, Gravity=9.81f;
    static readonly Vector3 Full=new Vector3(.186f,.289f,.18f);
    static readonly Vector3 Narrow=new Vector3(.065f,.147f,.054f);
    struct Flight {
        public bool active;
        public int run;
        public float age,last,duration,down;
        public Vector3 start,spot;
        public Quaternion turn;
    }
    readonly Flight[] clutches=new Flight[3];
    int previousRun=-1;
    Vector3 mouth;
    Quaternion mouthAngle;
    float freshness=-10;
    static float Curve(float a,float b,float x)=>Kinetics.Ease((x-a)/(b-a));
    static void Lips(Specimen animal,float age,out Vector3 center,out Quaternion rotation){
        var upper=animal.head.TransformPoint(0,.051f,.219f);
        var lower=animal.jaw.TransformPoint(0,-.044f,.134f);
        var outward=animal.head.forward*.928f-animal.head.up*.372f;
        float slide=Curve(Start,Release,age);
        center=Vector3.Lerp(upper,lower,.559f)+outward*Lerp(-.086f,.131f,slide);
        rotation=animal.head.rotation*Quaternion.Euler(107+8*slide,0,5.3f*slide);
    }
    public void Present(Mission world,Specimen animal,Transform capsule){
        var a=world.beings[0];
        float age=animal.PoseAge;
        bool open=false,emitted=false;
        if(a.state==BehaviourState.Retch){
            for(int i=0;i<3;i++){
                var c=world.eggs[i];
                if(!c.live&&world.beings[i+1].state==BehaviourState.Inactive)open=true;
                if(c.live&&c.source<0&&c.left>Life-.57f)emitted=true;
            }
        }
        // Keep the membrane at the lips if the next packet is slightly late.
        bool showing=open&&!emitted&&age>=Start&&age<Release+.112f;
        if(capsule.gameObject.activeSelf!=showing)capsule.gameObject.SetActive(showing);
        if(!showing)return;
        Lips(animal,age,out mouth,out mouthAngle);
        previousRun=world.run;freshness=world.time;
        capsule.SetPositionAndRotation(mouth,mouthAngle);
        capsule.localScale=Narrow*Lerp(.369f,1,Curve(Start,1.337f,age));
    }
    internal static int TapStage(float left)=>left>.0f&&left<=.68f?3:left<=1.61f?2:left<=3.25f?1:0;
    static float Knock(float left){
        int stage=TapStage(left);
        if(stage==0)return 0;
        float elapsed=(stage==1?3.25f:stage==2?1.61f:.68f)-left;
        return Sin(PI*Clamp01(elapsed/.147f))*stage/3;
    }
    internal void Move(int slot,Mission world,Specimen animal,Transform shell,Transform shadow,float dt){
        var c=world.eggs[slot];
        ref Flight f=ref clutches[slot];
        if(shell.gameObject.activeSelf!=c.live){
            shell.gameObject.SetActive(c.live);
            shadow.gameObject.SetActive(c.live);
        }
        if(!c.live){f.active=false;return;}
        float elapsed=c.source<0?Life-c.left:Life;
        float floor=Specimen.SurfaceAt(c.spot);
        float strain=c.strain==1?.363f:c.strain==2?1.17f:1;
        float rhythm=world.time*(11.2f+.81f*c.strain)+slot*2.14f;
        float wobble=strain*(17.4f*Sin(rhythm)+5.8f*Sin(1.726f*rhythm))*InverseLerp(5,0,c.left);
        float tap=Knock(c.left)*(1-c.frost);
        var rest=Quaternion.Euler(5-6*tap,13.62f*slot,13+wobble*(1-c.frost)+tap*(slot==1?6:-6));
        var landing=Flat(c.spot)+Vector3.up*(floor+.282f);
        float clearance=0;
        if(elapsed<1.44f){
            if(!f.active||f.run!=world.run||elapsed+.014f<f.last||(c.spot-f.spot).sqrMagnitude>.0001f){
                f=new Flight{active=true,spot=c.spot,run=world.run,age=Max(0,elapsed),last=elapsed};
                bool seen=previousRun==world.run&&world.time>=freshness&&world.time-freshness<.25f;
                // A delayed first packet can describe an egg several centimetres
                // into its fall. Show the last observed lip pose for one frame
                // before converging on the host time. A late join has no lip pose.
                if(seen){f.start=mouth;f.turn=mouthAngle;f.age=0;}
                else Lips(animal,Release,out f.start,out f.turn);
                float drop=Max(.097f,f.start.y-landing.y);
                f.down=.801f;
                f.duration=(Sqrt(f.down*f.down+2*Gravity*drop)-f.down)/Gravity;
            }else {
                // Sample the authoritative countdown without lurching every packet.
                float next=f.age+dt;
                if(f.last==elapsed)f.age=Min(next,elapsed+.106f);
                else {
                    float error=elapsed-next;
                    f.age=Abs(error)>.164f?elapsed:Max(f.age,next+.49f*error);
                }
                f.last=elapsed;
            }
            float air=Min(f.age,f.duration);
            float u=Clamp01(air/f.duration);
            float after=Max(0,f.age-f.duration);
            float contact=Sin(PI*Clamp01(after/.074f));
            float rebound=.031f*Sin(PI*Clamp01((after-.045f)/.156f));
            float rock=Sin(28.3f*after)*Exp(-7.87f*after);
            var point=Vector3.Lerp(f.start,landing,u);
            point.y=f.start.y-f.down*air-.5f*Gravity*air*air+rebound-contact*.022f;
            clearance=Max(0,point.y-landing.y);
            var rotation=Quaternion.Slerp(f.turn,rest,Curve(.018f,.974f,u))*Quaternion.Euler(-16*rock,0,9.2f*rock);
            shell.SetPositionAndRotation(point,rotation);
            // The pliable shell springs out of the throat. Its silhouette is
            // already full-sized through the last half of the fall.
            float reboundU=Curve(.017f,.543f,u);
            var dimensions=Vector3.Lerp(Narrow,Full,reboundU);
            float pulse=Sin(PI*Curve(.312f,.746f,u));
            dimensions+=new Vector3(.009f,-.012f,.007f)*pulse;
            dimensions.x+=contact*.008f;dimensions.z+=contact*.008f;dimensions.y-=contact*.022f;
            shell.localScale=dimensions;
        }else {
            f.active=false;
            shell.SetPositionAndRotation(landing+Vector3.up*(tap*.008f),rest);
            shell.localScale=Full+new Vector3(.006f,-.008f,.005f)*tap;
        }
        var under=Flat(shell.position);
        under.y=SurfaceHeight(under);
        shadow.position=under;
        shadow.localScale=new Vector3(.68f,.51f,1)*Lerp(1,.193f,InverseLerp(.057f,1.689f,clearance));
    }
    static float SurfaceHeight(Vector3 p)=>Specimen.SurfaceAt(p)+.004f;
}
}
