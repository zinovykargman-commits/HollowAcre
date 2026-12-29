#if ACRE_QA
using System.Collections;
using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
public sealed partial class Sidearm {
    public Transform LastMag=>cursor>0?dropModel[weapon-1,(cursor-1)%dropMax]:null;
    public int ThrowProof(int k){
        // Mix low releases, free-falls and angled tosses across the entrance ruts.
        var rnd=new System.Random(7111+k);
        var load=spent[k,3];int through=0;
        float Rand(float lo,float hi)=>lo+(float)rnd.NextDouble()*(hi-lo);
        var t=load.pivot;
        t.gameObject.SetActive(true);
        for(int i=0;i<128;i++){
            float delta=i<96?.02f:1/72f;
            var p=new Vector3(Rand(-3f,3f),Rand(.13f,1.94f),Rand(-21.7f,-16.3f));
            var rot=Quaternion.Euler(Rand(-90,90),Rand(-180,180),Rand(-80,80));
            load.Toss(p,rot,new Vector3(Rand(-1.25f,1.25f),Rand(-4.12f,.23f),Rand(-.9f,.9f)),rot*new Vector3(3.46f,2.2f,-1.13f));
            Physics.SyncTransforms();
            for(int n=0;n<1.26f/delta;n++){
                Physics.Simulate(delta);
                load.KeepOnSurface();
                Vector3 pt=load.body.worldCenterOfMass;
                if(pt.y<Yard.Grade(pt.x,pt.z)-.01f){through++;break;}
                if(load.body.IsSleeping())break;
            }
            load.Secure();
        }
        t.gameObject.SetActive(false);
        return through;
    }
}
public partial class Operation {
    IEnumerator PracticeProof(){
        var r=pilot.r;var l=pilot.l;var q=Quaternion.identity;
        Sim(66);yield return null;
        Press("hide");gun.Equip(0);
        var oldMode=Physics.simulationMode;
        Physics.simulationMode=SimulationMode.Script;
        void Run(int frames=1){
            for(int j=0;j<frames;j++){Sim();Physics.SyncTransforms();Physics.Simulate(simFrame);}
        }
        void Grip(Palm h,bool grab,int frames=3){h.squeeze=grab?1:0;Run(frames);}
        void Point(Palm h,Vector3 to,Quaternion rot,int n=15){
            var pose=h.pose;
            for(int t=1;t<=n;t++){
                float u=Kinetics.Ease(t/(float)n);
                h.aim=h.pose.rotation=Quaternion.Slerp(pose.rotation,rot,u);
                h.pose.position=Vector3.Lerp(pose.position,to,u);
                Run();
            }
        }
        void Capture(string key,Vector3 from,Vector3 to,float fov=53){
            var t=eye.transform;var pos=t.position;var dir=t.rotation;var lens=eye.fieldOfView;
            ui.Hide();t.position=from;t.LookAt(to);eye.fieldOfView=fov;
            Review.Shoot(eye,key,1200,890);t.SetPositionAndRotation(pos,dir);eye.fieldOfView=lens;
        }
        for(int i=0;i<2;i++){
            var g=i==0?l:r;var h=i==0?r:l;
            bool lh=g==l;
            var tag=lh?"pistol-l":"carbine-r";
            gun.Equip(i+1);
            var o=Plan.Base+Z*.85f;
            Position(o,o+Y*1.42f+Z);Run(29);DrawFromHip(lh);
            var v=gun.view;
            int capacity=gun.capacity;
            var b=o+Y*1.283f+Z*.359f+X*(lh?-.084f:.084f);
            Point(g,b,q);Run(18);
            g.trigger=1;Run(3);g.trigger=0;Run(19);
            Check(gun.loaded==capacity-1,tag+" index finger");
            // Pull a used magazine, retain the live chamber, then throw it onto the floor.
            Point(h,v.baseplate.position,q);Grip(h,true);
            Check(gun.handlingMag,tag+" grasp baseplate");
            Point(h,h.pose.position+v.root.rotation*v.withdraw*(v.removeLength*.48f),q,11);
            Check(gun.seated&&gun.handlingMag,tag+" no early extraction");
            Grip(h,false);Check(gun.seated&&!gun.handlingMag,tag+" let go reseats");
            Point(h,v.baseplate.position,q);Grip(h,true);
            Point(h,h.pose.position+v.root.rotation*v.withdraw*(v.removeLength*1.15f),q);
            Check(gun.heldMag&&gun.chamber&&gun.heldCount==capacity-2,tag+" retain live round");
            Point(h,o+X*(lh?.289f:-.289f)+Z*.4f+Y*.994f,q);
            Grip(h,false);Run(167);yield return null;
            var spent=gun.LastMag;
            if(!spent){Check(false,tag+" no physical magazine");continue;}
            Check(spent.gameObject.activeSelf&&spent.position.y>-.005f&&spent.position.y<.129f,tag+" magazine floor");
            Capture(tag+"-spent",spent.position+new Vector3(-.17f,.25f,-.326f),spent.position,35);
            Point(h,spent.position+Y*.035f,q,33);Grip(h,true);
            Check(gun.heldCount==capacity-2&&gun.heldMag&&!spent.gameObject.activeSelf,tag+" recover physical magazine");
            Point(h,b-Y*.29f,Quaternion.Euler(0,167,0),27);
            var vq=v.root.rotation;var withdraw=vq*v.withdraw;
            Vector3 PalmAt(float distance)=>v.well.position+withdraw*distance-vq*Sidearm.MagOffset(lh);
            Point(h,PalmAt(v.removeLength),vq*Quaternion.Euler(0,172,0));
            Check(!gun.inWell&&gun.heldMag,tag+" reject reversed");
            Point(h,PalmAt(.012f),vq*Quaternion.Euler(90,0,0));
            Check(!gun.seated&&!gun.inWell&&gun.heldMag,tag+" reject sideways");
            Point(h,PalmAt(.012f),vq,10);Check(!gun.seated&&!gun.inWell,tag+" reject center insertion");
            Point(h,PalmAt(.322f)+X*.16f,vq);Point(h,PalmAt(v.removeLength+.012f),vq);
            Check(gun.inWell&&gun.heldMag,tag+" guide contact");
            Point(h,PalmAt(v.removeLength+.143f),vq);Check(!gun.inWell&&!gun.seated,tag+" guide cancel");
            Point(h,PalmAt(v.removeLength+.02f),vq);Point(h,PalmAt(.099f),vq);
            Run(5);yield return null;
            Capture(tag+"-guide",v.well.position+new Vector3(lh?.418f:-.418f,.107f,-.162f),v.well.position-Y*.055f,45);
            Point(h,PalmAt(.033f),vq,11);Run(4);
            Grip(h,false);
            Check(gun.seated&&gun.loaded==capacity-1&&gun.spares==3,tag+" same partial rounds after recovery");
            Point(h,v.pull.position,vq);Grip(h,true);
            Point(h,v.pull.position-v.root.forward*(v.pullLength*.53f),vq);
            Grip(h,false);Check(gun.chamber&&gun.loaded==capacity-1,tag+" short stroke retains round");
            Point(h,v.pull.position,vq);Grip(h,true);Point(h,v.pull.position-v.root.forward*(v.pullLength*1.1f),vq);
            Run(6);yield return null;Capture(tag+"-charge",v.pull.position+new Vector3(lh?.374f:-.374f,.204f,-.193f),v.pull.position,45);
            Grip(h,false);Check(gun.chamber&&gun.loaded==capacity-2,tag+" full action ejects and chambers");
            g.trigger=0;Run();
            gun.PrepareLastRound();g.trigger=1;Run(2);g.trigger=0;Run(14);
            Check(!gun.chamber&&gun.locked,tag+" locked open");
            r.first=true;Run();r.first=false;Run();
            Point(h,body.slots[1].position,vq);Grip(h,true);Run(5);
            Check(gun.heldMag&&gun.spares==2,tag+" take center pouch");
            Point(h,PalmAt(v.removeLength+.124f)+X*(lh?.136f:-.136f),vq);
            Point(h,PalmAt(v.removeLength),vq);Point(h,PalmAt(.027f),vq,18);Grip(h,false);
            Check(gun.locked&&gun.seated&&!gun.chamber,tag+" separate chamber operation");
            Point(h,v.pull.position,vq);Grip(h,true);Point(h,v.pull.position-v.root.forward*v.pullLength,vq);Grip(h,false);
            Check(!gun.locked&&gun.chamber&&gun.loaded==capacity,tag+" chamber loaded");
            Point(h,v.baseplate.position,vq);Grip(h,true);Point(h,h.pose.position+withdraw*(v.removeLength*1.1f),vq);
            Point(h,body.slots[1].position,vq);Grip(h,false);Check(gun.spares==3&&!gun.seated&&gun.chamber,tag+" store in empty pouch");
            Point(g,gun.hip,q);
            Grip(g,false);Check(gun.atBelt,tag+" belt");
            yield return null;
        }
        // Physical workbench inventory is individual and survives picking up the other weapon.
        r.squeeze=l.squeeze=0;gun.Equip(0);Run(5);
        for(int i=0;i<4;i++){
            int j=i%2;var pos=GunView.RestPosition(j);
            Position(pos-Z*.607f,pos);Run(14);Point(r,pos+Y*.041f,q);Grip(r,true);
            Check(gun.weapon==j+1&&gun.inHand&&gun.loaded==gun.capacity-(i>1?1:0),"rack return "+i);
            Point(r,pos+Y*.486f-Z*.241f,q,22);Run(19);r.trigger=1;Run(2);r.trigger=0;Run(16);
            Check(gun.loaded==gun.capacity-(i>1?2:1),"rack issue fired "+i);
            Point(r,gun.hip,q,22);Grip(r,false);Run(4);
        }
        yield return null;
        Session(Phase.Field,1);ApplyState();Run(18);
        for(int k=0;k<4;k++){
            var pad=Containment.Pad(k);var axis=k==3?-Z:Y;
            var approach=k==3?-Z:k==1?-X:X;
            var hand=(k%2==0)?l:r;
            Position(pad+approach*.606f,pad);
            Run(21);var a=Quaternion.LookRotation(-approach)*Quaternion.Euler(k==3?-6:31,0,0);
            Point(hand,pad+axis*.224f,a,13);Run(3);
            Check(touchingHand<0,"pad clear "+k);
            Point(hand,pad+axis*.007f,a,19);Run(8);yield return null;
            Debug.Log($"HA_PAD {k} hand={touchingHand} focus={focus} progress={Tasks.Fraction(k,world):F3}");
            Check(touchingHand==(k%2)&&Tasks.Fraction(k,world)>.009f,"tactile contact "+k);
            eye.fieldOfView=73;Cap("touch-"+k);
            Point(hand,pad+axis*.23f,a,12);Run(3);
            Check(touchingHand<0&&lastTask<0,"physical release "+k);
            Point(hand,pad+axis*.003f,a,17);Run(k==3?74:278);
            Check(k<3?world.Cold(k):world.lure==1,"physical input objective "+k);
            yield return null;
        }
        // Reset each scenario to avoid depending on the 14-second refill cooldown.
        for(int k=4;k<=8;k++){
            Session(Phase.Field,10+k);ApplyState();
            l.first=r.first=false;l.squeeze=r.squeeze=0;
            if(k==4){world.ice=7;world.trapped=true;}
            var pad=EquipmentPad(k);var normal=k==4?X:Y;
            var approach=k==4?X:-Art.Flat(pad).normalized;
            if(k==8)approach=Z;
            var hand=(k%2==0)?r:l;
            Position(Art.Flat(pad)+approach*.671f,pad);
            Run(18);var a=Quaternion.LookRotation(-approach)*Quaternion.Euler(k==4?0:39,0,0);
            Point(hand,pad+normal*.203f,a,13);Run(3);
            Check(touchingHand<0&&world.fills[Slot]==0,"pad ready "+k);
            Point(hand,pad+normal*.003f,a,17);Run(6);yield return null;
            Debug.Log($"HA_PAD {k} hand={touchingHand} focus={focus} fills={world.fills[Slot]} extraction={world.extraction:F3}");
            Check(k==4?world.extraction>.01f:world.fills[Slot]==1,"physical equipment contact "+k);
            eye.fieldOfView=69;Cap("touch-"+k);
            if(k==4){Run(165);Check(world.phase==Phase.Success,"extract by hand");}
        }
        Session(Phase.Field,34);ApplyState();
        Physics.SyncTransforms();
        float worst=0;int samples=0;
        void Soil(Vector3 p){
            if(Physics.Raycast(p,-Y,out var floorHit,3,1<<10)){
                samples++;
                float error=Mathf.Abs(floorHit.point.y-Yard.Grade(p.x,p.z));
                if(error>worst&&error>.002f)Debug.Log($"HA_BAD_GROUND {p:F3} {floorHit.collider.name} height={floorHit.point.y:F4} target={Yard.Grade(p.x,p.z):F4}");
                worst=Mathf.Max(worst,error);
            }
        }
        for(int iz=-25;iz<30;iz++)for(int ix=-27;ix<=27;ix++)Soil(new Vector3(ix+.381f,2,iz+.358f));
        Soil(new Vector3(16.8075f,2,5.977f));Soil(new Vector3(16.8075f,2,6.69f));
        Check(samples==3027&&worst<.002f,"ground collision samples "+samples+" peak error "+worst);
        Debug.Log($"HA_SOIL samples={samples} largest_error={worst:F6}");
        for(int k=0;k<2;k++){
            gun.Equip(k+1);Position(Plan.Arrival,Plan.Trap+Y*1.2f);
            Run(9);DrawFromHip();
            Point(r,Plan.Arrival+new Vector3(.184f,1.181f,.462f),q,17);
            gun.Eject();Run(20);var spent=gun.LastMag;
            Grip(r,false,3);Run(163);yield return null;
            float rest=gun.handle.y-Yard.Grade(gun.handle.x,gun.handle.z);
            float top=spent.position.y-Yard.Grade(spent.position.x,spent.position.z);
            Check(gun.onGround&&rest>=-.01f&&rest<.159f,"rests on dirt "+k);
            Check(spent.gameObject.activeSelf&&top>0&&top<.103f,"mag rests on dirt "+k);
            var item=spent.GetComponent<MeshFilter>().sharedMesh;
            var rigid=spent.GetComponent<Rigidbody>();
            float minimum=10;
            foreach(var local in item.vertices){
                var pt=spent.TransformPoint(local);minimum=Mathf.Min(minimum,pt.y-Yard.Grade(pt.x,pt.z));
            }
            Check(minimum>=-.008f&&minimum<.006f,"visible magazine touches dirt "+k);
            Debug.Log($"HA_SOIL weapon={k+1} grip={rest:F4} mag={top:F4} bottom={minimum:F4} size={item.bounds.size:F4} c={item.bounds.center:F4} v={rigid.linearVelocity.magnitude:F3} sleeping={rigid.IsSleeping()}");
            var col=spent.GetComponent<Collider>();
            Physics.Raycast(spent.position+Y*.264f,-Y,out var under,1.11f,(1<<10)|Walls);
            Debug.Log($"HA_SOIL gap={(col.bounds.min.y-under.point.y):F5} skin={col.contactOffset:F5} diff={(spent.position-rigid.position).magnitude:F5} collision={under.collider?.name} age={Time.time:F2} shift={Vector3.Distance(col.bounds.center,spent.position):F4}");
            Capture("earth-mag"+k,spent.position+new Vector3(.186f,.061f,-.29f),spent.position,35);
            Capture("earth-"+k,gun.handle+new Vector3(.536f,.224f,-.476f),gun.handle+gun.view.root.forward*.109f,58);
            Point(r,gun.handle+Y*.047f,q);Grip(r,true);Check(gun.inHand,"dirt pickup "+k);
            Grip(r,false);
        }
        for(int k=0;k<2;k++){
            int lost=gun.ThrowProof(k);
            Debug.Log($"HA_DROP_TEST weapon={k+1} lost={lost}/128");
            Check(lost==0,"fast magazine stays above dirt "+k);
        }
        world.deep=true;Session(Phase.Field,58);ApplyState();
        world.protect[0]=80;
        Physics.SyncTransforms();samples=0;worst=0;
        for(int zi=0;zi<=24;zi++)for(int xi=0;xi<=22;xi++)Soil(new Vector3(-2.662f+.241f*xi,2,-22.866f+.204f*zi));
        Check(samples==575&&worst<.002f,"grate and adjacent floor "+samples+" error "+worst);
        Check(Mathf.Abs(Yard.Grade(0,-20.4f)-.044f)<.001f,"cargo deck height");
        Debug.Log($"HA_LIFT_SUPPORT samples={samples} peak={worst:F6}");
        for(int k=0;k<2;k++){
            gun.Equip(k+1);Position(Plan.Arrival,Vector3.up);Run(10);DrawFromHip();
            Point(r,Plan.Arrival+new Vector3(.184f,1.181f,.462f),q,17);
            gun.Eject();Run(20);var load=gun.LastMag;Grip(r,false);Run(155);yield return null;
            float bottom=10;
            foreach(var local in load.GetComponent<MeshFilter>().sharedMesh.vertices){
                var point=load.TransformPoint(local);bottom=Mathf.Min(bottom,point.y-Yard.Grade(point.x,point.z));
            }
            float level=gun.handle.y-Yard.Grade(gun.handle.x,gun.handle.z);
            Check(gun.onGround&&level>-.01f&&level<.159f,"loose weapon on lift "+k);
            Check(bottom>=-.008f&&bottom<.006f,"magazine rests on grating "+k);
            Capture("floor-grid"+k,load.position+new Vector3(.211f,.102f,-.374f),load.position,34);
            int lost=gun.ThrowProof(k);
            Check(lost==0,"dropped load caught on cargo deck "+k);
            Debug.Log($"HA_LIFT_SUPPORT gun={k} grip={level:F5} bottom={bottom:F5} lost={lost}/128");
        }
        Physics.simulationMode=oldMode;
        Debug.Log($"HA_PRACTICE_END checks={checks} failed={failed}");
        Application.Quit();
    }
}
}
#endif
