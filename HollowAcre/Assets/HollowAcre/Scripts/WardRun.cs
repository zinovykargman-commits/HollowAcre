#if ACRE_QA
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public partial class Operation {
    IEnumerator WardTake(bool rushes){
        const float dt=1f/60;
        var mode=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;Time.captureFramerate=30;
        yield return null;yield return null;
        Sim(63);Click("solo");Click("farm");Click("deploy");Sim(29);sound.StopBrief();
        world.BeginField();ApplyState();world.time=7.89f;world.tape=0;
        world.nextPulse=world.time+1.09f;
        world.searchAt=world.spawnTime=world.patience=80;
        foreach(var c in world.beings)c.Enter(BehaviourState.Inactive);
        var pad=FieldArchive.Base(0);var key=FieldArchive.Key(0);
        var q=FieldArchive.Turn(0);var front=q*Z;var right=q*X;
        var start=pad-front*3.17f;var floor=start;
        Position(floor,key);pilot.l.squeeze=pilot.r.squeeze=pilot.r.trigger=pilot.l.trigger=0;
        lamp=true;gun.Equip(1);sound.QuietVoice();weather.fade=0;eye.fieldOfView=64;
        for(int i=0;i<18;i++)Sim(1,dt);
        int held=0,lines=0;float copiedAt=-1;
        float yaw=-31,pitch=7,pan=0,tilt=0,maxReach=0;
        using(var record=new FieldTake(eye,rushes)){
            for(int i=0;i<1122;i++){
                float t=i*dt;
                float near=EaseAt(t,1.18f,3.97f);
                float lower=Band(t,3.21f,4.63f,8.182f,10.36f);
                float retreat=EaseAt(t,8.391f,11.681f);
                float turn=Band(t,10.12f,12.689f,15.786f,18.513f);
                float extend=Band(t,4.463f,5.181f,7.69f,8.42f);
                var desired=Vector3.Lerp(start,pad-front*.592f+right*.103f,near)-front*retreat*1.538f;
                floor=Pilot.Move(floor,Vector3.ClampMagnitude(desired-floor,1.57f*dt),1.53f,out bool block);
                var at=floor+Y*(1.662f-.434f*lower);
                var delta=key+Y*.049f-at;
                float toward=Atan2(delta.x,delta.z)*Rad2Deg;
                float lean=-Atan2(delta.y,Max(.17f,Flat(delta).magnitude))*Rad2Deg;
                yaw=SmoothDampAngle(yaw,toward+turn*121.45f+5.37f*(1-near),ref pan,.191f,81,dt);
                pitch=SmoothDampAngle(pitch,Lerp(lean,3.553f,turn),ref tilt,.173f,67,dt);
                var view=Quaternion.Euler(pitch,yaw,0);
                Position(floor,at+view*Z*4);pilot.p.head=at;pilot.p.headRot=view;pilot.p.yaw=yaw;
                var basis=Quaternion.Euler(0,yaw,0);
                var rightAt=at+basis*At(.346f,-.61f,.23f);
                var left=at+basis*At(-.317f,-.558f,.256f);
                var contact=key+q*At(-.031f,.054f,-.09f);
                left=Vector3.Lerp(left,contact,extend)+Y*.073f*Sin(PI*extend);
                var rotation=Quaternion.Slerp(basis*Quaternion.Euler(49,0,0),q*Quaternion.Euler(23,10,-17),extend);
                pilot.l.pose=new Pose(left,rotation);pilot.l.aim=rotation;
                pilot.r.pose=new Pose(rightAt,basis*Quaternion.Euler(54,0,0));pilot.r.aim=pilot.r.pose.rotation;
                pilot.l.squeeze=t>5.151f&&t<7.619f?1:0;
                Sim(1,dt);Physics.SyncTransforms();Physics.Simulate(dt);
                if(touchingHand==0&&lastTask==24){held++;maxReach=Max(maxReach,(left-at).magnitude);}
                if(world.decoded==0&&copiedAt<0)copiedAt=t;
                if(playing==0&&playback.isPlaying)lines|=1<<FieldArchive.Line(0,playback.time);
                if(i%90==0)Debug.Log($"HA_TAPE {t:F1} accept={world.reader} hold={world.transfer:F2} copy={world.decoded} deck={playing} text={ui.call}");
                if((i&1)==0||rushes&&i%24!=1)continue;
                yield return null;record.Add();
            }
        }
        Check(copiedAt>6&&world.reader==0&&held>96&&maxReach<.765f,"reached and copied the first reel by hand");
        Check(world.spareSignal==0&&!FieldArchive.Saved(0),"extra light before extraction");
        if(!rushes)Check(lines==7&&playing<0,"three voiced lines through to the end");
        Debug.Log($"HA_WARD_END checks={checks} failed={failed} copied={copiedAt:F3} held={held} reach={maxReach:F2} lines={lines}");
        Physics.simulationMode=mode;Application.Quit();
    }
}
}
#endif
