using System;
using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Kinetics;
using static UnityEngine.Mathf;
namespace HollowAcre {
public enum BehaviourState { Inactive, Stalk, Listen, Chase, Windup, Strike, Recover, Retch, Stun, Lured, Contained, Emerging, Falling }
// A shot uses the pose visible on the last frame. Never replicate these
// samples or accept a hit location from a remote player.
internal struct LimbPose {
    internal Vector3 hip,knee,ankle,foot,shoulder,elbow,wrist;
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
    public float hitSide,hitHeight;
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
    public bool Hostile=>state==BehaviourState.Chase||state==BehaviourState.Windup||state==BehaviourState.Strike;
    public void Enter(BehaviourState target){
        state=target;age=0;eventId++;sample=default;
    }
}
public sealed class Specimen {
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
    readonly Vector3 origin,gullet;
    readonly float scale,phase;
    public bool boot,step;
    public float PoseAge{get;private set;}
    BehaviourState sampledState;
    float sampledAge,previousHit,strikeSide=1;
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
    public Vector3 Mouth=>head.TransformPoint(0,.04f,.214f);
    // Upper jaw and throat articulate from the actual dry vocal envelope.
    // Mechanically driven attack and retch poses reserve their own jaw travel.
    public void Voice(float amount){
        if(amount<.002f)return;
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
    float glance,elevation;
    Vector3 old,vel,weightShift,weightMomentum,delayedSpeed;
    float saccade,stance,heft;
    int next;
    public Specimen(Transform parent,int id){
        model=MeshFile.Read("Art/Specimen").Spawn(parent,Tissue);
        var near=model.skin;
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
        }
        origin=hips.localPosition;gullet=gut.localPosition;
        shade=SoftShadow(root,1.935f,1.617f);root.localScale=Vector3.one*scale;
        model.Show(false);
    }
    public void Detail(float distance){
        float threshold=scale*(Quest2?8.15f:11.8f);
        bool far=distance>threshold+(simplified?-.82f:.82f);
        if(far!=simplified){model.skin.enabled=!far;distanceSkin.enabled=far;simplified=far;}
    }
    public void Hide(){boot=false;model.Show(false);}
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
            float drop=Pulse(t,0,.21f,1.25f);
            h=new Vector3(-.069f,2.38f-.267f*drop,.49f+.214f*drop);break;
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
                step=true;planted=foot.point;holdTime[i]=0;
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
        model.Show(true);step=false;throat.localScale=Vector3.one;
        bool reset=!boot||GroundDistance(old,m.pos)>1.78f;
        if(reset){yaw=m.yaw;old=m.pos;root.position=m.pos;vel=weightShift=weightMomentum=delayedSpeed=Vector3.zero;}
        Vector3 travel=Flat(m.pos-old);old=m.pos;
        Vector3 previousRoot=root.position;
        float oldYaw=yaw;
        root.position=Vector3.Lerp(root.position,m.pos,Damp(37,dt));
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
        float t=clock*(scale<1?1.23f:1)+phase;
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
        if(brace&&sampledState!=m.state)strikeSide=Cos((m.yaw+phase)*.0873f)>0?1:-1;
        float age=FollowAge(m,dt,reset||finalAttack);
        Recoil(m,dt,reset);
        float recoil=response.y,sideKick=response.x,headKick=response.z;
        listen=Chase(listen,m.state==BehaviourState.Listen?1:0,6.85f,dt);
        charge=Chase(charge,brace?Ease(age/.56f):0,brace?14:8,dt);
        float release=sw?Ease(age/.102f):wind?1-Ease(age/.527f):0;
        attack=Chase(attack,release,sw?44:13.5f,dt);
        hurt=Chase(hurt,stunned?1-.46f*Ease(age/1.3f):0,stunned?14:4,dt);
        retch=Chase(retch,sick?Pulse(age,.24f,1.387f,2.316f):0,16,dt);
        collapse=Chase(collapse,m.state==BehaviourState.Falling?Ease(age/.49f):m.state==BehaviourState.Emerging?1-Ease(age/.965f):0,22,dt);
        float heaveIn=sick?Pulse(age,.036f,.348f,.714f)+Pulse(age,.643f,.981f,1.283f):0;
        float expel=sick?Pulse(age,1.113f,1.385f,1.707f):0;
        float fold=sick?Pulse(age,.865f,1.39f,2.039f):0;
        float bite=sw?Pulse(age,.091f,.203f,.561f):wind?Pulse(age+.312f,.091f,.203f,.561f):0;
        float hook=sw?Ease((age-.042f)/.202f):wind?1-Ease((age+.019f)/.493f):0;
        float recoilArm=sw?Ease((age-.165f)/.144f):wind?1-Ease(age/.616f):0;
        float wring=charge*.68f-attack*.42f-hook*.53f;
        float pull=writhing?Pow(Clamp01(Sin(t*2.17f-.31f)),5):0;
        shiver=Chase(shiver,m.flinch,24,dt);
        call=Chase(call,Mathf.Max(0,attack+.31f*charge+retch+.46f*hurt+pull),18,dt);
        float lapse=Pow(Clamp01(Sin(t*1.37f+.44f+.466f*Sin(t*.521f))),17)*Sin(t*21.84f+.734f);
        float nervous=.86f+lapse*.31f;
        float lurch=attack*.192f-.103f*charge+pull*.071f+fold*.066f-.045f*recoil;
        float sink=.061f*heave-.112f*v-.173f*charge-.152f*attack-.241f*hurt-.53f*collapse-.059f*retch-.014f*heaveIn-.091f*fold-.073f*shiver;
        hips.localPosition=origin+new Vector3(.092f*roll+.013f*Sin(t*1.42f)-.039f*sideKick+.028f*strikeSide*hook,sink+.011f*breath,lurch-.061f*v);
        hips.localRotation=Quaternion.Euler(2.26f*v+12*collapse,-9.83f*roll,5.36f*roll-2.25f*charge+1.872f*sideKick);
        spine.localRotation=Quaternion.Euler(3.68f+6.7f*v+9.53f*charge+13.5f*attack-4.134f*retch+15.774f*fold-7.4f*heaveIn+15*hurt-4.78f*recoil+8*pull+25*collapse+1.64f*breath,
            7.9f*roll-9.71f*strikeSide*wring+Sin(t*1.22f)*1.975f+6.91f*sideKick,1.72f*Sin(t*1.4f)-4.33f*roll+4.113f*sideKick+3.1f*fold);
        chest.localRotation=Quaternion.Euler(-4.06f+5*v-14.1f*charge+15.8f*attack+5.64f*retch+9.285f*fold-7.86f*shiver+4.88f*bite+4.1f*pull+23*collapse,
            9.1f*roll-15.26f*strikeSide*wring+2.3f*Sin(t*.659f)+9.213f*sideKick,2.8f*roll+6.1f*hurt-8.4f*strikeSide*attack+4.73f*fold+3.46f*sideKick);
        gut.localPosition=gullet+weightShift+new Vector3(.021f*Sin(gait-.87f)*v+.007f*breath,.025f*heave+.016f*breath+.049f*retch,.032f*breath+.025f*Sin(gait*2-1.18f)*v-.118f*retch-.063f*heaveIn-.067f*shiver);
        gut.localScale=new Vector3(1+.032f*breath,1+.046f*heave,1+.023f*breath);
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
            target=-14.5f+scan*29.3f+6.2f*Sin(t*.824f);
            pitch=7.6f+6.5f*Sin(t*.91f)+6.3f*scan;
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
        tilt=Chase(tilt,19.32f*cock*cockSide+3.57f*Sin(t*1.27f)+sideKick*13.5f+6.64f*lapse+8.47f*heaveIn,12.3f,dt);
        throat.localRotation=Quaternion.Euler(-2.84f+10.2f*v-9.22f*charge+8.9f*attack-13.8f*retch+21.3f*fold-8.1f*heaveIn+16.67f*hurt+2.398f*breath-8.56f*headKick,glance*.282f-8.73f*sideKick,tilt*.17f);
        nape.localRotation=Quaternion.Euler(-1.48f+2.12f*breath-11.6f*charge+13.6f*attack+9.33f*retch+9.62f*expel+7.26f*lapse-9.21f*headKick,glance*.36f-13.6f*sideKick,tilt*.37f);
        head.rotation=lookRotation=face*Quaternion.Euler(3.1f+elevation-18.4f*charge+6.51f*attack+16.71f*hurt+11.4f*retch+5.18f*expel-9.32f*heaveIn+2.49f*lapse-13.28f*shiver-24.66f*headKick+31*collapse,
            glance+1.44f*Sin(t*2.41f)+3.81f*lapse-24.81f*sideKick,tilt+1.67f*Sin(t*4.17f)*nervous+strikeSide*attack*14.2f);
        jaw.localRotation=Quaternion.Euler(1.18f+1.02f*breath+Min(49.2f,36.2f*call+15.8f*fold+6.42f*headKick-17.33f*bite)+Abs(lapse)*5.07f,1.48f*Sin(t*3.25f),1.38f*call);
        // The reflective points acquire a target before the heavy neck can catch up.
        float reflex=Repeat(t+1.48f+.34f*Sin(.57f*t),6.81f);
        float blinkGoal=Pulse(reflex,.005f,.072f,.209f);
        blinkGoal=Max(blinkGoal,Clamp01(1-Abs(reflex-3.217f)/.050f)*.83f);
        blink=Chase(blink,Clamp01(blinkGoal*1.37f+shiver*.86f+.81f*headKick),60,dt);
        saccade=Chase(saccade,Clamp((target-glance)*.56f,-12,12)+2.11f*Sin(3.41f*t)+lapse*9,29,dt);
        shade.localPosition=new Vector3(.085f*roll,(SurfaceAt(m.pos)+.006f)/scale,.125f+lurch);

