using UnityEngine;
using static UnityEngine.Mathf;
using HollowAcre.Net;
namespace HollowAcre {
public partial class Officer {
    // Gesture accents use seconds from the recorded briefing. Blended hand targets
    // keep torso, elbows and wrists in the same IK solve as the rest of the team.
    public bool deep;
    PlayerPose BriefPose(Vector3 eye,float time,bool speaking,float dt){
        float t=time;
        float Cue(float start,float arrive,float leave,float end){
            if(!speaking||t<start||t>end)return 0;
            return Kinetics.Ease(InverseLerp(start,arrive,t))*(1-Kinetics.Ease(InverseLerp(leave,end,t)));
        }
        float first=Cue(.04f,.57f,.94f,1.87f);
        float read=speaking?Cue(1.46f,2.22f,2.85f,3.39f):.07f+.044f*Sin(.622f*t);
        float radio=Cue(4.79f,5.57f,7.27f,8.52f);
        float partner=Cue(9.93f,10.61f,11.57f,12.83f);
        float scan=Cue(13.21f,14.32f,16.46f,17.83f);
        float turn=Cue(16.97f,17.94f,20.79f,21.99f);
        float map=Cue(17.51f,18.24f,20.85f,22.33f);
        float east=Cue(18.41f,19.02f,19.35f,20.18f);
        float north=Cue(19.48f,20.25f,20.94f,21.8f);
        float press=Cue(21.89f,22.52f,24.37f,25.24f);
        float push=Cue(22.52f,22.94f,24.23f,24.86f);
        float stop=Cue(26.32f,26.96f,27.87f,29.1f);
        float cold=Cue(28.53f,29.21f,29.66f,30.43f);
        float lure=Cue(30.49f,31.24f,32.07f,33.08f);
        float close=Cue(33.19f,33.81f,34.74f,35.91f);
        float warn=Cue(36.19f,36.73f,37.54f,38.12f);
        float twice=Cue(37.68f,38.28f,39.18f,40.12f);
        float mark=Cue(37.95f,38.22f,38.3f,38.53f)+Cue(38.57f,38.83f,38.93f,39.3f);
        if(deep){
            // Two victims, a copied transmission, both switches, then the return route.
            partner=Cue(4,4.62f,5.45f,6.12f);radio=Cue(8.15f,9.02f,12.21f,13.23f);
            scan=Cue(13.28f,14.08f,15.25f,16.38f);stop=Cue(16.54f,17.08f,18.28f,19.13f);
            turn=Cue(19.42f,20.39f,26.84f,27.91f);
            map=Cue(20.11f,21.05f,26.74f,27.61f);east=Cue(21.89f,22.57f,23.66f,24.49f);
            north=Cue(24.97f,25.94f,26.49f,27.29f);
            press=Cue(27.94f,28.48f,29.32f,30.22f);push=Cue(28.38f,28.76f,29.05f,29.51f);
            cold=Cue(31.34f,31.8f,32.82f,33.55f);lure=0;close=0;
            warn=Cue(33.34f,34.07f,34.82f,35.81f);
        }
        Vector3 d=eye-stand;
        float gaze=180+Clamp(DeltaAngle(180,Atan2(d.x,d.z)*Rad2Deg),-42,42);
        float yaw=Lerp(gaze+10*scan-17*partner+1.22f*Sin(.51f*t),108+8*east-3*north,turn);
        if(heading==0)heading=yaw;
        heading=LerpAngle(heading,yaw,Art.Damp(8,dt));
        float pitch=4+10.8f*read+4.6f*radio+6.5f*press+1.43f*mark-6*north+.18f*Sin(t*1.54f);
        Vector3 head=stand+new Vector3(.003f*Sin(t*.513f)+.067f*turn-.009f*radio,
            1.721f+.0017f*Sin(t*1.94f)-.018f*read-.026f*press-.009f*twice,
            -.085f-.019f*read-.03f*press-.017f*twice+.032f*turn);
        Vector3 left=new Vector3(.216f,.999f+.006f*read,-.525f);
        Vector3 right=new Vector3(-.241f,1.156f+.011f*Sin(time*1.36f),-.292f);
        Quaternion rl=Quaternion.Euler(28,198,-66),rr=Quaternion.Euler(11,123,49);
        float curlL=.24f,curlR=.43f;
        void Move(ref Vector3 palm,ref Quaternion angle,ref float grip,float amount,Vector3 goal,Vector3 rot,float squeeze){
            if(amount<=0)return;
            palm=Vector3.Lerp(palm,goal,amount);angle=Quaternion.Slerp(angle,Quaternion.Euler(rot),amount);grip=Lerp(grip,squeeze,amount);
        }
        void Left(float a,float x,float y,float z,float p,float ry,float r,float grip)=>Move(ref left,ref rl,ref curlL,a,new Vector3(x,y,z),new Vector3(p,ry,r),grip);
        void Right(float a,float x,float y,float z,float p,float ry,float r,float grip)=>Move(ref right,ref rr,ref curlR,a,new Vector3(x,y,z),new Vector3(p,ry,r),grip);
        Right(first,-.239f,1.427f,-.401f,-22,158,84,.18f);
        Left(read,.126f,1.018f,-.512f,26,188,-65,.207f);
        Right(radio,-.172f,1.636f,-.059f,-61,111,42,.335f);
        Right(partner,-.462f,1.281f,-.421f,-5,226,13,.153f);
        Left(scan,.339f,1.281f+level*.03f,-.426f,-21,138,33,.208f);
        Right(scan,-.282f,1.269f,-.407f,-14,198,-28,.21f);
        Right(turn,-.061f,1.149f,-.433f,27,139,57,.486f);
        Left(map,.793f-.075f*east,1.531f+.084f*east+.163f*north,.153f+.048f*east,-16-21*north,65+14*east,-39,.504f);
        Left(press,.195f,1.237f-.209f*push,-.532f,14+7*push,191,-82,.128f);
        Right(stop,-.236f,1.453f,-.493f,-63,169,65,.066f);
        Right(cold,-.181f,1.235f,-.437f,13,132,79,.69f);
        Left(lure,.433f,1.291f,-.392f,-16,112,-12,.48f);
        Left(close,.107f,1.327f,-.439f,-4,205,-6,.418f);
        Right(close,-.103f,1.333f,-.462f,-4,139,15,.426f);
        Left(warn,.366f,1.35f,-.419f,-27,106,14,.19f);
        Right(twice,-.183f+.028f*mark,1.442f-.055f*mark,-.496f-.076f*mark,-21+14*mark,164,24,.46f);
        left.y+=.002f*Sin(t*3.94f)+level*.006f;
        right.y+=.004f*Sin(t*2.78f+1.12f)+level*.009f;
        return new PlayerPose{root=stand,head=head,height=1.729f,health=100,
            headRot=Quaternion.Euler(pitch,heading,.39f*Sin(t*.98f)-3.15f*radio+2.7f*partner),yaw=175-39*turn+4*partner+2*Sin(t*.849f),
            left=stand+left,right=stand+right,leftRot=rl,rightRot=rr,gunRot=Quaternion.identity,
            flags=(RoundToInt(curlL*15)<<16)|(RoundToInt(curlR*15)<<20)};
    }
}
}
