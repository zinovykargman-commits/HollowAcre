using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
using static HollowAcre.Letter;
using static UnityEngine.Mathf;
namespace HollowAcre {
// One working spring escapement moves between the three buildings. The clock
// belongs to the room, including while the player who wound it is leaving.
public sealed partial class Mission {
    public float timerAt=-1;
    public int TimedNest=>(run+2)%3;
    public bool Timing=>!deep&&timerAt>=0&&!Cold(TimedNest);
    public bool Latched=>Timing&&time>=timerAt;
}
public partial class Simulation {
    bool ArmClock(int i,FieldOrder order){
        var w=state;
        if(w.deep||w.timerAt>=0||w.Cold(w.TimedNest))return false;
        var p=team[i];int k=w.TimedNest;
        var handle=TripClock.Handle(k);
        var pulled=handle+TripClock.Out(k)*TripClock.Length;
        var palm=order.hand==0?p.left:p.right;
        if((order.pos-pulled).sqrMagnitude>.0484f||(palm-handle).sqrMagnitude>.55f||
           !Tasks.Reach(handle,p,k,.08f)||Physics.Linecast(p.head,handle,Walls,QueryTriggerInteraction.Ignore))return false;
        w.timerAt=w.time+4f;return true;
    }
}
sealed class TripClock {
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    public const float Length=.16f;
    public static Vector3 Out(int k)=>k==1?-X:X;
    public static Vector3 Handle(int k)=>Plan.Stations[k]-Y*.133f+Out(k)*.462f;
    readonly Transform root,pull,needle,pin;
    readonly TextMesh plate;
    int tick=-1;
    float last;
    public void Reset(){
        root.gameObject.SetActive(false);tick=-1;last=0;
    }
    static void Cast(Transform dest,Transform parts){
        var shapes=parts.GetComponentsInChildren<MeshFilter>();
        var instances=new CombineInstance[shapes.Length];
        for(int i=0;i<shapes.Length;i++){
            instances[i].mesh=shapes[i].sharedMesh;
            instances[i].transform=dest.worldToLocalMatrix*shapes[i].transform.localToWorldMatrix;
        }
        var mesh=new Mesh{name="Timer hardware"};mesh.CombineMeshes(instances,true,true);
        Draw(dest,mesh,iron);parts.gameObject.SetActive(false);Object.Destroy(parts.gameObject);
    }
    public TripClock(Transform parent){
        root=Node("Clockwork delay",parent);
        var parts=Node("Valve body",root);
        Transform Block(float x,float y,float z,float a,float b,float c,string ink,float grain=.51f)=>
            Solid(parts,"Plate",new Vector3(x,y,z),new Vector3(a,b,c),ink,grain);
        void Rod(Vector3 p,Vector3 q,float d,string ink,float grain=.45f){
            var t=Solid(parts,"Barrel",(p+q)*.5f,new Vector3(d,(q-p).magnitude*.5f,d),ink,grain,PrimitiveType.Cylinder);
            t.localRotation=Quaternion.FromToRotation(Y,q-p);
        }
        const string green="4f584a",dark="1f231f",brass="b2925b",steel="a4a598",ochre="e8a239";
        Block(0,-.019f,.127f,.357f,.211f,.062f,dark);
        Block(0,-.018f,.096f,.337f,.194f,.042f,green);
        Block(0,-.084f,.07f,.292f,.041f,.012f,"27261f");
        for(int i=-1;i<=1;i+=2){
            Rod(X*i*.085f+Z*.079f,X*i*.085f+Z*.039f,.051f,brass);
            Rod(X*i*.085f+Z*.041f,X*i*.085f+Z*.036f,.036f,dark);
            for(int j=-1;j<=1;j+=2){
                var a=new Vector3(i*.152f,j*.073f-.015f,.075f);
                Rod(a,a-Z*.009f,.014f,steel);
            }
        }
        var center=Y*.026f;
        Rod(center+Z*.078f,center+Z*.059f,.09f,brass);
        Rod(center+Z*.059f,center+Z*.057f,.078f,"dfd4ae");
        for(int j=-4;j<=4;j++){
            var r=Quaternion.Euler(0,0,j*31);
            var at=center+r*Y*.031f;
            Block(at.x,at.y,.054f,.0036f,.009f,.002f,j>2?"8c2e1e":dark).localRotation=r;
        }
        Cast(root,parts);
        needle=Node("Spring",root,center+Z*.051f);
        Solid(needle,"Pointer",Y*.012f,new Vector3(.0044f,.037f,.0037f),"69291d");
        plate=Label(root,"PULL   /   4 SEC",new Vector3(0,-.084f,.061f),.022f,"ffc968",true);
        pull=Node("Bow",root);
        parts=Node("Pull lever",pull);
        for(int i=-1;i<=1;i+=2){
            Rod(X*i*.085f-Z*.006f,X*i*.085f+Z*.221f,.016f,steel,.24f);
            Rod(X*i*.085f-Z*.003f,X*i*.085f+Z*.025f,.032f,dark);
        }
        Rod(-X*.107f,X*.107f,.038f,"9f692d");
        Rod(-X*.094f,X*.094f,.042f,ochre);
        for(int i=-4;i<=4;i++)Rod(X*(i*.019f-.002f),X*(i*.019f+.001f),.044f,"a87331");
        Cast(pull,parts);
        pin=Solid(root,"Armed",new Vector3(-.105f,.051f,.066f),new Vector3(.052f,.011f,.011f),"ff922e",1.46f);
        Reset();
    }
    public void Tick(Mission w,Vector3 eye,float local,float dt,Soundscape mix){
        int k=w.TimedNest;
        var handle=Handle(k);
        bool close=(eye-handle).sqrMagnitude<153;
        if(root.gameObject.activeSelf!=close)root.gameObject.SetActive(close);
        if(!close)return;
        root.SetPositionAndRotation(handle,Quaternion.LookRotation(-Out(k)));
        bool running=w.Timing&&!w.Latched;
        float progress=running?Clamp01((w.timerAt-w.time)*.25f):0;
        float val=running?.48f+.52f*progress:w.Latched?.485f:local;
        last=MoveTowards(last,val,dt*(running?10:6.4f));
        pull.localPosition=-Z*(last*Length);
        needle.localRotation=Quaternion.Euler(0,0,122-244*(running?progress:local));
        int step=w.Cold(k)?12:w.Latched?10:running?1+FloorToInt((1-progress)*8):0;
        if(step!=tick){
            if(tick>=0&&step>0&&step<=10){
                mix.Play(step==10?"rack":"latch",handle,step==10?.712f:.47f,step==10?.734f:step%2==1?1.243f:.943f,9);
            }
            tick=step;
            Change(plate,step==12?"COLD":step==10?(w.blackout&&w.powered>=0&&w.powered!=k?"QUEUED":"AUTO"):step==0?"PULL   /   4 SEC":"START     "+CeilToInt(4*progress));
        }
        if(w.Latched&&w.powered==k&&plate.text=="QUEUED")Change(plate,"AUTO");
        bool blink=w.Latched||running&&step%2==1;
        if(blink!=pin.gameObject.activeSelf)pin.gameObject.SetActive(blink);
    }
}
public partial class Operation {
    TripClock trip;
    int winding=-1;
    float cable,deniedUntil;
    Vector3 holdAt;
    void TimerHand(bool active){
        if(!active||world.deep||world.phase!=Phase.Field||world.Cold(world.TimedNest)||world.timerAt>=0||clock<deniedUntil){
            winding=-1;cable=0;return;
        }
        int k=world.TimedNest;
        var spot=TripClock.Handle(k);
        if((pilot.p.head-spot).sqrMagnitude>3.16f){winding=-1;cable=0;return;}
        if(winding<0){
            for(int j=0;j<2;j++){
                var h=j==0?pilot.l:pilot.r;
                if(!h.pinch||!HandFree(h)||heldRescue>=0||(h.pose.position-spot).sqrMagnitude>.0117f||
                   !Sidearm.CanTouch(pilot.p.head,h.pose.position))continue;
                holdAt=h.pose.position;winding=j;h.Pulse(.218f,.052f);sound.UI("take",.34f,1.19f);break;
            }
        }
        if(winding<0)return;
        var hand=winding==0?pilot.l:pilot.r;
        var delta=hand.pose.position-holdAt;
        float amount=Vector3.Dot(TripClock.Out(k),delta);
        if(!hand.grab||!HandFree(hand)||(delta-TripClock.Out(k)*amount).sqrMagnitude>.046f||amount<-.12f){
            winding=-1;cable=0;return;
        }
        hand.reserved=true;cable=Clamp01(amount/TripClock.Length);
        if(cable<.85f)return;
        if(SendGear(5,winding,hand.pose.position)){
            hand.Pulse(.609f,.082f);deniedUntil=clock+.456f;
        }
        winding=-1;cable=0;
    }
}
}
