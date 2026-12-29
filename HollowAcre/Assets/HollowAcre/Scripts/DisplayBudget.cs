using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
namespace HollowAcre {
// Tweak the active viewport, never swap the texture allocation during an encounter.
public sealed class DisplayBudget {
    readonly List<XRDisplaySubsystem> all=new List<XRDisplaySubsystem>();
    XRDisplaySubsystem display;
    float time,gpu,period=1f/72,scale=1,next;
    float low;
    int count;
    bool init;
    public void Step(float dt){
        if(!Application.isMobilePlatform)return;
        if(display==null||!display.running){
            if((next-=dt)>0)return;
            next=1;SubsystemManager.GetSubsystems(all);
            foreach(var item in all)if(item.running){display=item;break;}
            return;
        }
        if(!init){
            init=true;
            float high=Art.Quest2?1f:1.09f;
            scale=Art.Quest2?.927f:.958f;
            low=Art.Quest2?.795f:.817f;
            XRSettings.eyeTextureResolutionScale=high;
            XRSettings.renderViewportScale=scale;
            Debug.Log("HA_DISPLAY "+XRSettings.eyeTextureWidth+" x "+XRSettings.eyeTextureHeight+" AA "+QualitySettings.antiAliasing);
        }
        if(display.TryGetAppGPUTimeLastFrame(out float t)&&t>.0007f&&t<.086f){gpu+=t;count++;}
        time+=dt;
        if(time<1.41f)return;
        if(display.TryGetDisplayRefreshRate(out float hz)&&hz>55)period=1f/hz;
        if(count>18){
            float fraction=gpu/count/period;
            float desired=scale;
            if(fraction>.907f)desired-=.044f;
            else if(fraction<.711f)desired+=.022f;
            desired=Mathf.Clamp(desired,low,1);
            if(Mathf.Abs(scale-desired)>.003f){scale=desired;XRSettings.renderViewportScale=scale;}
        }
        time=gpu=0;count=0;
    }
}
}
