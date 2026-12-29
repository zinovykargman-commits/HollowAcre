#if ACRE_QA
using UnityEngine;
using HollowAcre.Net;
using System;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Review {
    int passed;
    void Check(bool ok,string reason){
        if(!ok)Debug.LogError("HA_CHECK_FAIL "+reason);else passed++;
    }
    System.Collections.IEnumerator Bench(Yard room) {
        var X=Vector3.right;var Z=Vector3.forward;var Y=Vector3.up;
        var pivot=Node("Bench proof",room.root);
        var pilot=new Pilot(c){simulated=true};
        var suit=new Suit(pivot);
        var g=new Sidearm(pivot,pilot,suit,null);
        Vector3 o=new Vector3(0,0,-79.6f);
        var p=new PlayerPose{root=o,head=o+Y*1.659f,yaw=0,height=1.659f,headRot=Quaternion.identity,leftRot=Quaternion.identity,rightRot=Quaternion.identity};
        var l=pilot.l;var r=pilot.r;
        l.tracked=r.tracked=true;r.aim=l.aim=Quaternion.identity;
        l.pose=new Pose(o+new Vector3(-.281f,1.054f,.276f),Quaternion.Euler(30,0,0));
        r.pose=new Pose(o+new Vector3(.134f,1.343f,.437f),Quaternion.identity);
        void Animate(int n){
            for(int i=0;i<n;i++){
                p.left=l.pose.position;p.leftRot=l.pose.rotation;p.right=r.pose.position;p.rightRot=r.aim;
                l.Edges();r.Edges();p.flags=0;
                suit.Fit(p,1/72f,0,false);
                g.Tick(1/72f,ref p,true);
                p.flags|=Suit.EncodeInputs(l,r);
                suit.Arms(p,1/72f);
            }
        }
        PhysicalGear.Floor(pivot);g.InstallBench(room.root);
        for(int weapon=1;weapon<=2;weapon++){
            r.squeeze=0;g.Equip(weapon);Animate(3);
            Vector3 oldPos=r.pose.position;r.pose.position=g.hip;
            r.squeeze=1;Animate(3);r.pose.position=oldPos;Animate(24);
            Check(g.inHand&&!g.leftHanded,"draw at physical holster");
            yield return null;
            string prefix=weapon==1?"a9":"c4";
            var v=g.view;
            void Take(string n,Vector3 a,Vector3 b,float lens){
                suit.kit.Show("Helmet",n=="kit"||n=="suit"||n.StartsWith("rig"));suit.kit.Show("Seal",n=="kit"||n=="suit"||n.StartsWith("rig"));Aim(a,b,lens,0);Shoot(c,n,1120,773);
            }
            Take(prefix+"-eye",p.head,p.head+new Vector3(.132f,-.21f,.53f),59);
            Take(prefix+"-detail",v.root.position+new Vector3(-.5f,.14f,.157f),v.root.position+Z*.112f,weapon==1?34:59);
            {
                string optic=weapon==2?"optic":"pistol-optic";
                Vector3 lens=v.sight.position;
                Vector3 viewEye=lens-v.root.forward*.406f;
                v.Render(v.root.position,v.root.rotation,0,0,0,true,true,viewEye);
                foreach(int shift in new[]{0,12,64}){
                    var e=viewEye+v.root.right*(shift*.001f);
                    Take(optic+"-"+shift,e,e+v.root.forward,18);
                }
                Take(optic+"-slope",viewEye,viewEye+v.root.forward+v.root.right*.016f,18);
            }
            v.Detail(10);
            Take(prefix+"-world",v.root.position+new Vector3(-.644f,.197f,.151f),v.root.position+Z*.094f,weapon==1?34:54);
            v.Detail(1);
            if(weapon==1){
                l.pose.position=r.pose.position+new Vector3(-.064f,-.025f,.049f);
                l.squeeze=1;Animate(12);
                Check(g.supporting&&g.seated&&!g.heldMag,"lower two-hand pistol support priority");
                l.squeeze=0;Animate(3);
            }
            if(weapon==2){
                l.pose.position=v.rest.position;l.squeeze=1;Animate(12);Check(g.supporting,"two-hand support");
                yield return null;
                Take("suit",o+new Vector3(-1.41f,1.44f,2.342f),o+Y*.992f,43);
                Take("kit",o+new Vector3(-.61f,1.58f,1.05f),o+Y*1.464f,41);
                Take("rig-side",o+new Vector3(-2.12f,1.19f,.165f),o+Y*.94f,49);
                Take("rig-high",o+new Vector3(1.41f,1.9f,.84f),o+Y*1.411f,31);
                Take("rig-face",o+new Vector3(.31f,1.617f,.817f),o+Y*1.609f,36);
                Take("rig-back",o+new Vector3(1.11f,1.29f,-1.91f),o+Y*1.323f,34);
                Take("rig-legs",o+new Vector3(.356f,.551f,1.44f),o+Y*.503f,41);
                Take("rig-front",o+new Vector3(.16f,1.1f,2.67f),o+Y*.95f,42);
                p.headRot=Quaternion.Euler(67,27,0);p.head-=Y*.156f;Animate(46);
                Take("rig-down",o+new Vector3(1.13f,1.492f,.211f),o+Y*1.456f,38);
                p.head+=Y*.156f;p.headRot=Quaternion.identity;Animate(28);
                l.squeeze=0;l.pose.position=o+new Vector3(-.46f,1.079f,.223f);Animate(3);
                p.headRot=Quaternion.Euler(80,0,0);Animate(24);yield return null;Take("vest",p.head,p.head+new Vector3(0,-1,.176f),84);p.headRot=Quaternion.identity;Animate(24);
                p.head-=Y*.47f;p.headRot=Quaternion.Euler(21,0,0);
                var lp=l.pose;var rp=r.pose;
                l.pose.position-=Y*.424f;r.pose.position-=Y*.453f;Animate(45);
                Take("rig-crouch",o+new Vector3(1.337f,1.21f,1.76f),o+Y*.712f,42);
                Take("rig-squat",o+new Vector3(-1.86f,.755f,.092f),o+Y*.673f,46);
                p.head+=Y*.47f;p.headRot=Quaternion.identity;l.pose=lp;r.pose=rp;Animate(59);
            }
            int old=g.shotId;
            for(int i=0;i<g.capacity;i++){r.trigger=1;Animate(2);r.trigger=0;Animate(13);}
            Check(g.shotId==old+g.capacity,prefix+" magazine capacity");
            Check(g.locked&&!g.chamber&&g.rounds==0,prefix+" last shot lock");
            r.trigger=1;Animate(32);r.trigger=0;Animate(1);
            Check(g.shotId==old+g.capacity,prefix+" dry fire");
            r.first=true;Animate(1);r.first=false;Animate(1);Check(!g.seated,prefix+" eject");
            l.pose.position=suit.slots[0].position;l.pose.rotation=Quaternion.identity;l.squeeze=1;Animate(5);
            Check(g.heldMag&&g.spares==2,prefix+" pouch draw");
            l.pose.position=v.well.position+v.root.rotation*v.withdraw*v.removeLength;Animate(10);
            yield return null;
            Take(prefix+"-reload",v.root.position+new Vector3(-.627f,.075f,-.15f),v.well.position-Y*.043f,48);
            l.pose.position=v.well.position-Y*.03f;Animate(12);
            l.squeeze=0;Animate(3);Check(g.seated&&g.rounds==g.capacity&&g.locked,prefix+" insert empty chamber");
            l.pose.position=v.pull.position;l.squeeze=1;Animate(6);Check(g.pulling,prefix+" grab");
            l.pose.position-=v.root.forward*v.pullLength;Animate(7);
            Check(g.manual>.96f,prefix+" full travel");
            l.squeeze=0;Animate(4);Check(g.chamber&&!g.locked&&g.loaded==g.capacity,prefix+" cock and release");
            r.trigger=1;Animate(1);r.trigger=0;Animate(14);
            Check(g.shotId==old+g.capacity+1,prefix+" fire after reload");
            l.pose.position=v.baseplate.position;l.squeeze=1;Animate(3);
            l.pose.position+=v.root.rotation*v.withdraw*v.removeLength;Animate(5);
            Check(!g.seated&&g.chamber&&g.heldMag,prefix+" tactical reload");
            l.pose.position=suit.slots[0].position;Animate(4);l.squeeze=0;Animate(2);
            Check(g.spares==3&&g.reserves[0]==g.capacity-2,prefix+" retain and stow partially used mag");
            l.pose.position=o+new Vector3(-.272f,1.056f,.36f);Animate(3);
        }
        for(int j=0;j<3;j++){
            float h=new float[]{1.33f,1.45f,1.7f}[j];
            foreach(int angle in new[]{0,33,66,84,90}){
                var q=Quaternion.Euler(angle,0,0);
                float k=(.091f*Mathf.Sin(angle*Mathf.Deg2Rad)+.096f*(1-Mathf.Cos(angle*Mathf.Deg2Rad)))*h/1.66f;
                Check(Kinetics.PhysicalDrop(h,h-k,q)<.026f,"look down "+angle+" / "+h);
                Check(Kinetics.PhysicalDrop(h,h-k-.415f,q)>.335f,"physical crouch "+angle+" / "+h);
            }
        }
        Debug.Log("HA_BENCH "+passed+" checks passed");
        pivot.gameObject.SetActive(false);
    }
}
}
#endif
