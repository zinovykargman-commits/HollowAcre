using UnityEngine;

namespace HollowAcre {
public sealed partial class Yard {
    // One indexed textile, with smooth normals across the bends and a separate
    // straight grain direction. No object per fold or cloth simulation on Quest.
    public void Cloth(System.Func<float,float,Vector3> shape,string color,int cols,int rows,
                      float across,float length,int textile=1,bool two=true,bool reverse=false){
        int stride=cols+1;
        var points=new Vector3[(rows+1)*stride];
        for(int j=0;j<=rows;j++)for(int i=0;i<=cols;i++)
            points[j*stride+i]=shape(i/(float)cols,j/(float)rows);
        var b=Choose(points[points.Length>>1]);
        var ink=Pigment(color,.956f);
        int first=b.p.Count;
        for(int j=0;j<=rows;j++)for(int i=0;i<=cols;i++){
            int k=j*stride+i;
            Vector3 along=points[i<cols?k+1:k]-points[i>0?k-1:k];
            Vector3 fall=points[j<rows?k+stride:k]-points[j>0?k-stride:k];
            var n=Vector3.Cross(along,fall).normalized;
            if(reverse)n=-n;
            var uv=new Vector3(across*i/cols,length*j/rows,textile);
            Point(b,points[k],n,ink,uv);
            if(j==rows||i==cols)continue;
            int a=first+k,c=a+stride;
            if(!reverse||two){
                b.tri.Add(a);b.tri.Add(a+1);b.tri.Add(c+1);
                b.tri.Add(a);b.tri.Add(c+1);b.tri.Add(c);
            }
            if(reverse||two){
                b.tri.Add(a);b.tri.Add(c+1);b.tri.Add(a+1);
                b.tri.Add(a);b.tri.Add(c);b.tri.Add(c+1);
            }
        }
    }
}
}
