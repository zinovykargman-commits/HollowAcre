using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
using System.Collections.Generic;

namespace HollowAcre {
public sealed partial class Yard {
    // Build the folded leaves in the authoring pass. Runtime rigging takes
    // over this same renderer after the static lighting and probe passes.
    internal string FoldedLeaves(Vector3 rail,Vector3 u,int wall,string bare){
        int oldRoom=roomPass,oldUnit=fixture;
        Subgroup(110);
        int id=RoomCell();
        for(int i=0;i<5;i++){
            Vector3 strip=rail-u*(.087f+i*.063f);
            Box(strip+Vector3.up*1.555f,new Vector3(.043f,2.967f,.132f),"5d5849",wall);
            for(int k=0;k<3;k++)Box(strip+Vector3.up*(.229f+k*1.29f),new Vector3(.07f,.062f,.174f),bare,wall);
        }
        roomPass=oldRoom;fixture=oldUnit;
        return "Block "+id;
    }
    internal Yard MechanicalFrame(out Batch assembly){
        var frame=new Yard("03 / Freight gate"){singleBatch=true};
        frame.lamps.AddRange(lamps);
        assembly=frame.Choose(Vector3.zero);
        return frame;
    }
    internal void RaisedHead(Vector3 p,float r,string colour,int layer){
        // Only the outside face is exposed. The back of the head bears on the
        // link. Avoid a second cap on several dozen small overlapping rivets.
        Tube(p+Vector3.forward*.018f,p-Vector3.forward*.005f,r,r*.966f,colour,layer,6,capped:false);
        var mesh=Choose(p);
        int start=mesh.p.Count;
        var ink=Pigment(colour,.51f);
        for(int j=0;j<6;j++){
            float a=-j*PI/3;
            var edge=new Vector3(Cos(a),Sin(a),0)*(r*.966f);
            Point(mesh,p-Vector3.forward*.005f+edge,Vector3.back,ink,new Vector3(edge.x,edge.y,layer));
            if(j<2)continue;
            mesh.tri.Add(start);mesh.tri.Add(start+j-1);mesh.tri.Add(start+j);
        }
    }
    internal void DressIron(Batch b,int start,int end,float xShift,bool horizontal,int salt){
        // Sample one strip of the worn paint sheet per piece. UVs stay on
        // the steel as it folds. The channels between sheets are excluded.
        float u=((3+salt*5)%14+.5f)/14f;
        float v=Repeat(salt*.57193f,.996f);
        float origin=b.p[start].x;
        for(int i=start;i<end;i++){
            var p=b.p[i];
            float a=horizontal?(p.y-1.282f)*.115f:(p.x-origin)*.237f;
            float h=horizontal?p.x*.986f:p.y*.58f;
            b.uv[i]=new Vector3(u+Clamp(a+.079f*(p.z+18.77f),-.029f,.029f),v+h,3);
            Color c=b.c[i];
            c.r*=1.206f;c.g*=1.276f;c.b*=1.376f;
            b.c[i]=c;
            // Sample the working span. Both leaves see the lamp above the
            // centreline once the gate has cleared its folded pockets.
            if(xShift!=0)b.b[i]=Bake(p+Vector3.right*xShift,b.n[i]);
        }
    }
}

public sealed partial class LowWater {
    // One dynamic mesh, with fixed-length steel links and four sliding joints
    // on every upright. Only the two seconds of travel touch vertex data.
    const float gateZ=cageCenter+cageDepth*.5f-.083f;
    const float foldStep=.063f,foldRise=1.219f,fixedJamb=2.439f,leadSeat=.054f;
    const float linkSquared=foldStep*foldStep+foldRise*foldRise;
    const float throwDistance=.118f;
    readonly struct Motion {
        public readonly int from,until,arm;
        public readonly Vector3 centre;
        public readonly float guides,slide,bolt;
        public Motion(int a,int b,float move,float ySlot,float catchPin,int spin,Vector3 pivot){
            from=a;until=b;guides=move;slide=ySlot;bolt=catchPin;arm=spin;centre=pivot;
        }
    }
    string shutterKey;
    readonly List<Motion> steelwork=new List<Motion>(112);
    Mesh shutter;
    Vector3[] folded,foldNormals,extended,metalNormals;
    float lastClosure=-1;

