using System;
using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Kinetics;
using static UnityEngine.Mathf;
namespace HollowAcre {
public enum BehaviourState { Inactive, Stalk, Listen, Chase, Windup, Strike, Recover, Retch, Stun, Lured, Contained, Emerging, Falling }
[Serializable]
public class Creature {
    public Vector3 pos,gaze;
    public float yaw,age,flinch,speed,hp;
    public int victim=-1,eventId;
    public BehaviourState state;
    public bool Alive=>state!=BehaviourState.Inactive&&state!=BehaviourState.Falling;
    public bool Hostile=>state==BehaviourState.Chase||state==BehaviourState.Windup||state==BehaviourState.Strike;
    public void Enter(BehaviourState target){
        state=target;age=0;eventId++;
    }
}
public sealed class Specimen {
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    readonly Model model;
    readonly SkinnedMeshRenderer distanceSkin;
    bool simplified;
    public readonly Transform root,head,jaw,throat,hips,chest;
    readonly Transform spine,gut,nape,shade;
    readonly Transform[] thigh=new Transform[2],knee=new Transform[2],ankle=new Transform[2],toe=new Transform[2];
    readonly Transform[] upper=new Transform[2],elbow=new Transform[2],wrist=new Transform[2],digit=new Transform[2];
    readonly Transform[] pupils=new Transform[2];
    readonly Walker[] steps={new Walker(),new Walker()};
    readonly Transform[] contacts=new Transform[2];
    readonly Vector3 origin,gullet;
    readonly float scale,phase;
    public bool boot,step;
    float yaw,gait,v,tilt,listen,charge,retch,attack,hurt,call,blink,collapse,shiver;
    float glance,elevation;
    Vector3 old,vel,weightShift,weightMomentum,delayedSpeed;
    float saccade;
    int next;
    public Specimen(Transform parent,int id){
        model=MeshFile.Read("Art/Specimen").Spawn(parent,Art.flesh);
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
        for(int i=0;i<2;i++){
            string s=i==0?".L":".R";
            pupils[i]=model["Eye"+s];model.Parent("Eye"+s,"Head");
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
    public void Tick(Creature m,float dt,float clock){
        if(m==null||m.state==BehaviourState.Inactive){Hide();return;}
        model.Show(true);step=false;
        bool reset=!boot||GroundDistance(old,m.pos)>1.78f;
        if(reset){yaw=m.yaw;old=m.pos;root.position=m.pos;vel=weightShift=weightMomentum=delayedSpeed=Vector3.zero;}
        Vector3 travel=Flat(m.pos-old);old=m.pos;
        root.position=Vector3.Lerp(root.position,m.pos,Damp(37,dt));
        yaw=Mathf.LerpAngle(yaw,m.yaw,Damp(24,dt));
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
        float roll=v*Sin(gait);
        float heave=(-.5f+.5f*Cos(gait*2))*v;
        bool brace=m.state==BehaviourState.Windup;
        var sw=m.state==BehaviourState.Strike;
        bool wind=m.state==BehaviourState.Recover;
        bool sick=m.state==BehaviourState.Retch;
        bool writhing=m.state==BehaviourState.Contained;
        bool stunned=m.state==BehaviourState.Stun;
        float age=m.age;
        listen=Chase(listen,m.state==BehaviourState.Listen?1:0,6.85f,dt);
        charge=Chase(charge,brace?Ease(age/.56f):0,brace?14:8,dt);
        float release=sw?Ease(age/.148f):wind?1-Ease(age/.591f):0;
        attack=Chase(attack,release,sw?34:12,dt);
        hurt=Chase(hurt,stunned?1-.46f*Ease(age/1.3f):0,stunned?14:4,dt);
        retch=Chase(retch,sick?Pulse(age,.24f,1.387f,2.316f):0,16,dt);
        collapse=Chase(collapse,m.state==BehaviourState.Falling?Ease(age/.49f):m.state==BehaviourState.Emerging?1-Ease(age/.965f):0,22,dt);
        float pull=writhing?Pow(Clamp01(Sin(t*2.17f-.31f)),5):0;
        shiver=Chase(shiver,m.flinch,24,dt);
        call=Chase(call,Mathf.Max(0,attack+.31f*charge+retch+.46f*hurt+pull),18,dt);
        float lapse=Pow(Clamp01(Sin(t*1.37f+.44f)),15)*Sin(t*23.5f);
        float nervous=.86f+lapse*.31f;
        float lurch=attack*.213f-.10f*charge+pull*.071f;
        float sink=.042f*heave-.081f*v-.179f*charge-.132f*attack-.241f*hurt-.53f*collapse-.095f*retch;
        hips.localPosition=origin+new Vector3(.077f*roll+.012f*Sin(t*1.42f),sink+.011f*breath,lurch-.061f*v);
        hips.localRotation=Quaternion.Euler(2.26f*v+12*collapse,-9.83f*roll,5.36f*roll-2.25f*charge);
        spine.localRotation=Quaternion.Euler(3.68f+6.7f*v+9.53f*charge+11.4f*attack-6.4f*retch+15*hurt+8*pull+25*collapse+1.64f*breath,
            7.9f*roll-10.41f*charge+Sin(t*1.22f)*1.975f,1.72f*Sin(t*1.4f)-4.33f*roll+3*shiver);
        chest.localRotation=Quaternion.Euler(-4.06f+5*v-14.1f*charge+17.1f*attack+9.3f*retch-9*shiver+4.1f*pull+23*collapse,
            9.1f*roll+12.2f*attack-9.9f*charge+2.3f*Sin(t*.659f),2.8f*roll+6.1f*hurt-8.4f*attack);
        gut.localPosition=gullet+weightShift+new Vector3(.021f*Sin(gait-.87f)*v+.007f*breath,.025f*heave+.016f*breath+.049f*retch,.032f*breath+.025f*Sin(gait*2-1.18f)*v-.096f*retch);
        gut.localScale=new Vector3(1+.032f*breath,1+.046f*heave,1+.023f*breath);
        var look=Quaternion.Inverse(face)*(m.gaze-(root.position+Y*(2.575f*scale)));
        float target=Clamp(Atan2(look.x,look.z)*Rad2Deg,-58,58);
        float pitch=Clamp(-Atan2(look.y,Max(.029f,Flat(look).magnitude))*Rad2Deg,-28,57);
        if(m.state==BehaviourState.Stalk){target=21*Sin(t*1.07f)+8*Sin(t*.537f);pitch=6+3*Sin(t*.91f);}
        if(writhing){target*=.41f;target+=33.1f*Sin(t*2.137f);pitch-=17*pull;}
        glance=Chase(glance,target,listen>0?11:8.37f,dt);elevation=Chase(elevation,pitch,7.91f,dt);
        tilt=Chase(tilt,listen*(Sin(t*.88f)>.12f?28:-21)+4.39f*Sin(t*1.42f)+shiver*10.1f+7.21f*lapse,10,dt);
        throat.localRotation=Quaternion.Euler(-2.84f+10.2f*v-9.22f*charge+8.9f*attack-20.1f*retch+16.67f*hurt+2.398f*breath,glance*.282f,tilt*.17f);
        nape.localRotation=Quaternion.Euler(-1.48f+2.12f*breath-11.6f*charge+13.6f*attack+19.92f*retch+7.26f*lapse,glance*.36f,tilt*.37f);
        head.rotation=face*Quaternion.Euler(3.1f+elevation-18.4f*charge+6.51f*attack+16.71f*hurt+28.4f*retch+2.49f*lapse-18.5f*shiver+31*collapse,
            glance+1.44f*Sin(t*2.41f)+3.81f*lapse,tilt+1.67f*Sin(t*4.17f)*nervous+attack*14.2f);
        jaw.localRotation=Quaternion.Euler(1.9f+1.8f*breath+Min(49,39.9f*call)+15*retch+Abs(lapse)*9.618f,1.48f*Sin(t*3.25f),1.38f*call);
        // The reflective points acquire a target before the heavy neck can catch up.
        float reflex=Repeat(t+1.48f,5.71f);
        float blinkGoal=Clamp01(1-Abs(reflex-.075f)/.067f);
        blinkGoal=Max(blinkGoal,Clamp01(1-Abs(reflex-3.217f)/.050f)*.83f);
        blink=Chase(blink,Clamp01(blinkGoal*1.37f+shiver*.86f),60,dt);
        saccade=Chase(saccade,Clamp((target-glance)*.56f,-12,12)+2.11f*Sin(3.41f*t)+lapse*9,29,dt);
        shade.localPosition=new Vector3(.085f*roll,Plan.Building(m.pos)>0?.016f:-.011f,.125f+lurch);

        int first=next;
        for(int k=0;k<2;k++){
            int i=(first+k)%2;float s=i*2-1;
            pupils[i].localRotation=Quaternion.Euler(Clamp((pitch-elevation)*.54f,-9,9)-1.6f*Sin(1.42f*t),saccade-1.74f*s,0);
            pupils[i].localScale=new Vector3(1,1-.95f*blink,1);
            var foot=steps[i];float speed=vel.magnitude;
            var at=root.position+face*new Vector3(s*(.352f+.073f*charge+.078f*hurt),.151f,-.127f+.078f*s+.076f*attack*s)*scale;
            if(reset)foot.Place(at,yaw+s*11);
            float allowance=.303f*scale;
            if(!steps[1-i].stepping&&!foot.stepping&&(GroundDistance(at,foot.point)>allowance||Mathf.Abs(Mathf.DeltaAngle(foot.angle,yaw))>44)){
                foot.Step(at+Vector3.ClampMagnitude(vel*(scale<1?.16f:.255f),.831f*scale));
                next=1-i;
            }
            if(foot.Tick(yaw+s*11,Mathf.Lerp(.375f,.219f,v)*(scale<1?.728f:1),scale*(.123f+.091f*v),dt))step=true;
            Vector3 leg=thigh[i].position;
            Vector3 goal=foot.point;
            if(GroundDistance(goal,at)>scale*.92f)goal=Vector3.MoveTowards(goal,at,dt*2);
            Vector3 joint=Solve(leg,goal,forward+right*s*(.33f+.26f*charge+.41f*collapse),.513f*scale,.494f*scale);
            thigh[i].rotation=Quaternion.FromToRotation(face*new Vector3(s*.067f,-.491f,.126f),joint-leg)*face;
            knee[i].position=joint;
            knee[i].rotation=Quaternion.FromToRotation(face*new Vector3(-s*.015f,-.453f,-.19f),goal-joint)*face;
            ankle[i].position=goal;
            float slope=foot.stepping?Sin(foot.alpha*PI*2)*21:0;
            ankle[i].rotation=Quaternion.Euler(slope,foot.angle,0);
            toe[i].localRotation=Quaternion.Euler(-Max(0,slope)*.74f,0,0);
            contacts[i].position=Flat(goal)+Y*(Plan.Building(goal)>0?.014f:-.009f);
            contacts[i].rotation=Quaternion.Euler(90,foot.angle,0);
            float reach=(i==1?1:.744f)*attack;
            float pulse=Sin(t*1.49f+3.4f*i)*.086f;
            var loose=new Vector3(s*(.844f+.038f*Sin(t*1.77f+i)+.083f*hurt+.166f*charge),.644f+.043f*breath+.033f*v+.01f*Sin(t*5)+.16f*charge,.117f+s*.372f*roll+pulse-.114f*charge);
            var striking=new Vector3(s*.362f,1.45f+.06f*s,1.402f+attack*.17f);
            var hand=Vector3.Lerp(loose,striking,reach);
            hand+=listen*new Vector3(s*.064f*Sin(1.03f*t+i),.048f*Sin(1.38f*t+2.4f*i)+.058f*i,.085f*s*Cos(1.15f*t));
            hand+=weightShift*((1.23f+.26f*s)*(1-reach));
            hand+=new Vector3(s*.117f*pull,.754f*pull+.405f*retch,.695f*pull+.41f*retch);
            if(collapse>0)hand=Vector3.Lerp(hand,new Vector3(s*.733f,.162f,.77f),collapse);
            Vector3 shoulder=upper[i].position;
            Vector3 palm=root.TransformPoint(hand);
            palm=Vector3.MoveTowards(shoulder,palm,1.262f*scale);
            Vector3 mid=Solve(shoulder,palm,right*s*(.684f+attack)-forward*.854f+Y*(.124f*reach),.683f*scale,.619f*scale);
            upper[i].rotation=Quaternion.FromToRotation(face*new Vector3(.253f*s,-.618f,-.117f),mid-shoulder)*face;
            elbow[i].position=mid;
            elbow[i].rotation=Quaternion.FromToRotation(face*new Vector3(s*.122f,-.575f,.205f),palm-mid)*face;
            wrist[i].position=palm;
            wrist[i].rotation=face*Quaternion.Euler(-12.6f-52.5f*reach-9.4f*Sin(t*1.664f+i)-26.8f*pull+9.2f*roll*s,9.3f*s*Sin(t*1.97f)-18.64f*reach*s,-s*(6.1f+14.97f*charge+9.14f*roll));
            digit[i].localRotation=Quaternion.Euler(-9.87f+7.648f*Sin(t*2.45f+i*1.73f)-18.2f*charge+17.2f*attack+7.2f*lapse,s*7.44f*Sin(t*.94f),s*3);
        }
        boot=true;
    }
}
}

