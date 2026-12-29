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
    public const int Torch=1,SeatedMag=2,Charged=4,Support=8,Held=16,Racking=32,GripL=64,GripR=128,TriggerL=256,TriggerR=512,Lock=1024,Down=2048,Stowed=4096;
    public readonly Model kit;
    public readonly Transform core,head,root;
    public readonly Transform[] slots=new Transform[3];
    public readonly Transform[] hands=new Transform[2],cuffs=new Transform[2];
    public readonly bool local;
    public float reach=1;
    public float drop;
    public Vector3 center,pelvis,velocity;
    public float chestYaw;
    public bool footstep;
    readonly Transform shadow;
    readonly Transform[] contacts=new Transform[2];
    readonly Walker[] feet={new Walker(),new Walker()};
    readonly Transform[] femur=new Transform[2],shin=new Transform[2],shoe=new Transform[2],arm=new Transform[2],fore=new Transform[2],grip=new Transform[2],index=new Transform[2];
    readonly float[] curls={0,0},fingers={0,0};
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    Vector3 prev;
    int next;
    float gait,breathing;
    bool boot;
    public Suit(Transform parent,bool firstPerson=false){
        local=firstPerson;
        kit=MeshFile.Read("Art/Operator").Spawn(parent,Art.fabric);
        root=kit.root;core=kit["Core"];head=kit["Helmet"];
        kit.Parent("Light","Helmet");kit.Show("Helmet",!local);
        for(int j=0;j<3;j++){kit.Parent("Slot"+j,"Core");slots[j]=kit["Slot"+j];}
        for(int i=0;i<2;i++){
            string s=i==0?".L":".R";
            kit.Parent("Index"+s,"Glove"+s);kit.Parent("Grip"+s,"Glove"+s);kit.Parent("Cuff"+s,"Glove"+s);
            femur[i]=kit["Thigh"+s];shin[i]=kit["Shin"+s];shoe[i]=kit["Boot"+s];
            arm[i]=kit["Upper"+s];fore[i]=kit["Fore"+s];hands[i]=kit["Glove"+s];cuffs[i]=kit["Cuff"+s];
            grip[i]=kit["Grip"+s];index[i]=kit["Index"+s];
        }
        shadow=SoftShadow(root,1.122f,.984f);
        for(int i=0;i<2;i++)contacts[i]=SoftShadow(root,.298f,.531f);
    }
    public void Fit(in PlayerPose body,float dt,float talking=0){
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
        float d=down&&!local?.81f*scale:Kinetics.PhysicalDrop(height,body.head.y,body.headRot);
        drop=reset?d:Mathf.Lerp(drop,d,Damp(21,dt));
        chestYaw=reset?body.yaw:Mathf.LerpAngle(chestYaw,body.yaw,Damp(18,dt));
        Quaternion facing=Quaternion.Euler(0,chestYaw,0);
        Vector3 right=facing*X,forward=facing*Z;
        float bend=Mathf.Clamp01(drop/(.56f*scale));
        float incline=3+15*bend+speed*1.36f;
        float nod=Mathf.Clamp01(-(body.headRot*Z).y);
        Vector3 ground=Flat(body.head)-forward*((.135f+.068f*nod+.01f*bend)*width);
        gait+=travel.magnitude*5.433f;
        float tip=Mathf.SmoothStep(0,1,Mathf.Clamp01(speed*.8f));
        float swing=tip*Mathf.Sin(gait);
        float bounce=(.01f*Mathf.Cos(2*gait)-.012f)*tip;
        pelvis=ground+Y*(.947f*scale-drop*.866f+bounce)-forward*((.128f*bend+.016f)*scale)+right*(swing*.027f);
        Vector3 upright=new Vector3(width,scale,width);
        var hips=kit["Hips"];
        hips.SetPositionAndRotation(pelvis,facing*Quaternion.Euler(bend*7,swing*5,-swing*2));
        hips.localScale=upright;
        core.SetPositionAndRotation(pelvis+Y*(.072f*scale+breath*.0033f),
            facing*Quaternion.Euler(incline+breath*.68f,-swing*3,swing*1.51f));
        core.localScale=upright;
        center=core.TransformPoint(0,.328f,0);
        if(!local){
            head.SetPositionAndRotation(down?center+Y*.127f+forward*.21f:body.head-body.headRot*(Z*.121f*width),
                down?facing*Quaternion.Euler(48,5,0):body.headRot*Quaternion.Euler(breath*.96f+talking*4,0,0));
            head.localScale=Vector3.one*width;kit.Show("Light",(body.flags&Torch)!=0);
        }
        shadow.position=ground+Y*(Plan.Building(ground)>0?.016f:-.013f);
        footstep=false;
        int start=next;
        for(int pass=0;pass<2;pass++){
            int i=(start+pass)%2;
            float s=i*2-1;
            var leg=feet[i];
            Vector3 goal=ground+right*(s*(.128f+.073f*bend)*width)+forward*(s*.047f-.032f*scale)+Y*(.104f*scale);
            if(reset)leg.Place(goal,chestYaw+s*6);
            if(!leg.stepping&&!feet[1-i].stepping&&(GroundDistance(goal,leg.point)>.214f*scale||Mathf.Abs(Mathf.DeltaAngle(leg.angle,chestYaw))>43)){
                leg.Step(goal+Vector3.ClampMagnitude(velocity*.102f,.315f*scale));
                next=1-i;
            }
            float sprint=Mathf.InverseLerp(.04f,4.3f,speed);
            if(leg.Tick(chestYaw+s*6,Mathf.Lerp(.24f,.126f,sprint),.065f+.061f*sprint,dt))footstep=true;
            var hip=pelvis+right*(s*.103f*width);
            var knee=Kinetics.Solve(hip,leg.point,forward+right*s*(.234f+.276f*bend),.433f*scale,.419f*scale);
            Kinetics.Sleeve(femur[i],hip,knee,facing,.43f,width);
            Kinetics.Sleeve(shin[i],knee,leg.point,facing,.412f,width);
            shoe[i].SetPositionAndRotation(leg.point,Quaternion.Euler(leg.stepping?Mathf.Sin(leg.alpha*Mathf.PI*2)*15:0,leg.angle,0));shoe[i].localScale=upright;
            var sole=Flat(leg.point)+shoe[i].forward*.044f;
            sole.y=Plan.Building(sole)>0?.012f:-.011f;
            contacts[i].SetPositionAndRotation(sole,Quaternion.Euler(90,leg.angle,0));
        }
        boot=true;
        Arms(body,dt);
    }
    public void Arms(in PlayerPose p,float dt) {
        Quaternion rot=core.rotation;
        Vector3 right=rot*X,forward=rot*Z;
        float k=Mathf.Clamp(p.height/1.66f,.78f,1.26f),w=Mathf.Lerp(1,k,.5f);
        for(int i=0;i<2;i++){
            float s=i*2-1;
            Vector3 point=i==0?p.left:p.right;
            var q=i==0?p.leftRot:p.rightRot;
            if(Quaternion.Dot(q,q)<.01f)q=rot;
            var hand=hands[i];hand.SetPositionAndRotation(point,q);
            hand.localScale=Vector3.one*(i==1&&p.gun!=0?1:Mathf.Lerp(1,w,.58f));
            bool hold=i==1?p.gun!=0&&(p.flags&Stowed)==0||(p.flags&GripR)!=0:(p.flags&(GripL|Support|Held|Racking))!=0;
            bool trigger=(p.flags&(i==0?TriggerL:TriggerR))!=0;
            float a=Damp(28,dt);
            curls[i]=Mathf.Lerp(curls[i],hold?1:.24f,a);
            fingers[i]=Mathf.Lerp(fingers[i],trigger?1:hold&&i==0?.94f:.12f,a);
            grip[i].localRotation=Quaternion.Euler(4*(1-curls[i]),s*73*(1-curls[i]),0);
            index[i].localRotation=Quaternion.Euler(1+fingers[i]*6,s*68*(1-fingers[i]),0);
            Vector3 shoulder=core.TransformPoint(s*.219f,.406f,-.015f);
            Vector3 wrist=cuffs[i].position;
            float armScale=k*reach;
            Vector3 dir=wrist-shoulder;
            float pull=Mathf.Clamp01((dir.magnitude-.508f*armScale)/(.157f*armScale));
            shoulder+=Vector3.ClampMagnitude(dir,.62f)*(.095f*pull)+Y*.019f*pull;
            Vector3 bend=right*s*(.68f+.43f*Mathf.Max(0,Vector3.Dot(dir,-Y)))-Y*.93f-forward*.48f;
            var elbow=Kinetics.Solve(shoulder,wrist,bend,.326f*armScale,.297f*armScale);
            Kinetics.Sleeve(arm[i],shoulder,elbow,rot,.322f,w);
            Kinetics.Sleeve(fore[i],elbow,wrist,rot,.291f,w);
        }
    }
}
}
