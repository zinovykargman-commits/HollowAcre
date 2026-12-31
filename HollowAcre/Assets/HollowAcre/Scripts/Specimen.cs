using System;
using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Kinetics;
using static UnityEngine.Mathf;
namespace HollowAcre {
public enum BehaviourState { Inactive, Stalk, Listen, Chase, Windup, Strike, Recover, Retch, Stun, Lured, Contained, Emerging, Falling, Watch, Withdraw, Investigate, Breakout }
// A shot uses the pose visible on the last frame. Never replicate these
// samples or accept a hit location from a remote player.
internal struct LimbPose {
    internal Vector3 hip,knee,ankle,foot,shoulder,elbow,wrist;
    internal Vector3 palm,inner,longTip,outer;
    internal Quaternion hand;
}
internal struct HitPose {
    internal LimbPose[] limbs;
    internal Quaternion look;
    internal Vector3 skull,shoulder,root;
    internal float age;
    internal BehaviourState state;
    internal bool Fresh(Creature b)=>state!=BehaviourState.Inactive&&state==b.state&&
        Abs(b.age-age)<.152f&&(b.pos-root).sqrMagnitude<.7396f;
}
[Serializable]
public class Creature {
    public Vector3 pos,gaze;
    public float yaw,age,flinch,speed,hp;
    public float hitSide,hitHeight,driveSide;
    public bool copying;
    public float staggerSpan;
    internal const float PushOff=.461f;
    public int victim=-1,eventId;
    public BehaviourState state;
    [NonSerialized] internal HitPose sample;
    internal void SampleHitPose(Specimen rig){
        sample.state=state;sample.root=pos;sample.age=age;
        sample.skull=rig.head.TransformPoint(0,.14f,.028f);
        sample.look=rig.lookRotation;sample.limbs=rig.limbs;
        sample.shoulder=rig.chest.TransformPoint(0,.11f,.04f);
    }
    public bool Alive=>state!=BehaviourState.Inactive&&state!=BehaviourState.Falling;
    // Both visual and sound clients derive the same inhalation from the
    // replicated event, including a late arrival in the middle of a search.
    internal const float NoseCue=.215f;
    internal bool SamplesAir=>gaze.y<.634f||(eventId&2)==0;
    internal float FirstSniff=>gaze.y<.634f?.486f:NoseCue;
    public bool Hostile=>state==BehaviourState.Breakout||state==BehaviourState.Chase||state==BehaviourState.Windup||state==BehaviourState.Strike;
    public void Enter(BehaviourState target){
        state=target;age=0;eventId++;sample=default;
    }
}
public sealed partial class Specimen {
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    static Material dermis;
    public static Material Tissue{
        get{
            if(dermis)return dermis;
            var shader=Resources.Load<Shader>("Shaders/Corium");
            var source=Resources.Load<TextAsset>("Art/Corium");
            byte[] raw=source?source.bytes:null;
            if(!shader||!shader.isSupported||raw==null||raw.Length!=1024*1024*4){
                Debug.LogWarning("3199 skin fallback");
                return dermis=Art.flesh;
            }
            var map=new Texture2D(1024,1024,TextureFormat.RGBA32,true,true){
                name="3199 / subdermis",filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Repeat};
            map.SetPixelData(raw,0);
            map.Apply(true,true);
            Resources.UnloadAsset(source);
            dermis=new Material(shader){name="3199 / tissue",enableInstancing=true};
            dermis.SetTexture("_Corium",map);
            return dermis;
        }
    }
    // Reuse joint coordinates already solved for the render pose.
    internal readonly LimbPose[] limbs=new LimbPose[2];
    internal Quaternion lookRotation;
    readonly Model model;
    readonly SkinnedMeshRenderer distanceSkin;
    bool simplified;
    public readonly Transform root,head,jaw,throat,hips,chest;
    readonly Transform spine,gut,nape,shade;
    readonly Transform[] thigh=new Transform[2],knee=new Transform[2],ankle=new Transform[2],toe=new Transform[2];
    readonly Transform[] upper=new Transform[2],elbow=new Transform[2],wrist=new Transform[2],digit=new Transform[2];
    readonly Transform[] pupils=new Transform[2],lid=new Transform[2],hooks=new Transform[2],spurs=new Transform[2];
    readonly Transform[] crop=new Transform[3];
    readonly Vector3[] restingCrop=new Vector3[3];
    readonly Walker[] steps={new Walker(),new Walker()};
    readonly Transform[] contacts=new Transform[2];
    readonly Vector3 origin,gullet,restHead;
    Vector3 neckAnchor;
    bool fixedStare;
    readonly float scale,phase;
    public bool boot,step;
    public float PoseAge{get;private set;}
    BehaviourState sampledState;
    float sampledAge,previousHit,strikeSide=1;
    int attackForm;
    // The near shoulder absorbs a low hit. A high one throws the nape back
    // first, and the slower torso follows it. Repeated shots add momentum.
    Vector3 response,responseVelocity;
    void Recoil(Creature actor,float dt,bool reset){
        if(reset){response=responseVelocity=Vector3.zero;previousHit=0;}
        float pulse=actor.flinch-previousHit;
        previousHit=actor.flinch;
        if(pulse>.086f){
            float head=InverseLerp(1.97f,2.534f,actor.hitHeight);
            float height=InverseLerp(.242f,2.15f,actor.hitHeight);
            float amount=Lerp(16.5f,31.56f,InverseLerp(.084f,.58f,pulse));
            var force=new Vector3(Clamp(actor.hitSide,-1,1),.332f+height*.694f,head);
            responseVelocity=Vector3.ClampMagnitude(responseVelocity+force*amount,49.4f);
            weightMomentum.z-=Lerp(.19f,.84f,1-head);
        }
        if(response.sqrMagnitude+responseVelocity.sqrMagnitude<.000003f){response=responseVelocity=Vector3.zero;return;}
        float h=Min(.02f,dt/3);
        for(int i=0;i<3;i++){
            responseVelocity-=response*(279*h);
            responseVelocity*=Exp(-17.8f*h);
            response+=responseVelocity*h;
        }
    }
    // A client may see the same host snapshot for several display frames.
    // Advance through that interval and absorb a small correction on arrival.
    float FollowAge(Creature c,float dt,bool reset){
        if(reset||sampledState!=c.state||c.age+.01f<sampledAge)PoseAge=c.age;
        else {
            float next=PoseAge+dt;
            if(c.age==sampledAge)PoseAge=Min(next,c.age+.104f);
            else {
                float error=c.age-next;
                PoseAge=Abs(error)<.004f||Abs(error)>.21f?c.age:Max(PoseAge,next+error*.384f);
            }
        }
        sampledAge=c.age;sampledState=c.state;
        return PoseAge;
    }
    public Vector3 planted;
    public float trackYaw,trackSide;
    public float trackScale=>scale;
    public Vector3 Mouth=>head.TransformPoint(0,.04f,.214f);
    // Upper jaw and throat articulate from the actual dry vocal envelope.
    // Mechanically driven attack and retch poses reserve their own jaw travel.
    public void Voice(float amount){
        if(amount<.002f||fixedStare||fallen!=null&&fallen.active)return;
        float freedom=Clamp01(1-call);
        jaw.localRotation*=Quaternion.Euler(amount*freedom*17.7f,amount*.623f,0);
        throat.localScale=new Vector3(1+.037f*amount,1,1+.052f*amount);
    }
    public void Fixate(Vector3 point,float influence){
        for(int i=0;i<2;i++){
            var socket=pupils[i];
            Vector3 f=head.InverseTransformDirection(point-socket.position);
            float horizontal=Clamp(Atan2(f.x,Max(.012f,f.z))*Rad2Deg,-18,18);
            float vertical=Clamp(-Atan2(f.y,Max(.012f,Flat(f).magnitude))*Rad2Deg,-14,15);
            socket.localRotation=Quaternion.Slerp(socket.localRotation,Quaternion.Euler(vertical,horizontal,0),influence);
        }
    }
    float yaw,gait,v,tilt,listen,charge,retch,attack,hurt,call,blink,collapse,shiver;
    float sag,catchArm,bracingSide;
    float setWeight,bound;
    float glance,elevation,performanceTime,aimLow;
    float probing,stoop,drawAir,ear,reachDown;
    float testingSide=1;
    // A stationary foot bears the weight while the ears and neck go first.
    // The two short chest pulses follow the transients of the recorded breath.
    void TestAir(Creature m,float age,float dt,bool reset){
        bool checking=m.state==BehaviourState.Investigate;
        if(reset)probing=stoop=drawAir=ear=reachDown=0;
        if(!checking&&probing<.0005f&&stoop<.0005f&&Abs(ear)<.0005f&&reachDown<.0005f){
            probing=stoop=drawAir=ear=reachDown=0;return;
        }
        if(checking)testingSide=(m.eventId&1)==0?1:-1;
        float sneak=checking?Ease((age+.032f)/.471f):0;
        float bend=checking&&m.gaze.y<.634f?Ease((age-.094f)/.58f):0;
        float scentTime=age-m.FirstSniff;
        float sniff=checking&&m.SamplesAir?
            Pulse(scentTime,-.065f,.095f,.219f)+.87f*Pulse(scentTime,.176f,.327f,.514f):0;
        float toEar=checking?sneak*(1-1.34f*Ease((age-.97f)/.334f)):0;
        float rate=checking?18.9f:10.36f;
        probing=reset?sneak:Chase(probing,sneak,rate,dt);
        stoop=reset?bend:Chase(stoop,bend,rate,dt);
        drawAir=reset?sniff:Chase(drawAir,sniff,30,dt);
        ear=reset?toEar:Chase(ear,toEar,rate,dt);
        float fingertip=checking?bend*Pulse(age,.41f,.98f,1.965f):0;
        reachDown=reset?fingertip:Chase(reachDown,fingertip,rate,dt);
    }
    Vector3 old,vel,weightShift,weightMomentum,delayedSpeed;
    float saccade,stance,heft;
    int next;
    public Specimen(Transform parent,int id){
        model=MeshFile.Read("Art/Specimen").Spawn(parent,Tissue);
        var near=model.skin;
        PrepareSkin();
        var far=distanceSkin=Node("Distance skin",near.transform.parent,near.transform.localPosition).gameObject.AddComponent<SkinnedMeshRenderer>();
        far.sharedMesh=MeshFile.Read("Art/WorldSpecimen")["Skin"].mesh;
        far.sharedMaterial=near.sharedMaterial;far.bones=near.bones;far.rootBone=near.rootBone;
        far.localBounds=near.localBounds;far.quality=SkinQuality.Bone2;Quiet(far);far.enabled=false;
        root=model.root;root.name=id==0?"3199 / Adult":"3199 / Brood "+id;
        scale=id==0?1:.429f+.019f*id;phase=id*11.39f;
        hips=model["Hips"];spine=model["Spine"];chest=model["Chest"];
        throat=model["Throat"];nape=model["Nape"];head=model["Head"];jaw=model["Jaw"];gut=model["Gullet"];
        model.Parent("Spine","Hips");model.Parent("Chest","Spine");model.Parent("Throat","Chest");
        model.Parent("Nape","Throat");model.Parent("Head","Nape");model.Parent("Jaw","Head");model.Parent("Gullet","Spine");
        for(int i=0;i<3;i++){
            string node="Crop"+i;
            if(!model.Has(node))continue;
            model.Parent(node,i==0?"Spine":i==1?"Chest":"Throat");
            crop[i]=model[node];restingCrop[i]=crop[i].localPosition;
        }
        for(int i=0;i<2;i++){
            string s=i==0?".L":".R";
            pupils[i]=model["Eye"+s];model.Parent("Eye"+s,"Head");
            if(model.Has("Blink"+s)){lid[i]=model["Blink"+s];model.Parent("Blink"+s,"Head");}
            if(model.Has("Hook"+s)){
                hooks[i]=model["Hook"+s];spurs[i]=model["Spur"+s];
                model.Parent("Hook"+s,"Digits"+s);model.Parent("Spur"+s,"Digits"+s);
            }
            model.Parent("Arm"+s,"Chest");model.Parent("Elbow"+s,"Arm"+s);model.Parent("Wrist"+s,"Elbow"+s);model.Parent("Digits"+s,"Wrist"+s);
            model.Parent("Femur"+s,"Hips");model.Parent("Knee"+s,"Femur"+s);model.Parent("Ankle"+s,"Knee"+s);model.Parent("Toes"+s,"Ankle"+s);
            thigh[i]=model["Femur"+s];knee[i]=model["Knee"+s];ankle[i]=model["Ankle"+s];toe[i]=model["Toes"+s];
            upper[i]=model["Arm"+s];elbow[i]=model["Elbow"+s];wrist[i]=model["Wrist"+s];digit[i]=model["Digits"+s];
            contacts[i]=SoftShadow(root,.39f,.694f);
            shoulderRest[i]=upper[i].localPosition;
        }
        origin=hips.localPosition;gullet=gut.localPosition;restHead=head.localPosition;
        shade=SoftShadow(root,1.935f,1.617f);root.localScale=Vector3.one*scale;
        model.Show(false);
    }
    public void Detail(float distance){
        float threshold=scale*(Quest2?8.15f:11.8f);
        bool far=distance>threshold+(simplified?-.82f:.82f);
        if(far!=simplified){model.skin.enabled=!far;distanceSkin.enabled=far;simplified=far;}
    }
    public void Hide(){ClearMarks();if(fallen!=null&&fallen.active)fallen.Reset();boot=false;model.Show(false);}
    float Chase(float a,float b,float k,float dt)=>boot?Mathf.Lerp(a,b,Damp(k,dt)):b;
    static float Pulse(float t,float on,float peak,float off){
        return t<peak?Ease((t-on)/(peak-on)):1-Ease((t-peak)/(off-peak));
    }
    // Before the first render (or in a simulation without renderers), follow
    // the main phases of the same animation. Positions are in rig space.
    internal static HitPose EstimateHitPose(Creature b,int index,Quaternion facing,float size){
        float t=b.age,run=Clamp01(b.speed*.374f);
        var h=new Vector3(0,2.59f-.24f*run,.25f+.171f*run);
        switch(b.state){
        case BehaviourState.Investigate:
            // Only the unsampled frame after join / migration uses this.
            // Match the stop, shoulder drop and side tilt of the live rig
            // so a shot at a lowered head does not pass above the body.
            bool floor=b.gaze.y<.634f;
            float leanIn=Ease((t-.047f)/.422f);
            float dip=Ease((t-.146f)/.471f);
            float straighten=Ease((t-.987f)/.417f);
            float sign=(b.eventId&1)==0?1:-1;
            float lateral=sign*((floor?-.231f:-.183f)*leanIn+.279f*straighten);
            h=floor?new Vector3(lateral,2.391f-.481f*dip,.439f+.388f*dip+.063f*straighten):
                new Vector3(lateral,2.591f-.146f*leanIn-.237f*run,.208f+.259f*leanIn+.159f*run);
            var shoulder=floor?new Vector3(lateral*.324f-.027f*sign,1.727f-.256f*dip,.011f+.213f*dip):
                new Vector3(lateral*.173f,1.836f-.114f*leanIn-.113f*run,.168f*leanIn);
            var foot=b.pos+Y*Yard.WalkHeight(b.pos.x,b.pos.z);
            return new HitPose{skull=foot+facing*(h*size),shoulder=foot+facing*(shoulder*size)};
        case BehaviourState.Windup:
            h=new Vector3(.04f,2.46f,.43f-.355f*Ease(t/.44f));break;
        case BehaviourState.Strike:
        case BehaviourState.Recover:
            float side=Cos((b.yaw+index*11.39f)*.0873f)>0?1:-1;
            if(b.state==BehaviourState.Strike){
                float lean=Ease((t-.01f)/.119f);
                h=new Vector3(side*.363f*Ease((t-.061f)/.168f),2.43f-.751f*lean+.15f*Ease((t-.17f)/.14f),.14f+.831f*lean);
            }else{
                float rise=Ease(t/.586f);
                h=new Vector3(side*.348f*(1-Ease(t/.397f)),1.862f+.704f*rise,1.01f-.73f*rise);
            }
            if(index!=0)h+=new Vector3(0,.121f,-.147f);
            break;
        case BehaviourState.Retch:
            float fold=Pulse(t,.865f,1.39f,2.039f);
            float gulp=Pulse(t,.036f,.348f,.714f)+Pulse(t,.643f,.981f,1.283f);
            h=new Vector3(-.138f*fold,2.588f-.465f*fold,.208f+.667f*fold-.197f*gulp);
            break;
        case BehaviourState.Stun:
            float span=b.staggerSpan>1.67f?b.staggerSpan:2.64f;
            float drop=Ease(t/.587f)*(1-Ease((t-span+.98f)/.97f));
            h=new Vector3(-.066f+((b.eventId&1)==1?1:-1)*.34f*drop,2.42f-.543f*drop,.467f+.431f*drop);break;
        case BehaviourState.Emerging:
            float low=1-Ease(t/.98f);
            h=new Vector3(.051f,2.617f-1.257f*low,.194f+.94f*(1-Ease((t-.109f)/.857f)));break;
        }
        var chest=new Vector3(h.x*.24f,1.84f-.53f*(2.59f-h.y),.018f+Max(0,h.z-.33f)*.42f);
        return new HitPose{skull=b.pos+facing*(h*size),shoulder=b.pos+facing*(chest*size)};
    }
    // Each sole alternates between a fixed contact and an arcing free phase.
    // Fast turns and the shorter brood stride need a little flight time. The
    // arriving toe commits its landing before the opposite heel lifts off.
    // The physics plane cannot locate the underside of a toe on a door sill.
    public static float SurfaceAt(Vector3 p)=>Yard.Grade(p.x,p.z);
    static bool Sill(Vector3 at){
        float x=Abs(at.x);
        return x<2.69f&&Abs(at.z-13.82f)<.835f||Abs(x-12.8f)<1.31f&&Abs(at.z+1.91f)<2.1f;
    }
    void SettleSill(ref Vector3 contact,float angle,float s){
        // Aiming exactly at the lip can leave only the very tip of a claw
        // supporting the whole foot. Clear that edge before committing a step.
        if(Abs(contact.z-13.7f)>.84f||Abs(contact.x)>2.57f)return;
        float dir=Cos(angle*Deg2Rad);
        if(Abs(dir)<.54f)return;
        float x=contact.x,z=contact.z;
        bool Lip(float at)=>Abs(Yard.Grade(x,at-.018f)-Yard.Grade(x,at+.018f))>.034f;
        float tip=z+scale*(.462f*dir-.031f*s*Sin(angle*Deg2Rad));
        if(Lip(tip))contact.z+=Sign(dir)*.039f;
        if(Lip(contact.z))contact.z+=Sign(dir)*.039f;
    }
    float AnkleHeight(Vector3 at,float angle,float s){
        // The load-bearing pad is 21 cm in front of the ankle pivot. The three
        // spread claws can bridge a rut or a sill while this pad is in the air.
        float a=angle*Deg2Rad,dx=Sin(a)*scale,dz=Cos(a)*scale;
        float Under(float z,float x=0)=>Yard.Grade(at.x+dx*z+dz*x*s,at.z+dz*z-dx*x*s);
        float floor=Under(.2133f,.0131f);
        bool sill=Sill(at);
        if(sill||floor<0){
            floor=Max(floor,Under(.091f,.016f)-.009f*scale);
            floor=Max(floor,Under(.4622f,.0304f)-.0086f*scale);
            floor=Max(floor,Under(.4106f,-.078f)-.0086f*scale);
            floor=Max(floor,Under(.4106f,.14f)-.0086f*scale);
        }
        if(sill){
            floor=Max(floor,Under(-.004f,.005f)-.047f*scale);
            floor=Max(floor,Under(.042f,.0013f)-.022f*scale);
            floor=Max(floor,Under(.163f,.021f)-.003f*scale);
            floor=Max(floor,Under(.313f,.024f)-.013f*scale);
        }
        return floor+.1468f*scale;
    }
    readonly float[] swingTime=new float[2],holdTime=new float[2],toeLift=new float[2];
    float footSink,angular;
    Vector3 counterbalance;
    void Feet(Quaternion face,Vector3 forecast,float dt,bool reset,float lurch){
        float rate=forecast.magnitude;
        float gaitSpeed=rate/scale+Abs(angular)*.00516f;
        float stride=InverseLerp(.19f,4.24f,gaitSpeed);
        float span=Lerp(.358f,.201f,stride)*Sqrt(scale);
        float duration=Min(span,.462f/Max(.55f,gaitSpeed)+.134f*Sqrt(scale));
        float support=Min(duration,.658f/Max(.19f,gaitSpeed));
        float release=.5f+.5f*support/duration;
        float urgency=InverseLerp(.51f,3.067f,gaitSpeed);
        float current=Max(1e-4f,scale);
        float spread=.313f+.061f*charge+.073f*hurt+.024f*attack;
        int first=next;
        for(int j=0;j<2;j++){
            int i=(j+first)%2;
            float s=2*i-1;
            var foot=steps[i];
            var other=steps[1-i];
            var offset=new Vector3(s*spread,0,-.083f+.062f*s*(1-.65f*urgency)+lurch*.636f+.092f*attack*s)*scale;
            offset.z+=scale*(s*.169f*setWeight+.057f*Abs(setWeight));
            offset.x+=scale*s*.034f*Abs(setWeight);
            Vector3 home=root.position+face*offset;
            float targetYaw=yaw+s*(9.61f-4.3f*urgency);
            if(reset){
                SettleSill(ref home,targetYaw,s);
                home.y=AnkleHeight(home,targetYaw,s);
                foot.Place(home,targetYaw);holdTime[i]=1;
                continue;
            }
            if(!foot.stepping){
                holdTime[i]+=dt;
                float lag=GroundDistance(home,foot.point)/current;
                float rotation=Abs(DeltaAngle(foot.angle,targetYaw));
                float trailing=Vector3.Dot(Flat(home-foot.point),forecast)/Max(.001f,rate*current);
                bool behind=trailing>.046f||rate<.294f||rotation>18;
                bool catchUp=trailing>.387f||lag>.588f;
                float threshold=Lerp(.152f,.089f,urgency);
                if(!other.stepping&&holdTime[1-i]>.105f&&rate>.21f)threshold=.069f;
                bool lift=lag>threshold&&behind||rotation>32||lag>.417f;
                bool takeOff=!other.stepping||other.alpha>=release-.037f||catchUp&&other.alpha>.424f;
                if(lift&&takeOff&&holdTime[i]>Min(.052f,support*.492f)){
                    swingTime[i]=duration;
                    if(!other.stepping&&holdTime[1-i]>.105f&&rate>.5f)
                        swingTime[i]=Max(.086f,Min(duration,.32f/gaitSpeed));
                    toeLift[i]=Lerp(.058f,.157f,urgency)*scale+(Sill(home)?.056f:0);
                    foot.Step(home);next=1-i;
                }
            }
            if(!foot.stepping)continue;
            // Update a landing for a bend in the route or sudden deceleration.
            // The tip is fixed for the last fifth of the contact approach.
            swingTime[i]=Min(swingTime[i],duration*1.07f);
            float remaining=swingTime[i]*(1-foot.alpha);
            float lead=remaining+.508f*support;
            float bend=Clamp(angular*lead,-52,52);
            var shift=Quaternion.Euler(0,bend*.441f,0)*forecast*lead;
            var anticipated=root.position+shift+Quaternion.Euler(0,yaw+bend,0)*offset;
            float aim=targetYaw+.771f*bend;
            if(foot.alpha<.802f){
                anticipated.y=AnkleHeight(anticipated,aim,s);
                float adjust=foot.alpha==0?1:Damp(22.6f,dt)*(1-Ease((foot.alpha-.58f)/.24f));
                foot.to=Vector3.Lerp(foot.to,anticipated,adjust);
            }
            if(foot.alpha>.62f||foot.alpha+dt/swingTime[i]>=1){
                SettleSill(ref foot.to,aim,s);
                foot.to.y=AnkleHeight(foot.to,aim,s);
            }
            if(foot.Tick(aim,swingTime[i],toeLift[i],dt)){
                foot.point.y=AnkleHeight(foot.point,foot.angle,s);
                step=true;planted=foot.point;trackYaw=foot.angle;trackSide=s;holdTime[i]=0;
            }else if(Sill(foot.point)||foot.alpha<.155f||foot.alpha>.916f){
                float toe=Max(0,Sin(foot.alpha*PI*2))*(Sill(foot.point)?.085f:.067f)*scale;
                foot.point.y=Max(foot.point.y,AnkleHeight(foot.point,foot.angle,s)+toe);
            }
        }
        // Transfer weight toward the foot that is carrying it. This keeps the
        // shin its real length when braking or crossing a tight corner.
        var desired=Vector3.zero;
        for(int i=0;i<2;i++){
            var d=Flat(steps[i].point-thigh[i].position)/current;
            float distance=d.magnitude;
            if(distance>.445f)desired+=d*((distance-.445f)/distance)*.748f;
        }
        desired=Vector3.ClampMagnitude(desired,.234f);
        counterbalance=reset?Vector3.zero:Vector3.Lerp(counterbalance,desired,Damp(26,dt));
        hips.position+=counterbalance*scale;
        float lower=0;
        for(int i=0;i<2;i++){
            Vector3 r=(thigh[i].position-steps[i].point)/current;
            float reach=Sqrt(Max(.0001f,.986f*.986f-r.x*r.x-r.z*r.z));
            float slack=r.y-reach;
            lower=Max(lower,(slack+Sqrt(slack*slack+.00036f))*.5f);
        }
        footSink=reset?lower:Max(lower,Mathf.Lerp(footSink,0,Damp(8.4f,dt)));
        hips.position-=Y*Min(.301f,footSink)*scale;
    }

