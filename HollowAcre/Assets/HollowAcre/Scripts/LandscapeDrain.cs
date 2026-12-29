using UnityEngine;

namespace HollowAcre {
public sealed partial class Yard {
    // Each stretch of thrown earth has one continuous perimeter and texture
    // projection, with broad shoulder normals and a concave, water-cut toe.
    internal void HeapedEarth(Vector3[] knots,int side,int n){
        const int width=9;
        var X=Vector3.right;var Y=Vector3.up;
        int steps=n*2;
        var grid=new Vector3[(steps+1)*width];
        Vector3 Knot(int i,int v)=>knots[4*Mathf.Clamp(i,0,n)+v];
        Vector3 Row(int i,int v){
            int k=i>>1;
            var a=Knot(k,v);
            if((i&1)==0)return a;
            // Round the change of slope without letting the bank fold back
            // on itself at a short, highly eroded section.
            var b=Knot(k+1,v);
            var skew=a+b-Knot(k-1,v)-Knot(k+2,v);
            return (a+b)*.5f+new Vector3(skew.x*.037f,skew.y*.051f,0);
        }
        for(int j=0;j<=steps;j++){
            int i=j*width;
            var a=Row(j,0);var b=Row(j,1);var c=Row(j,2);var d=Row(j,3);
            var s=X*side;
            float top=Mathf.Max(.004f,b.y-a.y);
            float kink=Mathf.Sin(3.413f*a.z+side*.413f);
            grid[i]=a-s*.081f-Y*.041f;
            grid[i+1]=Vector3.Lerp(a,b,.27f)-Y*(.174f*top)+s*(kink*.024f);
            grid[i+2]=Vector3.Lerp(a,b,.593f)-Y*(.106f*top)+s*(.034f*kink-.037f);
            grid[i+3]=Vector3.Lerp(a,b,.814f)+Y*.012f-s*.021f;
            grid[i+4]=b+s*.043f+Y*(.016f*kink);
            grid[i+5]=c-s*.023f+Y*(.053f*top);
            grid[i+6]=Vector3.Lerp(c,d,.254f)+Y*(.047f*top);
            grid[i+7]=Vector3.Lerp(c,d,.642f)-Y*(.094f*top);
            grid[i+8]=d-Y*.046f;
        }
        // Trampled stems collect below the cut at the ends, where the
        // drainage boards have fallen out. Thin roots hang from the peat.
        for(int j=1;j<steps;j++){
            bool end=j<=3||j+3>=steps;
            if(!end&&j%3!=0)continue;
            var root=grid[j*width+(end?4:3)];
            var crown=grid[j*width+4];
            var toe=grid[j*width+1];
            float angle=j*3.947f+root.z*1.127f;
            float curl=.5f+.5f*Mathf.Sin(angle);
            var toward=Vector3.left*side;
            var rise=(Y+.191f*toward)*(.19f+curl*.219f);
            var along=Vector3.back*(side*(.483f+.134f*curl));
            var normal=(toward+Y*.472f).normalized;
            if(end&&crown.y>.071f){
                Brush(Leaf.Bend,root+rise*.271f,along,rise,"aba778",.207f,.049f,normal,.342f);
                Brush(Leaf.Rush,root+rise*.174f+Vector3.forward*.096f,along*.922f,
                    rise*.711f+toward*.084f,"978865",.173f,.036f,normal,.385f);
            }
            var sprig=Vector3.Lerp(toe,root,.441f)+toward*.061f;
            if(root.y>.177f)Brush(j%2==0?Leaf.Bend:Leaf.Vine,sprig,along*.836f,(root-toe)*.926f,
                j%2==0?"817549":"696543",.064f,.039f,normal,.612f);
        }
        var batch=Choose(grid[n*width+4]);
        int first=batch.p.Count;
        for(int j=0;j<=steps;j++)for(int k=0;k<width;k++){
            int i=j*width+k;
            var along=grid[i+(j==steps?0:width)]-grid[i-(j==0?0:width)];
            var across=grid[i+(k==width-1?0:1)]-grid[i-(k==0?0:1)];
            var pos=grid[i];
            var up=(Vector3.Cross(along,across).normalized*side+Y*.134f).normalized;
            float l=.849f+.241f*Mathf.PerlinNoise(1.47f*pos.x,31.519f+pos.z*1.076f);
            float clay=Mathf.Clamp01(.887f-2.217f*pos.y);
            float life=Mathf.Clamp01((up.y-.36f)*1.677f)*Mathf.Clamp01(pos.y*4.156f);
            var loam=new Color32((byte)((139-7*life+7*clay)*l),(byte)((117+11*life+7*clay)*l),
                (byte)((82+9*life+18*clay)*l),226);
            // Arc-length contribution keeps the steep middle from stretching
            // into vertical streaks. No change of projection from row to row.
            float x=(pos.x+side*(k<5?pos.y+.14f:2*grid[j*width+4].y+.14f-pos.y)*.481f);
            var uv=new Vector3((x+.008f*pos.z)*.447f,(-pos.z+.008f*pos.x)*.447f,5);
            Point(batch,pos,up,loam,uv);
            if(k==width-1||j==steps)continue;
            int p=first+i,q=p+width;
            if(side>0){
                batch.tri.Add(p);batch.tri.Add(q);batch.tri.Add(q+1);
                batch.tri.Add(p);batch.tri.Add(q+1);batch.tri.Add(p+1);
            }else{
                batch.tri.Add(p);batch.tri.Add(q+1);batch.tri.Add(q);
                batch.tri.Add(p);batch.tri.Add(p+1);batch.tri.Add(q+1);
            }
        }
    }
}
}
