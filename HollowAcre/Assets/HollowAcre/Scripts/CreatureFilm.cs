#if ACRE_QA
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
// A reproducible sample of the live controller for the editable Blender rig.
// Set ACRE_MOTION=1 for the desktop -horrorproof run to refresh this file.
internal static class CreatureFilm {
    const int FPS=36;
    const float Step=1f/(FPS*2);
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;

    internal static void Capture(Transform parent,string directory){
        var tracks=new[]{"Listen","Stalk","Pursuit","Strike","Retch","Impact","Containment","Watch","Withdraw","Doorway","Scent"};
        int[] lengths={122,109,79,101,121,148,116,154,141,96,128};
        string target=Path.Combine(directory,"Motion3199.bin");
        using(var file=new BinaryWriter(File.Create(target))){
            file.Write(0x41393133); // "319A" little-endian
            file.Write(FPS);file.Write(tracks.Length);
            for(int k=0;k<tracks.Length;k++){
                var s=new Specimen(parent,0);
                var skin=s.root.GetComponentInChildren<SkinnedMeshRenderer>(true);
                var bones=skin.bones;
                var bind=skin.sharedMesh.bindposes;
                if(k==0){
                    file.Write(bones.Length);
                    foreach(var bone in bones)file.Write(bone.name);
                }
                string clip=tracks[k];
                file.Write(clip);file.Write(lengths[k]);
                var b=new Creature{state=BehaviourState.Listen,pos=Z*15.42f};
                var relative=Matrix4x4.identity;
                int step=0;
                Vector3 objectAt=default;
                for(int tick=-38;tick<(lengths[k]-1)*2+1;tick++){
                    var state=BehaviourState.Listen;
                    float t=tick*Step;
                    float speed=0;
                    float aim=1.81f*Sin(2.36f*t)+.69f*Sin(4.73f*t);
                    b.flinch=MoveTowards(b.flinch,0,Step*3.61f);
                    switch(k){
                    case 1:
                        state=BehaviourState.Stalk;
                        speed=1.342f+.164f*Sin(t*1.88f)+.09f*Cos(4.1f*t);break;
                    case 2:
                        state=BehaviourState.Chase;
                        speed=3.11f+.243f*Sin(t*3.4f);aim*=.41f;break;
                    case 3:
                        aim=.12f;
                        if(tick<14){state=BehaviourState.Chase;speed=2.76f;}
                        else if(tick<63)state=BehaviourState.Windup;
                        else if(tick<86){state=BehaviourState.Strike;speed=tick<76?3.363f:0;}
                        else state=BehaviourState.Recover;
                        break;
                    case 4:
                        aim=0;
                        if(tick>=18&&tick<194)state=BehaviourState.Retch;
                        break;
                    case 5:
                        state=tick<78?BehaviourState.Chase:tick<270?BehaviourState.Stun:BehaviourState.Listen;
                        speed=tick<78?2.38f:0;
                        if(tick==28||tick==53||tick==78){
                            b.hitSide=tick==28?-.81f:.74f;
                            b.hitHeight=tick==28?1.18f:tick==53?1.73f:2.6f;
                            b.flinch=.581f;
                        }
                        break;
                    case 6:
                        state=tick<105?BehaviourState.Lured:BehaviourState.Contained;
                        speed=tick<105?3.86f:0;
                        aim=-2.73f;break;
                    case 7:
                        state=tick<30?BehaviourState.Stalk:tick<219?BehaviourState.Watch:BehaviourState.Chase;
                        speed=tick<30?1.31f:tick<219?0:Min(3.19f,(tick-219)*Step*7.62f);
                        aim=1.65f*Sin(t*2.82f);break;
                    case 8:
                        state=tick<28?BehaviourState.Chase:tick<161?BehaviourState.Withdraw:BehaviourState.Watch;
                        speed=tick<28?2.48f:tick<126?3.39f:0;
                        float yaw=tick<28?0:tick<126?153f:0;
                        b.yaw=MoveTowardsAngle(b.yaw,yaw,Step*252);break;
                    case 9:
                    case 10:
                        int release=k==9?122:184;
                        state=tick<24?BehaviourState.Chase:tick<release?BehaviourState.Investigate:
                            k==9?BehaviourState.Chase:BehaviourState.Stalk;
                        speed=tick<24?2.27f:tick<release?1.215f*(1-Kinetics.Ease((tick-59)/14f)):
                            Min(k==9?2.81f:1.31f,(tick-release)*Step*7.62f);
                        aim=k==9?-.84f+.52f*Kinetics.Ease((tick-58)/32f):.057f;
                        break;
                    }
                    if(state!=b.state)b.Enter(state);
                    b.age+=Step;b.pos+=Quaternion.Euler(0,b.yaw,0)*Z*(Step*speed);b.speed=speed;
                    b.gaze=b.pos+X*aim+Y*(1.67f+.158f*Cos(t*2.11f))+Z*(k==3?1.63f:4.22f);
                    if(k==8)b.gaze=b.pos+Quaternion.Euler(0,b.yaw,0)*Z*4.19f+Y*1.67f+X*.87f;
                    if(k==10&&state==BehaviourState.Investigate){
                        if(tick==24)objectAt=b.pos+Z*1.977f+X*.058f+Y*.101f;
                        b.gaze=objectAt;
                    }
                    s.Tick(b,Step,3.77f+t);
                    if(tick<0||tick%2==1)continue;
                    if(tick==0)relative=Matrix4x4.Translate(-b.pos-Y*Specimen.SurfaceAt(b.pos));
                    for(int i=0;i<bones.Length;i++){
                        // Store the actual skin transform, including the bind
                        // offset. Blender may use a different bone roll.
                        var m=relative*bones[i].localToWorldMatrix*bind[i];
                        for(int row=0;row<3;row++)for(int col=0;col<4;col++)file.Write(m[row,col]);
                    }
                    step++;
                }
                Debug.Log("HA_MOTION "+clip+" "+step+" frames");
                s.Hide();Object.Destroy(s.root.gameObject);
            }
        }
    }
}
}
#endif
