using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
using static HollowAcre.SurgeonPose;

namespace HollowAcre {
// This is a separate, fully stereoscopic animal. Its launch remains anchored to
// the place the wearer was standing. The camera and tracking origin never move.
internal sealed class SurgeonDeath {
    const int Layer=25;
    const float Duration=2.071f;
    readonly Camera eye;
    readonly Soundscape mix;
    readonly SurgeonRig animal;
    readonly AudioSource visor;
    readonly Creature f=new Creature{gaze=new Vector3(0,1.68f,1.38f)};
    readonly Material shroud;
    readonly Lens lens;
    readonly Transform curtain;
    CameraClearFlags flags;
    Color background;
    Texture block;
    Vector4 emergency,lamp,axis,right;
    int mask,side,deaths;
    float time;
    Vector3 origin;
    Quaternion facing;
    bool cut;
    public bool Playing{get;private set;}
    public bool Closing=>Playing&&time>=1.61f;
    public SurgeonDeath(Transform parent,Camera cam,Soundscape sound){
        eye=cam;mix=sound;
        animal=new SurgeonRig(parent,0,true);
        foreach(Transform child in animal.Root.GetComponentsInChildren<Transform>(true))
            child.gameObject.layer=Layer;
        shroud=Art.Material("Shroud");shroud.renderQueue=4097;
        curtain=Solid(eye.transform,"Visor blackout",new Vector3(0,0,.109f),
            new Vector3(1.45f,1.45f,1),"ffffff",.5f,PrimitiveType.Quad,shroud);
        curtain.gameObject.layer=Layer;curtain.gameObject.SetActive(false);
        lens=new Lens(eye.transform);
        visor=Node("Steel against glass",parent).gameObject.AddComponent<AudioSource>();
        visor.playOnAwake=false;visor.spatialBlend=0;visor.dopplerLevel=0;
        visor.priority=2;visor.volume=.732f;
        visor.clip=Resources.Load<AudioClip>("Audio/surgeonVisor");
    }
    public void Begin(int run,int slot){
        Stop();
        Playing=true;time=0;
        side=((deaths++ +run+slot)&1)==0?1:-1;
        origin=eye.transform.position;facing=eye.transform.rotation;
        flags=eye.clearFlags;mask=eye.cullingMask;background=eye.backgroundColor;
        block=Shader.GetGlobalTexture("_Occluders");
        lamp=Shader.GetGlobalVector("_EyeLamp");axis=Shader.GetGlobalVector("_LampAxis");
        right=Shader.GetGlobalVector("_LampRight");emergency=Shader.GetGlobalVector("_Emergency");
        curtain.gameObject.SetActive(true);
        mix.CutIn(false);
        visor.pitch=side>0?1:.964f;visor.panStereo=.088f*side;
        if(visor.clip)visor.Play();
    }
    public bool Tick(float dt){
        if(!Playing)return false;
        time+=dt;
        if(time>=Duration){Stop();return true;}
        if(time>=.089f&&time<1.682f){
            if(!cut){
                cut=true;
                eye.clearFlags=CameraClearFlags.SolidColor;
                eye.backgroundColor=new Color(.00031f,.00054f,.0007f,1);
                eye.cullingMask=1<<Layer;
                Shader.SetGlobalTexture("_Occluders",Texture2D.whiteTexture);
                Shader.SetGlobalFloat("_LastSight",1);
            }
            Pin(dt);
        }else if(cut)Restore();
        float blink=Ease(0,.082f,time)*(1-Ease(.127f,.241f,time));
        float impact=.45f*Ease(.492f,.527f,time)*(1-Ease(.535f,.592f,time));
        float finish=Ease(1.324f,1.527f,time)*(1-Ease(1.751f,Duration,time));
        shroud.color=new Color(.001f,.002f,.002f,Max(blink,Max(impact,finish)));
        shroud.SetFloat("_Edge",.594f*Ease(.043f,.296f,time)*(1-Ease(1.69f,Duration,time)));
        return false;
    }
    static float ForwardReach(SurgeonPose p,Quaternion rotation,int direction){
        var arm=p.MakeArm(direction);
        float Depth(Vector3 point)=>-(rotation*(point-p.center)).z;
        return Max(Max(Depth(arm.tip),Depth(arm.edge)),Max(Depth(arm.hinge),Depth(arm.wrist)));
    }
    void Pin(float dt){
        float leap=Ease(.223f,.516f,time),tear=Ease(.518f,.946f,time),snap=Ease(1.128f,1.391f,time);
        float flutter=Sin(time*62.4f)*Ease(.511f,.586f,time)*(1-Ease(.812f,.951f,time));
        if(time<.219f){f.state=BehaviourState.Windup;f.age=.307f+time;}
        else {
            f.state=BehaviourState.Strike;
            f.age=.211f*leap-.136f*tear+.151f*snap;
        }
        var p=SurgeonPose.Get(f,0,false);
        animal.Tick(f,Vector3.zero,dt,time,0);
        float tilt=-8+14*leap-4*tear+4*snap;
        float yaw=side*(19-24*leap+11*tear-6*snap+.736f*flutter);
        float twist=side*(-24+37*leap-31*tear+27*snap+2*flutter);
        var q=Quaternion.Euler(tilt,180+yaw,twist);
        var lean=Quaternion.Inverse(facing)*(eye.transform.position-origin);
        var offset=new Vector3(side*(-.511f+.586f*leap-.183f*tear+.099f*snap),-.739f+.797f*leap-.092f*tear+.118f*snap,
            2.113f-1.105f*leap+.153f*tear-.266f*snap);
        // The moving blades can close across the view but cannot cross either
        // pupil, even if the wearer actually leans into the lunge.
        float reach=Max(ForwardReach(p,q,-1),ForwardReach(p,q,1));
        offset.z=Max(offset.z,lean.z+Max(reach+.289f,.96f));
        var rot=facing*q;
        animal.Root.SetPositionAndRotation(origin+facing*offset-rot*p.center,rot);
        if(time>.484f){
            var claw=p.MakeArm(side);
            var at=origin+facing*offset+rot*(claw.tip-p.center);
            lens.Show(eye.transform.InverseTransformPoint(at),side,time);
        }
        var source=origin+facing*new Vector3(-side*.149f,.123f,.043f);
        float lampPower=.086f+.355f*leap-.178f*tear+.215f*snap+.027f*flutter;
        Shader.SetGlobalVector("_EyeLamp",new Vector4(source.x,source.y,source.z,lampPower));
        Shader.SetGlobalVector("_LampAxis",(origin+facing*offset-source).normalized);
        Shader.SetGlobalVector("_LampRight",facing*Vector3.right);
        Shader.SetGlobalVector("_Emergency",new Vector4(0,.759f,0,0));
    }
    void Restore(){
        cut=false;animal.Hide();lens.Hide();
        eye.cullingMask=mask;eye.clearFlags=flags;eye.backgroundColor=background;
        Shader.SetGlobalTexture("_Occluders",block);Shader.SetGlobalFloat("_LastSight",0);
        Shader.SetGlobalVector("_EyeLamp",lamp);Shader.SetGlobalVector("_LampAxis",axis);
        Shader.SetGlobalVector("_LampRight",right);Shader.SetGlobalVector("_Emergency",emergency);
    }
    // A hairline split in the laminate starts at the projected claw tip.
    // Narrow dark and reflective slopes share one stereo draw on the visor.
    sealed class Lens {
        readonly Transform split;
        readonly Material surface;
        public Lens(Transform viewer){
            split=Node("Laminate / score",viewer);split.gameObject.layer=Layer;
            surface=Art.Material("Decal");surface.renderQueue=3621;
            var profile=new Texture2D(12,4,TextureFormat.RGBA32,false,true){
                name="Laminate / facet",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
            var colors=new Color32[48];
            var alpha=new byte[]{0,18,103,147,197,221,231,255,183,119,37,0};
            for(int y=0;y<4;y++)for(int x=0;x<12;x++){
                var gain=(byte)(alpha[x]*(.28f+y*.222f));
                colors[x+y*12]=x<5?new Color32(4,9,13,gain):new Color32(131,176,201,gain);
            }
            profile.SetPixels32(colors);profile.Apply(false,true);
            surface.mainTexture=profile;
            var points=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();
            void Scratch(float thickness,params int[] path){
                int count=path.Length/2;
                for(int i=0;i<count;i++){
                    float along=i/(count-1f);
                    int j=i*2,next=Min(count*2-2,j+2),prior=Max(0,j-2);
                    var axis=new Vector3(path[prior+1]-path[next+1],path[next]-path[prior],0).normalized;
                    var offset=axis*thickness*(1-.73f*along)*.5f;
                    var p=new Vector3(path[j],path[j+1],0)*.001f;
                    p.z=-.157f*p.sqrMagnitude;
                    int ix=points.Count;
                    points.Add(p-offset);points.Add(p+offset);
                    uv.Add(new Vector2(0,1-.749f*along));uv.Add(new Vector2(1,1-.749f*along));
                    if(i==0)continue;
                    triangles.Add(ix-2);triangles.Add(ix-1);triangles.Add(ix);
                    triangles.Add(ix);triangles.Add(ix-1);triangles.Add(ix+1);
                }
            }
            Scratch(.0051f,0,0,7,4,14,12,29,19,33,31,64,47,73,60,116,86,157,123);
            Scratch(.0027f,29,19,42,19,61,24,89,31);
            Scratch(.0024f,64,47,58,71,66,89,59,139);
            Scratch(.0047f,2,1,-13,-5,-17,-14,-41,-24,-58,-29,-103,-61,-113,-77,-164,-108);
            Scratch(.0023f,-18,-13,-40,-10,-77,-18);
            Scratch(.0038f,2,1,-2,11,-1,21,-13,39,-14,61,-38,101);
            Scratch(.0043f,1,0,5,-12,19,-29,25,-49,46,-71);
            Scratch(.0031f,14,12,17,8,27,5,26,-4,18,-8,13,-20,6,-19,3,-14,-8,-11,-13,-4,-5,2,2,4,8,1);
            var mesh=new Mesh{name="Laminated split"};
            mesh.SetVertices(points);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);
            mesh.RecalculateBounds();mesh.UploadMeshData(true);
            Draw(split,mesh,surface);Hide();
        }
        public void Hide(){split.gameObject.SetActive(false);}
        public void Show(Vector3 contact,int hand,float t){
            if(!split.gameObject.activeSelf){
                if(contact.z<.107f)return;
                float ratio=.461f/contact.z;
                split.localPosition=new Vector3(contact.x*ratio,contact.y*ratio,.461f);
                split.localRotation=Quaternion.Euler(0,0,hand*13.7f);
                split.gameObject.SetActive(true);
            }
            float pop=Ease(.484f,.512f,t)*(1-Ease(.542f,.731f,t));
            float bend=Ease(1.274f,1.371f,t);
            float size=.716f*Ease(.481f,.538f,t)+.359f*bend;
            split.localScale=new Vector3(size*hand,size,1);
            surface.color=new Color(.709f,.805f,.882f,(.171f+.413f*pop+.397f*bend)*(1-Ease(1.411f,1.562f,t)));
        }
    }
    public void Stop(){
        if(!Playing)return;
        Playing=false;visor.Stop();mix.CutOut();if(cut)Restore();
        curtain.gameObject.SetActive(false);
    }
}
}
