using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public partial class Operation {
    float lastStartle=-100;
    ShiftRadio shiftRadio;
    readonly PumpWorker[] shift=new PumpWorker[2];
    partial void PatientStart(){
        shiftRadio=new ShiftRadio(drain.root);
        for(int i=0;i<2;i++)shift[i]=new PumpWorker(drain.root,i);
    }
    partial void PatientTick(float dt){
        for(int j=0;j<2;j++){
            int guide=world.escort[j];
            // In a split squad the casualty faces the teammate who reached
            // them, including when this observer is still across the room.
            if(!world.Here(guide)){
                float best=float.MaxValue;
                for(int id=0;id<4;id++)if(world.Here(id)&&world.health[id]>0){
                    float distance=(team[id].root-world.evac[j]).sqrMagnitude;
                    if(distance<best){best=distance;guide=id;}
                }
            }
            var focus=world.Here(guide)?team[guide].head:pilot.p.head;
            var man=shift[j];
            man.talking=shiftRadio.SpeakingAt(j);
            bool covered=false;
            if((world.Waiting(j)||world.time-world.followAt[j]<2)&&world.Here(guide)){
                var arm=man.GuideShoulder;
                covered=(team[guide].left-arm).sqrMagnitude<.097f||(team[guide].right-arm).sqrMagnitude<.097f;
            }
            man.Tick(world,dt,pilot.p.head,focus,covered);
            if(man.fastening!=null)sound.Play(man.fastening,man.Wound,.694f,j==0?1:.945f,6.8f);
            float d=GroundDistance(man.position,pilot.p.head);
            if(man.stepped&&d<12){
                sound.Step(man.position,true,false,.285f);
                if(d<8)drain.Wake(man.position,.63f);
            }
            if(!shiftRadio.speaking&&man.exhale&&d<7.5f)sound.Play(j==0?"respirator0":"respirator1",man.face.position,.241f,j==0?.87f:1.07f,8);
        }
        if(world.exposed>=0&&world.exposedAt!=lastStartle){
            lastStartle=world.exposedAt;
            if(world.time-lastStartle<.418f){
                var p=world.beings[world.exposed].pos;
                sound.Play("surgeonGill",p+Vector3.up*.32f,.681f,1.102f,17);
                drain.Wake(p,.74f);
            }
        }
        shiftRadio.Tick(world,shift,pilot.p.head,dt,sound.LastSight||world.health[Slot]<=0);
    }
}