    void AssembleLift(){
        var holder=root.Find(shutterKey);
        if(!holder){Debug.LogError("Missing freight grille");return;}
        var part=yard.MechanicalFrame(out var batch);
        var track=P(0,0,gateZ);
        // The return is exposed above the upper rollers. Both floor channels
        // sit within the steel threshold and add no collision step.
        part.Box(track+Y*3.014f,P(4.976f,.093f,.158f),"48483e",Wall);
        part.Box(track+Y*3.044f-Z*.091f,P(4.964f,.076f,.037f),"9b8050",Wall);
        part.Box(track+Y*2.978f+Z*.091f,P(4.966f,.043f,.038f),Ferro,Wall);
        part.Box(track+Y*.049f,P(4.99f,.012f,.169f),"383b35",Wall);
        for(int i=-1;i<=1;i+=2)part.Box(track+Y*.056f+Z*(i*.064f),P(4.99f,.014f,.023f),"968865",Wall);
        int first=batch.p.Count;
        void Section(float stations,float ySlot=0,float pin=0,int swivel=0,Vector3 centre=default){
            int last=batch.p.Count;
            part.DressIron(batch,first,last,stations*.404f,pin>0,steelwork.Count);
            steelwork.Add(new Motion(first,last,stations,ySlot,pin,swivel,centre));
            first=last;
        }
        void Cap(Vector3 p,float r,string metal){
            part.RaisedHead(p,r,metal,Wall);
        }
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<5;i++){
                float row=-s*i;
                bool lead=i==4;
                Vector3 p=track+X*(s*(fixedJamb-i*foldStep));
                var centre=p+Y*1.519f;
                part.Box(centre,P(lead?.055f:.042f,2.902f,.104f),lead?"857453":"575b50",Wall,false,.813f,.544f);
                part.Box(centre+Z*.059f,P(.017f,2.863f,.017f),"7e806e",Wall);
                part.Box(p+Y*.079f,P(.06f,.046f,.125f),"3d4037",Wall);
                part.Box(p+Y*2.936f,P(.052f,.105f,.119f),Ferro,Wall);
                var roller=p+Y*2.977f;
                part.Tube(roller-Z*.092f,roller-Z*.049f,.028f,.029f,Bare,Wall,8);
                Cap(roller-Z*.091f,.012f,Midnight);
                for(int j=0;j<3;j++){
                    var b=p+Y*(.262f+j*1.257f)-Z*.051f;
                    float height=j==1?.328f:.173f;
                    part.Box(b,P(.057f,height,.024f),"928365",Wall);
                    part.Box(b-Z*.014f,P(.019f,height-.027f,.006f),Midnight,Wall);
                }
                Section(row);
                for(int tier=0;tier<2;tier++){
                    var bottom=p+Y*(.229f+tier*1.361f);
                    for(int end=0;end<2;end++){
                        var shoe=bottom+Y*(foldRise*end)-Z*.102f;
                        // Twin pins share a slotted cheek plate at the waist.
                        part.Tube(shoe+Z*.039f,shoe,.024f,.025f,i==4?"ad8651":Bare,Wall,Quest2?5:6,capped:false);
                        Cap(shoe-Z*.012f,.014f,"484438");
                        Section(row,end-.5f);
                    }
                    if(i==4)continue;
                    Vector3 mid=bottom+P(-s*foldStep*.5f,foldRise*.5f,0);
                    for(int cross=0;cross<2;cross++){
                        int direction=cross==0?-s:s;
                        var bar=mid-Z*(cross==0?.076f:.094f);
                        var q=Quaternion.AngleAxis(-direction*Atan2(foldStep,foldRise)*Rad2Deg,Z);
                        part.BoxQ(bar,P(.038f,Sqrt(linkSquared)+.035f,.014f),q,cross==0?"6a6c60":"9a815b",Wall,false,.659f,.48f);
                        Section(row-.5f*s,0,0,direction,bar);
                    }
                    Cap(mid-Z*.109f,.027f,Bare);
                    Cap(mid-Z*.121f,.014f,"4f493b");
                    Section(row-.5f*s);
                }
                if(!lead)continue;
                // Leading edges carry a mating lip, a rubber stop and a short
                // recessed handhold. The left jaw houses the sliding deadbolt.
                var nose=centre-X*(s*.032f);
                part.Box(nose,P(.033f,2.901f,.139f),"947244",Wall);
                part.Box(nose-X*(s*.017f),P(.0095f,2.901f,.124f),"282c2a",Wall);
                for(int k=0;k<2;k++){
                    var wear=p+Y*(.422f+k*1.95f)-Z*.062f;
                    part.Box(wear,P(.058f,.404f,.015f),"bc8d49",Wall);
                    for(int j=-1;j<2;j++)part.Box(wear+Y*(j*.111f)-Z*.011f,P(.055f,.053f,.011f),"403d30",Wall);
                }
                var grip=p+P(-s*.022f,.939f,-.113f);
                for(int k=-1;k<=1;k+=2){
                    var b=grip+Y*(k*.122f);
                    part.Tube(b+Z*.057f,b-Z*.016f,.023f,.02f,"89744b",Wall,7);
                }
                part.Tube(grip-Y*.122f,grip+Y*.122f,.015f,.015f,"a37941",Wall,8,capped:false);
                part.Tube(grip-Y*.076f,grip+Y*.076f,.018f,.018f,"5c503c",Wall,8);
                var keeper=p+Y*1.282f-Z*.136f;
                part.Box(keeper+Z*.053f,P(.064f,.221f,.082f),"454b43",Wall);
                part.Tube(keeper-X*.025f,keeper+X*.025f,.048f,.048f,"967949",Wall,8);
                for(int j=-1;j<=1;j+=2)Cap(keeper+Y*(j*.078f)-Z*.002f,.014f,Bare);
                Section(row);
                if(s<0){
                    // The guard guides a 118 mm throw. In the released state
                    // the nose ends just short of the rubber seal.
                    var start=keeper-X*.196f;
                    var tip=keeper+X*.046f;
                    part.Tube(start,tip,.027f,.027f,"ab9d81",Wall,9,capped:false);
                    part.Tube(tip,tip+X*.006f,.027f,.021f,"ac9669",Wall,9);
                    part.Tube(start-X*.009f,start+X*.021f,.036f,.036f,"775431",Wall,8);
                    var post=start+X*.033f;
                    part.Tube(post,post-Y*.087f-Z*.027f,.018f,.016f,"bd8a46",Wall,7);
                    part.Tube(post-Y*.072f-Z*.022f,post-Y*.118f-Z*.035f,.025f,.027f,"743a29",Wall,8);
                    Section(row,0,throwDistance);
                }
            }
        }
        // The shell's static bake and cubemaps were made with the leaves
        // folded. From here on their own buffer rides in the same renderer.
        folded=batch.p.ToArray();foldNormals=batch.n.ToArray();
        extended=(Vector3[])folded.Clone();metalNormals=(Vector3[])foldNormals.Clone();
        shutter=new Mesh{name="Lift / riveted lattice"};
        shutter.MarkDynamic();
        shutter.vertices=extended;shutter.normals=metalNormals;
        shutter.SetColors(batch.c);shutter.SetUVs(0,batch.uv);shutter.SetUVs(1,batch.b);shutter.SetTriangles(batch.tri,0);
        shutter.bounds=new Bounds(track+Y*1.54f,P(5.23f,3.16f,.486f));
        var filter=holder.GetComponent<MeshFilter>();
        var spare=filter.sharedMesh;
        yard.triangles+=batch.tri.Count/3-(int)spare.GetIndexCount(0)/3;
        filter.sharedMesh=shutter;
        holder.GetComponent<MeshRenderer>().sharedMaterial=Art.world;
        Object.Destroy(spare);
        Object.Destroy(part.root.gameObject);
        lastClosure=0;
    }
    // Travel is linear between a short acceleration ramp and the brake.
    // Reserving the final fraction for the bolt keeps the two halves apart
    // until both have come to rest. Reversing progress unbolts first.
    static float GrilleTravel(float phase){
        const float ramp=.159f;
        float t=Clamp01(phase/.86f);
        if(t<ramp)return t*t/(2*ramp*(1-ramp));
        if(t>1-ramp)return 1-(1-t)*(1-t)/(2*ramp*(1-ramp));
        return (t-.5f*ramp)/(1-ramp);
    }
    // The pack and shot tests share the actual clear width, including the
    // travel ramps, rubber stops and the interval reserved for the bolt.
    public static float GateHalfWidth(float progress){
        return (fixedJamb-4*foldStep-leadSeat)*(1-GrilleTravel(progress));
    }
    public void LiftClosure(float progress){
        float phase=Clamp01(progress);
        if(phase==lastClosure||!shutter)return;
        lastClosure=phase;
        float spacing=Lerp(foldStep,(fixedJamb-leadSeat)*.25f,GrilleTravel(phase));
        float slide=SmoothStep(0,1,InverseLerp(.89f,.986f,phase));
        float rise=Sqrt(linkSquared-spacing*spacing);
        float c=(foldStep*spacing+foldRise*rise)/linkSquared;
        float sine=(foldStep*rise-foldRise*spacing)/linkSquared;
        for(int k=0;k<steelwork.Count;k++){
            var m=steelwork[k];
            Vector3 shift=P((spacing-foldStep)*m.guides+m.bolt*slide,(rise-foldRise)*m.slide,0);
            if(m.arm==0){
                for(int i=m.from;i<m.until;i++)extended[i]=folded[i]+shift;
            }else{
                float sn=sine*m.arm;
                var o=m.centre;
                var q=o+shift;
                for(int i=m.from;i<m.until;i++){
                    var p=folded[i]-o;
                    extended[i]=P(q.x+c*p.x-sn*p.y,q.y+sn*p.x+c*p.y,folded[i].z);
                    var n=foldNormals[i];
                    metalNormals[i]=P(c*n.x-sn*n.y,sn*n.x+c*n.y,n.z);
                }
            }
        }
        var flags=UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds;
        shutter.SetVertices(extended,0,extended.Length,flags);
        shutter.SetNormals(metalNormals,0,metalNormals.Length,flags);
    }
}
}
