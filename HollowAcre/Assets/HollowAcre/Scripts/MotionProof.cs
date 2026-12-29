#if ACRE_QA
using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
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
