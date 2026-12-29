using UnityEngine;

namespace HollowAcre {
public sealed partial class Yard {
    // UVs follow the compressed sheaf all the way around its unequal bevels.
    // The cut ends use the same rim as the sides, including at the tied corners.
    public void Sheaf(Vector3 p,Vector3 axis,Vector3 side,Vector3[] rim,int key){
        Batch b=BrushBatch(p);
        float d=axis.magnitude;
        var right=axis.normalized;
        var up=Vector3.up;
        var center=p+up*(d*.307f);
        var tint=Pigment(key%3==0?"ded8c7":key%3==1?"e1d3bd":"d8cfba",.96f);
        void Pt(Vector3 point,Vector3 n,float u,float v){
            var uv=new Vector3(.75f+.25f*(.022f+.956f*u),.25f*(.022f+.956f*v),0);
            Point(b,point,n,tint,uv);
            int index=b.b.Count-1;
            var lamp=b.b[index];
            float shade=Mathf.Lerp(.58f,1.06f,Mathf.Clamp01((point.y-p.y)/(d*.467f)));
            b.b[index]=new Vector4(lamp.x*shade,lamp.y*shade,lamp.z*shade,lamp.w);
        }
        void Tri(int a,int c,int e){ b.tri.Add(a);b.tri.Add(c);b.tri.Add(e); }
        var widths=new float[rim.Length+1];
        for(int j=0;j<rim.Length;j++)widths[j+1]=widths[j]+(rim[(j+1)%rim.Length]-rim[j]).magnitude;
        var start=b.p.Count;
        for(int j=0;j<=rim.Length;j++){
            Vector3 q=rim[j%rim.Length];
            Vector3 prev=rim[(j+rim.Length-1)%rim.Length];
            Vector3 next=rim[(j+1)%rim.Length];
            var n=Vector3.Cross(right,(q-prev).normalized+(next-q).normalized).normalized;
            float v=widths[j]/widths[rim.Length];
            if(key%2==0)v=1-v;
            Pt(q-axis*.5f,n,0,v);
            Pt(q+axis*.5f,n,1,v);
            if(j==0)continue;
            int k=start+(j-1)*2;
            Tri(k,k+1,k+3);Tri(k,k+3,k+2);
        }
        for(int s=-1;s<=1;s+=2){
            Vector3 n=right*s;
            Vector3 shift=axis*s*.5f;
            start=b.p.Count;
            Pt(center+shift,n,.5f,.487f);
            for(int j=0;j<rim.Length;j++){
                var q=rim[j];
                float u=.5f+Vector3.Dot(q-p,side)/(d*d)*1.278f*s;
                float v=(q.y-p.y)/(.637f*d);
                Pt(q+shift,(n+(q-center).normalized*.317f).normalized,u,v);
                Tri(start,start+1+j,start+1+(j+1)%rim.Length);
            }
        }
    }
}
}
