using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
namespace HollowAcre {

// Purely local clues. Every mark comes from a real planted ankle. A clutch can
// produce only one group of shell fragments, on the replicated hatch edge.
internal sealed class FieldEvidence {
    const int Groups=3,Chips=9,Steps=16,Width=96,Height=144,States=8;
    const int Rim=10,Face=Rim+1,Sliver=2*Face,Pieces=Groups*Chips;
    const float WetTime=17.9f,FlakeTime=32.3f;
    readonly int cap;
    struct Mark {
        public Vector3 at;
        public int shade;
        public float time;
        public bool active;
    }
    struct Shard {
        public Vector3 start,end;
        public Quaternion rest,spin;
        public float duration,radius;
    }
    readonly Mark[] marks=new Mark[Steps];
    readonly Shard[] fragments=new Shard[Groups*Chips];
    readonly float[] born={-100,-100,-100};
    readonly Mesh prints=new Mesh{name="Three-toed tracks"},shells=new Mesh{name="Broken calcite"};
    readonly MeshRenderer trails,scatter;
    readonly Vector3[] floorVerts=new Vector3[Steps*9+Pieces*4],shellVerts=new Vector3[Pieces*Sliver];
    readonly Vector3[] local=new Vector3[Pieces*Sliver],normals=new Vector3[Pieces*Sliver];
    readonly Vector2[] shades=new Vector2[Steps*9+Pieces*4];
    readonly int[] visible=new int[Steps*24+Pieces*6];
    int cursor,epoch=-1;
    float previous=-1,refresh;
    bool wet,broken,redraw,settled;
    int contact;
    // A small coverage pattern is assembled once on load.
    // Six dry stages and shell shadows share a single draw with the wet track.
    static float Field(float x,float z,float a,float b,float c,float d,float r,float q){
        float dx=c-a,dz=d-b;
        float u=Clamp01(((x-a)*dx+(z-b)*dz)/(dx*dx+dz*dz));
        float ex=x-a-u*dx,ez=z-b-u*dz;
        return Lerp(r,q,u)-Sqrt(ex*ex+ez*ez);
    }
    static uint Hash(uint a){
        a^=a>>16;a*=0x7feb352du;a^=a>>15;a*=0x846ca68bu;return a^(a>>16);
    }
    static float Unit(int n)=>(Hash((uint)n)&65535)/65535f;
    static Texture2D Trace(){
        var tex=new Texture2D(Width*4,Height*2,TextureFormat.RGBA32,true){
            name="Interrupted pad and spur marks",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,anisoLevel=2};
        var pixels=new Color32[Width*Height*States];
        for(int y=0;y<Height;y++)for(int u=0;u<Width;u++){
            float x=(u/(float)(Width-1)-.5f)*.376f;
            float z=y/(float)(Height-1)*.584f-.07f;
            int i=y*Width+u;
            float grain=Unit(i),broken=Unit(i/3+1810);
            float dx=.0033f*Sin(85*z)+.0029f*Sin(212*z+73*x);
            float dz=.0054f*Sin(x*86-z*34);
            x+=dx;z+=dz;
            float d=Field(x,z,-.009f,.014f,.011f,.166f,.026f,.047f);
            for(int j=-1;j<2;j++){
                float longToe=j==0?1:0;
                float tip=.348f+.069f*longToe-.011f*j;
                float start=.167f+.007f*j,end=.104f*j+.023f;
                float near=.031f*j+.013f,mid=.073f*j+.015f;
                float basePad=Field(x,z,near,start,mid,tip-.081f,.026f,.019f);
                float distal=Field(x,z,mid,tip-.049f,end,tip,.023f,.014f);
                float spur=Field(x,z,end+.004f*j,tip+.021f,end+.012f*j,tip+.053f,.0054f,.0017f);
                d=Max(d,Max(Max(basePad,distal),spur));
            }
            d+=.007f*(grain-.47f)+.0047f*(broken-.5f);
            float fill=Clamp01(.5f+136*d);
            float coat=(.56f+.29f*grain)*(.869f+.131f*Cos((z+x*.17f)*103));
            float rim=Clamp01(1-Abs(d+.0011f)*188)*(.49f+.51f*grain);
            float grit=grain<.057f&&d>-.018f?grain*8:0;
            for(int k=0;k<States;k++){
                float a=1-k/(float)(States-1);
                float strength=Clamp01((fill*coat+.56f*rim+grit)*a);
                int p=(y+(k/4)*Height)*Width*4+u+(k%4)*Width;
                if(k==7){
                    float xx=2*u/(float)(Width-1)-1,yy=2*y/(float)(Height-1)-1;
                    float shadow=Clamp01(1-xx*xx-yy*yy);
                    pixels[p]=new Color32(7,4,3,(byte)(shadow*shadow*204));
                }else pixels[p]=new Color32((byte)(11+rim*42),(byte)(8+rim*39),(byte)(7+rim*32),(byte)(strength*236));
            }
        }
        tex.SetPixels32(pixels);tex.Apply(true,true);return tex;
    }
    public FieldEvidence(Transform parent){
        cap=Quest2?12:Steps;
        var mud=Art.Material("Decal");mud.mainTexture=Trace();
        mud.renderQueue=2984;
        prints.MarkDynamic();shells.MarkDynamic();prints.vertices=floorVerts;prints.uv=shades;
        trails=Draw(Node("Pressed earth",parent),prints,mud);
        // Distinct concave membrane and convex shell. The first cap of each
        // clutch is deeper. Most of the remaining pieces are narrow flakes.
        var colors=new Color32[shellVerts.Length];
        var tris=new int[Pieces*Rim*6];
        for(int i=0;i<Pieces;i++){
            int k=i*Sliver;
            bool cap=i%Chips==0;
            float cup=cap?.623f:.135f+.274f*Unit(i+311);
            float stretch=cap?.84f:.48f+.36f*Unit(i+321);
            local[k]=Vector3.up*(cup+.039f);local[k+Face]=Vector3.up*(cup-.016f);
            colors[k]=Ink((i%3==0)?"96796d":"b3a18d",.483f);
            colors[k+Face]=Ink(cap?"642d27":"994d38",.348f);
            for(int j=0;j<Rim;j++){
                float phase=j*(2*PI/Rim)+.236f*Unit(i*37+j);
                float length=(.774f+.315f*Unit(i*23+j))*(j==(i+2)%Rim?.68f:1);
                var edge=new Vector3(Sin(phase)*length,.08f*Unit(i*31+j)+(1-length)*cup,Cos(phase)*length*stretch);
                int n=(i*Rim+j)*6;
                int left=k+1+j,right=k+1+(j+1)%Rim;
                local[left]=edge+Vector3.up*.055f;
                local[left+Face]=edge;
                colors[left]=Ink((i+j)%5==0?"67463d":j==3?"d4c4ab":"958572",.575f);
                colors[left+Face]=Ink((i+j)%4==0?"83534a":j==3?"d3c8b4":"b79e80",.498f);
                tris[n]=k;tris[n+1]=left;tris[n+2]=right;
                tris[n+3]=k+Face;tris[n+4]=right+Face;tris[n+5]=left+Face;
            }
            for(int j=0;j<4;j++)shades[Steps*9+i*4+j]=new Vector2((3.01f+(j%2)*.98f)/4,(1.01f+(j/2)*.98f)/2);
        }
        shells.vertices=shellVerts;shells.colors32=colors;shells.triangles=tris;
        scatter=Draw(Node("Calcite fragments",parent),shells,polish);
        trails.enabled=scatter.enabled=false;
    }
    public void Clear(){
        if(!wet&&!broken&&contact==0)return;
        for(int j=0;j<Steps;j++)marks[j].active=false;
        for(int j=0;j<Groups;j++)born[j]=-100;
        wet=broken=redraw=false;cursor=contact=0;
        trails.enabled=scatter.enabled=false;
    }
    void Session(Mission s){
        if(epoch!=s.run||s.time+.246f<previous){Clear();epoch=s.run;}
        previous=s.time;
    }
    public void Print(Mission s,Specimen a){
        Session(s);
        var ankle=a.planted;
        var forward=Quaternion.Euler(0,a.trackYaw,0)*Vector3.forward;
        float width=a.trackScale;
        var side=Vector3.Cross(Vector3.up,forward)*a.trackSide;
        var center=ankle+forward*(.222f*width);
        if(cursor>0&&(marks[(cursor-1)%cap].at-center).sqrMagnitude<.004f)return;
        int n=cursor++%cap;
        marks[n]=new Mark{at=center,time=s.time,active=true,shade=-1};
        for(int z=0;z<3;z++)for(int x=0;x<3;x++){
            Vector3 p=center+((x-1)*.188f*side+(z-1)*.292f*forward)*width;
            p.y=Specimen.SurfaceAt(p)+.0031f;
            floorVerts[n*9+x+3*z]=p;
        }
        wet=redraw=true;
    }
    public void Hatch(Mission s,int index,Creature c){
        Session(s);
        if(index<0||index>=Groups||c.age>.311f||s.time-born[index]<.574f)return;
        born[index]=s.time-c.age;
        int tag=s.run*223+47*index+19*c.eventId;
        Vector3 at=Flat(c.pos);
        at.y=Specimen.SurfaceAt(at);
        for(int j=0;j<Chips;j++){
            int i=index*Chips+j;
            int seed=tag+j*33;
            float angle=6.283185f*(j+.62f*Unit(seed))/Chips;
            var outwards=new Vector3(Sin(angle),0,Cos(angle));
            float travel=.358f+.74f*Unit(seed+1);
            Vector3 origin=at+Vector3.up*.126f;
            if(Physics.Raycast(origin,outwards,out var hit,travel+.061f,Walls,QueryTriggerInteraction.Ignore))
                travel=Max(.102f,hit.distance-.072f);
            var end=at+outwards*travel;
            bool inside=j==0||j%3==1;
            float radius=j==0?.126f:j<4?.063f+.021f*Unit(seed+7):.033f+.024f*Unit(seed+7);
            end.y=Specimen.SurfaceAt(end)+radius*(j==0?.672f:inside?.477f:.104f);
            for(int h=0;h<4;h++){
                Vector3 p=end+new Vector3((h%2)*2-1,0,(h/2)*2-1)*(radius*1.28f);
                p.y=Specimen.SurfaceAt(p)+.0029f;
                floorVerts[Steps*9+i*4+h]=p;
            }
            fragments[i]=new Shard{
                start=at+Vector3.up*(.107f+.286f*Unit(seed+3))+outwards*.088f,
                end=end,radius=radius,
                spin=Quaternion.Euler(158+182*Unit(seed+5),-150*Unit(seed+10),136),
                rest=Quaternion.Euler(13.44f*(Unit(seed+11)-.5f),Unit(seed+6)*360,(inside?180:0)+14.16f*(Unit(seed+20)-.5f)),
                duration=.297f+.215f*Unit(seed+2)
            };
        }
        settled=false;broken=redraw=true;
    }
    void PrintTick(float time,Vector3 viewer){
        int count=0;bool dirty=redraw,anything=false;Bounds limits=default;
        for(int i=0;i<cap;i++){
            ref Mark m=ref marks[i];
            if(!m.active)continue;
            float age=time-m.time;
            if(age>WetTime){m.active=false;dirty=true;continue;}
            anything=true;
            int alpha=(viewer-m.at).sqrMagnitude<232?Clamp(FloorToInt((age-6)*(States-1)/(WetTime-6)),0,6):-2;
            if(m.shade!=alpha){
                dirty=true;m.shade=alpha;
                if(alpha>=0){
                    for(int z=0;z<3;z++)for(int x=0;x<3;x++)
                        shades[i*9+3*z+x]=new Vector2((alpha%4+.018f+.482f*x)*.25f,(alpha/4+.018f+.482f*z)*.5f);
                }
            }
            if(alpha<0)continue;
            if(count==0)limits=new Bounds(m.at,Vector3.zero);else limits.Encapsulate(m.at);
            for(int z=0;z<2;z++)for(int x=0;x<2;x++){
                int k=i*9+z*3+x;
                visible[count++]=k;visible[count++]=k+3;visible[count++]=k+1;
                visible[count++]=k+3;visible[count++]=k+4;visible[count++]=k+1;
            }
        }
        wet=anything;
        int shadeMask=0;
        if(broken)for(int i=0;i<Pieces;i++){
            ref var f=ref fragments[i];
            if(born[i/Chips]<0||time-born[i/Chips]<f.duration||(viewer-f.end).sqrMagnitude>249)continue;
            int k=Steps*9+i*4;shadeMask|=1<<i;
            if(count==0)limits=new Bounds(f.end,Vector3.zero);else limits.Encapsulate(f.end);
            visible[count++]=k;visible[count++]=k+2;visible[count++]=k+1;
            visible[count++]=k+2;visible[count++]=k+3;visible[count++]=k+1;
        }
        if(contact!=shadeMask){dirty=true;contact=shadeMask;}
        if(!dirty)return;
        trails.enabled=count>0;
        if(count>0){
            prints.vertices=floorVerts;
            prints.uv=shades;
            prints.SetTriangles(visible,0,count,0,false);
            limits.Expand(.93f);prints.bounds=limits;
        }
        redraw=false;
    }
    void ShellTick(float time,Vector3 eye){
        bool active=false,air=false,near=false;
        for(int n=0;n<Groups;n++){
            float age=Max(0,time-born[n]);
            if(age>=FlakeTime){
                if(born[n]>-1)settled=false;
                born[n]=-100;continue;
            }
            if(age<.708f)air=true;
            active=true;
            if((fragments[n*Chips].start-eye).sqrMagnitude<271)near=true;
        }
        broken=active;scatter.enabled=near;
        if(!near||settled)return;
        for(int n=0;n<Groups*Chips;n++){
            ref Shard f=ref fragments[n];
            float dt=Max(0,time-born[n/Chips]);
            int k=n*Sliver;
            if(dt>=FlakeTime||f.duration<=0){
                for(int j=0;j<Sliver;j++)shellVerts[k+j]=Vector3.zero;
                continue;
            }
            float t=Clamp01(dt/f.duration),rem=Clamp01((dt-f.duration)/.17f);
            var pivot=Vector3.Lerp(f.start,f.end,t);
            pivot.y+=4.905f*f.duration*f.duration*t*(1-t)+.123f*rem*(1-rem);
            var turn=f.rest*Quaternion.Slerp(f.spin,Quaternion.identity,t*.84f+rem*.16f);
            var up=turn*Vector3.up;
            for(int j=0;j<Face;j++){
                var p=turn*local[k+j];
                shellVerts[k+j]=pivot+p*f.radius;
                shellVerts[k+j+Face]=pivot+turn*local[k+j+Face]*f.radius;
                var normal=(up+p*(n%Chips==0?.873f:.49f)).normalized;
                normals[k+j]=normal;normals[k+j+Face]=-normal;
            }
        }
        shells.vertices=shellVerts;shells.normals=normals;
        shells.RecalculateBounds();
        settled=!air;
    }
    public void Tick(Mission w,Vector3 eye,float dt){
        if(!wet&&!broken&&contact==0)return;
        if(w.phase!=Phase.Field||w.deep){Clear();return;}
        Session(w);
        refresh-=dt;
        if(broken)ShellTick(w.time,eye);
        if(redraw||refresh<=0||!settled&&broken||contact!=0&&!broken){PrintTick(w.time,eye);refresh=.129f;}
    }
}
}
