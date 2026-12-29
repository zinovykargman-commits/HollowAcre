#if ACRE_QA
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.Rendering;
using UnityEngine.XR.OpenXR;
using CA=UnityEngine.XR.OpenXR.Features.ConformanceAutomation.ConformanceAutomationFeature;
using System;
using System.Collections;
using System.Runtime.InteropServices;
namespace HollowAcre{
public partial class Operation {
    [DllImport("mock_runtime",EntryPoint="MockRuntime_SetReferenceSpace")]
    static extern void SetXR(int referenceSpace,Vector3 position,Quaternion rotation,ulong flags);
    [DllImport("mock_runtime",EntryPoint="MockRuntime_SetView")]
    static extern void SetEye(int type,int index,Vector3 position,Quaternion rotation,Vector4 fov);
    const string LHand="/user/hand/left", RHand="/user/hand/right", Touch="/interaction_profiles/oculus/touch_controller";
    void XRHead(float height,float pitch=0){
        // The native mock space uses OpenXR coordinates. Device inputs use Unity convention.
        var q=Quaternion.Euler(pitch,0,0);
        SetXR(1,new Vector3(0,height,0),q,15);
        for(int i=0;i<2;i++)SetEye(2,i,Vector3.up*height+Vector3.right*(i==0?-.032f:.032f),q,new Vector4(-.828f,.828f,.812f,-.812f));
    }
    void XRHand(string hand,Vector3 p,Quaternion rot){
        CA.ConformanceAutomationSetPose(hand,hand+"/input/grip/pose",p,rot*Quaternion.Euler(31,0,0));
        CA.ConformanceAutomationSetPose(hand,hand+"/input/aim/pose",p,rot);
    }
    IEnumerator XRProof(){
        Application.targetFrameRate=72;
        for(int i=0;i<8;i++)yield return null;
        Debug.Log($"HA_XR runtime={OpenXRRuntime.name}, enabled={XRSettings.enabled}, stereo={eye.stereoEnabled}, views={XRSettings.eyeTextureWidth}x{XRSettings.eyeTextureHeight}, extension={OpenXRRuntime.IsExtensionEnabled("XR_EXT_conformance_automation")}");
        if(!OpenXRRuntime.name.Contains("Mock")||!OpenXRRuntime.IsExtensionEnabled("XR_EXT_conformance_automation")){
            Debug.LogError("HA_XR test runtime unavailable");Application.Quit();yield break;
        }
        bool a=CA.ConformanceAutomationSetActive(Touch,LHand,true),b=CA.ConformanceAutomationSetActive(Touch,RHand,true);
        Debug.Log($"HA_XR activated both {a} {b}");
        XRHead(1.68f);
        for(int i=0;i<15;i++)yield return null;
        Vector3 lh=new Vector3(-.21f,1.31f,.321f),rh=new Vector3(.234f,1.385f,.436f);
        XRHand(LHand,lh,Quaternion.Euler(9,-6,0));XRHand(RHand,rh,Quaternion.Euler(7,12,0));
        for(int i=0;i<95;i++)yield return null;
        foreach(var channel in new[]{XRNode.Head,XRNode.CenterEye,XRNode.LeftEye}){
            var d=InputDevices.GetDeviceAtXRNode(channel);
            d.TryGetFeatureValue(CommonUsages.devicePosition,out var head);
            d.TryGetFeatureValue(CommonUsages.centerEyePosition,out var ctr);
            Debug.Log($"HA_XR {channel} device {head} center {ctr}");}
        var devs=new System.Collections.Generic.List<InputDevice>(); InputDevices.GetDevices(devs);
        foreach(var d in devs)Debug.Log("HA_XR "+d.name+" "+d.characteristics);
        Debug.Log($"HA_XR head raw {pilot.rawHead} live {pilot.live}, L {pilot.l.tracked} R {pilot.r.tracked}, rot {pilot.r.aim.eulerAngles}, position {pilot.r.pose.position-pilot.floor}, eye {pilot.p.head} ");
        Check(eye.stereoEnabled,"two eyes active");
        Check(pilot.live&&Mathf.Abs(pilot.p.head.y-1.68f)<.036f,"XR head height");
        Check(pilot.r.tracked&&pilot.l.tracked,"sensed two tracked controllers");
        Check(Vector3.Distance(pilot.r.pose.position-pilot.floor,rh)<.035f,"grip position");
        Check(Quaternion.Angle(pilot.r.aim,Quaternion.Euler(7,12,0))<2,"pointer orientation");
        CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/squeeze/value",.791f);
        CA.ConformanceAutomationSetFloat(RHand,RHand+"/input/trigger/value",.853f);
        CA.ConformanceAutomationSetBool(RHand,RHand+"/input/a/click",true);
        CA.ConformanceAutomationSetBool(LHand,LHand+"/input/x/click",true);
        CA.ConformanceAutomationSetVec2(LHand,LHand+"/input/thumbstick",new Vector2(.21f,.61f));
        for(int i=0;i<12;i++)yield return null;
        Debug.Log($"HA_XR grip {pilot.l.squeeze} trigger {pilot.r.trigger} A {pilot.r.first} X {pilot.l.first} stick {pilot.l.axis}");
        Check(pilot.l.grab&&pilot.r.fire,"trigger and squeeze");
        Check(pilot.r.first&&pilot.l.first,"A and X buttons");
        Check(pilot.l.axis.y>.575f,"stick movement");
        CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/squeeze/value",0);
        CA.ConformanceAutomationSetFloat(RHand,RHand+"/input/trigger/value",0);
        CA.ConformanceAutomationSetBool(RHand,RHand+"/input/a/click",false);
        CA.ConformanceAutomationSetBool(LHand,LHand+"/input/x/click",false);
        CA.ConformanceAutomationSetVec2(LHand,LHand+"/input/thumbstick",Vector2.zero);
        XRHead(1.541f,72);
        for(int i=0;i<32;i++)yield return null;
        float nod=Kinetics.PhysicalDrop(1.68f,pilot.p.head.y,pilot.p.headRot);
        Debug.Log($"HA_XR nod {pilot.rawHead} look {pilot.p.headRot.eulerAngles} crouch {nod}");
        Check(nod<.04f&&Mathf.Abs(pilot.p.head.y-1.541f)<.04f,"XR nod");
        XRHead(1.151f,72);
        for(int i=0;i<21;i++)yield return null;
        float squat=Kinetics.PhysicalDrop(1.68f,pilot.p.head.y,pilot.p.headRot);
        Debug.Log($"HA_XR squat {squat}");
        Check(squat>.31f,"XR squat");
        XRHead(1.68f);XRHand(RHand,rh,Quaternion.identity);
        yield return new WaitForSecondsRealtime(.54f);
        if(!menu.Visible){
            CA.ConformanceAutomationSetBool(LHand,LHand+"/input/y/click",true);
            yield return new WaitForSecondsRealtime(.10f);
            CA.ConformanceAutomationSetBool(LHand,LHand+"/input/y/click",false);
        }
        Debug.Log("HA_XR opening panel "+menu.page);
        yield return new WaitForSecondsRealtime(.31f);
        yield return Stereo("hub");
        Check(menu.page==Page.Hub,"HUD startup");
        if(menu.page==Page.Hub){
            yield return SelectXR("fit",rh);
            Check(menu.page==Page.Fit,"fit button from Touch aim");
            if(menu.page==Page.Fit){
                XRHand(RHand,new Vector3(.213f,1.491f,.559f),Quaternion.identity);
                XRHand(LHand,new Vector3(-.212f,1.487f,.552f),Quaternion.identity);
                yield return new WaitForSecondsRealtime(1.38f);
                Debug.Log($"HA_XR calibration {pilot.height:F3} reach {pilot.reach:F3} accepted={pilot.accepted}");
                Check(pilot.accepted&&Mathf.Abs(pilot.height-1.68f)<.03f,"OpenXR calibration");
                Check(Mathf.Abs(pilot.leftReach-1)<.088f&&Mathf.Abs(pilot.rightReach-1)<.088f,"independent neutral wrist reach");
                XRHand(LHand,lh,Quaternion.identity);yield return SelectXR("back",rh);
            }
            if(menu.page==Page.Hub)yield return SelectXR("solo",rh);
            if(menu.page==Page.Squad)yield return SelectXR("gear",rh);
            if(menu.page==Page.Gear)yield return SelectXR("pistol",rh);
            Check(gun.weapon==Sidearm.Pistol&&menu.page==Page.Squad,"choose service pistol");
            if(menu.page==Page.Squad)yield return SelectXR("hide",rh);
            if(!menu.Visible&&gun.weapon>0){
                XRHand(RHand,rh,Quaternion.identity);
                XRHand(LHand,lh,Quaternion.identity);
                yield return new WaitForSecondsRealtime(.36f);
                yield return Stereo("armory");
                Check(gun.atBelt,"issue is placed at belt");
                var v=gun.view;
                CA.ConformanceAutomationSetFloat(RHand,RHand+"/input/trigger/value",1);
                yield return new WaitForSecondsRealtime(.12f);
                CA.ConformanceAutomationSetFloat(RHand,RHand+"/input/trigger/value",0);
                Check(gun.loaded==gun.capacity,"no unheld shot");
                XRHand(RHand,gun.hip-pilot.floor,Quaternion.Euler(33,0,0));
                yield return new WaitForSecondsRealtime(.128f);
                CA.ConformanceAutomationSetFloat(RHand,RHand+"/input/squeeze/value",1);
                yield return new WaitForSecondsRealtime(.176f);
                Check(gun.inHand&&pilot.r.grab,"Touch squeeze draws from belt");
                XRHand(RHand,rh,Quaternion.identity);
                yield return new WaitForSecondsRealtime(.21f);
                CA.ConformanceAutomationSetPose(RHand,RHand+"/input/aim/pose",rh,Quaternion.Euler(28,16,0));
                yield return new WaitForSecondsRealtime(.203f);
                Check(Quaternion.Angle(pilot.r.aim,pilot.r.pose.rotation)>20&&Quaternion.Angle(v.root.rotation,Quaternion.identity)<3,"wrist decoupled from pointer ray");
                XRHand(RHand,rh,Quaternion.identity);
                yield return Stereo("pistol");
                yield return TestGlass(false);
                XRHand(RHand,rh,Quaternion.identity);yield return new WaitForSecondsRealtime(.22f);
                int before=gun.loaded;
                CA.ConformanceAutomationSetFloat(RHand,RHand+"/input/trigger/value",1);
                yield return new WaitForSecondsRealtime(.11f);
                CA.ConformanceAutomationSetFloat(RHand,RHand+"/input/trigger/value",0);
                yield return new WaitForSecondsRealtime(.18f);
                Check(gun.loaded+1==before,"fire with right trigger");
                CA.ConformanceAutomationSetBool(RHand,RHand+"/input/a/click",true);
                yield return new WaitForSecondsRealtime(.10f);
                CA.ConformanceAutomationSetBool(RHand,RHand+"/input/a/click",false);
                Check(!gun.seated&&gun.chamber,"A eject retains chamber");
                XRHand(LHand,body.slots[1].position-pilot.floor,Quaternion.identity);
                yield return new WaitForSecondsRealtime(.08f);
                CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/squeeze/value",1);
                yield return new WaitForSecondsRealtime(.14f);
                Check(gun.heldMag&&gun.spares==2,"hand reaches middle pouch");
                XRHand(LHand,v.well.position-pilot.floor+v.root.rotation*v.withdraw*v.removeLength,Quaternion.identity);
                yield return new WaitForSecondsRealtime(.08f);
                XRHand(LHand,v.well.position-pilot.floor-Y*.03f,Quaternion.identity);
                yield return new WaitForSecondsRealtime(.14f);
                CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/squeeze/value",0);
                yield return new WaitForSecondsRealtime(.10f);
                Check(gun.seated&&gun.loaded==gun.capacity+1,"insert and retain round");
                XRHand(LHand,v.pull.position-pilot.floor,Quaternion.identity);
                yield return new WaitForSecondsRealtime(.08f);
                CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/squeeze/value",1);
                yield return new WaitForSecondsRealtime(.07f);
                XRHand(LHand,v.pull.position-pilot.floor-Z*v.pullLength,Quaternion.identity);
                yield return new WaitForSecondsRealtime(.14f);
                Check(gun.manual>.94f,"manual slide through OpenXR");
                CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/squeeze/value",0);
                yield return new WaitForSecondsRealtime(.12f);
                Check(gun.loaded==gun.capacity&&gun.chamber,"manual live cycle");
                XRHand(LHand,lh,Quaternion.identity);XRHead(1.51f,81);
                yield return new WaitForSecondsRealtime(.19f);yield return Stereo("vest");
                float hips=body.pelvis.y;
                XRHead(1.086f,81);yield return new WaitForSecondsRealtime(.336f);
                Check(body.pelvis.y<hips-.278f&&body.drop>.411f,"look down squad crouch");
                yield return Stereo("squat");
                XRHead(1.51f,81);yield return new WaitForSecondsRealtime(.304f);
                Check(Mathf.Abs(body.pelvis.y-hips)<.035f&&body.drop<.021f,"look down and stand back up");
                CA.ConformanceAutomationSetFloat(RHand,RHand+"/input/squeeze/value",0);
                yield return new WaitForSecondsRealtime(.85f);
                Check(gun.onGround&&gun.rig.body.position.y<.165f,"Touch release plus real rigid body fall");
                var fallen=v.root.position-pilot.floor;
                XRHand(LHand,fallen+Y*.055f,Quaternion.identity);
                yield return new WaitForSecondsRealtime(.12f);
                CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/squeeze/value",1);
                yield return new WaitForSecondsRealtime(.13f);
                Check(gun.inHand&&gun.leftHanded,"other hand recovered same gun");
                XRHead(1.68f);XRHand(LHand,lh,Quaternion.identity);
                yield return new WaitForSecondsRealtime(.26f);
                int original=gun.loaded;
                CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/trigger/value",1);
                yield return new WaitForSecondsRealtime(.14f);
                CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/trigger/value",0);
                Check(gun.loaded+1==original,"opposite trigger fires");
                yield return Stereo("left");
                XRHand(LHand,gun.hip-pilot.floor,Quaternion.Euler(49,-8,0));
                yield return new WaitForSecondsRealtime(.19f);
                CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/squeeze/value",0);
                yield return new WaitForSecondsRealtime(.18f);
                Check(gun.atBelt,"cross draw returned on release");
                yield return XRBench();

                foreach(bool site in new[]{false,true}){
                    world.deep=site;
                    string env=site?"low-":"";
                    Session(Phase.Field,site?78:77);ApplyState();XRHead(1.68f);
                    yield return new WaitForSecondsRealtime(.813f);
                    yield return Stereo(env+"night");
                    var originalPosition=eye.transform.position;
                    var originalRotation=eye.transform.rotation;
                    int normalView=eye.cullingMask;
                    world.health[Slot]=0;world.bleed[Slot]=38;
                    for(int f=0;f<65&&!Attacking;f++)yield return null;
                    Check(Attacking&&!menu.Visible,"XR casualty starts in world");
                    float clash=clock;
                    float wall=Time.realtimeSinceStartup;
                    while(Attacking&&clock-clash<(site?.437f:.661f))yield return null;
                    Debug.Log($"HA_XR strike t={clock-clash:F3} wall={Time.realtimeSinceStartup-wall:F3} active={Attacking}");
                    yield return Stereo(env+"last-sight");
                    Check(Attacking&&eye.cullingMask!=normalView,"local stereo attack isolated");
                    Check((eye.transform.position-originalPosition).sqrMagnitude<.000001f&&Quaternion.Angle(originalRotation,eye.transform.rotation)<.1f,
                        "attack never moves headset view");
                    XRHead(1.61f,12);for(int f=0;f<9;f++)yield return null;
                    Check(Mathf.Abs(eye.transform.position.y-1.61f)<.014f&&Quaternion.Angle(originalRotation,eye.transform.rotation)>10,"XR head remains mobile during attack");
                    XRHead(1.68f);
                    for(int f=0;f<2200&&Attacking;f++)yield return null;
                    Check(!Attacking&&menu.page==Page.End&&eye.cullingMask==normalView,"stereo restored after defeat");
                    yield return Stereo(env+"defeat");
                }
            }
        }
        Debug.Log($"HA_XR_END checks={checks} failed={failed}");Application.Quit();
    }
    IEnumerator TestGlass(bool left){
        var v=gun.view;
        var side=left?LHand:RHand;
        string label=left?"carbine-left":"pistol-right";
        var offset=v.root.InverseTransformPoint(v.sight.position);
        Vector3 pupil=new Vector3(left?-.032f:.032f,1.68f,0);
        var aim=pupil+Z*(left?.361f:.45f)-offset;
        var level=left?Quaternion.Euler(-1.38f,0,0):Quaternion.identity;
        XRHand(side,aim,level);
        yield return new WaitForSecondsRealtime(.381f);
        var d=v.sight.InverseTransformPoint(pilot.floor+pupil);
        Debug.Log($"HA_XR {label} eye relief={d:F4} hand={aim:F4}");
        Check(Mathf.Abs(d.x)<.008f&&Mathf.Abs(d.y)<.007f&&d.z<-.29f,"sight aligned with dominant eye "+label);
        yield return Stereo(label);
        XRHand(side,aim+X*(left?-.04f:.04f),level);
        yield return new WaitForSecondsRealtime(.213f);
        Check(Mathf.Abs(v.sight.InverseTransformPoint(pilot.floor+pupil).x)>.028f,"optic moved off pupil "+label);
        yield return Stereo(label+"-offset");
    }
    IEnumerator XRBench(){
        const string pressure="/input/squeeze/value";
        void Grip(string side,bool on)=>CA.ConformanceAutomationSetFloat(side,side+pressure,on?1:0);
        var rest=GunView.RestPosition(1);
        var mark=new Vector3(rest.x+.124f,0,rest.z-.63f);
        var hand=new Vector3(-.171f,1.341f,.343f);
        var flat=Quaternion.Euler(1.22f,-1.61f,3);
        XRHand(LHand,hand,flat);
        XRHand(RHand,new Vector3(.226f,1.18f,.24f),Quaternion.identity);
        float begin=Time.realtimeSinceStartup;
        while(Time.realtimeSinceStartup-begin<4.3f){
            var delta=mark-pilot.floor;
            if(delta.sqrMagnitude<.0064f)break;
            Vector2 vec=new Vector2(delta.x,delta.z);
            CA.ConformanceAutomationSetVec2(LHand,LHand+"/input/thumbstick",vec.normalized*Mathf.Lerp(.26f,1,Mathf.InverseLerp(.107f,.85f,vec.magnitude)));
            yield return null;
        }
        CA.ConformanceAutomationSetVec2(LHand,LHand+"/input/thumbstick",Vector2.zero);
        XRHead(1.62f,39);yield return new WaitForSecondsRealtime(.44f);
        float reach=(rest-pilot.floor).magnitude;
        Debug.Log($"HA_XR rack floor={pilot.floor:F3} toGrip={rest-pilot.floor:F3}");
        Check(Vector3.Distance(mark,pilot.floor)<.153f&&reach<1.42f,"walk to right cradle with thumbstick");
        if(Vector3.Distance(mark,pilot.floor)>.34f){XRHead(1.68f);yield break;}
        yield return Stereo("rack");
        var benchTurn=GunView.OnBench(1);
        XRHand(LHand,rest-pilot.floor+Y*.019f,benchTurn);
        yield return new WaitForSecondsRealtime(.124f);Grip(LHand,true);
        yield return new WaitForSecondsRealtime(.18f);
        Check(gun.weapon==2&&gun.leftHanded&&gun.inHand,"Touch left-hand carbine lift");
        if(gun.weapon!=2){Grip(LHand,false);XRHead(1.68f);yield break;}
        var v=gun.view;
        XRHand(LHand,rest-pilot.floor+Y*.236f,benchTurn);
        yield return new WaitForSecondsRealtime(.144f);XRHead(1.68f);
        yield return TestGlass(true);
        yield return new WaitForSecondsRealtime(.199f);
        XRHead(1.68f,19);XRHand(LHand,hand,flat);
        yield return new WaitForSecondsRealtime(.44f);
        XRHand(RHand,v.rest.position-pilot.floor,flat);
        yield return new WaitForSecondsRealtime(.107f);Grip(RHand,true);
        yield return new WaitForSecondsRealtime(.174f);
        Check(gun.supporting,"Touch support grip");
        yield return Stereo("brace");
        int before=gun.loaded;
        CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/trigger/value",1);
        yield return new WaitForSecondsRealtime(.197f);
        CA.ConformanceAutomationSetFloat(LHand,LHand+"/input/trigger/value",0);
        Grip(RHand,false);yield return new WaitForSecondsRealtime(.213f);
        int retained=gun.loaded;
        Check(retained<before-1&&retained>1,"supported automatic burst");
        XRHead(1.638f,37);XRHand(RHand,v.baseplate.position-pilot.floor,flat);
        yield return new WaitForSecondsRealtime(.116f);Grip(RHand,true);
        yield return new WaitForSecondsRealtime(.122f);
        XRHand(RHand,v.baseplate.position-pilot.floor+v.root.rotation*v.withdraw*(v.removeLength+.046f),flat);
        yield return new WaitForSecondsRealtime(.209f);
        Check(gun.heldMag&&!gun.seated&&gun.heldCount==retained-1,"Touch baseplate pull retains exact rounds");
        var deltaMag=Sidearm.MagOffset(true);
        for(int j=0;j<=20;j++){
            var center=v.well.position+v.root.rotation*(v.withdraw*Mathf.Lerp(v.removeLength+.089f,.009f,j/20f)-deltaMag);
            XRHand(RHand,center-pilot.floor,v.root.rotation);
            yield return null;
            if(j==6)yield return Stereo("insert");
        }
        yield return new WaitForSecondsRealtime(.12f);
        Grip(RHand,false);yield return new WaitForSecondsRealtime(.13f);
        Check(gun.seated&&gun.loaded==retained,"Touch partial reseat conserves ammo");
        XRHead(1.66f,24);XRHand(RHand,v.pull.position-pilot.floor,flat);
        yield return new WaitForSecondsRealtime(.132f);Grip(RHand,true);
        yield return new WaitForSecondsRealtime(.12f);
        XRHand(RHand,v.pull.position-pilot.floor-v.root.forward*(v.pullLength+.023f),flat);
        yield return new WaitForSecondsRealtime(.163f);
        Check(gun.manual>=.955f,"Touch charging handle reaches stop");
        yield return Stereo("charge");
        Grip(RHand,false);yield return new WaitForSecondsRealtime(.166f);
        Check(gun.loaded==retained-1&&gun.chamber,"automatic cycle ejects one live round");
        XRHand(RHand,new Vector3(.223f,1.184f,.29f),Quaternion.identity);
        XRHand(LHand,gun.hip-pilot.floor,Quaternion.Euler(63,0,0));
        yield return new WaitForSecondsRealtime(.19f);Grip(LHand,false);
        yield return new WaitForSecondsRealtime(.15f);
        Check(gun.atBelt,"stow carbine");XRHead(1.68f);
        XRHand(LHand,new Vector3(-.21f,1.31f,.321f),Quaternion.identity);
        yield return new WaitForSecondsRealtime(.18f);
    }
    IEnumerator SelectXR(string key,Vector3 at){
        var pt=menu.PointAt(key);
        XRHand(RHand,at,Quaternion.LookRotation(pt-pilot.floor-at));
        yield return new WaitForSecondsRealtime(.146f);
        CA.ConformanceAutomationSetFloat(RHand,RHand+"/input/trigger/value",1);
        yield return new WaitForSecondsRealtime(.083f);
        CA.ConformanceAutomationSetFloat(RHand,RHand+"/input/trigger/value",0);
        yield return new WaitForSecondsRealtime(.104f);
        Debug.Log("HA_XR selected "+key+" result "+menu.page);
    }
    // The mock runtime has no headset compositor. Reproject both real XR matrices to readable targets.
    IEnumerator Stereo(string name){
        yield return new WaitForEndOfFrame();
        var observer=new GameObject("Readback "+name).AddComponent<Camera>();
        observer.CopyFrom(eye);observer.enabled=false;observer.stereoTargetEye=StereoTargetEyeMask.None;
        var a=eye.GetStereoViewMatrix(Camera.StereoscopicEye.Left).inverse.GetColumn(3);
        var b=eye.GetStereoViewMatrix(Camera.StereoscopicEye.Right).inverse.GetColumn(3);
        Debug.Log($"HA_XR {name} IPD={(a-b).magnitude:F4} m");
        Check(Mathf.Abs((a-b).magnitude-.064f)<.004f,"eye separation "+name);
        for(int i=0;i<2;i++){
            var side=(Camera.StereoscopicEye)i;
            var mat=eye.GetStereoViewMatrix(side);
            observer.transform.SetPositionAndRotation(mat.inverse.GetColumn(3),eye.transform.rotation);
            observer.worldToCameraMatrix=mat;observer.projectionMatrix=eye.GetStereoProjectionMatrix(side);
            Review.Shoot(observer,name+i,1134,1260);
        }
        Destroy(observer.gameObject);
    }
}
}
#endif