        var instant=Vector3.ClampMagnitude(Flat(root.position-previousRoot)/Max(.003f,dt),5.5f);
        var forecast=Vector3.Lerp(vel,instant,m.speed<.05f?.77f:.34f);
        Feet(face,forecast,dt,reset,lurch);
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
            var poised=lead?new Vector3(s*1.024f,1.711f,-.237f):new Vector3(s*.764f,1.132f,.473f);
            loose=Vector3.Lerp(loose,poised,charge);
            var striking=lead?
                new Vector3(s*(.749f-1.041f*hook),1.843f-.688f*hook,1.345f+.27f*bite-.158f*recoilArm):
                new Vector3(s*(.552f-.367f*hook),1.115f+.437f*hook,1.319f+.133f*recoilArm);
            var hand=Vector3.Lerp(loose,striking,reach);
            hand+=listen*new Vector3(s*.027f*Sin(1.03f*t+i),.029f*Sin(1.38f*t+2.4f*i)+.041f*i,.066f*s*Cos(1.15f*t));
            hand+=weightShift*((1.23f+.26f*s)*(1-reach));
            hand+=new Vector3(s*.117f*pull,.754f*pull,.695f*pull);
            var hold=new Vector3(s*(.599f-.134f*fold-.095f*heaveIn),1.175f+.133f*s-.176f*heaveIn,.573f-.094f*s+.304f*fold);
            hand=Vector3.Lerp(hand,hold,retch);
            float spasm=Max(0,s*sideKick);
            hand+=new Vector3(s*(.174f*spasm+.057f*recoil),.337f*spasm-.092f*recoil,-.227f*recoil);
            hand+=new Vector3(s*.039f*expel,.104f*heaveIn-.107f*expel,.044f*heaveIn+.019f*s*retch);
            if(collapse>0)hand=Vector3.Lerp(hand,new Vector3(s*.733f,.162f,.77f),collapse);
            Vector3 shoulder=upper[i].position;
            Vector3 palm=root.TransformPoint(hand);
            palm=Vector3.MoveTowards(shoulder,palm,1.262f*scale);
            Vector3 mid=Solve(shoulder,palm,right*s*(.398f+attack)-forward*.923f+Y*(.124f*reach),.683f*scale,.619f*scale);
            upper[i].rotation=Quaternion.FromToRotation(face*new Vector3(.253f*s,-.618f,-.117f),mid-shoulder)*face;
            elbow[i].position=mid;
            elbow[i].rotation=Quaternion.FromToRotation(face*new Vector3(s*.122f,-.575f,.205f),palm-mid)*face;
            wrist[i].position=palm;
            var wristTurn=face*Quaternion.Euler(-12.6f-53.4f*reach-9.4f*Sin(t*1.664f+i)-26.8f*pull+9.2f*roll*s-18*retch+13.7f*recoilArm,9.3f*s*Sin(t*1.97f)-26.13f*reach*s-24.7f*s*hook-46.3f*s*retch,-s*(6.1f+14.97f*charge+9.14f*roll+16*retch));
            wrist[i].rotation=wristTurn;
            limbs[i]=new LimbPose{hip=leg,knee=joint,ankle=goal,foot=sole,
                shoulder=shoulder,elbow=mid,wrist=palm,hand=wristTurn};
            digit[i].localRotation=Quaternion.Euler(-8.37f+5.54f*Sin(t*2.45f+i*1.73f)-16.2f*charge+10.7f*attack+24.2f*hook+6.2f*lapse+9.1f*heaveIn,s*7.44f*Sin(t*.94f),s*3);
            if(hooks[i]){
                hooks[i].localRotation=Quaternion.Euler(-7.61f+5.3f*Sin(t*3.01f+s)-13.1f*charge+15.3f*reach+16.8f*hook+9.17f*recoil,-s*1.62f,-s*2.33f);
                spurs[i].localRotation=Quaternion.Euler(4.62f+4.9f*Sin(t*2.8f+s)-8.1f*hurt-9.3f*heaveIn,3.1f*s,s*(.81f+4.91f*reach));
            }
        }
        if(!finalAttack&&(m.state==BehaviourState.Listen||m.Hostile))Fixate(m.gaze,.646f);
        boot=true;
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
            upper[i].rotation=Quaternion.FromToRotation(face*new Vector3(.253f*s,-.618f,-.117f),mid-shoulder)*face;
            elbow[i].position=mid;
            elbow[i].rotation=Quaternion.FromToRotation(face*new Vector3(s*.122f,-.575f,.205f),palm-mid)*face;
            wrist[i].position=palm;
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

