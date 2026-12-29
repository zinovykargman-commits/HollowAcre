using System;
using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
// One short stream per ejected magazine while it moves. Only the owner simulates
// physics. The last sample keeps a dropped partial magazine in place until picked up.
[Serializable] public struct LooseMag {
    public int run,index,load;
    public bool field;
    public Vector3 pos;
    public Quaternion rot;
}
public sealed partial class Sidearm {
    public const int dropMax=5;
    struct DropState {
        public int count;
        public float age;
        public bool visible,grounded;
        public Transform shade;
        public Vector3 last;
        public Quaternion angle;
    }
    readonly DropState[,] stack=new DropState[2,dropMax];
    float nextSample;
    int NextSpace(int type) {
        // Never recycle a recoverable magazine if a free or empty slot remains.
        int oldest=0;float score=-1;
        for(int i=0;i<dropMax;i++) {
            if(!dropModel[type,i].gameObject.activeSelf)return i;
            ref var s=ref stack[type,i];
            float rank=s.age+(s.count==0?1000000:0);
            if(rank>score){score=rank;oldest=i;}
        }
        return oldest;
    }
    void LoadShadow(int type,int i,Transform item,ref DropState s){
        var rigid=spent[type,i].body;
        bool settled=rigid.IsSleeping();
        if(!settled){
            // Use the curved shell alone for low-speed resting contacts.
            float speed=rigid.linearVelocity.sqrMagnitude;
            if(speed<.756f&&rigid.collisionDetectionMode!=CollisionDetectionMode.Discrete)
                rigid.collisionDetectionMode=CollisionDetectionMode.Discrete;
            else if(speed>1.71f&&rigid.collisionDetectionMode==CollisionDetectionMode.Discrete)
                rigid.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
        }
        if(s.grounded&&settled)return;
        s.grounded=settled;
        if(!Physics.Raycast(item.position+Vector3.up*.095f,Vector3.down,out var hit,.216f,Walls|(1<<10),QueryTriggerInteraction.Ignore)||hit.normal.y<.52f){
            if(s.shade)s.shade.gameObject.SetActive(false);
            return;
        }
        if(!s.shade){
            s.shade=SoftShadow(droppedRoot,type==0?.081f:.11f,type==0?.199f:.274f);
            Paint(s.shade.GetComponent<Renderer>(),new Color(.008f,.008f,.006f,.65f),true);
        }
        s.shade.gameObject.SetActive(true);
        var tangent=Vector3.ProjectOnPlane(item.up,hit.normal);
        if(tangent.sqrMagnitude<.003f)tangent=Vector3.ProjectOnPlane(item.forward,hit.normal);
        s.shade.SetPositionAndRotation(hit.point+hit.normal*.0026f,Quaternion.LookRotation(-hit.normal,tangent));
    }
    void Gravity(float dt){
        for(int t=0;t<2;t++)for(int i=0;i<dropMax;i++){
            var item=dropModel[t,i];
            ref var state=ref stack[t,i];
            if(!item.gameObject.activeSelf){
                state.grounded=false;
                if(state.shade&&state.shade.gameObject.activeSelf)state.shade.gameObject.SetActive(false);
                continue;
            }
            spent[t,i].KeepOnSurface();
            LoadShadow(t,i,item,ref state);
            state.age+=dt;
            if((state.count==0&&state.age>14)||item.position.y< -1)item.gameObject.SetActive(false);
        }
    }
    public void RefreshLoose(){
        for(int t=0;t<2;t++)for(int i=0;i<dropMax;i++)stack[t,i].visible=false;
        nextSample=0;
    }
    public void SendLoose(float dt,Mission world,Net.CoopClient net) {
        if(net.PlayerCount<=1||(nextSample-=dt)>0)return;
        nextSample=.084f;
        for(int t=0;t<2;t++)for(int i=0;i<dropMax;i++){
            var obj=dropModel[t,i];
            ref var s=ref stack[t,i];bool show=obj.gameObject.activeSelf;
            if(show==s.visible&&(!show||((s.last-obj.position).sqrMagnitude<.000004f&&Mathf.Abs(Quaternion.Dot(s.angle,obj.rotation))>.999962f)))continue;
            s.visible=show;s.last=obj.position;s.angle=obj.rotation;
            var sample=new LooseMag{run=world.run,field=world.Field,index=t*dropMax+i,
                load=show?s.count:-1,pos=s.last,rot=s.angle};
            net.SendAction("mag",JsonUtility.ToJson(sample));
        }
    }
}
public partial class Teammate {
    sealed class MagCopy {
        public Transform shape;
        public Vector3 target;
        public Quaternion angle;
        public bool shown,settled;
    }
    readonly MagCopy[] stack=new MagCopy[Sidearm.dropMax*2];
    void ClearDrops(){
        for(int i=0;i<stack.Length;i++)if(stack[i]!=null){
            stack[i].shown=false;stack[i].shape.gameObject.SetActive(false);
        }
    }
    public void ReceiveMag(LooseMag s){
        int j=s.index;
        if(j<0||j>=stack.Length||s.load< -1||s.load>30)return;
        if(s.load<0){
            if(stack[j]!=null){stack[j].shown=false;stack[j].shape.gameObject.SetActive(false);}
            return;
        }
        float norm=Quaternion.Dot(s.rot,s.rot);
        if(!(s.pos.sqrMagnitude<16000&&norm>.97f&&norm<1.03f&&s.pos.y>=-1&&s.pos.y<16))return;
        var m=stack[j];
        if(m==null){
            int i=j/Sidearm.dropMax;
            Arm(i);
            if(old!=i+1)guns[i].m.Show(false);
            stack[j]=m=new MagCopy{shape=guns[i].Spare(ground,true,true)};
        }
        m.target=s.pos;m.angle=Quaternion.Normalize(s.rot);
        if(!m.shown||(m.shape.position-s.pos).sqrMagnitude>1.7f)m.shape.SetPositionAndRotation(m.target,m.angle);
        m.shown=true;m.settled=false;
        m.shape.GetChild(0).gameObject.SetActive(s.load>0);
    }
    void Replicas(Vector3 eye,float dt){
        for(int i=0;i<stack.Length;i++){
            var m=stack[i];if(m==null||!m.shown)continue;
            bool near=(eye-m.target).sqrMagnitude<121;
            if(m.shape.gameObject.activeSelf!=near)m.shape.gameObject.SetActive(near);
            if(m.settled)continue;
            float step=Damp(28,dt);
            Vector3 p=Vector3.Lerp(m.shape.position,m.target,step);
            Quaternion q=Quaternion.Slerp(m.shape.rotation,m.angle,step);
            if(!near||((p-m.target).sqrMagnitude<.000001f&&Mathf.Abs(Quaternion.Dot(q,m.angle))>.99998f)){
                m.settled=true;p=m.target;q=m.angle;
            }
            m.shape.SetPositionAndRotation(p,q);
        }
    }
#if ACRE_QA
    public bool SeesLoose(int gun,int rounds,out Vector3 pos){
        pos=Vector3.zero;
        for(int i=0;i<Sidearm.dropMax;i++){
            var p=stack[(gun-1)*Sidearm.dropMax+i];
            if(p!=null&&p.shown&&p.shape.gameObject.activeSelf&&p.shape.GetChild(0).gameObject.activeSelf==(rounds>0)){
                pos=p.shape.position;return true;
            }
        }
        return false;
    }
#endif
}
}
