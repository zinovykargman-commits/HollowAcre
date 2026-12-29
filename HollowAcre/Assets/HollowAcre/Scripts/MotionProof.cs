#if ACRE_QA
using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Officer {
    internal Suit TestOperator=>actor;
}
public partial class Operation {
    System.Collections.IEnumerator HeadStudy(){
        Sim(63);Click("solo");Click("water");Click("deploy");Sim(30);
        var rig=new Teammate(farm.root,1);
        const float delta=1f/60;
        var subject=new Specimen(farm.root,0);
        var m=new Creature{pos=At(0,0,20),yaw=180,gaze=At(0,1.5f,4),state=BehaviourState.Chase,speed=2.91f};
        using(var log=new System.IO.StreamWriter(System.IO.Path.Combine(Review.Dir,"head.csv"))){
            log.WriteLine("name,frame,x,y,z,relativeX,relativeY,relativeZ,pitch,yaw,roll");
            void Measure(string who,int n,Transform face,Transform chest,Vector3 root){
                var p=face.position-root;
                var local=chest.InverseTransformPoint(face.position);
                var r=face.rotation.eulerAngles;
                log.WriteLine(System.FormattableString.Invariant($"{who},{n},{p.x:F6},{p.y:F6},{p.z:F6},{local.x:F6},{local.y:F6},{local.z:F6},{r.x:F5},{r.y:F5},{r.z:F5}"));
            }
            for(int i=0;i<255;i++){
                float t=i*delta;var root=At(0,0,-16+t*2);
                WalkIntoYard(rig,root,0,At(0,1.6f,-19+t*1.5f),1,t);
                Measure("operator",i,rig.body.head,rig.body.core,root);
                officer.deep=false;officer.Tick(At(.35f,1.623f,-78.401f),delta,t,true);
                var b=officer.TestOperator;
                Measure("mercer",i,b.head,b.core,At(-.266f,0,-75.544f));
                m.age=t;m.pos.z=20-t*m.speed;subject.Tick(m,delta,t);
                Measure("3199",i,subject.head,subject.chest,m.pos);
            }
            world.time=41.51f;Sim(9);world.aided=3;world.ice=3;
            for(int i=0;i<213;i++){
                var root=At(.7f,0,-8-i*delta*1.8f);
                world.time=2+i*delta;world.evac[0]=root;var viewer=root-Z*3.68f+Y*1.54f;
                shift[0].Tick(world,delta,viewer,viewer);
                Measure("voss",i,shift[0].face,shift[0].face.parent,root);
            }
        }
        Debug.Log("HA_HEAD_END sampled");Application.Quit();yield break;
    }
}
public partial class Review {
    System.Collections.IEnumerator MotionProof(Yard yard) {
        var s=new Specimen(yard.root,0);
        var pos=new Vector3(0,0,21.48f);
        var eye=new Vector3(.83f,1.52f,17.36f);
        var m=new Creature{pos=pos,yaw=168,gaze=eye,state=BehaviourState.Listen};
        float time=1;
        yard.UpdateHalos(eye);
        System.Collections.IEnumerator Sample(BehaviourState action,int frames,string file,float walk=0,bool full=false) {
            if(m.state!=action)m.Enter(action);
            for(int i=0;i<frames;i++){
                time+=1/72f;m.age+=1/72f;m.pos.z-=walk/72f;m.speed=walk;
                s.Tick(m,1/72f,time);
            }
            yield return null;
            Aim(eye,m.pos+Vector3.up*1.428f,52,.71f);
            Shoot(c,file,full?1134:612,full?1210:674);
        }
        yield return Sample(BehaviourState.Listen,127,"listen",0,true);
        s.Detail(18);yield return Sample(BehaviourState.Listen,1,"distance");
        s.Detail(3);yield return Sample(BehaviourState.Stalk,28,"footfall",1.3f);
        yield return Sample(BehaviourState.Chase,13,"chase",2.8f);
        yield return Sample(BehaviourState.Windup,41,"wound");
        yield return Sample(BehaviourState.Strike,11,"strike");
        yield return Sample(BehaviourState.Recover,29,"recover");
        yield return Sample(BehaviourState.Retch,97,"retch");
        yield return Sample(BehaviourState.Stun,27,"stun");
        yield return Sample(BehaviourState.Contained,42,"cage");
        s.Hide();
    }
}
}
#endif