    public void Tick(Creature m,float dt,float clock,bool finalAttack=false){
        if(m==null||m.state==BehaviourState.Inactive){Hide();return;}
        model.Show(true);step=false;
        bool down=m.state==BehaviourState.Falling;
        if(fallen!=null&&fallen.active&&(!down||fallen.serial!=m.eventId||GroundDistance(old,m.pos)>1.78f)){
            fallen.Reset();boot=false;
        }
        bool reset=!boot||GroundDistance(old,m.pos)>1.78f;
        // Keep the actual loaded pose. A late join without one first solves
        // the skeleton below, then catches up the short local simulation.
        if(down&&!reset){Fall(m,dt);return;}
        bool watch=m.state==BehaviourState.Watch;
        // Let a final step settle before locking the entire pose. Only the
        // actual ocular bones follow a visible target during this interval.
        fixedStare=!reset&&watch&&sampledState==BehaviourState.Watch&&m.age>.472f&&
            !steps[0].stepping&&!steps[1].stepping&&(m.pos-old).sqrMagnitude<.000001f;
        if(fixedStare){
            FollowAge(m,dt,false);
            Fixate(m.gaze,Damp(13.44f,dt));return;
        }
        throat.localScale=Vector3.one;head.localPosition=restHead;
        if(reset){yaw=m.yaw;old=m.pos;root.position=m.pos;vel=weightShift=weightMomentum=delayedSpeed=Vector3.zero;}
        Vector3 travel=Flat(m.pos-old);old=m.pos;
        Vector3 previousRoot=root.position;
        float oldYaw=yaw;
        var ground=m.pos;
        if(!finalAttack)ground.y+=Yard.WalkHeight(ground.x,ground.z);
        root.position=reset?ground:Vector3.Lerp(root.position,ground,Damp(37,dt));
        yaw=Mathf.LerpAngle(yaw,m.yaw,Damp(24,dt));
        angular=reset?0:Mathf.Lerp(angular,Clamp(DeltaAngle(oldYaw,yaw)/Max(.003f,dt),-204,204),Damp(16.71f,dt));
        var face=Quaternion.Euler(0,yaw,0);
        root.rotation=face;
        var right=face*X;var forward=face*Z;
        vel=Vector3.Lerp(vel,Vector3.ClampMagnitude(travel/Max(.002f,dt),5.6f),Damp(14,dt));
        // A damped secondary motion follows the hips, with shorter travel on the brood.
        var accel=Quaternion.Inverse(face)*(vel-delayedSpeed);
        delayedSpeed=Vector3.Lerp(delayedSpeed,vel,Damp(5.7f,dt));
        var weightTarget=Vector3.ClampMagnitude(-accel*.019f,.083f);
        weightTarget.y+=.031f*Sin(gait*2-.47f)*v;
        for(int i=0;i<3;i++){
            float h=Min(.021f,dt/3);
            weightMomentum+=(weightTarget-weightShift)*(141*h);
            weightMomentum*=Exp(-10.3f*h);weightShift+=weightMomentum*h;
        }
        v=Chase(v,Clamp01(Max(vel.magnitude,m.speed)*.374f),12,dt);
        gait+=(travel.magnitude*4.924f/Max(.52f,scale));
        // Let the physiological cycle pause with the body. Otherwise the
        // first frame after a stare skips ahead several seconds in the wrist,
        // throat and breathing curves.
        performanceTime=reset||finalAttack?clock:performanceTime+dt;
        float t=performanceTime*(scale<1?1.23f:1)+phase;
        float breath=Sin(t*2.8f+Sin(t*.846f)*.28f)+.23f*Sin(t*5.6f+.423f);
        // Drive the lateral weight transfer from the supporting foot so a change
        // of direction or gait cannot send the belly over the airborne leg.
        float leftAir=steps[0].stepping?Sin(PI*steps[0].alpha):0;
        float rightAir=steps[1].stepping?Sin(PI*steps[1].alpha):0;
        stance=Chase(stance,leftAir-rightAir,21,dt);
        heft=Chase(heft,Max(leftAir,rightAir),20,dt);
        float roll=v*stance;
        float heave=(heft-1)*v;
        bool brace=m.state==BehaviourState.Windup;
        var sw=m.state==BehaviourState.Strike;
        bool wind=m.state==BehaviourState.Recover;
        bool sick=m.state==BehaviourState.Retch;
        bool writhing=m.state==BehaviourState.Contained;
        bool stunned=m.state==BehaviourState.Stun;
        // Consecutive attacks pass through wind-up, strike, recovery and
        // pursuit. The event number selects the same hand on every client,
        // including a late join in the middle of a swing.
        if((brace||sw||wind)&&(reset||sampledState!=m.state)){
            int cycle=Max(0,m.eventId-(sw?1:wind?2:0));
            int turn=Max(0,cycle-1)/4;
            strikeSide=((turn+cycle+(int)(phase*.23f))&1)==0?-1:1;
            attackForm=turn%3;
        }
        float age=FollowAge(m,dt,reset||finalAttack);
        TestAir(m,age,dt,reset||finalAttack);
        Recoil(m,dt,reset);
        float recoil=response.y,sideKick=response.x,headKick=response.z;
        listen=Chase(listen,m.state==BehaviourState.Listen?1:0,6.85f,dt);
        bool breakout=m.state==BehaviourState.Breakout;
        float coil=breakout?.933f*Pulse(age,0,.314f,.611f):0;
        // Push from the outside foot, then let the opposite shoulder lead
        // across the line. The skull still follows the last sighting.
        float plant=breakout?Ease(age/.218f)*(1-Ease((age-.363f)/.167f)):0;
        float drive=breakout?Pulse(age,.391f,.572f,.888f):0;
        if(reset){setWeight=0;bound=0;}
        setWeight=Chase(setWeight,m.driveSide*plant,23,dt);
        bound=Chase(bound,m.driveSide*drive,26,dt);
        charge=Chase(charge,brace?Ease(age/.56f):coil,brace||breakout?16:8,dt);
        float release=sw?Ease((age+.031f)/.204f):wind?1-Ease(age/.527f):0;
        attack=Chase(attack,release,sw?48:13.5f,dt);
        if(brace||reset&&sw)aimLow=scale<.8f?0:InverseLerp(1.736f,.876f,m.gaze.y-root.position.y);
        if(!brace&&!sw&&!wind)aimLow=0;
        // One compression per stagger. Weight gives way first, the forearm
        // catches up, then the neck unfolds before the legs straighten.
        if(reset){sag=catchArm=0;bracingSide=1;}
        if(stunned&&(reset||sampledState!=m.state||sag<.014f))
            bracingSide=(m.eventId&1)==1?1:-1;
        float recover=m.staggerSpan>1.67f?m.staggerSpan:2.64f;
        float braceIn=Ease((age-.041f)/.517f);
        float wakeUp=Ease((age-recover+.987f)/.937f);
        float compression=stunned?braceIn*(1-wakeUp):0;
        sag=Chase(sag,compression*(1-.238f*Ease((age-.66f)/Max(.41f,recover-1.54f))),stunned?13.53f:11.75f,dt);
        catchArm=Chase(catchArm,stunned?Ease((age-.184f)/.54f)*(1-Ease((age-recover+.75f)/.713f)):0,stunned?12.4f:8.43f,dt);
        hurt=Chase(hurt,stunned?(1-.192f*Ease(age/.761f))*(1-.81f*wakeUp):0,stunned?14:7,dt);
        retch=Chase(retch,sick?Pulse(age,.24f,1.387f,2.316f):0,16,dt);
        collapse=Chase(collapse,m.state==BehaviourState.Emerging?1-Ease(age/.965f):0,22,dt);
        float heaveIn=sick?Pulse(age,.036f,.348f,.714f)+Pulse(age,.643f,.981f,1.283f):0;
        float expel=sick?Pulse(age,1.113f,1.385f,1.707f):0;
        float fold=sick?Pulse(age,.865f,1.39f,2.039f):0;
        float bite=sw?Pulse(age,.091f,.203f,.561f):wind?Pulse(age+.312f,.091f,.203f,.561f):0;
        float hook=sw?Ease((age-.071f)/.213f):wind?1-Ease((age+.019f)/.493f):0;
        float recoilArm=sw?Ease((age-.165f)/.144f):wind?1-Ease(age/.616f):0;
        float high=attackForm==1?charge:0;
        float low=attackForm==2?charge:0;
        float wring=charge*.68f-attack*.42f-hook*.53f+high*.237f-low*.294f;
        float pull=writhing?Pow(Clamp01(Sin(t*2.17f-.31f)),5):0;
        shiver=Chase(shiver,m.flinch,24,dt);
        call=Chase(call,Mathf.Max(0,attack+.31f*charge+retch+.46f*hurt+pull),18,dt);
        // Once it has a visual target, the head follows only that bearing,
        // posture and impacts. Keep the tiny idle startle out of pursuit.
        float lapse=m.state==BehaviourState.Chase||breakout?0:
            Pow(Clamp01(Sin(t*1.37f+.44f+.466f*Sin(t*.521f))),17)*Sin(t*8.16f+.734f)*.162f;
        float stride=Clamp01(v*1.53f)*(1-Clamp01(probing+charge+attack+hurt+retch+shiver));
        float neckBreath=breath*(1-.86f*stride);
        float lurch=attack*.135f-.103f*charge+pull*.071f+fold*.066f-.045f*recoil;
        float sink=-.065f*low+.038f*high-.102f*aimLow*attack+.039f*heave-.112f*v-.173f*charge-.152f*attack-.241f*hurt-.53f*collapse-.059f*retch-.014f*heaveIn-.091f*fold-.073f*shiver;
        // Keep the change of weight in the hips. Twisting the skull alone
        // makes a sniff read like the head is loose on the neck.
        sink-=.091f*probing+.177f*stoop;
        lurch+=.071f*probing-.096f*stoop;
        if(!finalAttack)ArmRoom(root.position,forward,dt,reset);
        hips.localPosition=origin+Quaternion.Inverse(face)*wallLean+new Vector3(.092f*roll+.013f*Sin(t*1.42f)-.039f*sideKick+.028f*strikeSide*hook,sink+.011f*breath,lurch-.061f*v);
        hips.localRotation=Quaternion.Euler(2.26f*v+12*collapse,-9.83f*roll,5.36f*roll-2.25f*charge+1.872f*sideKick);
        spine.localRotation=Quaternion.Euler(3.68f+6.7f*v+9.53f*charge+(8.34f+3.67f*aimLow)*attack-4.134f*retch+15.774f*fold-7.4f*heaveIn+15*hurt-4.78f*recoil+8*pull+25*collapse+1.64f*neckBreath,
            7.9f*roll-9.71f*strikeSide*wring+Sin(t*1.22f)*1.975f+6.91f*sideKick,1.72f*Sin(t*1.4f)+strikeSide*(6.7f*high-6.41f*low)-4.33f*roll+4.113f*sideKick+3.1f*fold);
        chest.localRotation=Quaternion.Euler(-4.06f+5*v-14.1f*charge+10.46f*attack+5.64f*retch+9.285f*fold-7.86f*shiver+4.88f*bite+4.1f*pull+23*collapse,
            9.1f*roll-15.26f*strikeSide*wring+2.3f*Sin(t*.659f)+9.213f*sideKick,2.8f*roll+6.1f*hurt-8.4f*strikeSide*attack+4.73f*fold+3.46f*sideKick);
        if(Abs(setWeight)+Abs(bound)>.002f){
            hips.localPosition+=new Vector3(-.118f*setWeight+.086f*bound,-.102f*Abs(setWeight),.119f*Abs(bound));
            hips.localRotation*=Quaternion.Euler(3*Abs(setWeight),-8*setWeight+7*bound,4.15f*setWeight);
            spine.localRotation*=Quaternion.Euler(13.4f*Abs(setWeight)+4f*Abs(bound),10f*setWeight-12.37f*bound,6.41f*setWeight-9f*bound);
            chest.localRotation*=Quaternion.Euler(4.7f*Abs(setWeight),16*setWeight-13*bound,-2f*setWeight-3.4f*bound);
        }
        if(sag>.001f){
            float lean=sag*bracingSide;
            hips.localPosition+=new Vector3(.102f*lean,-.131f*sag,-.131f*sag);
            hips.localRotation*=Quaternion.Euler(3.26f*sag,6.2f*lean,-5.2f*lean);
            spine.localRotation*=Quaternion.Euler(9.3f*sag,-10.73f*lean,-6.8f*lean);
            chest.localRotation*=Quaternion.Euler(3.83f*sag,12.33f*lean,-5.27f*lean);
        }
        if(probing>0||stoop>0){
            hips.localRotation*=Quaternion.Euler(3.16f*stoop,-4.71f*testingSide*probing,1.82f*ear*testingSide);
            spine.localRotation*=Quaternion.Euler(9.44f*probing+12.11f*stoop-1.716f*drawAir,6.14f*testingSide*probing,3.17f*ear*testingSide);
            chest.localRotation*=Quaternion.Euler(7.12f*probing+8.86f*stoop-2.22f*drawAir,6.13f*ear*testingSide,-1.33f*testingSide*stoop);
        }
        gut.localPosition=gullet+weightShift+new Vector3(.021f*Sin(gait-.87f)*v+.007f*breath,.025f*heave+.016f*breath+.049f*retch,.032f*breath+.025f*Sin(gait*2-1.18f)*v-.118f*retch-.063f*heaveIn-.067f*shiver);
        gut.localScale=new Vector3(1+.032f*breath+.019f*drawAir,1+.046f*heave-.019f*stoop,1+.023f*breath-.041f*stoop);
        for(int j=0;j<3;j++)if(crop[j]){
            float rise=j*.291f;
            float gulp=sick?Pulse(age,.166f+rise,.613f+rise,.981f+rise):0;
            crop[j].localPosition=restingCrop[j]+new Vector3(.009f*gulp,.018f*gulp,((j==2?.131f:.096f)*gulp));
            crop[j].localScale=new Vector3(1+.117f*gulp,1-.09f*gulp,1+.067f*gulp);
        }
        var look=Quaternion.Inverse(face)*(m.gaze-(root.position+Y*(2.575f*scale)));
        float target=Clamp(Atan2(look.x,look.z)*Rad2Deg,-58,58);
        float pitch=Clamp(-Atan2(look.y,Max(.029f,Flat(look).magnitude))*Rad2Deg,-28,57);
        if(m.state==BehaviourState.Stalk){
            float shift=Repeat(t*.382f+.18f*Sin(t*.687f),2f);
            float scan=Ease((shift-.22f)*6.1f)-Ease((shift-.94f)*5.3f);
            float route=.741f*target;
            // Look around the actual corner first, then inspect the verges.
            float verge=-14.5f+scan*29.3f+6.2f*Sin(t*.824f);
            target=Clamp(route+verge*(1-Clamp01(Abs(route)/31)),-51,51);
            pitch=8.37f+3.1f*Sin(t*.91f)+6.3f*scan;
        }
        if(probing>0){
            // The eyes take the new bearing. A small roll exposes the ear,
            // then the nostrils drop to the object on the floor.
            target=Clamp(target-7.42f*ear*testingSide,-58,58);
            pitch=Clamp(pitch-6.53f*probing+4.11f*stoop-4.6f*drawAir,-24,56);
        }
        if(sick){
            float choke=Ease(age/.301f);
            target=Mathf.Lerp(target,8.32f*Sin(age*4.37f)-3.83f*expel,choke);
            pitch=Mathf.Lerp(pitch,4.81f+12.68f*fold-9.44f*heaveIn,choke);
        }
        if(writhing){target*=.41f;target+=33.1f*Sin(t*2.137f);pitch-=17*pull;}
        glance=Chase(glance,target,listen>0?11:8.37f,dt);elevation=Chase(elevation,pitch,7.91f,dt);
        float cock=listen*Pulse(age,.133f,.592f,1.593f);
        float cockSide=Sin((t-age)*1.39f+phase*.44f)>.0f?1:-1;
        tilt=Chase(tilt,17.43f*ear*testingSide+strikeSide*(10.87f*high-12.63f*low)+19.32f*cock*cockSide+1.32f*Sin(t*1.27f)+sideKick*13.5f+2.7f*lapse+8.47f*heaveIn,12.3f,dt);
        throat.localRotation=Quaternion.Euler(-2.84f+10.2f*v-9.22f*charge+5.06f*attack-13.8f*retch+21.3f*fold-8.1f*heaveIn+16.67f*hurt+2.398f*neckBreath-8.56f*headKick,glance*.282f-8.73f*sideKick,tilt*.17f);
        nape.localRotation=Quaternion.Euler(-1.48f+2.12f*neckBreath-11.6f*charge+13.6f*attack+9.33f*retch+9.62f*expel+3.1f*lapse-9.21f*headKick,glance*.36f-13.6f*sideKick,tilt*.37f);
        if(probing>0){
            throat.localRotation*=Quaternion.Euler(-7.53f*probing+3.7f*stoop-1.89f*drawAir,0,2.7f*ear*testingSide);
            nape.localRotation*=Quaternion.Euler(-5.12f*probing+2.3f*stoop,0,3.93f*ear*testingSide);
        }
        throat.localRotation*=Quaternion.Euler(3.18f*sag-7.4f*catchArm,-8.1f*bracingSide*catchArm,0);
        nape.localRotation*=Quaternion.Euler(-9.3f*sag,7.13f*bracingSide*sag,0);
        head.rotation=lookRotation=face*Quaternion.Euler(3.1f+12.8f*sag-9.27f*catchArm+elevation-18.4f*charge+6.51f*attack+16.71f*hurt+11.4f*retch+5.18f*expel-9.32f*heaveIn+2.49f*lapse-13.28f*shiver-24.66f*headKick+31*collapse,
            glance+.43f*Sin(t*1.41f)+1.64f*lapse-24.81f*sideKick,tilt-11.6f*sag*bracingSide+.43f*Sin(t*1.13f)+strikeSide*attack*14.2f);
        jaw.localRotation=Quaternion.Euler(1.18f+1.02f*breath+Min(49.2f,36.2f*call+15.8f*fold+6.42f*headKick-17.33f*bite)+Abs(lapse)*5.07f,1.48f*Sin(t*3.25f),1.38f*call);
        // The reflective points acquire a target before the heavy neck can catch up.
        float reflex=Repeat(t+1.48f+.34f*Sin(.57f*t),6.81f);
        float blinkGoal=Pulse(reflex,.005f,.072f,.209f);
        blinkGoal=Max(blinkGoal,Clamp01(1-Abs(reflex-3.217f)/.050f)*.83f);
        blink=Chase(blink,watch?0:Clamp01(blinkGoal*1.37f+shiver*.86f+.81f*headKick),60,dt);
        saccade=Chase(saccade,Clamp((target-glance)*.56f,-12,12)+2.11f*Sin(3.41f*t)+lapse*9,29,dt);
        shade.localPosition=new Vector3(.085f*roll,(SurfaceAt(m.pos)+.006f-root.position.y)/scale,.125f+lurch);

        var instant=Vector3.ClampMagnitude(Flat(root.position-previousRoot)/Max(.003f,dt),5.5f);
        var forecast=Vector3.Lerp(vel,instant,m.speed<.05f?.77f:.34f);
        Feet(face,forecast,dt,reset,lurch);
        // Keep the gaze steady while the pelvis bears weight from foot to
        // foot. Correct the base of the skull, never the viewer's camera.
        var center=head.position;
        var natural=Quaternion.Inverse(face)*(center-root.position)/scale;
        bool walking=m.state==BehaviourState.Stalk||m.state==BehaviourState.Chase||m.state==BehaviourState.Breakout||
            m.state==BehaviourState.Investigate||
            m.state==BehaviourState.Withdraw||m.state==BehaviourState.Lured;
        float steady=stride*(1-Clamp01(Abs(sideKick)+Abs(headKick)+Abs(recoil)));
        neckAnchor=reset||!walking?natural:Vector3.Lerp(neckAnchor,natural,Damp(Mathf.Lerp(14.2f,2.46f,steady),dt));
        if(walking){
            var correction=Vector3.Scale(neckAnchor-natural,new Vector3(.957f,.96f,.933f));
            head.position=center+face*(Vector3.ClampMagnitude(correction,.074f)*(scale*steady));
        }
        int first=next;
        for(int k=0;k<2;k++){
            int i=(first+k)%2;float s=i*2-1;
            pupils[i].localRotation=Quaternion.Euler(Clamp((pitch-elevation)*.54f,-9,9)-1.6f*Sin(1.42f*t),saccade-1.74f*s,0);
            if(lid[i]){
                // Sweep the margin around the cornea, then settle it into the
                // lower fold. Linear skinning alone would cut through the lens.
                lid[i].localRotation=Quaternion.Euler(62.1f*blink,0,0);
                lid[i].localPosition=pupils[i].localPosition+Z*(.0065f*blink);
                pupils[i].localScale=new Vector3(1,1-.111f*blink,1-.083f*blink);
            }else pupils[i].localScale=new Vector3(1,1-.95f*blink,1);
            var foot=steps[i];
            Vector3 leg=thigh[i].position;
            Vector3 goal=foot.point;
            Vector3 joint=Solve(leg,goal,forward+right*s*(.33f+.26f*charge+.41f*collapse),.513f*scale,.494f*scale);
            thigh[i].rotation=Quaternion.FromToRotation(face*new Vector3(s*.067f,-.491f,.126f),joint-leg)*face;
            knee[i].position=joint;
            knee[i].rotation=Quaternion.FromToRotation(face*new Vector3(-s*.015f,-.453f,-.19f),goal-joint)*face;
            ankle[i].position=goal;
            float slope=foot.stepping?Sin(foot.alpha*PI*2)*Min(116*toeLift[i]/scale,11.7f+6.68f*v):0;
            ankle[i].rotation=Quaternion.Euler(slope,foot.angle,0);
            toe[i].localRotation=Quaternion.Euler(-Max(0,slope)*.74f,0,0);
            var sole=Quaternion.Euler(0,foot.angle,0)*new Vector3(.022f*s,0,.209f)*scale;
            var pad=Flat(goal)+sole;
            contacts[i].position=pad+Y*(SurfaceAt(pad)+.004f);
            contacts[i].rotation=Quaternion.Euler(90,foot.angle,0);
            if(finalAttack)continue; // Settle both arms after positioning the head.
            bool lead=s==strikeSide;
            float reach=(lead?1:.761f)*attack;
            float pulse=Sin(t*1.49f+3.4f*i)*.086f;
            var loose=new Vector3(s*(.681f+.019f*Sin(t*1.74f+i)+.043f*v+.095f*hurt+.173f*charge),
                .661f+.028f*s+.027f*breath+.069f*v+.008f*Sin(t*4.69f)+.184f*charge,
                .084f+s*.359f*roll+pulse-.159f*charge);
            var poised=lead?new Vector3(s*1.123f,1.648f,.257f):new Vector3(s*.764f,1.132f,.473f);
            if(attackForm==1)poised=lead?new Vector3(s*.894f,2.175f,.121f):new Vector3(s*.763f,.937f,.356f);
            else if(attackForm==2)poised=lead?new Vector3(s*1.005f,.902f,-.156f):new Vector3(s*.765f,1.368f,.366f);
            loose=Vector3.Lerp(loose,poised,sw?Max(charge,1-Ease(age/.155f)):charge);
            var striking=lead?
                new Vector3(s*(.749f-1.041f*hook),1.843f-.688f*hook,1.345f+.27f*bite-.158f*recoilArm):
                new Vector3(s*(.552f-.367f*hook),1.115f+.437f*hook,1.319f+.133f*recoilArm);
            // Aim at the height seen before commitment. Ducking during the
            // actual lunge moves the operator below that fixed swipe.
            if(scale>.8f){
                // The claw crosses the armoured sternum, below the headset.
                // Height is committed with the wind-up, so a late sidestep or
                // duck can still carry an operator out of the attack.
                float mark=1.736f-.998f*aimLow;
                striking.y=mark-(lead?.409f+.247f*hook:.618f-.078f*hook);
            }
            var hand=Vector3.Lerp(loose,striking,reach);
            // The elbow takes a rounded path while the hand sweeps past it.
            float arc=4*reach*(1-reach)*(lead?1:.53f);
            hand+=new Vector3(s*(attackForm==1?.254f:.207f)*arc,(attackForm==2?-.083f:.076f)*arc,0);
            hand+=listen*new Vector3(s*.027f*Sin(1.03f*t+i),.029f*Sin(1.38f*t+2.4f*i)+.041f*i,.066f*s*Cos(1.15f*t));
            bool testing=s==testingSide;
            if(probing>0){
                // The high shoulder stays folded against the body. The other
                // hand reaches below the crop when investigating the ground.
                float curl=testing?1:0;
                hand+=new Vector3(-.093f*s*probing,
                    (.042f+.451f*curl)*probing-.168f*stoop-.441f*curl*reachDown,
                    (.083f+.506f*curl)*probing+.104f*stoop+.322f*curl*reachDown);
                if(testing&&reachDown>0){
                    var place=root.InverseTransformPoint(m.gaze);
                    place.x=Clamp(place.x,-.14f,.14f)+s*.221f;
                    place.y=.436f;place.z=Clamp(place.z-.236f,.568f,1.158f);
                    hand=Vector3.Lerp(hand,place,reachDown);
                }
            }
            if(Abs(setWeight)+Abs(bound)>.002f){
                bool near=s*m.driveSide>0;
                hand+=Abs(setWeight)*new Vector3(s*(near?.11f:.016f),near?.163f:-.418f,near?-.24f:.31f);
                hand+=Abs(bound)*new Vector3(s*.067f,near?-.027f:.133f,near?.332f:-.269f);
            }
            if(catchArm>.001f){
                bool catchFall=s*bracingSide>0;
                Vector3 drop=catchFall?new Vector3(s*.841f,.484f,.85f):new Vector3(s*.582f,1.053f,.323f);
                hand=Vector3.Lerp(hand,drop,catchArm);
            }
            hand+=weightShift*((1.23f+.26f*s)*(1-reach));
            hand+=new Vector3(s*.117f*pull,.754f*pull,.695f*pull);
            var hold=new Vector3(s*(.599f-.134f*fold-.095f*heaveIn),1.175f+.133f*s-.176f*heaveIn,.573f-.094f*s+.304f*fold);
            hand=Vector3.Lerp(hand,hold,retch);
            float spasm=Max(0,s*sideKick);
            hand+=new Vector3(s*(.174f*spasm+.057f*recoil),.337f*spasm-.092f*recoil,-.227f*recoil);
            hand+=new Vector3(s*.039f*expel,.104f*heaveIn-.107f*expel,.044f*heaveIn+.019f*s*retch);
            if(collapse>0)hand=Vector3.Lerp(hand,new Vector3(s*.733f,.162f,.77f),collapse);
            if(scale>.8f)upper[i].localPosition=shoulderRest[i];
            Vector3 shoulder=upper[i].position;
            if(armLimits>0){
                for(int hit=0;hit<armLimits;hit++){
                    var n=outside[hit];
                    float shift=.117f-Vector3.Dot(n,shoulder-planes[hit]);
                    if(shift>0)shoulder+=n*Min(.109f,shift);
                }
                upper[i].position=shoulder;
            }
            Vector3 palm=root.TransformPoint(hand)+wallLean;
            palm=Vector3.MoveTowards(shoulder,palm,1.262f*scale);
            Vector3 mid=Solve(shoulder,palm,right*s*(.398f+attack)-forward*.923f+Y*(.124f*reach),.683f*scale,.619f*scale);
            var wristTurn=face*Quaternion.Euler(-12.6f-53.4f*reach-9.4f*Sin(t*1.664f+i)-26.8f*pull+9.2f*roll*s-18*retch+13.7f*recoilArm,9.3f*s*Sin(t*1.97f)-26.13f*reach*s-24.7f*s*hook-46.3f*s*retch,-s*(6.1f+14.97f*charge+9.14f*roll+16*retch));
            if(probing>0&&testing)
                wristTurn*=Quaternion.Euler(7.15f*reachDown,-s*(16.4f*probing+6.78f*reachDown),6.1f*ear);
            // The wrist stops short of the target plane. Leave the reach
            // of the fingers plus the front of the plate carrier, even when
            // a wearer ducks through the locked swing after commitment.
            if(brace||sw||wind){
                float sternum=Vector3.Dot(m.gaze-root.position,forward);
                float span=scale*Vector3.Dot(wristTurn*new Vector3(-s*.063f,-.464f,.172f),forward);
                float excess=Vector3.Dot(palm-root.position,forward)+Max(.072f*scale,span)+(.128f+.139f*scale)-sternum;
                if(sternum>.51f*scale&&excess>0){
                    palm-=forward*Min(.96f*scale,excess);
                    mid=Solve(shoulder,palm,right*s*(.398f+attack)-forward*.923f+Y*(.124f*reach),.683f*scale,.619f*scale);
                }
            }
            if(armLimits>0){
                var shift=root.position-previousRoot;
                FoldArm(shoulder,reset?mid:limbs[i].elbow+shift,reset?palm:limbs[i].wrist+shift,
                    right*s,forward,wristTurn*new Vector3(0,-.359f,.149f),dt,ref palm,ref mid);
            }
            BendArm(i,s,shoulder,mid,palm,face);
            wrist[i].rotation=wristTurn;
            limbs[i]=new LimbPose{hip=leg,knee=joint,ankle=goal,foot=sole,
                shoulder=shoulder,elbow=mid,wrist=palm,hand=wristTurn};
            digit[i].localRotation=Quaternion.Euler(-8.37f+5.54f*Sin(t*2.45f+i*1.73f)-16.2f*charge+10.7f*attack+24.2f*hook+6.2f*lapse+9.1f*heaveIn,s*7.44f*Sin(t*.94f),s*3);
            if(testing&&probing>0)digit[i].localRotation*=Quaternion.Euler(18.88f*probing-28.32f*reachDown,0,0);
            if(hooks[i]){
                hooks[i].localRotation=Quaternion.Euler(-7.61f+5.3f*Sin(t*3.01f+s)-13.1f*charge+15.3f*reach+16.8f*hook+9.17f*recoil,-s*1.62f,-s*2.33f);
                spurs[i].localRotation=Quaternion.Euler(4.62f+4.9f*Sin(t*2.8f+s)-8.1f*hurt-9.3f*heaveIn,3.1f*s,s*(.81f+4.91f*reach));
            }
        }
        if(sw&&!finalAttack){
            // Only during the very short strike. These points are attached to the
            // same driven finger bones as the mesh and are never sent over the wire.
            for(int i=0;i<2;i++){
                float s=2*i-1;
                ref var limb=ref limbs[i];
                limb.palm=digit[i].position;
                limb.longTip=digit[i].TransformPoint(-.077f*s,-.268f,.132f);
                limb.inner=hooks[i]?hooks[i].TransformPoint(-.096f*s,-.251f,.141f):limb.longTip;
                limb.outer=spurs[i]?spurs[i].TransformPoint(-.006f*s,-.216f,.146f):limb.longTip;
            }
        }
        if(!finalAttack&&(watch||m.state==BehaviourState.Listen||m.state==BehaviourState.Investigate||m.Hostile))Fixate(m.gaze,.646f);
        boot=true;
        if(down)Fall(m,dt);
    }
    // An adult is broader than its navigation capsule. At partitions, the
    // hand grazes the wood and the elbow folds along it. One fixed query
    // supplies both arms, including the wind-up at the end of a chase.
    readonly Vector3[] shoulderRest=new Vector3[2];
    readonly Collider[] obstructions=new Collider[10];
    readonly Vector3[] planes=new Vector3[10],outside=new Vector3[10];
    int armLimits;
    Vector3 wallLean;
    void ArmRoom(Vector3 foot,Vector3 ahead,float dt,bool reset){
        armLimits=0;
        if(scale<.8f)return;
        var center=foot+Y*1.036f;
        Vector3 lean=Vector3.zero;
        int count=Physics.OverlapSphereNonAlloc(center,1.49f,obstructions,Walls,QueryTriggerInteraction.Ignore);
        for(int j=0;j<count;j++){
            if(!(obstructions[j] is BoxCollider box))continue;
            var p=box.ClosestPoint(center);
            if(p.y<foot.y+.393f||p.y>foot.y+1.934f)continue;
            var away=Flat(center-p);
            float dist=away.magnitude;
            if(dist<.162f)continue;
            var n=away/dist;
            planes[armLimits]=p;outside[armLimits++]=n;
            float space=.775f-.068f*Vector3.Dot(n,ahead);
            lean+=n*Max(0,space-dist);
        }
        lean=Vector3.ClampMagnitude(lean,.281f);
        wallLean=reset?lean:Vector3.Lerp(wallLean,lean,Damp(24.74f,dt));
    }
    void FoldArm(Vector3 shoulder,Vector3 prior,Vector3 priorHand,Vector3 side,Vector3 ahead,
        Vector3 wristAxis,float dt,ref Vector3 palm,ref Vector3 elbow){
        // Tangents to the closest edge also turn smoothly around a corner.
        // Limit the wrist and the claw, then rotate the elbow around the
        // shoulder-wrist axis without stretching either bone.
        for(int j=0;j<armLimits;j++){
            var p=planes[j];var n=outside[j];
            float end=Vector3.Dot(n,palm-p)+Min(0,Vector3.Dot(wristAxis,n));
            float push=.098f-end;
            if(push>0){
                Vector3 flow=Vector3.Cross(n,Y);
                palm+=n*push+flow*(Vector3.Dot(flow,ahead)*Min(.226f,push*.46f));
                palm.y=Mathf.Lerp(palm.y,Min(shoulder.y-.336f,palm.y+.073f),Clamp01(push*3.88f));
                palm.y=MoveTowards(priorHand.y,palm.y,7.26f*dt);
                palm=Vector3.MoveTowards(shoulder,palm,1.265f);
                elbow=Solve(shoulder,palm,side*.529f-ahead*.951f,.683f,.619f);
            }
            float maxWrist=14.1f*dt;
            if((palm-priorHand).sqrMagnitude>maxWrist*maxWrist){
                palm=Vector3.MoveTowards(priorHand,palm,maxWrist);
                palm+=n*Max(0,.098f-Vector3.Dot(n,palm-p)-Min(0,Vector3.Dot(wristAxis,n)));
                palm=Vector3.MoveTowards(shoulder,palm,1.265f);
                elbow=Solve(shoulder,palm,side*.529f-ahead*.951f,.683f,.619f);
            }
            bool over=(elbow-prior).sqrMagnitude>dt*dt*151.29f;
            if(!over&&Vector3.Dot(n,elbow-p)>.113f)continue;
            var line=palm-shoulder;
            var axis=line.normalized;
            var pivot=shoulder+axis*Vector3.Dot(elbow-shoulder,axis);
            var planeAxis=n-axis*Vector3.Dot(n,axis);
            float len=planeAxis.magnitude;
            float radius=Vector3.Distance(pivot,elbow);
            if(radius<.003f||len<.01f)continue;
            if(over){
                var old=Vector3.ProjectOnPlane(prior-pivot,axis);
                if(old.sqrMagnitude>.0001f)
                    elbow=pivot+Vector3.RotateTowards(old.normalized*radius,elbow-pivot,10.55f*dt/radius,0);
                if(Vector3.Dot(n,elbow-p)>.113f)continue;
            }
            planeAxis/=len;
            float along=Clamp((.113f-Vector3.Dot(pivot-p,n))/len,-radius,radius);
            float lift=Sqrt(Max(0,radius*radius-along*along));
            var tangent=Vector3.Cross(axis,planeAxis);
            if(Vector3.Dot(tangent,prior-pivot)<0)tangent=-tangent;
            elbow=pivot+planeAxis*along+tangent*lift;
        }
    }
    // Transport the shoulder roll through the elbow. Two independent
    // shortest-arc swings used to twist the elbow shut when the arms rose above it.
    void BendArm(int i,float s,Vector3 shoulder,Vector3 mid,Vector3 palm,Quaternion face){
        Vector3 humerus=mid-shoulder,forearm=palm-mid;
        Vector3 restUpper=new Vector3(.253f*s,-.618f,-.117f);
        Vector3 restLower=new Vector3(.122f*s,-.575f,.205f);
        var up=Quaternion.FromToRotation(face*restUpper,humerus)*face;
        var low=Quaternion.FromToRotation(up*restLower,forearm)*up;
        upper[i].rotation=up;
        elbow[i].SetPositionAndRotation(mid,low);
        wrist[i].position=palm;
    }
    // In the last attack, solve from the final shoulders toward the outside
    // of the mask. A normal gameplay swipe would pass between the two eyes.
    internal void CloseGrip(Vector3 origin,Quaternion facing,float time,int side){
        float close=Ease((time-.297f)/.314f);
        float recoil=Ease((time-.619f)/.216f);
        float bite=Ease((time-.869f)/.245f);
        float grip=Ease((time-.535f)/.142f)-.58f*recoil+.44f*bite;
        var face=facing*Quaternion.Euler(0,180,0);
        for(int i=0;i<2;i++){
            float s=2*i-1,edge=-s;
            bool lead=edge==side;
            var shoulder=upper[i].position;
            var home=shoulder+facing*new Vector3(.234f*edge,-.96f,-.187f);
            var trap=new Vector3(edge*((lead?.656f:.769f)-.084f*grip),
                (lead?.131f:-.282f)-.114f*grip+.066f*recoil,
                (lead?.591f:.668f)-.071f*grip+.071f*recoil-.044f*bite);
            float extend=lead?close:Ease((time-.367f)/.346f);
            var palm=Vector3.Lerp(home,origin+facing*trap,extend);
            palm=Vector3.MoveTowards(shoulder,palm,1.265f);
            var pole=facing*new Vector3(edge*1.03f,lead?.661f:.154f,.612f);
            var mid=Solve(shoulder,palm,pole,.683f,.619f);
            BendArm(i,s,shoulder,mid,palm,face);
            var turn=face*Quaternion.Euler(8+5*extend+6*grip,-s*(13+9*grip),-s*(4+16*extend));
            var axis=turn*new Vector3(.011f*s,-.194f,.093f);
            var limit=Vector3.RotateTowards((palm-mid).normalized,axis.normalized,.966f,0);
            wrist[i].rotation=Quaternion.FromToRotation(axis,limit)*turn;
            digit[i].localRotation=Quaternion.Euler(-13+22*grip,6*s,-5*s);
            if(hooks[i]){
                hooks[i].localRotation=Quaternion.Euler(-11+27*grip,2*s,5*s);
                spurs[i].localRotation=Quaternion.Euler(8+23*grip,-7*s,edge);
            }
        }
    }
}
}

