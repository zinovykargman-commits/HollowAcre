using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
public sealed class RouteGrid {
    const int W=101,H=105;
    const float Dx=.5f;
    static readonly Vector3 Y=Vector3.up;
    static readonly int[] directions={-W,W,1,-1,-W-1,-W+1,W-1,W+1};
    readonly bool[] open=new bool[W*H];
    readonly int[] came=new int[W*H],seen=new int[W*H],queue=new int[W*H];
    // The walkable cells do not change during a run. Store the legal edges
    // in traversal order, including the two corner tests for a diagonal.
    readonly ushort[] links=new ushort[W*H*8];
    readonly int[] edgeStart=new int[W*H+1];
    int stamp,first,count,destination=-1;
    static Vector3 Center(int index)=>new Vector3(index%W*Dx-25,0,index/W*Dx-24);
    public RouteGrid(){
        int total=0;
        for(int i=W;i<open.Length-W;i++){
            if(i%W==0||i%W==W-1)continue;
            var p=Center(i);
            open[i]=!Physics.CheckCapsule(p+Y*.57f,p+Y*2.036f,.478f,Walls,QueryTriggerInteraction.Ignore);
            if(open[i])total++;
        }
        int edges=0;
        for(int h=0;h<open.Length;h++){
            edgeStart[h]=edges;
            if(!open[h])continue;
            for(int j=0;j<directions.Length;j++){
                int delta=directions[j],dest=h+delta;
                if(!open[dest])continue;
                if(j>=4&&(!open[h+(delta>0?W:-W)]||!open[h+((j&1)==0?-1:1)]))continue;
                links[edges++]=(ushort)dest;
            }
        }
        edgeStart[open.Length]=edges;
        Debug.Log($"HA_GRID {total} reachable floor samples");
    }
    int Cell(Vector3 p){
        int x=Mathf.Clamp(Mathf.RoundToInt((p.x+25)*2),1,W-2),z=Mathf.Clamp(Mathf.RoundToInt((p.z+24)*2),1,H-2);
        int k=z*W+x;
        if(open[k])return k;
        int best=-1;float d=float.MaxValue;
        for(int j=-6;j<=6;j++)for(int i=-6;i<=6;i++){
            int id=(z+j)*W+x+i;
            if(id<=W||id>=open.Length-W||!open[id])continue;
            float n=(p-Center(id)).sqrMagnitude;
            if(n<d){best=id;d=n;}
        }
        return best;
    }
    public static bool Clear(Vector3 a,Vector3 b,float width){
        Vector3 delta=Flat(b-a);
        return delta.sqrMagnitude<.00015f||!Physics.CapsuleCast(a+Y*.562f,a+Y*2.01f,width,delta.normalized,delta.magnitude,Walls,QueryTriggerInteraction.Ignore);
    }
    public Vector3 Next(Vector3 a,Vector3 b,float radius=.44f){
        a=Flat(a);b=Flat(b);
        if(Clear(a,b,radius))return b;
        int goal=Cell(b),source=Cell(a);
        if(source<0||goal<0)return a;
        if(goal==source)return Center(goal);
        // Grow a reverse search only as far as needed. Repeated steps towards
        // the same goal can reuse it, but visibility is retested at every step.
        if(goal!=destination){
            destination=goal;stamp++;
            if(stamp==0){System.Array.Clear(seen,0,seen.Length);stamp=1;}
            first=0;count=1;queue[0]=goal;seen[goal]=stamp;
        }
        while(first<count&&seen[source]!=stamp){
            int h=queue[first++];
            int end=edgeStart[h+1];
            for(int j=edgeStart[h];j<end;j++){
                int dest=links[j];if(seen[dest]==stamp)continue;
                came[dest]=h;seen[dest]=stamp;queue[count++]=dest;
            }
        }
        if(seen[source]!=stamp)return Center(source);
        int i0=came[source];
        for(int j=0;j<14&&i0!=goal;j++){
            int i=came[i0];
            if(!Clear(a,Center(i),radius))break;
            i0=i;
        }
        return Center(i0);
    }
}
}
