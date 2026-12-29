#if ACRE_QA
using System.Collections;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Operation {
    bool Locate(int index,out Vector3 here,out Vector3 handle){
        var point=farm.FixturePoint(index);
        var samples=new PlayerPose[4];
        bool open=(world.fixtures&(1<<index))==0;
        // Pick a clear stance with direct sight, within real hand reach.
        for(int ring=0;ring<6;ring++)for(int a=0;a<36;a++){
            var p=Flat(point)+Quaternion.Euler(0,a*10f,0)*Z*(.466f+.108f*ring);
            if(Physics.CheckCapsule(p+Y*.29f,p+Y*1.456f,.221f,Walls,QueryTriggerInteraction.Ignore))continue;
            samples[0].root=p;samples[0].head=p+Y*1.652f;
            var tap=farm.FixturePoint(index,samples[0].head);
            if(!HandleClear(samples[0].head,tap)||!farm.CanMoveFixture(index,open,samples,1))continue;
            if(!Tasks.Reach(tap,samples[0],0)||Tasks.Choose(world,0,samples)>=0)continue;
            here=p;handle=tap;return true;
        }
        here=point;handle=point;return false;
    }
    IEnumerator ServiceProof(){
        Sim(63);Click("solo");Click("farm");Click("deploy");
        world.time=41.44f;Sim(36);world.protect[0]=260;eye.fieldOfView=75;
        Check(farm.FixtureCount>=9,"installed fixtures");
        TriggerFixture(0,0);Check(world.fixtures==0,"refuse remote handle");
        for(int i=0;i<farm.FixtureCount;i++){
            for(int t=0;t<2;t++){
                bool reachable=Locate(i,out var p,out var handle);
                Check(reachable,"walk to device "+i+" / "+t);
                if(!reachable)continue;
                Position(p,handle);Sim(4);
                bool manual=t==0;
                if(manual){pilot.l.pose.position=handle;pilot.l.squeeze=1;}
                else pilot.l.first=true;
                Sim(6);
                int expected=t==0?1<<i:0;
                Check(world.fixtures==expected,"operate "+i+" / "+t+" focus "+focus+" aimed "+fixtureAim);
                Sim(43);
                Check(world.fixtures==expected,"one activation per press "+i+" / "+t);
                pilot.l.first=false;pilot.l.squeeze=0;Position(p,handle);Sim(55);
                Check(world.fixtures==expected,"persistent switch "+i+" / "+t);
                yield return null;
                if(t==0||i==4||i==1||i==9)Cap("device"+i+"-"+t,true);
                if(world.fixtures!=expected){world.fixtures=0;Sim(100);break;}
            }
        }
        var here=new Vector3(25.44f,0,10);here.y=Yard.WalkHeight(here.x,here.z);
        var p2=pilot.p;p2.root=here;p2.yaw=0;
        foreach(float pitch in new[]{0,47,85}){
            var q=Quaternion.Euler(pitch,0,0);
            float nod=.108f*Mathf.Sin(pitch*Mathf.Deg2Rad)+.097f*(1-Mathf.Cos(pitch*Mathf.Deg2Rad));
            p2.headRot=q;p2.head=here+Y*(p2.height-nod);
            for(int f=0;f<60;f++)body.Fit(p2,simFrame,0,false);
            Check(body.drop<.036f,"ditch nod "+pitch);
            p2.head-=Y*.514f;
            for(int f=0;f<60;f++)body.Fit(p2,simFrame,0,false);
            Check(body.drop>.406f,"ditch squat "+pitch);
        }
        Debug.Log($"HA_SERVICE_END props={farm.FixtureCount} depth={here.y} checks={checks} failed={failed}");Application.Quit();
    }
}
}
#endif
