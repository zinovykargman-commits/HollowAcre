using System;
using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;

namespace HollowAcre {
public partial class Operation {
    // Life edges belong to the local operator. A host change, late join or a teammate
    // bleeding out must never replay an attack on this headset.
    DeathEncounter encounter;
    SurgeonDeath breach;
    bool Attacking=>world.deep?breach!=null&&breach.Playing:encounter.Playing;
    Action showOutcome;
    Transform debriefShade;
    bool lastAlive;
    int seenRun=-1,seenSlot=-1;
    bool DeathPending=>world.Field&&seenRun==world.run&&seenSlot==Slot&&world.health[Slot]<=0&&
        (Attacking||lastAlive&&pilot.live);
    void SetupHorror(Action outcome){
        showOutcome=outcome;
        encounter=new DeathEncounter(transform,eye,sound);
        evidence=new FieldEvidence(transform);
        var after=Art.Material("Shroud");
        after.color=new Color(.0014f,.0021f,.0021f,.952f);
        after.SetFloat("_Edge",.16f);
        after.renderQueue=2930;
        debriefShade=Solid(eye.transform,"Lost signal",new Vector3(0,0,.108f),new Vector3(1.38f,1.38f,1),"ffffff",.5f,PrimitiveType.Quad,after);
        debriefShade.gameObject.SetActive(false);
    }
    void HorrorTick(float dt){
        MovementFoley(dt,world,pilot.p,Slot);
        int id=Slot;
        bool lost=world.phase==Phase.Failure&&world.health[id]<=0&&(!DeathPending||(world.deep?breach!=null&&breach.Closing:encounter.Closing));
        if(debriefShade.gameObject.activeSelf!=lost)debriefShade.gameObject.SetActive(lost);
        if(!world.Field||seenRun!=world.run||seenSlot!=id){
            encounter.Stop();breach?.Stop();
            seenRun=world.Field?world.run:-1;seenSlot=id;
            lastAlive=world.Field&&world.health[id]>0;
            return;
        }
        bool alive=world.health[id]>0;
        if(alive||!pilot.live){
            if(Attacking){
                if(world.deep)breach.Stop();else encounter.Stop();
                if(world.Complete)showOutcome();
            }
        }else{
            if(lastAlive){
                if(menu.Visible)menu.Open(Page.Hidden,world);
                int killer=((world.claws>>(3*id))&7)-1;
                Vector3 source=killer>=0&&killer<4?world.beings[killer].pos:world.beings[0].pos;
                if(world.deep)breach.Begin(world.run,id);else encounter.Begin(world.run,id,source,killer>0);
                pilot.l.Pulse(.33f,.079f);pilot.r.Pulse(.39f,.084f);
            }
            if(Attacking){
                ui.Hide();
                if((world.deep?breach.Tick(dt):encounter.Tick(dt))&&world.Complete)showOutcome();
            }
        }
        lastAlive=alive;
    }