// Knee, boot and hand contacts are solved in metres. Only the path, treatment
// and evacuation state are authoritative. The rendered gait is pose-local.
public sealed class PumpWorker {
    readonly int j;
    readonly float size,build;
    readonly Model m;
    public readonly Transform face;
    readonly Transform waist,coat,shadow;
    readonly Transform[] leg=new Transform[2],shin=new Transform[2],boot=new Transform[2],
        upper=new Transform[2],arm=new Transform[2],hand=new Transform[2],contact=new Transform[2];
    readonly Walker[] feet={new Walker(),new Walker()};
    readonly static Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    public Vector3 position;
    public bool stepped,exhale;
    internal bool talking;
    internal string fastening;
    internal Vector3 Wound=>arm[0].TransformPoint(0,-.084f,0);
    internal Vector3 Support(Vector3 at,Glove glove){
        // A capsule follows the flexed sleeve. Use the palm and individual
        // finger pads so a contact survives the wrap gaining thickness.
        var bone=arm[0];
        var axis=-bone.up;
        Vector3 c=bone.position;
        Vector3 d=at-c;
        float v=Clamp(Vector3.Dot(d,axis),.03f,.246f);
        Vector3 normal=(d-axis*v).normalized;
        if(normal.sqrMagnitude<.1f)return Vector3.zero;
        float push=0;
        for(int i=0;i<6;i++){
            var p=(i==5?at:glove.Tip(i))-c;
            float h=Vector3.Dot(p,axis);
            var delta=p-axis*Clamp(h,.024f,.252f);
            float radius=(h<.145f?DisplayedDressing>.04f?.103f:.086f:.066f)*build+(i==5?.031f:.009f);
            float gap=delta.magnitude;
            if(gap<radius)push=Max(push,(radius-gap)/Max(.65f,Vector3.Dot(delta.normalized,normal)));
        }
        return normal*Min(push,.078f);
    }
    readonly Transform wrap,buckle;
    int secured;
    float signal,flinch,protect,offer,warnAt,nextScan,murmur,neckPitch,quiet;
    internal float WaitPose=>quiet;
    internal Vector3 GuideShoulder=>coat.TransformPoint(.197f,.35f,.162f);
    bool warned;
    Vector3 alarm;
    internal float DisplayedDressing=>wrap&&wrap.gameObject.activeSelf?wrap.localScale.y:0;
    internal bool Buckled=>buckle&&buckle.gameObject.activeSelf;
    internal float Recoil=>protect;
    internal float Greeting=>signal;
    void Watch(Mission w,float dt,bool inLift){
        if(inLift){warned=false;protect=MoveTowards(protect,0,dt*1.95f);return;}
        if((nextScan-=dt)<=0){
            nextScan=.148f+.025f*j;
            float best=15.21f;
            bool alert=false;
            for(int i=0;i<w.beings.Length;i++){
                var c=w.beings[i];
                if(!c.Hostile)continue;
                float sq=(c.pos-position).sqrMagnitude;
                if(sq>best||Physics.Linecast(position+Y*(.898f+stand*.56f),c.pos+Y*.18f,Walls,QueryTriggerInteraction.Ignore))continue;
                best=sq;alarm=c.pos;alert=true;
            }
            if(alert){
                if(!warned)flinch=.57f;
                warnAt=w.time;
            }
            warned=alert||w.time-warnAt<.704f;
        }
        protect=Lerp(protect,warned?1:0,Damp(warned?8.69f:3.2f,dt));
    }
    void Dress(float progress,bool reset){
        fastening=null;
        if(reset)secured=progress>=1?3:progress>.31f?2:progress>.02f?1:0;
        if(progress<=.001f)secured=0;
        else if(progress>=.9998f&&secured<3){secured=3;fastening="dressingCatch";}
        else if(progress>.315f&&secured<2){secured=2;fastening="dressingDraw";}
        else if(progress>.018f&&secured<1){secured=1;fastening="dressingOpen";}
        if(wrap){
            bool show=progress>.048f;
            if(wrap.gameObject.activeSelf!=show)wrap.gameObject.SetActive(show);
            if(show)wrap.localScale=new Vector3(1,Lerp(.11f,1,InverseLerp(.04f,.836f,progress)),1);
        }
        if(buckle){
            bool show=progress>.811f;
            if(buckle.gameObject.activeSelf!=show)buckle.gameObject.SetActive(show);
            if(show){
                float k=Kinetics.Ease(InverseLerp(.81f,.9999f,progress));
                buckle.localScale=new Vector3(1,Max(.02f,k),1);
                buckle.localRotation=Quaternion.Euler(0,Lerp(-9,58,k),0);
            }
        }
    }
    float yaw,look,glance,stand,lastTime=-1,stride,breathing,velocity,breathDue;
    bool far;
    int next,run=-1;
    public PumpWorker(Transform parent,int index){
        j=index;size=j==0?.984f:1.036f;build=j==0?1.024f:.984f;
        m=MeshFile.Read("Art/Works").Spawn(parent,fabric);
        m.root.name=j==0?"Voss / Screen fitter":"Hale / Electrician";
        waist=m["Waist"];coat=m["Coat"+j];face=m["Head"+j];
        m.Show("Coat"+(1-j),false);m.Show("Head"+(1-j),false);
        // The geometry is centred on the forearm axis. Changing only the
        // longitudinal scale rolls the pad up the sleeve from the wrist.
        if(m.Has("Wrap")){
            wrap=m["Wrap"];wrap.SetParent(m["Arm.L"],false);
            wrap.localPosition=Vector3.down*.142f;wrap.localRotation=Quaternion.identity;
            buckle=m["Lock"];buckle.SetParent(m["Arm.L"],false);
            // Fasten at the distal edge of the wrap. The operator's thumb
            // covers its centre while the outer tab closes at the wrist.
            buckle.localPosition=Vector3.down*.122f;
            m.Show("Wrap",false);m.Show("Lock",false);
        }
        shadow=SoftShadow(m.root,1.29f,.99f);
        for(int i=0;i<2;i++){
            string s=i==0?".L":".R";
            leg[i]=m["Leg"+s];shin[i]=m["Calf"+s];boot[i]=m["Shoe"+s];
            upper[i]=m["Bicep"+s];arm[i]=m["Arm"+s];hand[i]=m["Hand"+s];
            contact[i]=SoftShadow(m.root,.293f,.487f);
        }
    }
    public void Tick(Mission w,float dt,Vector3 eye,Vector3 leader,bool shoulderCovered=false){
        bool aided=(w.aided&(1<<j))!=0,inLift=(w.boarded&(1<<j))!=0;
        Vector3 dest=w.evac[j];
        bool reset=w.run!=run||lastTime>w.time+.07f||GroundDistance(dest,position)>3.4f;
        if(reset){
            run=w.run;position=dest;stand=aided?1:0;
            quiet=w.Waiting(j)?1:0;
            flinch=protect=offer=signal=murmur=nextScan=0;
            warned=false;warnAt=-100;alarm=dest;breathing=j*1.707f;
            yaw=look=j==0?146:212;glance=8;next=j;stride=j*2.11f;velocity=0;breathDue=.35f+j*.842f;
        }
        lastTime=w.time;
        bool cheap=GroundDistance(eye,dest)>(far?3.72f:4.1f);
        if(far!=cheap){
            far=cheap;
            foreach(var piece in MeshFile.Read(far?"Art/WorldWorks":"Art/Works").pieces)
                if(piece.mesh&&m[piece.key].TryGetComponent<MeshFilter>(out var f))f.sharedMesh=piece.mesh;
        }
        var old=position;
        position=Vector3.Lerp(position,dest,Damp(17.41f,dt));
        var delta=Flat(position-old);
        velocity=Lerp(velocity,Min(2.8f,delta.magnitude/Max(.004f,dt)),Damp(8.51f,dt));
        float attention=GroundDistance(leader,position);
        float progress=aided?1:w.firstAid[j];
        Dress(progress,reset);
        Watch(w,dt,inLift);
        float approaching=1-InverseLerp(1.23f,2.542f,attention);
        offer=Lerp(offer,!aided&&w.pumps==3?Max(approaching,InverseLerp(0,.14f,progress)):0,Damp(4.15f,dt));
        murmur=Lerp(murmur,talking?1:0,Damp(7,dt));
        bool wave=talking&&!aided&&attention>2.896f&&attention<9.46f&&!warned;
        signal=MoveTowards(signal,wave?1:0,dt*(wave?1.814f:1.393f));
        // Give the guiding glove time to clear the sleeve before replying.
        bool responding=w.Waiting(j)&&w.quietUntil[j]-w.time<8.484f&&(!shoulderCovered||quiet>.01f);
        quiet=MoveTowards(quiet,responding?1:0,dt*(responding?2.41f:1.92f));
        float hush=Kinetics.Ease(quiet);
        float duck=Max(protect,hush*.48f)*(1-offer);
        flinch=Max(0,flinch-dt);float jolt=Sin(flinch*PI/.57f)*duck;
        var see=Vector3.Lerp(leader,alarm+Y*.32f,protect*(1-offer));
        var target=velocity>.19f?delta:inLift?new Vector3(j==0?.568f:-.461f,0,1):attention<5.1f?Flat(leader-position):Vector3.zero;
        float wanted=target.sqrMagnitude>.000008f?Atan2(target.x,target.z)*Rad2Deg:yaw;
        if(!aided)wanted=(j==0?146:212)+Clamp(DeltaAngle(j==0?146:212,wanted),-22,22);
        yaw=MoveTowardsAngle(yaw,wanted,(aided?171:32)*dt);
        look=LerpAngle(look,attention<4.89f||duck>.33f?Atan2(see.x-position.x,see.z-position.z)*Rad2Deg:yaw,Damp(4.2f+duck*2.62f,dt));
        // Take the injured arm back before loading the knee. The dressing
        // remains visible for a beat while the operator lets go.
        bool riseNow=aided&&(stand>.01f||w.guideReady[j]-w.time<1.568f);
        stand=MoveTowards(stand,riseNow?1:0,dt*(j==0?1.036f:1.004f));
        float upright=Kinetics.Ease(stand),low=1-upright;
        float move=InverseLerp(.036f,1.25f,velocity);
        stride+=delta.magnitude*5.91f;
        breathing+=dt*(2.24f+low*.946f+velocity*.67f);
        exhale=(breathDue-=dt)<=0;
        if(exhale)breathDue=(aided?4.376f:3.271f)+j*.284f+.639f*Sin(breathing);
        float breathe=Sin(breathing),sway=move*Sin(stride);
        Vector3 scale=new Vector3(build,size,build);
        var q=Quaternion.Euler(0,yaw,0);
        var right=q*X;var forward=q*Z;
        float rise=Sin(PI*stand);
        Vector3 hips=position+Y*((.908f-.49f*low-.022f*move+.011f*move*Cos(stride*2)-(.062f*duck+.038f*jolt)*upright)*size)
            +right*(.024f*sway-.051f*low)-forward*(low*.036f-rise*.054f);
        waist.SetPositionAndRotation(hips,q*Quaternion.Euler(3*low,4*sway,1.38f*sway));waist.localScale=scale;
        float stoop=8+low*14+rise*12+2*move+duck*8.7f+jolt*6.8f-offer*5.8f;
        var torso=q*Quaternion.Euler(stoop,-6-3*sway,3.62f+low*2.11f);
        // Take some of each heel strike in the lower back and keep the head
        // carried by the coat. Keep the stagger during a startle and rise.
        var shoulderBase=hips+Y*(.072f*size+.0038f*breathe-.0083f*size*move*Cos(stride*2))-right*(.012f*sway);
        coat.SetPositionAndRotation(shoulderBase,torso);coat.localScale=scale;
        float wantedPitch=-Atan2(leader.y-(hips.y+.609f),Max(.28f,attention))*Rad2Deg;
        glance=MoveTowards(glance,Lerp(Clamp(wantedPitch,-24,15),8+10*low,InverseLerp(2.64f,4.61f,attention)),39*dt);
        float pitch=glance+low*4+rise*11.46f+.69f*breathe+duck*14+jolt*7+.28f*murmur*Sin(w.time*6.11f);
        float dressing=offer*InverseLerp(.02f,.23f,progress)*(1-InverseLerp(.79f,.998f,progress));
        pitch=Lerp(pitch,28.36f+.68f*breathe,dressing*.88f);
        neckPitch=reset?pitch:LerpAngle(neckPitch,pitch,Damp(duck>.15f?15:8.75f,dt));
        face.SetPositionAndRotation(coat.TransformPoint(0,.594f,.013f),q*Quaternion.Euler(neckPitch,Clamp(DeltaAngle(yaw,look),-47,47),2.41f));
        face.localScale=Vector3.one*build;
        shadow.position=position+Y*.014f;stepped=false;
        var flatVelocity=Vector3.ClampMagnitude(delta/Max(.005f,dt),2.69f);
        int first=next;
        for(int k=0;k<2;k++){
            int i=(first+k)%2;
            float s=2*i-1;
            var foot=feet[i];
            var goal=position+right*(s*.118f*build)+forward*(s*.054f)+Y*(.097f*size);
            if(reset||stand<.84f)foot.Place(goal,yaw+s*6);
            if(!foot.stepping&&!feet[1-i].stepping&&(GroundDistance(goal,foot.point)>.198f||Abs(DeltaAngle(foot.angle,yaw))>48)){
                foot.Step(goal+flatVelocity*(i==0?.084f:.098f));next=1-i;
            }
            if(foot.Tick(yaw+s*7,Lerp(.258f,.151f,velocity/2.6f)+(i==0?.016f:0),.088f,dt))stepped=true;
            var ankle=Vector3.Lerp(foot.point,position+q*(i==0?new Vector3(-.229f,.097f,.408f):new Vector3(.178f,.145f,-.366f))*size,low);
            var hip=hips+right*(s*.101f*build);
            var knee=Kinetics.Solve(hip,ankle,forward+right*(s*.21f),.427f*size,.404f*size);
            if(i==1)knee=Vector3.Lerp(knee,position+q*new Vector3(.163f,.099f,.028f)*size,low);
            Kinetics.Sleeve(leg[i],hip,knee,q,.427f,build);Kinetics.Sleeve(shin[i],knee,ankle,q,.404f,build);
            var angle=Quaternion.Euler(foot.stepping?Sin(2*PI*foot.alpha)*12:0,foot.angle,0);
            boot[i].SetPositionAndRotation(ankle,Quaternion.Slerp(angle,q*Quaternion.Euler(i==0?0:64,s*10,0),low));
            boot[i].localScale=scale;contact[i].SetPositionAndRotation(Flat(ankle)+forward*.045f+Y*.009f,Quaternion.Euler(90,yaw,0));
        }
        // The right hand supports the injured left forearm. The fitter braces
        // on his knee for the first half of the rise, then resumes supporting it.
        var injured=coat.TransformPoint(.056f-.016f*j,.151f+.022f*j+.009f*breathe,.247f+.022f*low);
        if(j==1)injured+=right*(.012f*rise)-Y*(.053f*rise);
        injured+=offer*(Y*.089f+forward*.068f+right*.026f);
        var brace=injured-right*.101f-forward*.023f-Y*.043f;
        var reach=position+q*new Vector3(-.154f,.607f,.336f);
        brace=Vector3.Lerp(brace,reach,(j==0?.67f:.32f)*rise);
        brace+=offer*(right*.152f-Y*.045f);
        float hail=Kinetics.Ease(signal)*(1-offer);
        var raised=coat.TransformPoint(.308f+.044f*Sin(4.78f*w.time),.647f+j*.052f,.314f);
        var shield=coat.TransformPoint(.141f,.614f,.288f);
        var rightHand=Vector3.Lerp(raised,shield,duck);
        // A firm acknowledgement, then rest the hand by the injured sleeve.
        // A frightened worker always protects their face first.
        float held=8.484f-(w.quietUntil[j]-w.time);
        float stop=hush*(1-protect)*(1-SmoothStep(0,1,InverseLerp(1.077f,1.724f,held)));
        var reply=coat.TransformPoint(.357f,.484f+.034f*Sin(PI*stop),.325f);
        rightHand=Vector3.Lerp(rightHand,reply,stop);
        // A quiet recall gets a deliberate hand to the chest. No nod or
        // sudden head turn. Never reach through a guide still gripping us.
        float since=w.time-w.followAt[j];
        float copy=w.Following(j)&&!w.Waiting(j)&&w.followAt[j]>=0&&!shoulderCovered?
            SmoothStep(0,1,InverseLerp(.38f,.827f,since))*(1-SmoothStep(0,1,InverseLerp(1.127f,1.769f,since)))*(1-protect):0;
        var confirm=coat.TransformPoint(.129f,.357f,.226f+.07f*Sin(PI*copy));
        rightHand=Vector3.Lerp(rightHand,confirm,copy);
        float reaching=Max(Max(hail,protect*(1-offer)),Max(stop,copy));
        brace=Vector3.Lerp(brace,rightHand,reaching)+(right*.094f+forward*.048f)*Sin(reaching*PI);
        for(int i=0;i<2;i++){
            float s=i*2-1;
            var shoulder=coat.TransformPoint(.212f*s,.39f,0);
            var wrist=i==0?injured:brace;
            var elbow=Kinetics.Solve(shoulder,wrist,right*(s*.87f)-Y*.62f-forward*.17f,.306f*size,.287f*size);
            Kinetics.Sleeve(upper[i],shoulder,elbow,torso,.306f,build);
            Kinetics.Sleeve(arm[i],elbow,wrist,torso,.287f,build);
            var rot=Quaternion.FromToRotation(torso*Vector3.down,(wrist-elbow).normalized)*torso;
            hand[i].SetPositionAndRotation(wrist,rot*Quaternion.Euler(i==0?-9:16,i==0?32:-53,0));
            if(i==1&&reaching>0)hand[i].rotation=Quaternion.Slerp(hand[i].rotation,q*Quaternion.Euler(-156+duck*39,-19,22+duck*37),reaching);
            if(i==1&&stop>0)hand[i].rotation=Quaternion.Slerp(hand[i].rotation,q*Quaternion.Euler(-172,-5,15),stop);
            if(i==1&&copy>0)hand[i].rotation=Quaternion.Slerp(hand[i].rotation,q*Quaternion.Euler(-125,61,-47),copy);
            hand[i].localScale=Vector3.one*build;
        }
    }
}
}
