#if ACRE_QA
using System.Collections;
using HollowAcre.Net;
using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {
public partial class Operation {
    IEnumerator WindTake(bool rushes){
        const float dt=1f/60;
        var mode=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;Time.captureFramerate=30;
        yield return null;yield return null;
        Sim(65);Click("solo");Click("farm");Click("deploy");Sim(41);sound.StopBrief();
        world.BeginField();ApplyState();world.time=8.05f;
        world.searchAt=world.spawnTime=world.patience=104;
        foreach(var c in world.beings)c.Enter(BehaviourState.Inactive);
        int k=world.TimedNest;
        var spot=TripClock.Handle(k);var front=-TripClock.Out(k);
        var side=Vector3.Cross(Y,front);var q=Quaternion.LookRotation(front);
        var origin=Flat(spot)-front*2.324f-side*.469f;var floor=origin;
        Position(floor,spot);lamp=true;gun.Equip(2);sound.QuietVoice();weather.fade=0;eye.fieldOfView=64;
        pilot.l.squeeze=pilot.r.squeeze=pilot.r.trigger=pilot.l.trigger=0;
        Sim(17);
        float pan=0,tilt=0,pitch=9,yaw=q.eulerAngles.y-6,max=0;
        bool aborted=false,cleared=false,remains=false;
        using(var record=new FieldTake(eye,rushes)){
            for(int i=0;i<810;i++){
                float t=i*dt;
                float near=EaseAt(t,.511f,2.72f);
                float bend=Band(t,1.479f,2.82f,5.23f,7.14f);
                float tryIt=Band(t,2.47f,3.12f,5.094f,5.84f);
                float tug=.071f*Band(t,3.17f,3.429f,3.512f,3.96f)+.16f*EaseAt(t,4.137f,4.616f);
                float back=EaseAt(t,5.12f,8.409f);
                var close=Flat(spot)-front*.415f+side*.139f;
                var goal=Vector3.Lerp(origin,close,near)-front*2.395f*back+side*.239f*back;
                floor=Pilot.Move(floor,Vector3.ClampMagnitude(goal-floor,dt*1.68f),1.61f,out _);
                var at=floor+Y*(1.672f-.347f*bend);
                var target=spot+Y*(.24f-.172f*bend)+front*(.396f-.37f*bend);
                var delta=target-at;
                yaw=SmoothDampAngle(yaw,Atan2(delta.x,delta.z)*Rad2Deg,ref pan,.156f,81,dt);
                pitch=SmoothDampAngle(pitch,-Atan2(delta.y,Max(.15f,Flat(delta).magnitude))*Rad2Deg,ref tilt,.177f,75,dt);
                var view=Quaternion.Euler(pitch,yaw,0);
                Position(floor,at+view*Z*4);pilot.p.head=at;pilot.p.headRot=view;pilot.p.yaw=yaw;
                var rest=at+q*At(-.338f,-.48f,.19f);
                var left=Vector3.Lerp(rest,spot-front*(tug+.017f)-side*.022f,tryIt)+Y*.084f*Sin(PI*tryIt);
                var turn=q*Quaternion.Slerp(Quaternion.Euler(42,0,0),Quaternion.Euler(13,11,84),tryIt);
                pilot.l.pose=new Pose(left,turn);pilot.l.aim=turn;
                pilot.r.pose=new Pose(at+q*At(.335f,-.506f,.239f),q*Quaternion.Euler(53,0,0));pilot.r.aim=pilot.r.pose.rotation;
                pilot.l.squeeze=t>3.119f&&t<3.52f||t>4.048f&&t<4.918f?1:0;
                Sim(1,dt);Physics.SyncTransforms();Physics.Simulate(dt);
                max=Max(max,cable);
                if(i==234)aborted=world.timerAt<0&&max>.2f&&cable<.01f;
                if(t>7.4f&&!world.Latched&&world.Timing&&GroundDistance(at,spot)>2)cleared=true;
                if(t>9&&world.chill[k]>.1f&&world.chill[k]<.8f)remains=focus<0&&lastTask<0;
                if(i%30==0)Debug.Log($"HA_WIND {t:F1} k={k} hand={winding} cord={cable:F2} arm={world.timerAt:F2} chill={world.chill[k]:F3} dist={GroundDistance(at,spot):F2} reach={(left-at).magnitude:F2}");
                if((i&1)==0||rushes&&i%24!=1)continue;
                yield return null;record.Add();
            }
        }
        Check(aborted,"spring returned after a short grip");
        Check(world.timerAt>=0&&cleared&&remains,"wind and leave before the motor starts");
        Check(world.Cold(k)&&world.Frozen==1,"one nest freezes without contact");
        var saved=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(world));
        Check(saved.GearValid()&&saved.timerAt==world.timerAt,"clock state travels with host");
        var actors=new PlayerPose[4];
        for(int m=0;m<3;m++){
            var sample=new Mission{run=m+1,phase=Phase.Field,blackout=true,present=3};
            sample.BeginField();sample.spawnTime=99;sample.beings[0].Enter(BehaviourState.Inactive);
            var site=sample.TimedNest;var sideJob=(site+1)%3;
            var knob=TripClock.Handle(site);
            var fwd=TripClock.Out(site);
            var closeAt=Flat(knob)+fwd*.438f;
            var headAt=closeAt+Y*1.37f;
            var pt=knob+fwd*TripClock.Length;
            var other=Plan.Stations[sideJob]+TripClock.Out(sideJob)*.923f;
            actors[0].root=Flat(other);actors[0].head=actors[0].root+Y*1.641f;
            actors[1].root=closeAt;actors[1].head=headAt;actors[1].right=pt;
            var near=new Simulation(null,actors,sample);
            var order=new FieldOrder{kind=5,run=sample.run,hand=1,pos=pt};
            Check(!near.Signal(0,order),"remote cannot pull timer "+m);
            Check(near.Signal(1,order)&&!near.Signal(1,order),"valid control exactly once "+m);
            sample.time+=3.1f;
            // A new authority resumes halfway through the countdown.
            var transferred=JsonUtility.FromJson<Mission>(JsonUtility.ToJson(sample));
            var second=new Simulation(null,actors,transferred);
            for(int n=0;n<133;n++){second.Control(0,sideJob);second.Tick(dt);}
            Check(transferred.Latched&&transferred.chill[site]==0&&transferred.chill[sideJob]>.3f,"honour occupied generator "+m);
            second.Control(0,-1);
            for(int n=0;n<362;n++)second.Tick(dt);
            Check(transferred.Cold(site)&&transferred.Frozen==1&&transferred.powered!=sideJob,"single feed resumes "+m);
        }
        Debug.Log($"HA_WIND_END checks={checks} failed={failed} nest={k} armed={world.timerAt:F2} max={max:F2} cold={world.ice}");
        Physics.simulationMode=mode;Application.Quit();
    }
}
}
#endif
