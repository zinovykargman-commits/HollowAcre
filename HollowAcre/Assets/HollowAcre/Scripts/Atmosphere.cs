using UnityEngine;
using HollowAcre.Net;
using static HollowAcre.Art;
namespace HollowAcre {
public sealed class Atmosphere {
    readonly Transform parent,flash,ring,screen;
    readonly Transform[] shells=new Transform[18],chips=new Transform[18],marks=new Transform[21];
    readonly Vector3[] shellV=new Vector3[18],chipV=new Vector3[18];
    readonly float[] shellTime=new float[18],chipTime=new float[18];
    readonly Material shroud;
    readonly Texture2D depth;
    readonly Color32[] samples;
    readonly int width;
    readonly int[] posIDs=new int[3],dirIDs=new int[3];
    float burst,flare,blockedTime,snapshot,tint;
    public float hurt,fade,comfort;
    public bool blackout;
    Vector3 shot,forward;
    int next,chip,mark;
    readonly Transform[] lights=new Transform[4];
    readonly Soundscape audio;
    int storm=-1;
    static readonly Vector3 Y=Vector3.up,X=Vector3.right;
    public Atmosphere(Transform holder,Camera eye,Soundscape sound) {
        parent=Node("Atmosphere",holder);audio=sound;
        for(int i=0;i<3;i++){
            posIDs[i]=Shader.PropertyToID("_RemoteLamp"+i);dirIDs[i]=Shader.PropertyToID("_RemoteDir"+i);
        }
        width=Quest2?37:57;depth=new Texture2D(width,1,TextureFormat.RGBA32,false,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
        samples=new Color32[width];
        for(int i=0;i<samples.Length;i++)samples[i]=new Color32(255,255,255,255);
        depth.SetPixels32(samples);depth.Apply(false,false);Shader.SetGlobalTexture("_Occluders",depth);
        flash=Glow(parent,Vector3.zero,Vector2.one*.546f,"ffa550",2.81f);
        ring=Glow(parent,Vector3.zero,Vector2.one*.126f,"ffedbc",6.426f);
        flash.gameObject.SetActive(false);ring.gameObject.SetActive(false);
        shroud=Art.Material("Shroud");shroud.color=Color.clear;
        screen=Solid(eye.transform,"Safety fade",new Vector3(0,0,.095f),new Vector3(.893f,.893f,1),"ffffff",.51f,PrimitiveType.Quad,shroud);
        for(int j=0;j<shells.Length;j++){
            shells[j]=Solid(parent,"Case",Vector3.zero,new Vector3(.009f,.014f,.009f),"cda160",.172f,PrimitiveType.Cylinder);
            chips[j]=Solid(parent,"Particle",Vector3.zero,Vector3.one*.011f,"e4b779",1.1f);
            shells[j].gameObject.SetActive(false);chips[j].gameObject.SetActive(false);
        }
        for(int j=0;j<marks.Length;j++){
            marks[j]=Solid(parent,"Impact",Vector3.zero,Vector3.one*.056f,"0e0907",.78f,PrimitiveType.Quad,Art.shadow);marks[j].gameObject.SetActive(false);
        }
        fade=1;
    }
    public void Clear(){
        foreach(var a in marks)a.gameObject.SetActive(false);
        foreach(var a in shells)a.gameObject.SetActive(false);
        foreach(var a in chips)a.gameObject.SetActive(false);
        storm=-1;burst=0;hurt=0;
    }
    public void Shot(Vector3 at,Vector3 dir,bool large){
        Vector3 p=at+dir*.029f;
        shot=p;burst=1;forward=dir;flare=large?1:.81f;
        flash.position=ring.position=p;
        flash.gameObject.SetActive(true);ring.gameObject.SetActive(true);
    }
    public void Casing(Vector3 point,Vector3 right,bool full){
        int i=next++%shells.Length;
        var t=shells[i];t.position=point;t.rotation=Random.rotation;t.gameObject.SetActive(true);
        shellTime[i]=2.35f;shellV[i]=right*Random.Range(.993f,2.419f)+Y*Random.Range(.76f,1.75f)+Random.insideUnitSphere*.31f;
    }
    public void Impact(Vector3 point,Vector3 normal,bool living) {
        if(!living){
            var a=marks[mark++%marks.Length];
            a.gameObject.SetActive(true);
            a.SetPositionAndRotation(point+normal*.006f,Quaternion.LookRotation(normal));
        }
        for(int j=0;j<(living?3:6);j++){
            int i=chip++%chips.Length;var f=chips[i];
            f.gameObject.SetActive(true);f.position=point;
            f.localScale=new Vector3(.006f,.006f,Random.Range(.011f,.048f));
            Vector3 v=normal*.78f+Random.insideUnitSphere*1.53f;
            f.rotation=Quaternion.LookRotation(v);
            chipTime[i]=Random.Range(.057f,.23f);chipV[i]=v;
            Paint(f.GetComponent<Renderer>(),living?Hex("94382c"):Color.white);
        }
    }
    public void Others(PlayerPose[] team,int mine,int active){
        int j=0;
        for(int i=0;i<4&&j<3;i++){
            if(i==mine||(active&(1<<i))==0||(team[i].flags&Suit.Torch)==0)continue;
            var other=team[i];var h=other.head;Vector3 z=other.headRot*Vector3.forward;
            Shader.SetGlobalVector(posIDs[j],new Vector4(h.x,h.y,h.z,.713f));
            Shader.SetGlobalVector(dirIDs[j++],z);
        }
        for(;j<3;j++)Shader.SetGlobalVector(posIDs[j],Vector4.zero);
    }
    public void Tick(float dt,Camera cam,bool field,bool lamp,float time,float damage,float edge) {
        var a=cam.transform;
        Vector3 eye=a.position,f=a.forward,right=a.right;
        Vector3 o=eye+right*.081f-a.up*.045f;
        float jolt=0;
        if(field) {
            float tick=time+9.12f;
            int seq=(int)(tick/43.7f);
            float frame=tick-seq*43.7f;
            if(seq>0&&frame<.89f){
                float a0=Mathf.Max(0,1-Mathf.Abs(frame-.153f)*8.12f);
                float b0=Mathf.Max(0,1-Mathf.Abs(frame-.478f)*4.26f);
                jolt=a0*.7f+b0*.5f;
                if(seq!=storm){audio.UI("storm",.622f);storm=seq;}
            }
        }
        Shader.SetGlobalVector("_Emergency",new Vector4(jolt,blackout&&field?1:0,0,0));
        Shader.SetGlobalVector("_EyeLamp",new Vector4(o.x,o.y,o.z,lamp?.923f:0));
        Shader.SetGlobalVector("_LampAxis",f);Shader.SetGlobalVector("_LampRight",right);
        if(lamp&&(snapshot-=dt)<=0){
            snapshot=Quest2?.064f:.047f;
            for(int i=0;i<width;i++){
                float k=((i+.5f)/width-.5f)/.56f;
                Vector3 aim=(f+k*right).normalized;
                if(Physics.Raycast(o,aim,out var h,39,Walls,QueryTriggerInteraction.Ignore))
                    samples[i].r=(byte)Mathf.Min(255,Mathf.RoundToInt((h.distance+.47f)*6.375f));
                else samples[i].r=255;
            }
            depth.SetPixels32(samples);depth.Apply(false,false);
        }
        if(burst>0){
            Face(ring,eye);Face(flash,eye);
            flash.localScale=Vector3.one*burst*.577f;
            ring.localScale=Vector3.one*.143f*burst;
            burst=Mathf.Max(0,burst-dt*19.711f);
        }else if(ring.gameObject.activeSelf){ring.gameObject.SetActive(false);flash.gameObject.SetActive(false);}
        Shader.SetGlobalVector("_ShotPosition",new Vector4(shot.x,shot.y,shot.z,burst*flare*.923f));
        for(int j=0;j<shells.Length;j++){
            if(shells[j].gameObject.activeSelf){
                var t=shells[j];
                if((shellTime[j]-=dt)<=0){t.gameObject.SetActive(false);continue;}
                if(shellV[j].sqrMagnitude>.00025f){
                    shellV[j]+=dt*Physics.gravity;
                    var delta=shellV[j]*dt;
                    if(Physics.Raycast(t.position,delta.normalized,out var hit,delta.magnitude+.007f,Walls)){
                        t.position=hit.point+hit.normal*.009f;shellV[j]=Vector3.Reflect(shellV[j],hit.normal)*.38f;
                        if(shellV[j].sqrMagnitude<.273f){shellV[j]=Vector3.zero;t.rotation=Quaternion.Euler(0,j*37,90);}
                    }else t.position+=delta;
                    if(t.position.y<.009f){t.position=Flat(t.position)+Y*.008f;shellV[j]=Vector3.zero;t.rotation=Quaternion.Euler(0,j*38,90);}
                    else if(shellV[j].sqrMagnitude>.02f)t.Rotate(dt*new Vector3(713,562,834),Space.Self);
                }
            }
            if(chips[j].gameObject.activeSelf){
                if((chipTime[j]-=dt)<=0){chips[j].gameObject.SetActive(false);continue;}
                chipV[j]+=Physics.gravity*dt;chips[j].position+=chipV[j]*dt;
            }
        }
        hurt=Mathf.MoveTowards(hurt,0,dt*1.38f);
        comfort=Mathf.Lerp(comfort,edge,Damp(9,dt));
        shroud.color=new Color(.001f,.005f,.007f,fade);shroud.SetFloat("_Impact",Mathf.Max(damage,hurt));shroud.SetFloat("_Edge",comfort);
        screen.gameObject.SetActive(fade>.003f||damage+hurt+comfort>.015f);
    }
}
}
