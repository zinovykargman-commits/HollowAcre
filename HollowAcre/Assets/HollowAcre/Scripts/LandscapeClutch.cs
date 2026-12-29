using UnityEngine;

namespace HollowAcre {
public sealed partial class Yard {
    // Four seams in the tangled bedding let the compressed straw run around
    // the form without a star-shaped texture pinch. The six deep sockets and
    // the high lip sit below the live eggs, which remain independent objects.
    public void Bedding(Vector3 center,int kind){
        var b=BrushBatch(center);
        var x=Vector3.right;
        var z=Vector3.forward;
        float seed=kind*4.196f+1.029f;
        float[] radius={.006f,.333f,.498f,.652f,.746f,.828f,.924f,1.094f};
        float[] height={.264f,.267f,.27f,.363f,.335f,.239f,.087f,.001f};
        float[] shade={.47f,.53f,.668f,.945f,1.015f,.871f,.687f,.402f};
        int n=radius.Length;
        float tau=Mathf.PI*2;
        Vector3 Spoke(float a)=>x*Mathf.Sin(a)+z*Mathf.Cos(a);
        Vector3 Joint(float a,int j){
            float torn=.046f*Mathf.Sin(a*3+seed)+.036f*Mathf.Cos(a*5-seed)+.028f*Mathf.Sin(a*11+seed+j*.821f);
            float width=radius[j]+torn*(j<3?.22f:j==7?1.512f:.884f);
            if(j==0)width=.006f;
            float h=height[j];
            if(j>1&&j<7)h+=.026f*Mathf.Sin(6*a-1.512f)+.034f*Mathf.Cos(3*a+seed)+.023f*Mathf.Sin(a*13+j*.891f);
            return center+Spoke(a)*width+up*h;
        }
        Vector3 At(float a,float level){
            int k=Mathf.Clamp((int)level,0,n-2);
            return Vector3.Lerp(Joint(a,k),Joint(a,k+1),level-k);
        }
        var ink=Pigment(kind==0?"b59a86":kind==1?"c6ab8d":"dbba91",.938f);
        int steps=Art.Quest2?6:8;
        for(int patch=0;patch<4;patch++){
            int start=b.p.Count;
            for(int i=0;i<=steps;i++){
                float t=i/(float)steps;
                float a=(patch+t)*tau*.25f;
                for(int j=0;j<n;j++){
                    var joint=Joint(a,j);
                    var normal=Vector3.Cross(Joint(a,j==n-1?j:j+1)-Joint(a,j==0?j:j-1),
                        Joint(a+.051f,j)-Joint(a-.051f,j)).normalized;
                    if(j<=1)normal=up;
                    var uv=new Vector3(.75f+.25f*(.022f+.956f*t),.25f*(.022f+.956f*j/(n-1)),0);
                    Point(b,joint,normal,ink,uv);
                    int p=b.b.Count-1;
                    var l=b.b[p];
                    float f=shade[j]*(.946f+.086f*Mathf.Cos(a*13+seed));
                    b.b[p]=new Vector4(l.x*f,l.y*f,l.z*f,l.w);
                    if(i*j==0)continue;
                    int e=start+i*n+j;
                    b.tri.Add(e-n-1);b.tri.Add(e-n);b.tri.Add(e);
                    b.tri.Add(e-n-1);b.tri.Add(e);b.tri.Add(e-1);
                }
            }
        }
        ShadePatch(center,1.219f,1.155f,.89f);
        var rand=new System.Random(304123+kind*1431);
        float V(float a,float d)=>Mathf.Lerp(a,d,(float)rand.NextDouble());
        // Long bent twigs hold the strands in the raised rim. Bury the tips.
        string[] fibers={"82613f","74523a","664940","92704b","b39565","8a7553","5d3d2b"};
        int count=Art.Quest2?10:15;
        for(int i=0;i<count;i++){
            float a=i*2.402f+seed;
            float level=V(2.62f,5.87f);
            var normal=(up+Spoke(a)*Mathf.Clamp(level-3,-.53f,2.18f)).normalized;
            var rise=normal*V(.017f,.032f);
            var start=At(a-.231f,level-.37f);
            var bend=At(a,level)+rise;
            var end=At(a+.262f,level+.28f);
            float r=V(.0068f,.0164f);
            Hose(new[]{start-rise*.328f,bend,end+rise*.359f},r,fibers[(i+kind)%7],4,2,.688f,.614f);
            if(i%3==0)Blade(bend-normal*.005f,bend+normal*.016f,end+Spoke(a)*.082f+up*.035f,"96754f",true,normal);
        }
        count=Art.Quest2?54:93;
        for(int k=0;k<count;k++){
            float a=k*2.409f+seed;
            float level=V(2.09f,6.918f);
            var v=Spoke(a);
            var along=Vector3.Cross(up,v);
            var outward=(up+v*Mathf.Clamp(level-3.281f,-.702f,2.084f)).normalized;
            var cross=Vector3.Cross(along,outward);
            var p=At(a,level)+outward*V(-.006f,.024f);
            var end=p+along*V(.085f,.306f)+outward*V(-.029f,.046f)+cross*V(-.072f,.051f);
            string c=fibers[k%7];
            var w=cross*V(.0027f,.008f);
            Blade(p-w,p+w,end,c,true,outward);
            if(k%6==0)Blade(p+w,p+along*.019f,p+up*V(.073f,.149f)+v*.061f,"9f8253",true,outward);
        }
        // The bedding is made from what was to hand in this building. Litter
        // accumulates in clumps, including feathers in the laying house.
        for(int k=0;k<12;k++){
            float a=k*2.4f+seed;
            var v=Spoke(a);
            var side=Vector3.Cross(up,v);
            var p=center+v*V(.962f,1.273f)+up*(.011f+.00071f*k);
            bool feather=kind==1?k%4!=0:kind==0?k%4==0:k==8;
            Brush(feather?Leaf.Feathers:Leaf.Chaff,p,side*V(.59f,1.057f),v*V(.438f,.847f),
                feather?"dbccb1":kind==2?"c9ae78":"a58a63",0,0,up);
            if(k%2==1)continue;
            // Wrap the finer debris around the same rising and falling lip.
            // Flat strips here float above the eggs when viewed from a crouch.
            int cols=Art.Quest2?3:4;
            int start=b.p.Count;
            var straw=Pigment(feather?"c3ad99":"c1ab87",.847f);
            float span=V(.59f,.884f);
            for(int row=0;row<3;row++)for(int col=0;col<=cols;col++){
                float u=col/(float)cols,t=row*.5f;
                float ang=a+(u-.5f)*span;
                float level=2.353f+t*1.899f;
                var q=At(ang,level)+up*(.007f+.006f*Mathf.Cos(ang*17));
                var normal=(up+Spoke(ang)*(level-3.354f)*.63f).normalized;
                var uv=new Vector3(.25f*((feather?2:3)+.022f+.956f*u),.25f*(1.022f+.956f*t),0);
                Point(b,q,normal,straw,uv);
                if(row*col==0)continue;
                int e=start+row*(cols+1)+col;
                b.tri.Add(e-cols-2);b.tri.Add(e-1);b.tri.Add(e);
                b.tri.Add(e-cols-2);b.tri.Add(e);b.tri.Add(e-cols-1);
            }
        }
    }
}
}