    // Network arrivals precede controller polling. Keep the pose the shooter
    // still sees until the new snapshot is presented later in the frame.
    static void CarryCreaturePoses(Mission old,Mission current){
        if(old==null||current==null||old.deep||current.deep||old.phase!=Phase.Field||current.phase!=Phase.Field||
            old.run!=current.run||current.time<old.time||current.time-old.time>.152f)return;
        for(int i=0;i<4;i++){
            var was=old.beings[i];var b=current.beings[i];
            if(b!=null&&was!=null&&b.Alive&&b.state!=BehaviourState.Contained&&b.eventId==was.eventId&&
                was.sample.Fresh(b))b.sample=was.sample;
        }
    }
    void CreatureCue(int i,Creature b,Specimen f,bool changed){
        if(b.Alive&&b.state!=BehaviourState.Contained)b.SampleHitPose(f);
        if(world.phase!=Phase.Field||DeathPending)return;
        GroundCue(i,b,f,changed);
        Vector3 origin=f.Mouth;
        if(i==0)signals.Witness(world,team,Slot,origin);
        if(changed&&(events[i]!=-1||b.state==BehaviourState.Emerging)){
            if(i>0&&b.state==BehaviourState.Emerging)evidence.Hatch(world,i-1,b);
            sound.React(i,b,origin,clock,i==0?0:world.eggs[i-1].strain);
        }
        sound.TrackMouth(i,origin,f,b.state);
        if(b.Alive&&f.step&&GroundDistance(eye.transform.position,b.pos)<17){
            sound.Claw(f.planted,i==0,Plan.Building(f.planted)>0);
            if(b.Alive&&b.state!=BehaviourState.Emerging)evidence.Print(world,f);
        }
    }
}

// Screen cut, followed by a real binocular mesh at a fixed point in space.
// No camera parenting, per-eye projection change, turn, shake or displacement.
internal sealed class DeathEncounter {
    const int Layer=24;
    const float Duration=1.82f;
    readonly Camera eye;
    readonly Soundscape sound;
    readonly Specimen animal;
    readonly Creature ghost=new Creature{state=BehaviourState.Listen,yaw=180};
    readonly Material shroud;
    readonly Transform curtain;
    CameraClearFlags flags;
    Color background;
    Texture block;
    int mask,side=1,deaths,variation;
    float time;
    Vector3 origin;
    Quaternion facing;
    bool cut;
    public bool Playing{get;private set;}
    public bool Closing=>Playing&&time>=1.372f;
#if ACRE_QA
    internal SkinnedMeshRenderer AttackSkin=>animal.root.GetComponentInChildren<SkinnedMeshRenderer>(true);
#endif
    public DeathEncounter(Transform parent,Camera cam,Soundscape mix){
        eye=cam;sound=mix;
        animal=new Specimen(parent,0);
        animal.root.name="Last sight";
        foreach(Transform t in animal.root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=Layer;
        shroud=Art.Material("Shroud");
        shroud.renderQueue=4097;
        curtain=Solid(eye.transform,"Eyelids",new Vector3(0,0,.109f),new Vector3(1.45f,1.45f,1),"ffffff",.5f,PrimitiveType.Quad,shroud);
        curtain.gameObject.layer=Layer;
        curtain.gameObject.SetActive(false);
    }
    public void Begin(int run,int slot,Vector3 attacker=default,bool low=false){
        Stop();
        Playing=true;
        time=0;
        int take=deaths++ + run + slot;
        origin=eye.transform.position;
        facing=eye.transform.rotation;
        var bearing=Quaternion.Inverse(facing)*Flat(attacker-origin);
        bool located=attacker!=default&&bearing.sqrMagnitude>.04f;
        side=located&&Abs(bearing.x)>.18f?(bearing.x<0?-1:1):((take&1)==0?-1:1);
        variation=low?2:located&&bearing.z<-.14f?1:take%3;
        mask=eye.cullingMask;
        flags=eye.clearFlags;
        background=eye.backgroundColor;
        block=Shader.GetGlobalTexture("_Occluders");
        curtain.gameObject.SetActive(true);
        sound.CutIn();
    }
    static float EaseIn(float a,float b,float x)=>Kinetics.Ease((x-a)/(b-a));
    public bool Tick(float dt){
        if(!Playing)return false;
        float prev=time;
        time+=dt;
        if(time>=Duration){Stop();return true;}
        if(time>=.117f&&time<1.452f){
            if(!cut){
                cut=true;
                eye.clearFlags=CameraClearFlags.SolidColor;
                eye.backgroundColor=new Color(.00034f,.00051f,.00077f,1);
                eye.cullingMask=1<<Layer;
                Shader.SetGlobalTexture("_Occluders",Texture2D.whiteTexture);
                Shader.SetGlobalFloat("_LastSight",1);
            }
            Pose(dt);
        }else if(cut)Restore();
        float close=EaseIn(0,.095f,time)*(1-EaseIn(.183f,.369f,time));
        float shut=EaseIn(1.112f,1.348f,time)*(1-EaseIn(1.513f,Duration,time));
        shroud.color=new Color(0,0,0,Max(close,shut));
        shroud.SetFloat("_Edge",.45f*EaseIn(0,.125f,time)*(1-EaseIn(1.42f,Duration,time)));
        float cue=variation==1?.428f:variation==2?.332f:.383f;
        if(prev<cue&&time>=cue)sound.FinishStrike(side<0?1f:.964f,variation,side);
        return false;
    }
    void Pose(float dt){
        float p=variation==1?EaseIn(.395f,.659f,time):variation==2?EaseIn(.27f,.56f,time):EaseIn(.317f,.635f,time);
        float recoil=EaseIn(.616f,.804f,time);
        float bite=EaseIn(.922f,1.149f,time);
        float yaw=side*(12-22*p+14*recoil-4*bite);
        float roll=side*(19-35*p+21*recoil-8*bite);
        float distance=1.544f-1.174f*p+.122f*recoil-.151f*bite;
        var offset=new Vector3(side*(.251f-.294f*p+.068f*recoil-.034f*bite),.077f-.102f*p+.058f*recoil-.03f*bite,distance);
        if(variation==1){
            // It initially enters from the shoulder that was hit, then
            // hooks past the nose. Only the actor moves through the arc.
            float whip=Sin(p*PI);
            offset.x+=side*(.476f*(1-p)+.096f*whip-.046f*recoil);
            offset.y+=.265f*(1-p)-.057f*whip;
            yaw+=side*(14*(1-p)-9*whip);
            roll+=side*(-36*(1-p)+15*whip+4*bite);
        }else if(variation==2){
            // Lower, upward interception. Make a short, uneven second bite.
            float peck=Sin(EaseIn(.698f,.951f,time)*PI);
            offset.x+=side*(.194f*(1-p)-.06f*peck);
            offset.y-=.684f*(1-p)+.074f*peck;
            offset.z+=.085f*peck;
            roll-=side*(22*(1-p)+13*peck);
            yaw+=side*(17*peck-13*(1-p));
        }
        // A user leaning into the lunge still has clearance from the teeth.
        offset.z=Max(offset.z,.346f+(Quaternion.Inverse(facing)*(eye.transform.position-origin)).z);
        animal.root.SetPositionAndRotation(Vector3.zero,Quaternion.Euler(0,180,0));
        ghost.pos=Vector3.zero;ghost.gaze=new Vector3(0,2.49f,-2);
        // The crop tightens, shoulders rise and the body and fingers follow the
        // head into the last bite. The displacement comes from the actor alone.
        bool takingHold=time>=.59f;
        bool thrust=time>=.324f;
        if(!thrust){ghost.state=BehaviourState.Windup;ghost.age=.128f+time*1.31f;}
        else if(!takingHold){ghost.state=BehaviourState.Strike;ghost.age=(time-.324f)*.565f;}
        else {ghost.state=BehaviourState.Recover;ghost.age=(time-.59f)*.763f;}
        animal.Tick(ghost,dt,time,true);
        float tremor=Sin((time-.64f)*62.5f)*EaseIn(.626f,.71f,time)*(1-EaseIn(.843f,1.036f,time));
        animal.head.rotation=Quaternion.Euler(3+11*recoil-13*bite+.77f*tremor,180+yaw+1.27f*tremor,roll);
        animal.jaw.localRotation=Quaternion.Euler(3+39*EaseIn(.352f,.56f,time)-7*recoil-27*bite+1.55f*tremor,3*side,2*side);
        var face=animal.head.TransformPoint(0,.107f,.216f)-animal.root.position;
        animal.root.SetPositionAndRotation(origin+facing*(offset-face),facing*Quaternion.Euler(0,180,0));
        var lean=Quaternion.Inverse(facing)*(eye.transform.position-origin);
        animal.CloseGrip(origin+facing*Vector3.forward*Max(0,lean.z),facing,time,side);
        animal.Fixate(eye.transform.position,.97f);
        var source=origin+facing*new Vector3(side*-.127f,.146f,.008f);
        float light=(.024f+.278f*EaseIn(.323f,.483f,time)-.105f*recoil+.078f*bite);
        Shader.SetGlobalVector("_EyeLamp",new Vector4(source.x,source.y,source.z,light));
        Shader.SetGlobalVector("_LampAxis",(origin+facing*offset-source).normalized);
        Shader.SetGlobalVector("_LampRight",facing*Vector3.right);
        Shader.SetGlobalVector("_Emergency",new Vector4(0,.7f,0,0));
    }
    void Restore(){
        cut=false;
        animal.Hide();
        eye.cullingMask=mask;eye.clearFlags=flags;eye.backgroundColor=background;
        Shader.SetGlobalTexture("_Occluders",block);
        Shader.SetGlobalFloat("_LastSight",0);
    }
    public void Stop(){
        if(!Playing)return;
        Playing=false;
        sound.CutOut();
        if(cut)Restore();
        curtain.gameObject.SetActive(false);
    }
}
}
