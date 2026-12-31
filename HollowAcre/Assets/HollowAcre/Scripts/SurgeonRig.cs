using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {
// One draw per animal. Hips, propodi, claws, eyes and the four mouth parts are
// driven directly in world space; the authored centers remain in mesh bind space.
internal sealed partial class SurgeonRig {
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    static readonly Vector3[] hip={new Vector3(.227f,.282f,.12f),new Vector3(.262f,.269f,.032f),new Vector3(.247f,.267f,-.079f),new Vector3(.205f,.29f,-.161f)};
    static readonly Vector3[] knees={new Vector3(.508f,.471f,.368f),new Vector3(.58f,.449f,.11f),new Vector3(.57f,.438f,-.163f),new Vector3(.442f,.428f,-.41f)};
    static Vector3 Mirror(Vector3 p,int s){p.x*=s;return p;}
    internal static Vector3 Hip(int i,int side)=>Mirror(hip[i],side);
    internal static Vector3 Knee(int i,int side)=>Mirror(knees[i],side);
    sealed class Leg {
        internal Transform baseJoint,knee;
        internal Vector3 root,tip,extensor,tibia,from,foot,goal;
        internal float a,b,step;
        internal bool crossing;
    }
    sealed class Chela {
        internal Transform arm,fore,wrist,claw,eye,mouth,feel;
        internal Vector3 optic,jaw,antenna;
    }
    readonly Leg[] legs=new Leg[8];
    readonly Chela[] hands={new Chela(),new Chela()};
    readonly Model rig;
    readonly Transform shell,shade;
    readonly Transform[] hinges;
    static Vector3[][] contactCloud,farCloud;
    bool settling;
    readonly SkinnedMeshRenderer distanceSkin;
    readonly Transform[] fingers=new Transform[2];
    readonly int index;
    readonly bool last;
    readonly float offset;
    Vector3 prev,velocity;
    Quaternion oldPlane;
    float motion;
    float signalTime=-100,signalPitch=1;
    bool twoKnocks;
    bool fresh=true;
    internal Transform Root=>rig.root;
    internal bool Active=>Root.gameObject.activeSelf;
    internal Vector3 CorpseCenter=>shell.position;
    internal bool Supported{get;private set;}
    internal bool Planted{get;private set;}
    internal Vector3 Contact{get;private set;}
    static Material chitin;
    static Material Surface(){
        if(chitin)return chitin;
        var shader=Resources.Load<Shader>("Shaders/Surgeon");
        var resource=Resources.Load<TextAsset>("Art/SurgeonCrust");
        var bytes=resource?resource.bytes:null;
        if(!shader||!shader.isSupported||bytes==null||bytes.Length!=512*512*4){
            Debug.LogWarning("098 crust material unavailable");
            return chitin=Specimen.Tissue;
        }
        var map=new Texture2D(512,512,TextureFormat.RGBA32,true,true){
            name="Mineral stain / shell",filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Repeat};
        map.SetPixelData(bytes,0);map.Apply(true,true);
        if(resource)Resources.UnloadAsset(resource);
        chitin=new Material(shader){name="Surgeon / chitin",enableInstancing=true};
        chitin.SetTexture("_Crust",map);
        return chitin;
    }
    // The rigid chitin segments have one joint per vertex. Cache their
    // bind-space support points once so the tumbling animal can settle on its
    // actual shell and blade edges without a runtime mesh bake.
    static Vector3[][] ContactCloud(Mesh source,string asset){
        var weights=MeshFile.Read(asset)["Skin"].weights;
        var corners=source.vertices;
        var bind=source.bindposes;
        var counts=new int[bind.Length];
        for(int i=0;i<weights.Length;i++)counts[weights[i].boneIndex0]++;
        var cloud=new Vector3[bind.Length][];
        for(int i=0;i<cloud.Length;i++)cloud[i]=new Vector3[counts[i]];
        for(int i=0;i<corners.Length;i++){
            int bone=weights[i].boneIndex0;
            cloud[bone][--counts[bone]]=bind[bone].MultiplyPoint3x4(corners[i]);
        }
        return cloud;
    }
    float GroundCorrection(bool near,float floorY){
        var cloud=near?contactCloud:farCloud;
        float low=10;
        for(int j=0;j<hinges.Length;j++){
            var samples=cloud[j];
            var row=hinges[j].localToWorldMatrix.GetRow(1);
            float floor=low-row.w;
            for(int i=0;i<samples.Length;i++){
                var p=samples[i];
                float level=row.x*p.x+row.y*p.y+row.z*p.z;
                if(level<floor)floor=level;
            }
            low=Min(low,floor+row.w);
        }
        return Max(0,floorY+.0016f-low);
    }
    internal SurgeonRig(Transform parent,int id,bool final=false){
        index=id;last=final;offset=.816f+1.911f*index;
        rig=MeshFile.Read("Art/Surgeon").Spawn(parent,Surface());
        Root.name=final?"98 / Visor":"98 / Cutter "+(id+1);
        Root.localScale=Vector3.one*SurgeonPose.Size(id);
        shell=rig["Shell"];
        var detailed=rig.skin.sharedMesh;var remote=MeshFile.Read("Art/SurgeonFar")["Skin"].mesh;
        rig.skin.quality=SkinQuality.Bone1;
        hinges=rig.skin.bones;
        if(contactCloud==null)contactCloud=ContactCloud(detailed,"Art/Surgeon");
        if(farCloud==null)farCloud=ContactCloud(remote,"Art/SurgeonFar");
        rig.skin.localBounds=new Bounds(new Vector3(0,.39f,0),new Vector3(2.831f,2.935f,2.91f));
        var properties=new MaterialPropertyBlock();
        properties.SetVector("_Molt",index==0?new Vector4(.926f,.909f,.88f,.147f):index==1?new Vector4(.676f,.827f,.933f,.634f):
            index==2?new Vector4(.924f,.664f,.559f,.891f):new Vector4(.861f,.993f,.864f,.314f));
        rig.skin.SetPropertyBlock(properties);
        if(!last){
            distanceSkin=Art.OtherDetail(rig.skin,remote);
            distanceSkin.SetPropertyBlock(properties);
        }
        for(int k=0;k<2;k++){
            string side=k==0?".L":".R";var a=hands[k];
            a.arm=rig["Reach"+side];a.fore=rig["Fold"+side];a.wrist=rig["Palm"+side];a.claw=rig["Scythe"+side];
            a.eye=rig["Eye"+side];a.mouth=rig["Mouth"+side];a.feel=rig["Ant"+side];
            a.optic=a.eye.localPosition;a.jaw=a.mouth.localPosition;a.antenna=a.feel.localPosition;
            for(int j=0;j<4;j++){
                var tag=j+side;
                var limb=legs[4*k+j]=new Leg {baseJoint=rig["Leg"+tag],knee=rig["Shin"+tag],tip=rig["Toe"+tag].localPosition};
                limb.root=limb.baseJoint.localPosition;
                limb.extensor=limb.knee.localPosition-limb.root;
                limb.tibia=limb.tip-limb.knee.localPosition;
                limb.a=limb.extensor.magnitude;limb.b=limb.tibia.magnitude;
            }
        }
        if(!last){
            shade=SoftShadow(Root,1.44f,1.304f);
            for(int i=0;i<2;i++)fingers[i]=SoftShadow(Root,.436f,.638f);
            // Prepare the shared hulls and reusable joints during site load,
            // outside the first firefight.
            corpse=new Ragdoll(this);
        }
        Hide();
    }
    internal void Knock(float time,float pitch,bool shortReply){
        signalTime=time;signalPitch=pitch;twoKnocks=shortReply;
    }
    static float Tap(float time,float beat){
        float d=time-beat;
        return SurgeonPose.Ease(-.081f,-.012f,d)*(1-SurgeonPose.Ease(.014f,.089f,d));
    }
    internal void Hide(){
        rig.Show(false);fresh=true;motion=0;signalTime=-100;
        settling=Supported=false;carry=Vector3.zero;
    }
    static void Solve(Leg k,Vector3 socket,Vector3 goal,Vector3 pole,float scale,Quaternion frame,SurgeonPose.Guard guard){
        Vector3 q=goal-socket;float d=Max(.001f,q.magnitude);
        Vector3 axis=q/d;
        float a=k.a*scale,b=k.b*scale;
        float span=Clamp(d,Abs(a-b)+.002f,a+b-.004f);
        float along=(a*a-b*b+span*span)/(2*span);
        var direction=pole-axis*Vector3.Dot(axis,pole);
        var pivot=socket+axis*along;
        float arc=Sqrt(Max(0,a*a-along*along));
        var middle=pivot+direction.normalized*arc;
        // Rotate the bend on its two-bone solution circle. This preserves
        // limb lengths and the planted tip when an elbow is beside a pipe.
        if(guard.Valid&&arc>.0001f&&guard.Excess(middle,.036f)>0){
            Vector3 across=guard.axis-axis*Vector3.Dot(guard.axis,axis);
            float length=across.magnitude;
            if(length>.001f){
                across/=length;
                float limit=Clamp(-guard.Excess(pivot,.036f)/length,-arc,arc);
                Vector3 alongWall=Vector3.Cross(axis,across);
                if(Vector3.Dot(alongWall,direction)<0)alongWall=-alongWall;
                middle=pivot+across*limit+alongWall*Sqrt(Max(0,arc*arc-limit*limit));
            }
        }
        // Solve in the carapace frame so a 180-degree turn never rolls
        // the limb around its own axis as a world-space FromTo would.
        Quaternion inv=Quaternion.Inverse(frame);
        k.baseJoint.SetPositionAndRotation(socket,frame*Quaternion.FromToRotation(k.extensor,inv*(middle-socket)));
        k.knee.SetPositionAndRotation(middle,frame*Quaternion.FromToRotation(k.tibia,inv*(goal-middle)));
    }
    void Legs(SurgeonPose pose,Creature f,float dt,float now,bool reset,bool near){
        bool mounting=f.state==BehaviourState.Emerging;
        bool jumping=f.state==BehaviourState.Strike;
        bool falls=f.state==BehaviourState.Falling;
        bool attached=mounting||f.state==BehaviourState.Lured;
        bool pipe=attached&&f.victim==-2;
        bool free=last||jumping||falls||mounting&&(pipe?f.age>1.208f&&f.age<1.963f:f.age>.818f);
        Vector3 normal=pose.plane*Y;
        if(reset||Quaternion.Angle(oldPlane,pose.plane)>35){
            velocity=Vector3.zero;motion=0;reset=true;
        }
        var delta=pose.origin-prev;
        Vector3 glide=Vector3.ProjectOnPlane(delta,normal);
        velocity=Vector3.Lerp(velocity,Vector3.ClampMagnitude(glide/Max(.001f,dt),4.11f),Damp(21,dt));
        if(!free)motion+=glide.magnitude*(1.738f/pose.scale)+Quaternion.Angle(oldPlane,pose.plane)*.0101f;
        prev=pose.origin;oldPlane=pose.plane;
        float threshold=pose.scale*Lerp(.166f,.287f,Clamp01(velocity.magnitude/2.284f));
        int allowed=((int)(motion*2))&1;
        Planted=false;
        int stance=8,first=0;
        float mostExtended=0;
        // Prioritise the trailing needle most in danger of reaching its limit.
        // Keeping two supports in reserve prevents a skid on a fast turn.
        if(near&&!reset&&!free)for(int j=0;j<8;j++){
            var limb=legs[j];
            if(limb.crossing){stance--;continue;}
            float span=limb.a+limb.b;
            float tension=(pose.Point(limb.root)-limb.foot).sqrMagnitude/(span*span);
            if(tension>mostExtended){mostExtended=tension;first=j;}
        }
        for(int order=0;order<8;order++){
            int i=(order+first)&7;
            var k=legs[i];
            Vector3 socket=pose.Point(k.root);
            Vector3 toe=k.tip*pose.scale;
            if(pipe){
                // The feeder is a 694 mm tube. Grip both curved flanks, then
                // release the needles in pairs before the body starts to roll.
                float x=Clamp(toe.x*.446f,-.312f,.312f);
                float release=mounting?SurgeonPose.Ease(1.092f+.027f*(i%4),1.298f+.025f*(i%4),f.age):0;
                var grip=new Vector3(x,Sqrt(.347f*.347f-x*x)-.347f,toe.z*1.219f);
                toe=Vector3.Lerp(grip,toe,release);
            }else if(attached){
                // At rest the animal hooks the broken grille itself. After the
                // climb begins its tips transfer from the frame to the wall.
                float leave=mounting?SurgeonPose.Ease(.114f,.643f,f.age):0;
                var grip=toe;
                if(i%4==0||i%4==3)grip.z=Sign(toe.z)*.596f;
                else grip.x=Sign(toe.x)*.842f;
                grip.y=-.043f;
                toe.y=-.158f;
                toe=Vector3.Lerp(grip,toe,leave)*(mounting?1-SurgeonPose.Ease(.827f,1.161f,f.age):1)
                    +k.tip*(pose.scale*(mounting?SurgeonPose.Ease(.827f,1.161f,f.age):0));
            }
            Vector3 at=pose.origin+pose.plane*toe;
            bool thresholdStep=!attached&&!last&&f.pos.y<.04f&&f.pos.z< -17.4f;
            if(thresholdStep)at.y+=LowWater.Grade(at.x,at.z)-(pose.origin.y-f.pos.y);
            var guard=free&&!jumping?default:pose.LegPlane(at);
            if(!free)at=guard.FixTip(at);
            float cycle=motion+.138f*(i%2)+(((i%4+i/4)&1)==1?.5f:0)+offset;
            Vector3 pole=pose.plane*k.extensor;
            if(free){
                var neutral=pose.Point(k.tip);
                float twist=Sin((falls?Min(f.age,.913f):now)*24+i*.939f);
                float curl=pose.jump*.223f+(last?.16f:0);
                var off=neutral-pose.center;
                var raised=pose.center+off*(1-curl)+pose.carapace*(Y*((.066f+.021f*twist)*pose.jump)
                    +Z*(twist*.051f*pose.jump))*pose.scale;
                if(mounting)raised=at+(pose.plane*Y)*(.087f+.069f*twist);
                if(last)raised+=pose.carapace*(Y*(.087f*twist)+Z*(.076f*Sin(now*17.8f+i*.876f)));
                if(jumping){
                    raised=Vector3.Lerp(at,raised,SurgeonPose.Ease(0,.61f,pose.jump));
                    raised.y=Max(.003f,raised.y);
                }
                if(falls)raised.y=Max(pose.origin.y-f.pos.y+.004f,raised.y);
                k.foot=raised;k.crossing=false;k.step=0;
                pole=pose.carapace*k.extensor;
                if(falls)pole.y=Max(pole.y,.071f);
            }else if(reset||Abs(Vector3.Dot(k.foot-at,normal))>.251f){
                k.foot=at;k.crossing=false;k.step=0;
            }else if(!near){
                float sweep=Sin(cycle*2*PI);
                k.foot=at+normal*(Max(0,Cos(cycle*2*PI))*.017f*velocity.magnitude)-velocity*(sweep*.056f);
                k.crossing=false;
            }else{
                float zone=Vector3.Distance(k.foot,at);
                bool turn=velocity.sqrMagnitude<.015f&&zone>.067f;
                bool ready=((i%4+i/4)&1)==allowed;
                if(!k.crossing&&stance>2&&(zone>threshold*(ready?.438f:1.138f)||turn)){
                    stance--;
                    k.from=k.foot;k.step=0;k.crossing=true;
                    Vector3 reach=Vector3.ClampMagnitude(velocity*.155f,.263f*pose.scale);
                    k.goal=guard.FixTip(at+reach);
                    if(thresholdStep)k.goal.y+=LowWater.Grade(k.goal.x,k.goal.z)-LowWater.Grade(at.x,at.z);
                }
                if(k.crossing){
                    k.step=Min(1,k.step+dt*Lerp(6.334f,13.27f,Clamp01(velocity.magnitude/3.32f)));
                    float rise=Sin(k.step*PI)*Clamp((k.from-k.goal).magnitude*.315f,.042f,.144f);
                    k.foot=Vector3.Lerp(k.from,k.goal,k.step*k.step*(3-2*k.step))+normal*rise;
                    if(k.step>=1){
                        k.foot=k.goal;k.crossing=false;stance++;
                        Planted=true;Contact=k.foot;
                    }
                }
            }
            if(guard.Valid){
                // The tuck can cross the corner bisector even when the
                // original stance cleared it. Test the final tip as well.
                if(jumping||k.crossing)guard=pose.LegPlane(k.foot);
                k.foot=guard.FixTip(k.foot);
            }
            Solve(k,socket,k.foot,pole,pose.scale,free?pose.carapace:pose.plane,guard);
        }
    }
    internal void Tick(Creature f,Vector3 eye,float dt,float now,float water){
        bool dying=!last&&f.state==BehaviourState.Falling;
        if(dying&&!fresh&&(!settling||corpse.serial==f.eventId)){
            Collapse(f,dt,water);
            return;
        }
        if(settling){fresh=true;settling=false;carry=Vector3.zero;}
        Supported=false;
        var pose=SurgeonPose.Get(f,index,!last);
        float beat=(now-signalTime)*signalPitch;
        if(beat>=0&&beat<2.05f&&(f.state==BehaviourState.Lured||f.state==BehaviourState.Listen||f.state==BehaviourState.Stalk)){
            float tap=Tap(beat,.07f)+Tap(beat,twoKnocks?.57f:.59f);
            if(!twoKnocks)tap+=Tap(beat,1.16f)+Tap(beat,1.64f);
            pose.open=Clamp01(pose.open+.339f*SurgeonPose.Ease(0,.079f,beat)*(1-SurgeonPose.Ease(twoKnocks?.61f:1.707f,twoKnocks?.92f:2.05f,beat)));
            pose.cut=.188f*tap;
        }
        if(f.copying&&f.state==BehaviourState.Listen){
            float vowel=.5f+.5f*Sin(f.age*15.617f+1.441f*Sin(f.age*7.57f));
            pose.open=Clamp01(.28f+.44f*vowel);
            pose.cut+=.071f*vowel;
        }
        bool reset=fresh||Vector3.Distance(prev,pose.origin)>1.32f;
        if(!last)carry=reset?Vector3.zero:Vector3.Lerp(carry,
            Vector3.ClampMagnitude((pose.center-shell.position)/Max(.001f,dt),5.1f),Damp(23,dt));
        if(fresh){rig.Show(true);fresh=false;}
        Root.SetPositionAndRotation(pose.origin,Quaternion.identity);
        shell.SetPositionAndRotation(pose.center,pose.carapace);
        float range=Vector3.Distance(eye,pose.center);
        bool near=last||range<(Quest2?4.187f:6.247f)+(rig.skin.enabled?.5f:0);
        if(rig.skin.enabled!=near){
            rig.skin.enabled=near;distanceSkin.enabled=!near;
            reset=true;
        }
        Legs(pose,f,dt,now,reset,near);
        float twitch=dying?1-SurgeonPose.Ease(.28f,.894f,f.age):1;
        float chatter=twitch*(1.4f+10.4f*pose.coil+6*pose.cut+9*pose.open+pose.feed*(10.14f+4.39f*pose.gnaw)+(last?5f:0)+pose.clap*10.3f);
        Vector3 local=Quaternion.Inverse(pose.carapace)*(f.gaze-pose.center);
        float tracking=Clamp(Atan2(local.x,Max(.036f,local.z))*Rad2Deg*.159f,-8,8)*twitch;
        for(int i=0;i<2;i++){
            int s=i==0?-1:1;var a=hands[i];
            var q=pose.MakeArm(s);
            a.arm.SetPositionAndRotation(q.socket,q.upper);
            a.fore.SetPositionAndRotation(q.elbow,q.fore);
            a.wrist.SetPositionAndRotation(q.wrist,q.palm);
            a.claw.SetPositionAndRotation(q.hinge,q.blade);
            float wave=Sin(now*54.93f+offset+i*.768f);
            a.eye.SetPositionAndRotation(pose.Point(a.optic),pose.carapace*Quaternion.Euler(22*pose.shock+9*pose.coil-4*pose.open-9*pose.display,tracking,0));
            a.mouth.SetPositionAndRotation(pose.Point(a.jaw),pose.carapace*Quaternion.Euler(wave*chatter,s*(6*pose.open+9*pose.coil+chatter*wave),0));
            a.feel.SetPositionAndRotation(pose.Point(a.antenna),pose.carapace*Quaternion.Euler(8*wave*pose.coil+9*pose.open+8*Sin(now*4.46f+i)*twitch+pose.clap*21,tracking+3*wave*twitch+11*s*pose.dart,0));
            if(!last){
                var fingertip=fingers[i];
                bool support=near&&f.pos.y<.034f&&q.wrist.y<.496f&&!dying;
                if(fingertip.gameObject.activeSelf!=support)fingertip.gameObject.SetActive(support);
                if(support){
                    Vector3 surface=Flat((q.wrist+q.hinge)*.5f);
                    float plane=water;
                    if(surface.z< -17.4f&&water<=pose.origin.y-f.pos.y+.006f)
                        plane=LowWater.Grade(surface.x,surface.z);
                    surface.y=plane+.0041f;
                    fingertip.SetPositionAndRotation(surface,Quaternion.Euler(90,f.yaw-28*s,0));
                }
            }
        }
        if(!last){
            if(dying){
                // A late join can begin halfway through a fall. There was no
                // preceding visible pose, so seed from this snapshot once.
                Collapse(f,dt,water);
                return;
            }
            bool grounded=f.pos.y<.436f;
            if(shade.gameObject.activeSelf!=grounded)shade.gameObject.SetActive(grounded);
            if(grounded)shade.SetPositionAndRotation(Flat(pose.center)+Y*(water+.004f),Quaternion.Euler(90,f.yaw,0));
        }
    }
    void Collapse(Creature f,float dt,float water){
        if(!settling){
            corpse.Start(f,carry);settling=true;Planted=false;
            for(int i=0;i<2;i++)fingers[i].gameObject.SetActive(false);
        }
        corpse.Tick(dt,water,rig.skin.enabled);
    }
}
}
