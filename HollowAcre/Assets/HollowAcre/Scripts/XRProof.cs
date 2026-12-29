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
                XRHand(RHand,new Vector3(.841f,1.41f,.078f),Quaternion.identity);
                XRHand(LHand,new Vector3(-.841f,1.41f,.078f),Quaternion.identity);
                yield return new WaitForSecondsRealtime(1.38f);
                Debug.Log($"HA_XR calibration {pilot.height:F3} reach {pilot.reach:F3} accepted={pilot.accepted}");
                Check(pilot.accepted&&Mathf.Abs(pilot.height-1.68f)<.03f,"OpenXR calibration");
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
                var v=gun.view;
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
            }
        }
        Debug.Log($"HA_XR_END checks={checks} failed={failed}");Application.Quit();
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
