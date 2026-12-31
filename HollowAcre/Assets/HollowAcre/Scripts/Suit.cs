using System;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;

namespace HollowAcre {
public static class Kinetics {
    public static Vector3 Solve(Vector3 a,Vector3 c,Vector3 hint,float first,float second) {
        Vector3 target=c-a;
        float d=Mathf.Max(.002f,target.magnitude);
        Vector3 f=target/d;
        Vector3 axis=hint-Vector3.Dot(hint,f)*f;
        if(axis.sqrMagnitude<.0002f)axis=Vector3.Cross(f,Mathf.Abs(f.y)>.92f?Vector3.right:Vector3.up);
        float along=Mathf.Clamp((first*first-second*second+d*d)/Mathf.Max(.001f,2*d),.026f,first);
        float lift=Mathf.Sqrt(Mathf.Max(0,first*first-along*along));
        return a+f*along+axis.normalized*lift;
    }
    public static void Sleeve(Transform t,Vector3 a,Vector3 b,Quaternion frame,float length,float scale){
        Vector3 v=b-a;
        if(v.sqrMagnitude<.00001f)v=frame*Vector3.down*.02f;
        t.SetPositionAndRotation(a,Quaternion.FromToRotation(frame*Vector3.down,v)*frame);
        t.localScale=new Vector3(scale,Mathf.Max(.15f,v.magnitude/length),scale);
    }
    public static float Angle(Quaternion q,float fallback){
        var f=q*Vector3.forward;
        return f.x*f.x+f.z*f.z<.0105f?fallback:Mathf.Atan2(f.x,f.z)*Mathf.Rad2Deg;
    }
    public static float PhysicalDrop(float height,float trackedY,Quaternion view){
        float pitch=Mathf.Clamp01(-(view*Vector3.forward).y);
        float down=Mathf.Clamp01(1-(view*Vector3.up).y);
        float nod=(.108f*pitch+.097f*down)*Mathf.Clamp(height/1.66f,.82f,1.17f);
        float drop=height-trackedY;
        // A neck pivot lowers the eyes on a nod. Blend out this allowance in deep squats.
        float weight=1-Mathf.InverseLerp(.235f,.55f,drop);
        return Mathf.Clamp(drop-weight*nod-.027f,0,height*.593f);
    }
    public static float Ease(float t){t=Mathf.Clamp01(t);return t*t*(3-2*t);}
}
public sealed class Walker {
    public Vector3 point,from,to;
    public float angle,alpha=1;
    public bool stepping=>alpha<1;
    public void Place(Vector3 pos,float yaw){point=from=to=pos;angle=yaw;alpha=1;}
    public void Step(Vector3 pos){from=point;to=pos;alpha=0;}
    public bool Tick(float yaw,float duration,float lift,float dt){
        if(!stepping)return false;
        alpha=Mathf.Min(1,alpha+dt/duration);
        float p=Kinetics.Ease(alpha);
        point=Vector3.Lerp(from,to,p)+Vector3.up*(lift*4*alpha*(1-alpha));
        angle=Mathf.LerpAngle(angle,yaw,Damp(17,dt));
        return !stepping;
    }
}
public class Suit {
    public const int Torch=1,SeatedMag=2,Charged=4,Support=8,Held=16,Racking=32,GripL=64,GripR=128,TriggerL=256,TriggerR=512,Lock=1024,Down=2048,Stowed=4096,LeftMain=8192,Loose=16384,Withdraw=32768;
    // Preserve the original packet layout. Four four-bit joint values ride above the stance flags.
    public static int EncodeInputs(Palm left,Palm right){
        return (Mathf.RoundToInt(Mathf.Clamp01(left.squeeze)*15)<<16)|
            (Mathf.RoundToInt(Mathf.Clamp01(right.squeeze)*15)<<20)|
            (Mathf.RoundToInt(Mathf.Clamp01(left.trigger)*15)<<24)|
            (Mathf.RoundToInt(Mathf.Clamp01(right.trigger)*15)<<28);
    }
    public readonly Model kit;
    public readonly Transform core,head,root;
    public readonly Transform[] slots=new Transform[3];
    public readonly Transform[] hands=new Transform[2],cuffs=new Transform[2];
    public readonly bool local;
    public float reach=1;
    public float drop;
    public Vector3 center,pelvis,velocity;
    public float chestYaw;
    public Vector3 holster=>pelvis+Quaternion.Euler(0,chestYaw,0)*new Vector3(.296f*core.localScale.x,.029f*core.localScale.y,.12f*core.localScale.x);
    public float leftReach=1,rightReach=1;
    public bool footstep;
    public int signalHand=-1;
    readonly Transform shadow,seal;
    readonly Transform[] watch=new Transform[4];
    readonly Transform vital;
    readonly Renderer line;
    int lastPips=-1,lastLife=-1;
    void Watch(in PlayerPose body){
        if(!local)return;
        int pips=body.gun<=0?0:(body.mags&7)|((body.flags&Charged)!=0?8:0);
        if(pips!=lastPips){
            for(int i=0;i<4;i++)watch[i].gameObject.SetActive((pips&(1<<i))!=0);
            lastPips=pips;
        }
        int life=Mathf.Clamp(Mathf.CeilToInt(body.health),0,100);
        if(life!=lastLife){
            lastLife=life;
            float width=Mathf.Max(.0001f,life*.000386f);
            vital.localScale=new Vector3(.0014f,.0041f,width);
            vital.localPosition=new Vector3(-.0844f,-.181f,.0202f-width*.5f);
            Paint(line,Hex(life>55?"a9d29c":life>23?"f4b750":"f55236"));
        }
    }
    readonly Transform[] contacts=new Transform[2];
    readonly Walker[] feet={new Walker(),new Walker()};
    readonly Transform[] femur=new Transform[2],shin=new Transform[2],shoe=new Transform[2],arm=new Transform[2],fore=new Transform[2];
    public readonly Glove[] gloves=new Glove[2];
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    Vector3 prev;
    int next;
    float gait,breathing,collapse;
    bool boot,compact,simpleHands;
    int handFrame;
    float accumulated;
    public void Detail(float distance,bool briefing=false){
        if(local)return;
        // Keep skinning the fingers when we change the mesh. Dense stitching on
        // a hand becomes subpixel well before a gas mask or a silhouette does.
        bool easy=distance>(briefing?4.3f:Quest2?1.37f:1.83f)+(simpleHands?-.174f:.174f);
        if(easy!=simpleHands){
            simpleHands=easy;gloves[0].Detail(easy);gloves[1].Detail(easy);
        }
        bool small=distance>(briefing?5.24f:Quest2?2.17f:3.14f)+(compact?-.296f:.271f);
        if(small==compact)return;
        compact=small;
        var parts=MeshFile.Read(small?"Art/WorldOperator":"Art/Operator");
        foreach(var piece in parts.pieces){
            if(!piece.mesh)continue;
            if(kit[piece.key].TryGetComponent<MeshFilter>(out var filter))filter.sharedMesh=piece.mesh;
        }
    }
    public Suit(Transform parent,bool firstPerson=false){
        local=firstPerson;
        kit=MeshFile.Read("Art/Operator").Spawn(parent,Art.fabric);
        root=kit.root;core=kit["Core"];head=kit["Helmet"];
        kit.Parent("Light","Helmet");kit.Show("Helmet",!local);
        seal=kit.Has("Seal")?kit["Seal"]:null;kit.Show("Seal",!local);
        for(int j=0;j<3;j++){kit.Parent("Slot"+j,"Core");slots[j]=kit["Slot"+j];}
        for(int i=0;i<2;i++){
            string s=i==0?".L":".R";
            kit.Parent("Cuff"+s,"Glove"+s);
            femur[i]=kit["Thigh"+s];shin[i]=kit["Shin"+s];shoe[i]=kit["Boot"+s];
            arm[i]=kit["Upper"+s];fore[i]=kit["Fore"+s];hands[i]=kit["Glove"+s];cuffs[i]=kit["Cuff"+s];
            gloves[i]=new Glove(hands[i],i==0);
        }
        if(local){
            for(int j=0;j<4;j++)
                watch[j]=Solid(fore[0],j==3?"Chamber":"Pouch",new Vector3(-.0844f,-.207f,.016f-.01f*j),
                    new Vector3(.0014f,.021f,.0061f),j==3?"f9b14f":"8be2d4",1.11f);
            vital=Solid(fore[0],"Vitals",Vector3.zero,Vector3.one,"ffffff",1.1f);
            line=vital.GetComponent<Renderer>();
        }
        shadow=SoftShadow(root,1.122f,.984f);
        for(int i=0;i<2;i++)contacts[i]=SoftShadow(root,.298f,.531f);
    }
    public void Fit(in PlayerPose body,float dt,float talking=0,bool fitArms=true){
        float height=Mathf.Clamp(body.height,1.13f,2.23f);
        float scale=height/1.659f;
        float width=Mathf.Lerp(1,scale,.61f);
        bool reset=!boot || GroundDistance(prev,body.root)>1.3f;
        Vector3 travel=Flat(body.root-prev);
        Vector3 pace=travel/Mathf.Max(.005f,dt);
        velocity=reset?Vector3.zero:Vector3.Lerp(velocity,Vector3.ClampMagnitude(pace,6),Damp(13,dt));
        float speed=velocity.magnitude;
        breathing+=dt*(2.22f+speed*.92f);
        float breath=Mathf.Sin(breathing);
        prev=body.root;
        bool down=(body.flags&Down)!=0;
        float target=down&&!local?1:0;
        collapse=reset?target:Mathf.MoveTowards(collapse,target,dt*(target>0?2.9f:2.13f));
        float sink=Kinetics.Ease(collapse);
        float d=Mathf.Lerp(Kinetics.PhysicalDrop(height,body.head.y-body.root.y,body.headRot),.719f*scale,sink);
        drop=reset?d:Mathf.Lerp(drop,d,Damp(21,dt));
        // The rig must rotate in the same tracking frame as the head and controllers
        // on a snap turn or re-centre. Otherwise a lagging shoulder can cross the eyes.
        float yawStep=Mathf.Abs(Mathf.DeltaAngle(chestYaw,body.yaw));
        chestYaw=reset||yawStep>26.5f?body.yaw:Mathf.LerpAngle(chestYaw,body.yaw,Damp(18,dt));
        Quaternion facing=Quaternion.Euler(0,chestYaw,0);
        Vector3 right=facing*X,forward=facing*Z;
        float bend=Mathf.Clamp01(drop/(.56f*scale));
        float incline=2+18*bend+Mathf.Min(4,speed*1.13f)+14*sink;
        float nod=Mathf.Clamp01(-(body.headRot*Z).y);
        Vector3 ground=Flat(body.head)-forward*((.135f+.068f*nod+.01f*bend)*width);
        gait+=travel.magnitude*5.433f;
        float tip=Mathf.SmoothStep(0,1,Mathf.Clamp01(speed*.8f));
        float swing=tip*Mathf.Sin(gait);
        float bounce=(.01f*Mathf.Cos(2*gait)-.012f)*tip;
        pelvis=ground+Y*(body.root.y+.947f*scale-drop*.866f+bounce)-forward*((.128f*bend+.016f)*scale)+right*(swing*.027f);
        Vector3 upright=new Vector3(width,scale,width);
        var hips=kit["Hips"];
        hips.SetPositionAndRotation(pelvis,facing*Quaternion.Euler(bend*7,swing*5,-swing*2));
        hips.localScale=upright;
        Vector3 chest=pelvis+Y*(.072f*scale+breath*.0033f);
        // The highest pull tab must remain below the eyes even at the bottom of a
        // fast squat. Compress the upper spine, independently from the legs.
        float clearance=.253f+.044f*Mathf.Clamp01(1-scale);
        float ceiling=body.head.y-clearance-.191f*scale-.109f;
        if(!down||local)chest.y=Mathf.Min(chest.y,ceiling);
        // Counterbalance the stride at the lumbar spine. The pelvis follows
        // the support foot, the shoulder line stays over the centre of mass.
        // Keep a local operator's physical belt and pouch locations intact.
        if(!local){
            chest-=right*(swing*.0175f);
            chest.y-=bounce*.62f;
        }
        core.SetPositionAndRotation(chest,
            facing*Quaternion.Euler(incline+breath*.3f,-swing*(local?3:1.85f),swing*(local?1.51f:.79f)));
        core.localScale=upright;
        center=core.TransformPoint(0,.328f,0);
        if(!local){
            var chin=core.TransformPoint(.026f,.517f,.067f);
            // Pivot a visible helmet about the top of the neck. Inverting the
            // full eye offset at every pitch angle used to pull the mask away
            // from its collar. The head camera and the network pose are untouched.
            Vector3 eyes=body.head-body.headRot*(Z*.121f*width);
            var neck=core.TransformPoint(0,.637f,.008f);
            var fromEyes=eyes-neck;
            // A small residual keeps the seal compliant when the operator leans.
            // At deep crouch or unusual proportions the collar follows the rig.
            float compliance=Mathf.Lerp(.22f,.37f,bend);
            var mounted=neck+Vector3.ClampMagnitude(fromEyes*compliance,.034f*width);
            head.SetPositionAndRotation(Vector3.Lerp(mounted,chin,sink),
                Quaternion.Slerp(body.headRot,facing*Quaternion.Euler(49+breath*2.5f,9,-6),sink));
            head.localScale=Vector3.one*width;kit.Show("Light",(body.flags&Torch)!=0);
            if(seal){
                Vector3 a=core.TransformPoint(0,.443f,-.015f),b=head.TransformPoint(0,-.017f,-.024f);
                var v=b-a;
                seal.SetPositionAndRotation(a,Quaternion.FromToRotation(facing*Y,v)*facing);
                seal.localScale=new Vector3(width,Mathf.Max(.34f,v.magnitude/.163f),width);
            }
        }
        shadow.position=ground+Y*(ground.z< -50?.016f:Yard.Grade(ground.x,ground.z)+.009f);
        footstep=false;
        int start=next;
        for(int pass=0;pass<2;pass++){
            int i=(start+pass)%2;
            float s=i*2-1;
            var leg=feet[i];
            Vector3 goal=ground+right*(s*(.136f+.089f*bend)*width)+forward*(s*.047f-.032f*scale)+Y*(.104f*scale);
            if(reset)leg.Place(goal,chestYaw+s*6);
            if(!leg.stepping&&!feet[1-i].stepping&&(GroundDistance(goal,leg.point)>(speed<.09f?.079f:.214f)*scale||Mathf.Abs(Mathf.DeltaAngle(leg.angle,chestYaw))>43)){
                leg.Step(goal+Vector3.ClampMagnitude(velocity*.102f,.315f*scale));
                next=1-i;
            }
            float sprint=Mathf.InverseLerp(.04f,4.3f,speed);
            if(leg.Tick(chestYaw+s*6,Mathf.Lerp(.24f,.126f,sprint),.065f+.061f*sprint,dt))footstep=true;
            var hip=pelvis+right*(s*.103f*width);
            var joint=leg.point;
            var bootAngle=Quaternion.Euler(leg.stepping?Mathf.Sin(leg.alpha*Mathf.PI*2)*15:0,leg.angle,0);
            if(sink>0){
                joint=Vector3.Lerp(joint,ground+facing*(i==0?new Vector3(-.237f,.108f,.334f):new Vector3(.191f,.148f,-.341f))*scale,sink);
                bootAngle=Quaternion.Slerp(bootAngle,facing*Quaternion.Euler(i==0?0:67,i==0?-11:18,0),sink);
            }
            if(joint.z> -50)joint.y+=Yard.Grade(joint.x,joint.z);
            var knee=Kinetics.Solve(hip,joint,forward+right*s*(.147f+.292f*bend),.433f*scale,.419f*scale);
            if(i==1&&sink>0)knee=Vector3.Lerp(knee,ground+Y*body.root.y+facing*new Vector3(.207f,.092f,.083f)*scale,sink);
            Kinetics.Sleeve(femur[i],hip,knee,facing,.43f,width);
            Kinetics.Sleeve(shin[i],knee,joint,facing,.412f,width);
            shoe[i].SetPositionAndRotation(joint,bootAngle);shoe[i].localScale=upright;
            var sole=Flat(joint)+shoe[i].forward*.044f;
            sole.y=sole.z< -50?.012f:Yard.Grade(sole.x,sole.z)+.007f;
            contacts[i].SetPositionAndRotation(sole,Quaternion.Euler(90,leg.angle,0));
        }
        boot=true;
        if(fitArms)Arms(body,dt);
    }
    public Func<int,Transform,Glove,float,Vector3> Brace;
    public void Arms(in PlayerPose p,float dt) {
        Watch(p);
        Quaternion rot=core.rotation;
        Vector3 right=rot*X,forward=rot*Z;
        float k=Mathf.Clamp(p.height/1.66f,.78f,1.26f),w=Mathf.Lerp(1,k,.5f);
        accumulated+=dt;
        bool fingersNow=!compact||(++handFrame%3==1);
        for(int i=0;i<2;i++){
            float s=i*2-1;
            Vector3 point=i==0?p.left:p.right;
            var q=i==0?p.leftRot:p.rightRot;
            if(Quaternion.Dot(q,q)<.01f)q=rot;
            if(collapse>0){
                float t=Kinetics.Ease(collapse);
                var rest=i==0?new Vector3(-.131f,.15f,.276f):new Vector3(.354f,-.291f,.321f);
                var restTurn=i==0?Quaternion.Euler(11,53,-79):Quaternion.Euler(53,24,79);
                var yaw=Quaternion.Euler(0,chestYaw,0);
                point=Vector3.Lerp(point,pelvis+yaw*rest*k,t);q=Quaternion.Slerp(q,yaw*restTurn,t);
            }
            var hand=hands[i];hand.SetPositionAndRotation(point,q);
            bool leftGun=(p.flags&LeftMain)!=0,dominant=leftGun?i==0:i==1;
            bool main=dominant&&p.gun!=0&&(p.flags&Stowed)==0;
            bool across=!dominant&&(p.flags&(Support|Held|Racking|Withdraw))!=0;
            hand.localScale=Vector3.one*(main||across?1:Mathf.Lerp(1,w,.44f));
            bool hold=main||across||(p.flags&(i==1?GripR:GripL))!=0;
            bool trigger=(p.flags&(i==0?TriggerL:TriggerR))!=0;
            float press=((p.flags>>(16+i*4))&15)/15f;
            float finger=((p.flags>>(24+i*4))&15)/15f;
            float close=main||across?1:Mathf.Lerp(.148f,1,press==0&&hold?1:press);
            float flex=across?.98f:Mathf.Max(finger,trigger?.89f:main?0:.124f);
            if(collapse>0){close=Mathf.Lerp(close,.272f,collapse);flex=Mathf.Lerp(flex,.199f,collapse);}
            if(fingersNow)gloves[i].Pose(p,main,across,close,flex,accumulated,i==signalHand);
            if(Brace!=null)hand.position+=Brace(i,hand,gloves[i],dt);
            Vector3 shoulder=core.TransformPoint(s*.219f,.406f,-.015f);
            Vector3 wrist=cuffs[i].position;
            float armScale=k*(local?(i==0?leftReach:rightReach):reach);
            Vector3 dir=wrist-shoulder;
            float pull=Mathf.Clamp01((dir.magnitude-.508f*armScale)/(.157f*armScale));
            shoulder+=Vector3.ClampMagnitude(dir,.62f)*(.095f*pull)+Y*.019f*pull;
            Vector3 bend=right*s*(.68f+.43f*Mathf.Max(0,Vector3.Dot(dir,-Y)))-Y*.93f-forward*.48f;
            // At full extension the shoulder blade reaches forward. If one
            // hand is constrained by a foregrip, distribute residual reach
            // over both sleeve sections without moving either grip.
            float reachNow=(wrist-shoulder).magnitude;
            if(reachNow>.577f*armScale){
                float stretch=Mathf.InverseLerp(.577f*armScale,.738f*armScale,reachNow);
                shoulder+=forward*(.026f*stretch*w)-right*(s*.017f*stretch*w);
            }
            float fitted=Mathf.Max(armScale,(wrist-shoulder).magnitude/.608f);
            var elbow=Kinetics.Solve(shoulder,wrist,bend,.326f*fitted,.297f*fitted);
            Kinetics.Sleeve(arm[i],shoulder,elbow,rot,.322f,w);
            Vector3 foreAxis=(wrist-elbow).normalized;
            var natural=Quaternion.FromToRotation(rot*Vector3.down,foreAxis)*rot;
            var lateral=Vector3.ProjectOnPlane(q*X,foreAxis);
            float twist=lateral.sqrMagnitude<.006f?0:Mathf.Clamp(Vector3.SignedAngle(natural*X,lateral,foreAxis),-79,79);
            Kinetics.Sleeve(fore[i],elbow,wrist,Quaternion.AngleAxis(.58f*twist,foreAxis)*natural,.291f,w);
        }
        if(fingersNow)accumulated=0;
    }
}
}
