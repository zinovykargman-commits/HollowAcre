#if ACRE_QA
using System;
using System.Collections;
using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Operation {
    IEnumerator HandlingProof(){
        eye.fieldOfView=82;
        Sim(68);yield return null;
        Press("hide");gun.Equip(0);
        var oldMode=Physics.simulationMode;
        Physics.simulationMode=SimulationMode.Script;
        void Run(int frames=1){
            for(int i=0;i<frames;i++){
                Sim();Physics.SyncTransforms();Physics.Simulate(simFrame);
            }
        }
        void Shot(string key,Vector3 cam,Vector3 at,float lens=51){
            var t=eye.transform;
            var old=t.position;var rot=t.rotation;
            float oldLens=eye.fieldOfView;
            ui.Hide();t.position=cam;t.LookAt(at);eye.fieldOfView=lens;
            Review.Shoot(eye,key,1200,900);
            t.SetPositionAndRotation(old,rot);eye.fieldOfView=oldLens;
        }
        void Reach(Palm a,Vector3 next,Quaternion q,int n=24){
            var pose=a.pose;
            for(int j=1;j<=n;j++){
                float f=Kinetics.Ease(j/(float)n);
                a.pose.position=Vector3.Lerp(pose.position,next,f);
                a.pose.rotation=a.aim=Quaternion.Slerp(pose.rotation,q,f);
                Run();
            }
        }
        void Grab(Palm a,bool hold=true,int n=3){a.squeeze=hold?1:0;Run(n);}
        var r=pilot.r;var l=pilot.l;
        for(int id=1;id<=2;id++){
            bool rifle=id==2;
            string tag=rifle?"c4":"a9";
            var side=id==1?r:l;var spare=id==1?l:r;
            var q=Quaternion.identity;
            gun.Equip(0);r.squeeze=l.squeeze=r.trigger=l.trigger=0;
            var stand=GunView.RestPosition(id-1);
            var basePt=new Vector3(stand.x,0,-77.55f);
            Position(basePt,stand);
            Run(48);yield return null;
            Shot(tag+"-bench",stand+new Vector3(.031f,.38f,-.527f),stand,rifle?69:38);
            side.pose.position=stand-Z*.51f+Y*.15f;
            side.aim=side.pose.rotation=Quaternion.LookRotation(stand-side.pose.position);
            Grab(side);Check(gun.weapon==0,tag+" no distance equip");Grab(side,false);
            var pickup=Quaternion.Euler(41,0,id==1?-37:31);
            Reach(side,stand+Y*.037f,pickup);
            Grab(side);Check(gun.weapon==id&&gun.inHand&&gun.leftHanded==rifle,tag+" touch rack either hand");
            var g=gun.view;
            var ready=basePt+new Vector3(rifle?-.173f:.168f,1.371f,.395f);
            Reach(side,ready,q,31);Run(18);yield return null;
            Check(Vector3.Distance(g.root.position,ready)<.012f,tag+" primary hand grips");
            Check(gun.loaded==gun.capacity&&gun.spares==3,tag+" issue count");
            Shot(tag+"-first",pilot.p.head,ready+Z*.17f,67);
            var cross=rifle?-X:X;
            Shot(tag+"-hand",ready+cross*.248f+new Vector3(0,.079f,-.052f),ready-Y*.011f,46);
            Shot(tag+"-palm",ready-cross*.232f+new Vector3(0,.04f,.003f),ready-Y*.01f,49);
            int old=gun.loaded;
            side.trigger=1;Run(5);yield return null;
            Shot(tag+"-pull",ready+cross*.238f+new Vector3(0,.012f,.026f),ready+Z*.016f,42);
            Shot(tag+"-fire",ready-cross*.212f+new Vector3(0,.019f,.025f),ready+Z*.015f,42);
            side.trigger=0;Run(18);
            Check(old-gun.loaded==1,tag+" dominant trigger");
            var at=g.rest.position;
            Reach(spare,at,q,14);Grab(spare);Run(17);
            Check(gun.supporting,tag+" non-dominant support grip");yield return null;
            Shot(tag+"-support",ready-cross*.584f+Y*.147f+Z*.228f,ready+Z*(rifle?.142f:.035f),rifle?57:32);
            Grab(spare,false);Run(9);
            int load=gun.loaded;
            var high=new Vector3(stand.x,1.255f,stand.z-.187f);
            Reach(side,high,Quaternion.Euler(0,rifle?79:-80,-78),21);
            Run(12);Grab(side,false,1);
            Check(gun.onGround&&gun.rig.free,tag+" dynamic release");
            float peak=gun.rig.body.position.y;Run(12);
            Check(gun.rig.body.position.y<peak-.031f,tag+" gravity");
            Run(120);yield return null;
            var table=gun.rig.body.position;
            Debug.Log($"HA_GEAR {tag} table={table} visual={g.root.position} awake={!gun.rig.body.IsSleeping()}");
            Check(table.y>.95f&&table.y<1.19f,tag+" table supports gun");
            side.trigger=1;Run(18);side.trigger=0;
            Check(gun.loaded==load,tag+" never shoot dropped gun");
            side.pose.position=basePt+new Vector3(.374f,1.112f,.067f);spare.pose.position=basePt+new Vector3(-.368f,1.062f,.181f);
            Run(8);yield return null;
            Shot(tag+"-table",pilot.p.head,table,rifle?54:36);
            side.pose.position=table+Y*.039f;Grab(side);
            Check(gun.inHand&&gun.loaded==load,tag+" used gun regrab preserves chamber");
            Reach(side,ready,q,35);Run(11);
            Reach(spare,ready+Y*.021f,q,19);Grab(spare);Grab(side,false);
            Check(gun.inHand&&gun.leftHanded!=rifle&&gun.primary==spare,tag+" hand to hand");
            Reach(side,basePt+new Vector3(rifle?-.3f:.3f,1.191f,.201f),q);
            Reach(spare,gun.hip,q,24);Run(5);Grab(spare,false);
            Check(gun.atBelt&&gun.loaded==load,tag+" hip release");
            l.pose.position=basePt+new Vector3(-.37f,1.258f,.438f);r.pose.position=basePt+new Vector3(.459f,1.208f,.471f);
            pilot.p.headRot=Quaternion.Euler(72,49,0);Run(13);yield return null;
            Shot(tag+"-belt",pilot.p.head,gun.hip,79);
            Shot(tag+"-clamp",gun.hip+X*.45f+Z*.29f,gun.hip,59);
            Reach(side,gun.hip,q,12);Grab(side);Reach(side,ready,q,30);
            Check(gun.inHand&&gun.loaded==load,tag+" draw no refill");
            // A temporary solid wall beyond the grip should stop the muzzle before contact.
            float length=rifle?.535f:.144f;
            var wall=armory.Barrier(ready+Z*(length+.142f),new Vector3(1.08f,1.4f,.065f),0,"Proof bulkhead");
            Physics.SyncTransforms();
            Reach(side,ready+Z*.263f,q,25);Run(9);
            Debug.Log($"HA_GEAR {tag} wall gap={wall.bounds.min.z-g.muzzle.position.z:F4} blocked={gun.blocked} wrist={Vector3.Distance(g.root.position,side.pose.position):F3}");
            Check(gun.blocked&&g.muzzle.position.z<wall.bounds.min.z+.006f,tag+" no muzzle through wall");
            side.trigger=1;Run(4);side.trigger=0;Run();
            Check(gun.loaded==load,tag+" blocked trigger");
            Shot(tag+"-contact",ready+X*.69f-Y*.031f,ready+Z*(length*.45f),61);
            Reach(side,ready-Z*.096f,q,18);Run(13);
            Check(!gun.blocked,tag+" muzzle recovers");
            wall.gameObject.SetActive(false);Physics.SyncTransforms();
            side.tracked=false;Run(4);
            Check(gun.inHand,tag+" dropout grace");
            Run(14);Check(gun.atBelt,tag+" safe tracking loss");
            side.squeeze=0;side.tracked=true;Run(7);
            side.pose.position=gun.hip;Grab(side);Reach(side,ready,q,21);Run(22);
            var room=new Vector3(0,0,-79.925f);
            Position(room,room+Y*1.52f+Z*4);Run(25);
            var from=room+new Vector3(.131f,1.38f,.32f);
            Reach(side,from,q,12);
            for(int a=0;a<7;a++){side.pose.position+=X*.0235f+Y*.012f;Run();}
            var first=g.root.position;Grab(side,false,1);
            var speed=gun.rig.body.linearVelocity;
            Run(24);var flying=gun.rig.body.position;
            Debug.Log($"HA_GEAR {tag} throw {speed} flight={flying-first}");
            Check(gun.onGround&&flying.x>first.x+.134f,tag+" release momentum");
            Run(180);yield return null;
            var ground=gun.rig.body.position;
            Check(ground.y>.001f&&ground.y<.192f,tag+" physical floor");
            Shot(tag+"-floor",ground+new Vector3(.29f,.542f,-.467f),ground,53);
            side.pose.position=ground+Y*.045f;Grab(side);
            Check(gun.inHand&&gun.loaded==load,tag+" retrieve floor gun");
            Reach(side,room+new Vector3(.16f,1.18f,.37f),q,45);Run(4);Grab(side,false);Run(20);
            pilot.l.second=true;Run(3);pilot.l.second=false;Run(12);
            Check(menu.page==Page.Squad&&gun.onGround,tag+" Y exposes recovery from explore");
            if(menu.page==Page.Squad)Click("recover");Run(3);
            Check(gun.atBelt&&gun.loaded==load&&!menu.Visible,tag+" recover returns same ammo");
            yield return null;
        }
        Check(gun.spares==3,"exactly three chest mags after repeated hand changes");
        Position(Plan.Base,Plan.Base+Y*1.68f+Z*3);Run(28);
        var home=pilot.p.head;
        var gloves=home+new Vector3(0,-.193f,.422f);
        Reach(r,gloves+X*.138f,Quaternion.Euler(-17,0,-27),17);
        Reach(l,gloves-X*.138f,Quaternion.Euler(-17,0,27),17);
        Run(9);
        yield return null;
        float Span()=>Vector3.Distance(body.gloves[0].Tip(0),body.gloves[0].Tip(4));
        float firstSpan=Span();
        Shot("hands-open",home,gloves,55);
        Shot("hand-empty-side",gloves-X*.41f+Y*.022f,gloves-X*.138f,47);
        Shot("hand-empty-palm",gloves+Y*.071f+Z*.155f,gloves-X*.138f,59);
        r.squeeze=.75f;l.squeeze=.27f;r.trigger=.66f;Run(15);
        yield return null;Shot("hands-half",home,gloves,55);
        l.squeeze=r.squeeze=r.trigger=l.trigger=1;Run(17);
        yield return null;
        Shot("hands-closed",home,gloves,55);
        Shot("hand-fist-side",gloves-X*.41f+Y*.022f,gloves-X*.138f,47);
        Shot("hand-fist-palm",gloves+Y*.071f+Z*.155f,gloves-X*.138f,59);
        Debug.Log($"HA_GEAR firstSpan {firstSpan:F3} closed {Span():F3}");
        Check(Span()<firstSpan-.021f,"hand phalanges wrap");
        r.squeeze=l.squeeze=r.trigger=l.trigger=0;Run(9);
        resetPose();Run(18);
        foreach(float height in new[]{1.29f,1.68f,1.94f}){
            float nearest=2;
            pilot.p.height=pilot.height=height;pilot.p.head=pilot.floor+height*Y;
            pilot.p.headRot=Quaternion.identity;Run(32);
            var hips=body.pelvis;
            foreach(int a in new[]{0,35,68,84}){
                float rad=Mathf.Deg2Rad*a;
                float neck=(.093f*Mathf.Sin(rad)+.096f*(1-Mathf.Cos(rad)))*height/1.66f;
                pilot.p.headRot=Quaternion.Euler(a,0,0);
                for(int k=0;k<3;k++){
                    pilot.p.head=pilot.floor+(height-neck-(k==1?.429f:0))*Y;Run(23);
                    var stance=Kinetics.PhysicalDrop(height,pilot.p.head.y,pilot.p.headRot);
                    float dip=hips.y-body.pelvis.y;
                    Check(k==1?dip>.27f&&stance>.31f:Mathf.Abs(dip)<.017f&&stance<.023f,$"nod and squat {height} {a} {k}");
                    foreach(var slot in body.slots){
                        Vector3 v=slot.position+slot.up*.094f;
                        nearest=Mathf.Min(nearest,pilot.p.head.y-v.y);
                    }
                    if(Mathf.Abs(height-1.68f)<.001f&&a==84){
                        Shot(k==0?"nod":k==1?"squat":"rise",pilot.p.head,pilot.p.head+pilot.p.headRot*Z,89);
                        body.kit.Show("Helmet",true);
                        body.head.SetPositionAndRotation(pilot.p.head-pilot.p.headRot*Z*.121f,pilot.p.headRot);
                        Shot(k==0?"side-nod":k==1?"side-squat":"side-rise",pilot.floor+X*2.144f+Y*1.176f+Z*.28f,pilot.floor+Y*.901f,55);
                        body.kit.Show("Helmet",false);
                    }
                }
            }
            Debug.Log($"HA_STANCE eyes={height} nearest tab vertical clearance={nearest:F3}");
            Check(nearest>.217f,"pouch separation at "+height);
        }
        Physics.simulationMode=oldMode;
        Debug.Log($"HA_HANDLING_END checks={checks} failed={failed}");
        Application.Quit();
    }
}
}
#endif
