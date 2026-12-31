using UnityEngine;
using HollowAcre.Net;
using static UnityEngine.Mathf;

namespace HollowAcre {
// The palm is authored at the grip socket. Digits use three phalanges each.
// Curves are absolute in the palm frame so the distal pad can meet each prop
// without accumulating three full joint errors when wrist direction changes.
public sealed class Glove {
    readonly int side;
    SkinnedMeshRenderer reduced;
    public readonly Model model;
    readonly Transform[,] joint=new Transform[5,3];
    static readonly string[] digit={"Index","Middle","Ring","Little","Thumb"};
    static readonly float[] openSpread={-4.7f,-.65f,3.1f,7.9f};
    static readonly float[] closedYaw={14,36.4f,38.9f,40.4f};
    static readonly float[] intermediate={59,96,97,98};
    static readonly float[] tip={116,149,151,146};
    readonly float[] filtered={0,0,0,0,0};
    bool first=true;
    float pressed,holding,rest,mag,empty,slide,service,tube;
    public Glove(Transform hand,bool left){
        side=left?-1:1;
        model=MeshFile.Read(left?"Art/GloveL":"Art/GloveR").Spawn(hand,Art.fabric);
        for(int j=0;j<5;j++){
            string parent="Palm";
            for(int i=0;i<3;i++){
                string name=digit[j]+i;
                model.Parent(name,parent);
                joint[j,i]=model[name];parent=name;
            }
        }
        model.skin.localBounds=new Bounds(Vector3.zero,new Vector3(.39f,.38f,.46f));
        model.skin.quality=SkinQuality.Bone2;
    }
    public void Detail(bool far){
        if(far&&!reduced)reduced=Art.OtherDetail(model.skin,MeshFile.Read(side<0?"Art/WorldGloveL":"Art/WorldGloveR")["Shell"].mesh);
        model.skin.enabled=!far;
        if(reduced)reduced.enabled=far;
    }
    static float Unit(float x)=>Clamp01(x);
    void Curl(int j, float a,float b,float c,float pitch,float lift=0,float roll=0){
        var q=Quaternion.Euler(pitch,-side*a,roll*side);
        var r=Quaternion.Euler(pitch+lift,-side*b,roll*side*.7f);
        var t=Quaternion.Euler(pitch+lift*1.21f,-side*c,0);
        joint[j,0].localRotation=q;
        joint[j,1].localRotation=Quaternion.Inverse(q)*r;
        joint[j,2].localRotation=Quaternion.Inverse(r)*t;
    }
    public void Pose(in PlayerPose p,bool main,bool secondary,float squeeze,float trigger,float dt,bool signal=false){
        float quick=first?1:Art.Damp(43,dt);
        void Latch(ref float value,bool set){value=Lerp(value,set?1:0,quick);}
        Latch(ref tube,signal);
        Latch(ref holding,main);
        Latch(ref rest,secondary&&(p.flags&Suit.Support)!=0);
        Latch(ref mag,secondary&&(p.flags&(Suit.Held|Suit.Withdraw))!=0);
        Latch(ref slide,secondary&&(p.flags&Suit.Racking)!=0);
        Latch(ref service,p.gun==1);
        Latch(ref empty,!main&&!secondary&&!signal);
        pressed=Lerp(pressed,trigger,first?1:Art.Damp(49,dt));
        float wide=(1-service)*(.83f*mag+.56f*rest)+.34f*slide;
        for(int j=0;j<4;j++){
            float f=squeeze;
            if(j==0)f=main?trigger:secondary?.973f:Max(trigger,squeeze*.66f);
            float lag=first?1:Art.Damp((main||secondary?50:34)-j*2.2f,dt);
            float x=filtered[j]=Lerp(filtered[j],f,lag);
            float grip=SmoothStep(0,1,x);
            float pitch=Lerp(openSpread[j],j==0?3.7f:j==1?3.3f:1.06f,grip);
            float a=Lerp(3.5f+j*1.45f,closedYaw[j],grip);
            float b=Lerp(10+j*2.17f,intermediate[j],grip);
            float c=Lerp(14+j*3.31f,tip[j],grip);
            if(j==0){
                // Clear the trigger guard at rest, then flex into the recess.
                float pull=SmoothStep(0,1,pressed);
                float other=Unit(rest+slide+mag);
                a=Lerp(a,30.5f,other);b=Lerp(b,91,other);c=Lerp(c,142,other);
                a=Lerp(a,Lerp(10.6f,16.4f,pull),holding);
                b=Lerp(b,Lerp(1.2f,67f,pull),holding);
                c=Lerp(c,Lerp(-.8f,116.5f,pull),holding);
                pitch=Lerp(pitch,Lerp(-6,4.8f,pull),holding);
                pitch=Lerp(pitch,1,other);
            }
            a-=wide*8.1f;b-=wide*7.5f;c-=wide*5;
            // A released, unoccupied hand can close a little farther than the grip.
            float tight=empty*grip;
            a+=15*tight;b+=19*tight;c+=27*tight;
            if(j==0){a+=22*tight;b+=42*tight;c+=34*tight;}
            if(j>0){
                float stadium=service*rest;
                a-=10*stadium;b-=14*stadium;
                c-=12*stadium;
            }
            // Grip is centred just inside the knuckles. The distal pads
            // turn around the tube instead of crossing through its axis.
            a=Lerp(a,j==0?35.8f:j==1?36.1f:j==2?33.3f:21.9f,tube);
            b=Lerp(b,j==0?93.8f:j==1?92.4f:j==2?86.2f:66.6f,tube);
            c=Lerp(c,j==0?143.9f:j==1?146.8f:j==2?138.6f:117.3f,tube);
            pitch=Lerp(pitch,j==0?3:j==3?-.6f:1.4f,tube);
            Curl(j,a,b,c,pitch,(j==0?.7f:-1.6f)*grip,1.8f*empty);
        }
        float thumb=filtered[4]=Lerp(filtered[4],Max(squeeze,Max(holding,Max(slide,Max(mag,rest)))),first?1:Art.Damp(27,dt));
        float bend=SmoothStep(0,1,thumb);
        float oppose=Unit(holding+mag+slide+rest+tube);
        float tilt=Lerp(-36,-27,bend)+8*mag+8*rest;
        var baseQ=Quaternion.Euler(tilt,-side*Lerp(46,75,bend),side*17);
        var middleQ=Quaternion.Euler(Lerp(-19,-5,bend)+12*empty*bend,-side*Lerp(11,28,bend),side*8);
        var endQ=Quaternion.Euler(Lerp(-7,1,bend)+36*empty*bend,side*(10*oppose+15*bend-11-12*tube),0);
        joint[4,0].localRotation=baseQ;
        joint[4,1].localRotation=Quaternion.Inverse(baseQ)*middleQ;
        joint[4,2].localRotation=Quaternion.Inverse(middleQ)*endQ;
        first=false;
    }
    public Vector3 Tip(int j)=>joint[j,2].TransformPoint(0,0,j==0?.0195f:j==1?.0216f:j==2?.0206f:j==3?.0176f:.0255f);
}
}
