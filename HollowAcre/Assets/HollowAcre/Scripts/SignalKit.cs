using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;
using static UnityEngine.Mathf;

namespace HollowAcre {
public sealed partial class Soundscape {
    internal AudioClip Clip(string name)=>sounds.TryGetValue(name,out var clip)?clip:null;
}
sealed class FieldShadows {
    // Cast 48 azimuths once on landing and follow moving hands at 12 Hz.
    // Two nearest lights share a single range texture in both eyes.
    const int Count=48;
    Texture2D atlas;
    readonly Color32[] scan=new Color32[Count*2];
    readonly Vector3[] castFrom={Vector3.up*50,Vector3.up*50};
    readonly float[] nextCast={-10,-10};
    static readonly int Shadow=Shader.PropertyToID("_FuseShadow");
    static readonly int[] lamps={Shader.PropertyToID("_FuseA"),Shader.PropertyToID("_FuseB")};
    public void Clear(){
        Shader.SetGlobalVector(lamps[0],Vector4.zero);Shader.SetGlobalVector(lamps[1],Vector4.zero);
        castFrom[0]=castFrom[1]=Vector3.up*50;
    }
    bool Place(int row,FuseView s,float clock){
        if(s==null){Shader.SetGlobalVector(lamps[row],Vector4.zero);return false;}
        var p=s.point+Vector3.up*.142f;
        Shader.SetGlobalVector(lamps[row],new Vector4(p.x,p.y,p.z,s.power));
        float dist=(castFrom[row]-p).sqrMagnitude;
        if(dist<.003f&&nextCast[row]+.75f>clock||dist<1f&&clock<nextCast[row])return false;
        castFrom[row]=p;nextCast[row]=clock+.081f;
        for(int i=0;i<Count;i++){
            float a=(i+.5f)*(4f/Count);
            float x=1-Abs(1-Min(a,4-a));
            Vector3 d=new Vector3((a<2?-1:1)*x,0,(a<1||a>3?-1:1)*(1-x));
            bool hit=Physics.Raycast(p,d.normalized,out var h,8,Walls,QueryTriggerInteraction.Ignore);
            byte g=hit?(byte)Clamp(RoundToInt(h.distance*255/8),0,255):(byte)255;
            scan[row*Count+i]=new Color32(g,g,g,255);
        }
        return true;
    }
    public void Tick(FuseView[] sticks,Vector3 eye,float clock){
        FuseView a=null,b=null;
        float best=400,second=400;
        for(int i=0;i<4;i++){
            var f=sticks[i];if(f==null||f.power<=.002f)continue;
            float d=(f.point-eye).sqrMagnitude;
            if(d<best){second=best;b=a;best=d;a=f;}else if(d<second){second=d;b=f;}
        }
        bool dirty=Place(0,a,clock)|Place(1,b,clock);
        if(!dirty)return;
        if(!atlas)atlas=new Texture2D(Count,2,TextureFormat.RGBA32,false,true){name="Flare horizon",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Repeat};
        atlas.SetPixels32(scan);atlas.Apply(false,false);Shader.SetGlobalTexture(Shadow,atlas);
    }
}
public partial class Operation {
    readonly FuseView[] sticks=new FuseView[4];
    readonly FieldShadows shadows=new FieldShadows();
    readonly Transform[] markers=new Transform[4];
    readonly TextMesh[] markLabel=new TextMesh[4];
    readonly float[] markerStamp={-100,-100,-100,-100},splashStamp={-80,-80,-80,-80};
    readonly int[] confirmations=new int[4];
    partial void NoteTransition();
    partial void NoteVisual(float dt);
    void HideSignalKit(){
        shadows.Clear();
        for(int i=0;i<4;i++){
            sticks[i]?.Hide();
            if(markers[i])markers[i].gameObject.SetActive(false);
            markerStamp[i]=-100;splashStamp[i]=-80;confirmations[i]=0;
        }
    }
    void ShowMark(int i,Vector3 eye){
        var m=world.marks[i];
        if(!m.Visible(world.time)||!world.Here(i)){
            if(markers[i]&&markers[i].gameObject.activeSelf)markers[i].gameObject.SetActive(false);
            return;
        }
        if(!markers[i]){
            var obj=markers[i]=Node("Squad sighting",hostRoot);
            markLabel[i]=Label(obj,"",Vector3.up*.039f,.0226f,Amber,true);
            for(int n=-1;n<=1;n+=2){
                var tip=Solid(obj,"Bracket",new Vector3(.012f*n,0,0),new Vector3(.026f,.0048f,.003f),"f5ad5a",1.15f);
                tip.localRotation=Quaternion.Euler(0,0,31*n);
            }
        }
        var marker=markers[i];
        if(markerStamp[i]!=m.start||confirmations[i]!=m.seen){
            var call=m.type==1?"CONTACT":"HERE";
            bool got=Mission.Bits(m.seen)>1;
            if(markerStamp[i]==m.start&&i==Slot&&got){sound.UI("snap",.206f,1.37f);pilot.r.Pulse(.17f);}
            else if(i!=Slot&&world.time-m.start<.54f)sound.Play("latch",m.point,.39f,1.29f,32);
            Change(markLabel[i],"0"+(i+1)+"  "+(got?"COPY":call));
            markLabel[i].color=Hex(got?Mint:m.type==1?Red:Amber);
            markerStamp[i]=m.start;confirmations[i]=m.seen;
        }
        float dist=Vector3.Distance(eye,m.point);
        bool show=dist>.92f&&dist<34&&!Physics.Linecast(eye,m.point,Walls,QueryTriggerInteraction.Ignore);
        if(marker.gameObject.activeSelf!=show)marker.gameObject.SetActive(show);
        if(show){
            float scale=Clamp(dist*.572f,.73f,7.88f);
            marker.position=m.point+Vector3.up*(.037f*scale)+(eye-m.point).normalized*.042f;
            marker.localScale=Vector3.one*scale*(.58f+.42f*InverseLerp(7.5f,7,world.time-m.start));
            Face(marker,eye);
        }
    }
    void GearVisual(float dt){
        NoteVisual(dt);
        if(world.phase!=Phase.Field)return;
        var eye=pilot.p.head;
        for(int j=0;j<4;j++){
            var f=world.signals[j];
            ShowMark(j,eye);
            bool mine=j==Slot;
            var wearer=mine?body:peers[j]?.body;
            bool near=mine||wearer!=null&&wearer.root.gameObject.activeInHierarchy&&(team[j].head-eye).sqrMagnitude<34;
            if(f.mode==5||f.mode==0&&(!near||!world.Here(j))||f.Held&&!world.Here(j)){
                if(sticks[j]!=null&&sticks[j].root.gameObject.activeSelf)sticks[j].Hide();
                continue;
            }
            var view=sticks[j]??(sticks[j]=new FuseView(hostRoot,sound.Clip("fuseBurn")));
            bool predict=mine&&!Leader&&clock<predictionUntil;
            int hand=predict?flareHand:f.Held?f.mode-1:-1;
            bool holster=hand<0&&f.mode==0;
            bool burn=f.Live(world.time);
            var turn=wearer==null?Quaternion.identity:Quaternion.Euler(29,wearer.chestYaw,4);
            Vector3 pocket=wearer==null?Vector3.zero:SignalStick.Pocket(wearer);
            Vector3 p=holster?pocket:f.at;Quaternion q=holster?turn:f.turn;
            if(hand>=0)SignalStick.PalmPose(team[j],hand,out p,out q);
            if(f.mode==3&&!Leader&&view.root.gameObject.activeSelf&&((view.root.position-p).sqrMagnitude<1.44f)){
                p=Vector3.Lerp(view.root.position,p,Damp(23,dt));q=Quaternion.Slerp(view.root.rotation,q,Damp(23,dt));
            }
            float floor=Yard.Grade(p.x,p.z);
            if(world.deep&&drain!=null)floor=Max(floor,drain.SurfaceAt(p));
            if(f.mode==4){
                if(world.deep&&p.y<floor+.021f){
                    p.y=floor+.022f+.004f*Sin(5.14f*clock+j);
                    q=Quaternion.AngleAxis(4*Sin(clock*3.64f),q*Vector3.right)*q;
                }
                if(splashStamp[j]!=f.landed){
                    splashStamp[j]=f.landed;
                    if(world.time-f.landed<.52f){
                        bool wet=world.deep&&drain!=null&&drain.DepthAt(p)>.012f;
                        if(wet)drain.Wake(p,.83f);
                        sound.Play(wet?"surgeonSplash":"knock",p,.552f,wet?1.37f:.921f,12);
                    }
                }
            }
            view.DrawStick(eye,pocket,turn,holster||hand>=0&&near,p,q,burn,world.time-f.lit,f.Fuel(world.time),floor,world.deep||Plan.Building(p)>0);
        }
        shadows.Tick(sticks,eye,clock);
        if(!string.IsNullOrEmpty(kitHint)&&focus<0)help=kitHint;
        if(pilot.tips&&focus<0&&world.signals[Slot].mode==0&&string.IsNullOrEmpty(help)&&
           (world.time>11.41f&&world.time<15.19f||(pilot.p.headRot*Vector3.forward).y<-.71f&&world.time<10))
            help="LEFT HIP    /    GRIP FLARE";
    }
}
}
