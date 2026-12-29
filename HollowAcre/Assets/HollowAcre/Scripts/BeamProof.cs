#if ACRE_QA
using System.Collections;
using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;

namespace HollowAcre {
public partial class Operation {
    IEnumerator BeamProof(){
        Sim(71);
        var actor=new Teammate(hostRoot,1);
        for(int k=0;k<2;k++){
            bool deep=k==1;
            if(!deep)Click("solo");
            else Click("water");
            Click("deploy");world.time=41.586f;Sim(48);
            Check(world.phase==Phase.Field&&world.deep==deep,"site ready");
            world.protect[Slot]=200;
            string key=deep?"sump":"acre";
            var at=Plan.Arrival+Z*(deep?5.41f:4.14f);
            Position(at-Z*2.76f,at+Y*1.24f);Sim(71);
            ui.Hide();body.root.gameObject.SetActive(false);gun.view.root.gameObject.SetActive(false);
            var close=at-Z*1.236f+Y*1.424f;
            var actorPose=new PlayerPose{root=at,head=at+Y*1.711f,height=1.711f,yaw=0,
                headRot=Quaternion.Euler(7,2,0),left=at+Y*.929f+Z*.22f-X*.269f,right=at+Y*.93f+Z*.29f+X*.271f,
                leftRot=Quaternion.Euler(59,12,0),rightRot=Quaternion.Euler(61,-12,0),flags=Suit.Torch};
            team[1]=actorPose;
            for(int i=0;i<40;i++)actor.Tick(actorPose,"ROWAN",close,simFrame,sound,weather,100);
            yield return null;
            Lens(close,at+Y*1.337f,39,.83f);Cap(key+"-pack");
            actor.Tick(actorPose,"WINTERSQUALL",close,simFrame,sound,weather,100);
            Lens(close+X*.463f,at+Y*1.397f,44,.77f);Cap(key+"-name");
            var viewpoint=at+X*1.297f-Z*2.534f+Y*1.524f;
            actor.Tick(actorPose,"ROWAN",viewpoint,simFrame,sound,weather,100);
            Lens(viewpoint,at+Y*1.24f,50,.79f);Cap(key+"-away");
            bool hands=true;
            for(int n=0;n<12;n++){
                actor.body.Detail(n%2==0?.9f:6.7f);
                int count=0;
                foreach(var layer in actor.root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                    if(layer.enabled&&layer.gameObject.activeInHierarchy)count++;
                hands&=count==2;
            }
            Check(hands,"one renderer per hand at both distances");
            actor.Hide();
            if(deep){
                var arthropod=new SurgeonRig(hostRoot,2);
                var foe=new Creature{state=BehaviourState.Windup,pos=at+Z*1.6f,yaw=180,hp=100,gaze=close,age=.21f};
                bool skins=true;
                for(int j=0;j<12;j++){
                    var centre=foe.pos+Y*.386f;
                    var from=centre-Z*(j%2==0?1.88f:8.33f)+Y*.434f;
                    arthropod.Tick(foe,from,simFrame,j*simFrame,0);
                    int count=0;
                    foreach(var layer in arthropod.Root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                        if(layer.enabled&&layer.gameObject.activeInHierarchy)count++;
                    skins&=count==1;
                    if(j<3){Lens(centre-Z*1.73f+Y*.487f,centre,43,.82f);Cap(key+"-claw"+j);}
                }
                Check(skins,"one active shell at both distances");arthropod.Hide();
            }
            var h=at+Y*1.597f;
            team[1].head=h;team[1].headRot=Quaternion.Euler(18,0,0);
            Lens(h-X*.31f,h+Z*4.33f-Y*1.31f,58,0);
            weather.Others(team,0,0);Cap(key+"-out");
            weather.Others(team,0,2);Cap(key+"-on");
            int dir=Shader.PropertyToID("_RemoteDir0");
            float reach=1/Shader.GetGlobalVector(dir).w;
            // An opaque physics blocker without a renderer isolates only the
            // difference a wall makes to the illumination past the threshold.
            var screen=new GameObject("QA beam stop");
            screen.layer=8;screen.transform.position=h+Z*.523f;
            var box=screen.AddComponent<BoxCollider>();box.size=new Vector3(4,4,.064f);
            Physics.SyncTransforms();
            weather.Others(team,0,2);Cap(key+"-wall");
            float clipped=1/Shader.GetGlobalVector(dir).w;
            Check(reach>clipped&&clipped<.92f,"blocked light");
            Check(Shader.GetGlobalVector("_RemoteReach0").sqrMagnitude>3.78f,"blocked spill at four edges");
            screen.SetActive(false);Object.Destroy(screen);Physics.SyncTransforms();
            weather.Others(team,0,2);
            Check(Mathf.Abs(1/Shader.GetGlobalVector(dir).w-reach)<.023f,"door reopens");
            int lit=0;
            for(int n=0;n<96;n++){
                team[1].headRot=Quaternion.Euler(-90+180*n/95f,37*n,0);
                weather.Others(team,0,2);var limit=Shader.GetGlobalVector("_RemoteReach0");
                if(limit.x>0&&limit.y>0&&limit.z>0&&limit.w>0&&limit.sqrMagnitude<128)lit++;
            }
            Check(lit==96,"stable lamp through pitch and yaw");
            weather.Clear();Check(Shader.GetGlobalVector("_RemoteLamp0").w==0,"no ghost after leave");
            Debug.Log($"HA_BEAM {key} clear {reach:F3} blocked {clipped:F3} turns {lit}");
            body.root.gameObject.SetActive(true);gun.view.root.gameObject.SetActive(true);
            world.phase=Phase.Success;Sim(40);Click("return");Sim(50);
        }
        Debug.Log($"HA_BEAM_END checks={checks} failed={failed}");Application.Quit();
    }
}
}
#endif
