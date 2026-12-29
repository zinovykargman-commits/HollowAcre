#if ACRE_QA
using System;
using System.Collections;
using UnityEngine;
using Timer=System.Diagnostics.Stopwatch;
namespace HollowAcre {
public partial class Operation {
    void FrustumCost(string label){
        var planes=GeometryUtility.CalculateFrustumPlanes(eye);
        int visible=0,parts=0;long faces=0;
        foreach(var r in UnityEngine.Object.FindObjectsByType<Renderer>()){
            if(!r.enabled||r.forceRenderingOff||!GeometryUtility.TestPlanesAABB(planes,r.bounds))continue;
            Mesh m=null;
            if(r is SkinnedMeshRenderer sk)m=sk.sharedMesh;
            else if(r.TryGetComponent<MeshFilter>(out var filter))m=filter.sharedMesh;
            visible++;
            if(!m)continue;
            parts+=m.subMeshCount;
            for(int i=0;i<m.subMeshCount;i++)faces+=m.GetIndexCount(i)/3;
        }
        Debug.Log($"HA_VIEW {label} renderer bounds={visible} submeshes={parts} potentialTriangles={faces}");
    }
    IEnumerator PaceProof(){
        // Single-camera Windows desktop diagnostics only. Report managed cost
        // separately from presented frames; neither estimates Quest refresh.
        Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;
        eye.fieldOfView=90;
        Sim(70);Press("hide");gun.Equip(2);Sim(5);DrawFromHip();
        var extras=new Teammate[3];
        for(int i=0;i<3;i++)extras[i]=new Teammate(hostRoot,i+1);
        string[] names={"armory","approach","team","pump","hatchery","barn","station","gallery","hoist"};
        const int warmup=69,n=240;
        var cost=new double[n];var interval=new double[n];var heap=new long[n];
        for(int zone=0;zone<names.Length;zone++){
            if(zone>0){
                world.deep=zone>=6;
                Session(Phase.Field,72+zone);ApplyState();Sim(8);DrawFromHip();
            }
            string label=names[zone];
            foreach(var actor in extras)actor.Hide();
            var pivot=zone==0?Plan.Base:zone<3?Plan.Arrival:zone==6?new Vector3(0,0,-12.45f):zone==7?LowWater.Pumps[1]:zone==8?new Vector3(0,0,5):Plan.Stations[zone-3];
            Vector3 walk=zone<3?Z:zone==3?-X:zone==4?X:Z;
            long last=0,allocations=0,events=0;
            for(int j=-warmup;j<n;j++){
                float t=(j+warmup)*simFrame;
                Vector3 basePos=pivot+walk*(zone==0?.55f:zone<3?t*1.37f:-3.58f+.27f*t);
                var ahead=Quaternion.Euler(0,Mathf.Sin(t*1.74f)*23,0)*walk;
                Position(basePos,basePos+Y*1.47f+ahead*5);
                if(zone==1||zone>=3)pilot.r.trigger=j>32&&j<50||j>120&&j<138?1:0;
                long now=Timer.GetTimestamp();
                long mem=GC.GetAllocatedBytesForCurrentThread();
                Sim();
                if(zone==2||zone==8)for(int i=0;i<3;i++){
                    Vector3 pos=basePos+Z*(2.1f+.5f*i)+X*(i-1)*1.52f;
                    WalkIntoYard(extras[i],pos,6f*(i-1),pilot.p.head,i+1,t);
                }
                long end=Timer.GetTimestamp();
                long bytes=GC.GetAllocatedBytesForCurrentThread()-mem;
                if(j>=0){
                    allocations+=bytes;if(bytes>0)events++;
                    cost[j]=(end-now)*1000.0/Timer.Frequency;
                    interval[j]=(now-last)*1000.0/Timer.Frequency;heap[j]=bytes;
                }
                last=now;
                yield return null;
            }
            Array.Sort(cost);Array.Sort(interval);Array.Sort(heap);
            FrustumCost(label);Review.Shoot(eye,"budget-"+label,840,632);
            Debug.Log($"HA_PACE {label} simulation p50/p95/p99 ms {cost[n/2]:F3}/{cost[228]:F3}/{cost[237]:F3} desktop frame interval p50/p95 {interval[n/2]:F3}/{interval[228]:F3} allocations B total={allocations} p50={heap[n/2]} p95={heap[228]} peak={heap[n-1]} count={events}/{n}");
            Check(gun.inHand&&world.health[Slot]>0,"uninterrupted camera in "+label);
            yield return null;
        }
        Debug.Log($"HA_PACE_END checks={checks} failed={failed}");Application.Quit();
    }
}
}
#endif
