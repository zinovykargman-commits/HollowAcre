using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.InputSystem.Controls;
using XrController=UnityEngine.InputSystem.XR.XRController;
using HollowAcre.Net;
using static HollowAcre.Art;
using static HollowAcre.Kinetics;

namespace HollowAcre {
public sealed class Palm {
    public Pose pose;
    public Quaternion aim;
    // The laser belongs to the UI. The grip sample drives the entire hand and weapon.
    public Quaternion neutral=Quaternion.identity,grip=Quaternion.identity;
    float elapsedLost=5;
    public float lost=>elapsedLost;
    public void ReadFit(int hand){
        string key="ha-wrist-"+hand;
        var q=new Quaternion(PlayerPrefs.GetFloat(key+"x"),PlayerPrefs.GetFloat(key+"y"),
            PlayerPrefs.GetFloat(key+"z"),PlayerPrefs.GetFloat(key+"w",1));
        neutral=Quaternion.Dot(q,q)>.98f&&Quaternion.Angle(Quaternion.identity,q)<46?q.normalized:Quaternion.identity;
    }
    public void SaveFit(int hand,Quaternion q){
        neutral=q.normalized;
        #if !ACRE_QA
        string key="ha-wrist-"+hand;
        PlayerPrefs.SetFloat(key+"x",neutral.x);PlayerPrefs.SetFloat(key+"y",neutral.y);
        PlayerPrefs.SetFloat(key+"z",neutral.z);PlayerPrefs.SetFloat(key+"w",neutral.w);
        #endif
    }
    public bool reserved;
    public bool tracked,first,second,pressed1,pressed2,grab,pinch,fire,tap,clicked,stick;
    public Vector2 axis;
    public float squeeze,trigger;
    InputDevice device;
    XrController control;
    QuaternionControl pointer;
    bool wasGrab,wasFire,wasFirst,wasSecond,wasStick;
    public void Update(int i,Vector3 reference,Quaternion turn,Vector3 head,Quaternion body,float dt){
        var slot=i==0?XRNode.LeftHand:XRNode.RightHand;
        if(!device.isValid)device=InputDevices.GetDeviceAtXRNode(slot);
        bool ok=device.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 pos);
        ok&=device.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion rot);
        if(device.TryGetFeatureValue(CommonUsages.isTracked,out bool valid))ok&=valid;
        tracked=ok&&pos.sqrMagnitude>.0001f&&Quaternion.Dot(rot,rot)>.86f;
        Quaternion heading;
        if(tracked){
            if(control==null||!control.added){
                control=i==0?XrController.leftHand:XrController.rightHand;
                pointer=control?.TryGetChildControl<QuaternionControl>("pointerRotation");
            }
            heading=pointer!=null?pointer.ReadValue():default;
            if(Quaternion.Dot(heading,heading)<.9f)heading=rot*Quaternion.Euler(-31,0,0);
            aim=turn*heading;
            grip=turn*rot*Quaternion.Euler(-31f,0,0);
            pose=new Pose(reference+turn*pos,grip*neutral);
            elapsedLost=0;
            device.TryGetFeatureValue(CommonUsages.primaryButton,out first);
            device.TryGetFeatureValue(CommonUsages.secondaryButton,out second);
            device.TryGetFeatureValue(CommonUsages.grip,out squeeze);
            device.TryGetFeatureValue(CommonUsages.trigger,out trigger);
            device.TryGetFeatureValue(CommonUsages.primary2DAxis,out axis);
            device.TryGetFeatureValue(CommonUsages.primary2DAxisClick,out stick);
        } else {
            elapsedLost+=dt;
            float s=i*2-1;
            var rest=head+body*new Vector3(s*.27f,-.53f,.13f);
            var relax=body*Quaternion.Euler(55,s*6,s*12);
            float fade=elapsedLost>=.58f?1:elapsedLost<.105f?0:Damp(10,dt);
            if(Quaternion.Dot(pose.rotation,pose.rotation)<.9f||Vector3.Distance(head,pose.position)>1.8f)
                pose=new Pose(rest,relax);
            pose.position=Vector3.Lerp(pose.position,rest,fade);
            pose.rotation=Quaternion.Slerp(pose.rotation,relax,fade);
            aim=pose.rotation;
            first=second=stick=false;trigger=squeeze=0;axis=Vector2.zero;
        }
        Edges();
    }
    public void Edges(){
        grab=squeeze>(wasGrab?.38f:.61f);fire=trigger>(wasFire?.38f:.65f);
        pinch=grab&&!wasGrab;tap=fire&&!wasFire;
        pressed1=first&&!wasFirst;pressed2=second&&!wasSecond;clicked=stick&&!wasStick;
        wasFirst=first;wasSecond=second;wasGrab=grab;wasFire=fire;wasStick=stick;
    }
    public void Pulse(float power,float seconds=.05f) {
        if(device.isValid&&device.TryGetHapticCapabilities(out var h)&&h.supportsImpulse)device.SendHapticImpulse(0,Mathf.Clamp01(power),seconds);
    }
}
public sealed class Pilot {
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    readonly List<XRInputSubsystem> inputs=new List<XRInputSubsystem>();
    public readonly Palm l=new Palm(),r=new Palm();
    public readonly Camera cam;
    public PlayerPose p;
    public float height=1.659f,reach=1,fitSeconds,bodyAngle,moveSpeed;
    public bool live,auto,measuring,accepted,blocked,running,bodyTracked;
    public bool simulated;
    public Vector3 floor=Plan.Base,rawHead;
    public Quaternion rawRotation=Quaternion.identity;
    public Vector3 Offset=>floor-Flat(Turn*rawHead)+Y*adjust;
    Quaternion Turn=>Quaternion.AngleAxis(turn,Y);
    float turn,adjust,waiting,baseline,holdMin,holdMax,holdHeight;
    bool snap,first=true,floorMode;
    public bool calibrated {get;private set;}
    Quaternion startLeft,startRight,meanLeft,meanRight;
    Vector3 leftBase,rightBase;
    int samples;
    public float leftReach=1,rightReach=1;
    Vector3 momentum,lastRaw;
    float retest;
    InputDevice hmd;
    public string fitStatus;
    public bool captions=true,tips=true,gripRelease;
    public int turnStyle;
    public void SaveOptions(){
        #if !ACRE_QA
        PlayerPrefs.SetInt("ha-hints",tips?1:0);
        PlayerPrefs.SetInt("ha-cc",captions?1:0);
        PlayerPrefs.SetInt("ha-turn",turnStyle);
        PlayerPrefs.Save();
        #endif
    }
    public Pilot(Camera main){
        cam=main;cam.nearClipPlane=.035f;cam.farClipPlane=108;cam.allowHDR=false;cam.allowMSAA=true;
        cam.gameObject.tag="MainCamera";
        height=Mathf.Clamp(PlayerPrefs.GetFloat("ha-eye",1.659f),1.13f,2.24f);
        reach=Mathf.Clamp(PlayerPrefs.GetFloat("ha-reach",1),.81f,1.21f);
        calibrated=PlayerPrefs.GetInt("ha-body-v2",0)==1;
        if(calibrated){
            l.ReadFit(0);r.ReadFit(1);
            leftReach=Mathf.Clamp(PlayerPrefs.GetFloat("ha-left-arm",reach),.81f,1.21f);
            rightReach=Mathf.Clamp(PlayerPrefs.GetFloat("ha-right-arm",reach),.81f,1.21f);
        } else leftReach=rightReach=reach;
        auto=!calibrated;
        #if !ACRE_QA
        tips=PlayerPrefs.GetInt("ha-hints",1)!=0;
        captions=PlayerPrefs.GetInt("ha-cc",1)!=0;
        turnStyle=Mathf.Clamp(PlayerPrefs.GetInt("ha-turn",0),0,2);
        #endif
        p.headRot=p.rightRot=p.leftRot=p.gunRot=Quaternion.identity;
        p.health=100;p.height=height;
        WantedFloor();
    }
    void WantedFloor(){
        inputs.Clear();SubsystemManager.GetSubsystems(inputs);
        foreach(var x in inputs)if(x.running){
            if((x.GetSupportedTrackingOriginModes()&TrackingOriginModeFlags.Floor)!=0)
                x.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
            floorMode=(x.GetTrackingOriginMode()&TrackingOriginModeFlags.Floor)!=0;
        }
    }
    public void Warp(Vector3 point,float yaw=0){
        var from=floor;
        var old=Turn;
        floor=Flat(point);momentum=Vector3.zero;
        floor.y=Yard.WalkHeight(floor.x,floor.z);
        turn=yaw-Kinetics.Angle(rawRotation,0);
        bodyAngle=yaw;lastRaw=rawHead;
        p.headRot=Turn*rawRotation;
        p.root=floor;p.head=floor+Y*(rawHead.y>.1f?Mathf.Clamp(rawHead.y+adjust,.25f,2.7f):height);
        p.yaw=bodyAngle;
        var rotate=Turn*Quaternion.Inverse(old);
        // The last tracking sample still belongs to the old room on this frame.
        // Rebase both controllers immediately, including a temporarily lost hand.
        for(int i=0;i<2;i++){
            var hand=i==0?l:r;
            var pos=floor+rotate*(hand.pose.position-from);
            var q=rotate*hand.pose.rotation;
            if(Vector3.Distance(pos,p.head)>1.61f||Quaternion.Dot(q,q)<.68f){
                var heading=Quaternion.Euler(0,yaw,0);
                pos=p.head+heading*new Vector3(i==0?-.251f:.251f,-.51f,.219f);
                q=heading*Quaternion.Euler(42,0,0);hand.aim=hand.grip=q;
            }else{hand.aim=rotate*hand.aim;hand.grip=rotate*hand.grip;}
            hand.pose=new Pose(pos,q);
        }
        p.left=l.pose.position;p.right=r.pose.position;p.leftRot=l.pose.rotation;p.rightRot=r.pose.rotation;
        cam.transform.SetPositionAndRotation(p.head,p.headRot);
    }
    public void Begin(){
        auto=false;measuring=true;accepted=false;ResetSample();
    }
    public void StopFit(){measuring=false;auto=false;ResetSample();}
    public void Resume(){first=true;waiting=0;WantedFloor();ResetSample();}
    float leftLength,rightLength;
    void ResetSample(){samples=0;leftLength=rightLength=fitSeconds=holdHeight=0;holdMin=5;holdMax=-5;}
    public static float FittedReach(float shoulderToGrip,float eyes)=>
        Mathf.Clamp((shoulderToGrip-.048f)/(.623f*eyes/1.659f),.81f,1.21f);
    void Measure(float dt){
        bool neutral=(p.headRot*Y).y>.954f;
        float raw=rawHead.y;
        bool sensible=raw>1.126f&&raw<2.245f;
        bool valid=neutral&&live&&dt<=.081f&&(sensible||!floorMode);
        var flat=Quaternion.Inverse(Quaternion.Euler(0,Angle(p.headRot,bodyAngle),0));
        var a=flat*(l.pose.position-p.head);
        var b=flat*(r.pose.position-p.head);
        var qa=flat*l.grip;
        var qb=flat*r.grip;
        // Straight wrists, thumbs up. Save each hand independently in grip space.
        // Never overwrite a valid fit from a sideways glance, a single sample or a lost device.
        if(measuring){
            float h=sensible?raw:height;
            float scale=h/1.659f;
            bool seen=l.tracked&&r.tracked;
            bool spread=a.x<-.047f&&b.x>.047f&&b.x-a.x<.91f*scale;
            bool arms=seen&&spread&&a.z>.378f*scale&&b.z>.378f*scale&&
                Mathf.Abs(a.y-b.y)<.139f&&Mathf.Abs(a.z-b.z)<.17f&&
                Mathf.Abs((a.y+b.y)*.5f+.174f*scale)<.227f;
            bool straight=Quaternion.Angle(qa,Quaternion.identity)<45&&Quaternion.Angle(qb,Quaternion.identity)<45;
            valid&=arms&&straight;
            fitStatus=!seen?"Keep both hands in view":!neutral?"Look straight ahead":!arms?"Reach straight forward":!straight?"Thumbs up, wrists straight":"Hold still";
            if(valid&&samples>0&&((a-leftBase).sqrMagnitude>.0025f||(b-rightBase).sqrMagnitude>.0025f||
                    Quaternion.Angle(qa,startLeft)>10||Quaternion.Angle(qb,startRight)>10)){
                ResetSample();fitStatus="Hold both hands steady";
            }
            if(samples==0){startLeft=meanLeft=qa;startRight=meanRight=qb;leftBase=a;rightBase=b;}
            float weight=1f/(samples+1);
            meanLeft=Quaternion.Slerp(meanLeft,qa,weight);meanRight=Quaternion.Slerp(meanRight,qb,weight);
            var shoulder=new Vector3(.217f,-.217f,-.123f)*scale;
            leftLength+=dt*(a-new Vector3(-shoulder.x,shoulder.y,shoulder.z)).magnitude;
            rightLength+=dt*(b-shoulder).magnitude;
        }
        if(!valid){ResetSample();return;}
        holdMin=Mathf.Min(holdMin,raw);holdMax=Mathf.Max(holdMax,raw);
        if(holdMax-holdMin>.044f){ResetSample();return;}
        fitSeconds+=dt;holdHeight+=raw*dt;samples++;
        if(fitSeconds<(auto?.76f:1.07f)||samples<(auto?18:25))return;
        baseline=holdHeight/fitSeconds;
        if(sensible){height=baseline;adjust=0;}
        else adjust=height-baseline;
        if(measuring){
            leftReach=FittedReach(leftLength/fitSeconds,height);rightReach=FittedReach(rightLength/fitSeconds,height);
            reach=.5f*(leftReach+rightReach);
            l.SaveFit(0,Quaternion.Inverse(meanLeft));r.SaveFit(1,Quaternion.Inverse(meanRight));
            #if !ACRE_QA
            PlayerPrefs.SetFloat("ha-eye",height);PlayerPrefs.SetFloat("ha-reach",reach);
            PlayerPrefs.SetFloat("ha-left-arm",leftReach);PlayerPrefs.SetFloat("ha-right-arm",rightReach);
            PlayerPrefs.SetInt("ha-body-v2",1);PlayerPrefs.Save();
            #endif
            calibrated=true;
            accepted=true;fitStatus="Fit saved";
        }
        auto=measuring=false;ResetSample();
    }
    public static Vector3 Move(Vector3 floor,Vector3 movement,float top,out bool obstructed,float radius=.216f){
        movement=Flat(movement);obstructed=false;
        for(int j=0;j<3;j++){
            float length=movement.magnitude;if(length<.00001f)break;
            var f=movement/length;
            var a=floor+Y*(.065f+radius);var b=floor+Y*Mathf.Max(.075f+radius,top-radius);
            if(!Physics.CapsuleCast(a,b,radius,f,out var hit,length+.014f,Walls,QueryTriggerInteraction.Ignore)){floor+=movement;break;}
            obstructed=true;float travel=Mathf.Max(0,hit.distance-.016f);
            floor+=travel*f;
            var n=Flat(hit.normal).normalized;if(n.sqrMagnitude<.101f)break;
            movement=Vector3.ProjectOnPlane(movement-f*travel,n);
        }
        return Flat(floor);
    }
    public void Poll(float dt,bool allowMove,bool allowTurn,bool down){
        if(simulated)return;
        if(!hmd.isValid)hmd=InputDevices.GetDeviceAtXRNode(XRNode.Head);
        bool ok=hmd.TryGetFeatureValue(CommonUsages.centerEyePosition,out Vector3 raw) || hmd.TryGetFeatureValue(CommonUsages.devicePosition,out raw);
        ok&=hmd.TryGetFeatureValue(CommonUsages.centerEyeRotation,out Quaternion q) || hmd.TryGetFeatureValue(CommonUsages.deviceRotation,out q);
        if(hmd.TryGetFeatureValue(CommonUsages.isTracked,out bool valid))ok&=valid;
        ok&=Quaternion.Dot(q,q)>.8f;
        if(!ok){
            retest-=dt;if(retest<0){retest=1.25f;WantedFloor();}
            ResetSample();live=false;momentum=Vector3.zero;
            if(first)Warp(floor,bodyAngle);
            return;
        }
        waiting+=dt;
        if(first||!live){
            lastRaw=raw;
            if(first) {turn=bodyAngle-Kinetics.Angle(q,0);first=false;}
            if(floorMode||raw.y>1.06f)adjust=0;
            else if(raw.y<.45f)adjust=height-raw.y;
        }
        // OpenXR can begin in device space and switch to floor space a few samples later.
        // Do not apply the device-space eye offset to a floor-height pose or its controllers.
        if(adjust>.56f && raw.y>1.03f){
            adjust=0;lastRaw=raw;ResetSample();WantedFloor();
        }
        live=true;rawHead=raw;rawRotation=q;
        p.headRot=Turn*q;
        p.head=floor+Y*Mathf.Clamp(rawHead.y+adjust,.23f,2.74f);
        l.Update(0,Offset,Turn,p.head,Quaternion.Euler(0,bodyAngle,0),dt);
        r.Update(1,Offset,Turn,p.head,Quaternion.Euler(0,bodyAngle,0),dt);
        if(auto||measuring)Measure(dt);
        var delta=raw-lastRaw;lastRaw=raw;var oldTurn=Turn;
        if(delta.sqrMagnitude>.57f)delta=Vector3.zero;
        if(turnStyle==2&&allowTurn){
            float input=Mathf.InverseLerp(.198f,.987f,Mathf.Abs(r.axis.x));
            float deltaTurn=input*input*Mathf.Sign(r.axis.x)*113f*dt;
            turn+=deltaTurn;bodyAngle+=deltaTurn;p.headRot=Turn*q;
        }else if(!snap&&allowTurn&&Mathf.Abs(r.axis.x)>.699f){
            float jump=(turnStyle==0?30:45)*Mathf.Sign(r.axis.x);turn+=jump;bodyAngle+=jump;snap=true;
            p.headRot=Turn*q;r.Pulse(.16f,.036f);
        }
        if(Mathf.Abs(r.axis.x)<.398f)snap=false;
        float yaw=Angle(p.headRot,bodyAngle);
        float look=(p.headRot*Z).y;
        if(Mathf.Abs(look)<.802f){
            float gap=Mathf.DeltaAngle(bodyAngle,yaw);
            bodyAngle+=gap*Damp(l.axis.sqrMagnitude>.06f?12:Mathf.Abs(gap)>32?9:2.97f,dt);
        }
        float drop=PhysicalDrop(height,p.head.y-floor.y,p.headRot);
        var heading=Quaternion.Euler(0,Mathf.Abs(look)<.82f?yaw:bodyAngle,0);
        float magnitude=Mathf.Min(1,l.axis.magnitude);
        if(l.clicked&&allowMove&&!gripRelease)running=!running;
        if(magnitude<.23f||down||drop>.27f)running=false;
        moveSpeed=down?.66f:running?4.36f:Mathf.Lerp(2.51f,1.26f,Mathf.InverseLerp(.16f,.57f,drop));
        var wish=allowMove&&!measuring?heading*new Vector3(l.axis.x,0,l.axis.y).normalized*moveSpeed*Mathf.InverseLerp(.165f,.94f,magnitude):Vector3.zero;
        momentum=Vector3.MoveTowards(momentum,wish,dt*(wish.sqrMagnitude>.05f?12.5f:19));
        Vector3 motion=Turn*Flat(delta)+momentum*dt;
        Vector3 old=floor;
        floor=Move(Flat(floor),motion,p.head.y-floor.y+.09f,out blocked);
        floor.y=Yard.WalkHeight(floor.x,floor.z);
        p.root=floor;p.head=floor+Y*Mathf.Clamp(rawHead.y+adjust,.23f,2.74f);
        p.yaw=bodyAngle;p.height=height;
        var spin=Turn*Quaternion.Inverse(oldTurn);
        p.left=floor+spin*(l.pose.position-old);p.right=floor+spin*(r.pose.position-old);
        l.aim=spin*l.aim;r.aim=spin*r.aim;l.pose.rotation=spin*l.pose.rotation;r.pose.rotation=spin*r.pose.rotation;
        l.pose.position=p.left;r.pose.position=p.right;
        p.leftRot=l.pose.rotation;p.rightRot=r.pose.rotation;
        p.flags=(l.grab?Suit.GripL:0)|(r.grab?Suit.GripR:0)|(l.fire?Suit.TriggerL:0)|(r.fire?Suit.TriggerR:0)|(down?Suit.Down:0);
        cam.transform.SetPositionAndRotation(p.head,p.headRot);
    }
    public void Tow(Vector3 from,float dt){
        // Only translate the tracking origin. Gaze, height and controller
        // relationships remain physical throughout a rescue.
        var shift=Vector3.ClampMagnitude(from-p.root,2.76f*dt);
        if(shift.sqrMagnitude<.000001f)return;
        momentum=Vector3.zero;floor+=shift;p.root+=shift;p.head+=shift;
        p.left+=shift;p.right+=shift;l.pose.position+=shift;r.pose.position+=shift;
        cam.transform.position=p.head;
    }
    public void LateHead(){
        if(!live||simulated||!hmd.isValid)return;
        if(hmd.TryGetFeatureValue(CommonUsages.centerEyeRotation,out var q)&&Quaternion.Dot(q,q)>.8f) {
            var pos=p.head;
            if(hmd.TryGetFeatureValue(CommonUsages.centerEyePosition,out var h)&&(h-rawHead).sqrMagnitude<.008f)pos+=Turn*(h-rawHead);
            cam.transform.SetPositionAndRotation(pos,Turn*q);
        }
    }
}
}
