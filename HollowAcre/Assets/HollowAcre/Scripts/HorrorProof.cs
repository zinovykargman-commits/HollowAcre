#if ACRE_QA
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Operation {
    IEnumerator HorrorProof(){
        eye.fieldOfView=84;
        Sim(54);
        yield return null;
        Session(Phase.Field,31);
        ApplyState();
        Position(Plan.Arrival,Plan.Arrival+Vector3.forward*5+Vector3.up*1.68f);
        Sim(51);
        yield return null;
        HuntProof();
        if(System.Environment.GetEnvironmentVariable("ACRE_MOTION")=="1")CreatureFilm.Capture(transform,Review.Dir);
        int mask=eye.cullingMask;
        var flags=eye.clearFlags;
        var before=eye.transform.rotation;
        Vector3 position=eye.transform.position;
        void Attack(){
            var a=world.beings[0];
            world.time=9;world.searchAt=world.spawnTime=999;
            world.health[0]=15;world.protect[0]=0;
            a.pos=pilot.floor+Vector3.forward*1.72f;a.gaze=pilot.p.head;a.yaw=180;a.victim=0;
            a.Enter(BehaviourState.Windup);a.age=.418f;
        }
        Attack();
        for(int i=0;i<68&&!encounter.Playing;i++)Sim();
        Check(world.health[0]<=0&&world.phase==Phase.Failure,"solo lethal strike");
        Check(DeathPending&&encounter.Playing&&!menu.Visible,"debrief waits for final attack");
        // A cropped mono image can hide an arm crossing only one eye. Check
        // the deformed vertices on every attack frame against a 64 mm pair.
        var skin=encounter.AttackSkin;
        var sample=new Mesh();
        var verts=new List<Vector3>(skin.sharedMesh.vertexCount);
        var weights=skin.sharedMesh.boneWeights;
        var bones=skin.bones;
        var arm=new bool[bones.Length];
        for(int i=0;i<bones.Length;i++){
            var name=bones[i].name;
            arm[i]=name.StartsWith("Arm.")||name.StartsWith("Elbow.")||name.StartsWith("Wrist.")||
                name.StartsWith("Digits.")||name.StartsWith("Hook.")||name.StartsWith("Spur.");
        }
        float nearest=float.MaxValue,depth=nearest;
        int inspected=0;
        void InspectArms(){
            if(!skin.gameObject.activeInHierarchy)return;
            skin.BakeMesh(sample,true);
            sample.GetVertices(verts);
            var relative=eye.transform.worldToLocalMatrix*skin.transform.localToWorldMatrix;
            for(int j=0;j<verts.Count;j++)if(arm[weights[j].boneIndex0]){
                Vector3 p=relative.MultiplyPoint3x4(verts[j]);
                p.x=Mathf.Abs(p.x)-.032f;
                nearest=Mathf.Min(nearest,p.sqrMagnitude);
                depth=Mathf.Min(depth,p.z);
            }
            inspected++;
        }
        int n=0;
        foreach(int f in new[]{6,17,26,34,44,58,74,89,104,125,142}){
            while(n<f){Sim();InspectArms();n++;}
            yield return null;
            if(f==44){
                Check(eye.cullingMask!=mask&&eye.clearFlags==CameraClearFlags.SolidColor,"close creature isolated");
                Check(Quaternion.Angle(before,eye.transform.rotation)<.05f&&Vector3.Distance(position,eye.transform.position)<.0001f,"no forced eye motion");
                foreach(float side in new[]{-.032f,.032f}){
                    eye.transform.position=position+eye.transform.right*side;
                    Review.Shoot(eye,side<0?"death-left":"death-right",968,968);
                }
                eye.transform.position=position;
            }
            Review.Shoot(eye,"death-"+f.ToString("000"),942,942);
        }
        Destroy(sample);
        Check(inspected>80&&depth>eye.nearClipPlane+.075f&&nearest>.22f*.22f,
            "arms and claws clear both eye origins and the near plane for the complete attack");
        Debug.Log($"HA_ARM_CLEARANCE frames={inspected} closest={Mathf.Sqrt(nearest):F4} depth={depth:F4}");
        Check(!encounter.Playing&&!DeathPending&&menu.page==Page.End,"debrief restored after local death");
        Check(mask==eye.cullingMask&&flags==eye.clearFlags,"camera restored");
        Sim(36);Check(!encounter.Playing&&menu.page==Page.End,"no looping death on frozen outcome");

        Session(Phase.Field,32);ApplyState();
        Position(Plan.Arrival,Plan.Arrival+Vector3.forward*5+Vector3.up*1.68f);
        Sim(48);
        // Retain a second authoritative team slot without opening a network socket.
        world.present=3;team[1]=team[0];team[1].root+=Vector3.right*.93f;team[1].head+=Vector3.right*.93f;
        world.health[1]=0;world.bleed[1]=18;HorrorTick(simFrame);
        Check(!encounter.Playing&&!DeathPending,"another player going down never triggers local death");
        world.health[1]=100;world.bleed[1]=0;
        Attack();world.protect[1]=40;
        for(int i=0;i<75&&!encounter.Playing;i++){host.Tick(simFrame);HorrorTick(simFrame);}
        Check(encounter.Playing&&world.phase==Phase.Field&&world.health[1]>0,"local co-op casualty plays once");
        for(int i=0;i<155;i++){host.Tick(simFrame);HorrorTick(simFrame);}
        Check(!menu.Visible&&!encounter.Playing&&world.bleed[0]>30,"co-op rescue window preserved");
        for(int i=0;i<199;i++){host.Control(1,9);host.Tick(simFrame);HorrorTick(simFrame);}
        Check(world.health[0]>0&&world.saved[1]==1&&lastAlive,"rescue re-arms the local death event");
        Attack();
        for(int i=0;i<75&&!encounter.Playing;i++){host.Tick(simFrame);HorrorTick(simFrame);}
        Check(encounter.Playing,"new casualty after rescue");
        for(int i=0;i<33;i++)HorrorTick(simFrame);
        Session(Phase.Station,32);ApplyState();HorrorTick(simFrame);
        Check(!encounter.Playing&&eye.cullingMask==mask&&eye.clearFlags==flags&&!DeathPending,"scene leave restores view during jump");
        Session(Phase.Field,33);ApplyState();world.health[0]=0;world.bleed[0]=16;
        HorrorTick(simFrame);HorrorTick(simFrame);
        Check(!encounter.Playing&&!DeathPending,"joining an existing downed slot cannot replay its death");
        Debug.Log("HA_HORROR_END passed="+checks+" failed="+failed);
        Application.Quit();
    }
}
}
#endif
