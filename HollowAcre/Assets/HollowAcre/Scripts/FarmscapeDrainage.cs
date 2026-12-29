using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // The walking grade drops by less than ten centimetres. Excavated earth,
    // hog boards and rushes raise the banks instead of warping a player's head.
    static void Sluice(Yard y){
        var source=y.rng;
        y.rng=new System.Random(803193);
        int seed=7117;
        void Bank(int side,float low,float high,float height,bool braced=false){
            int n=Mathf.CeilToInt((high-low)/.717f);
            var knots=new Vector3[(n+1)*4];
            var a=Vector3.zero;var b=a;var c=a;
            for(int i=0;i<=n;i++){
                float f=i/(float)n,z=Mathf.Lerp(low,high,f);
                float lip=Yard.Ditch(z);
                float h=height*y.R(.73f,1.22f)*Mathf.SmoothStep(.034f,1,Mathf.Min(i,n-i)*.578f);
                if(i==0||i==n)h=-.116f;
                float r=y.R(.934f,1.049f);
                Vector3 P0(float t,float top)=>P(lip+side*t,top,z);
                var e=P0(r-.272f-.117f*Mathf.Sin(i*1.168f+z),-.136f);
                var g=P0(1.179f+y.R(-.156f,.128f),h*.969f);
                var k=P0(y.R(1.43f,1.632f),h*.819f);
                var m=P0(side>0?2.326f:1.986f,-.099f);
                knots[4*i]=e;knots[4*i+1]=g;knots[4*i+2]=k;knots[4*i+3]=m;
                if(i!=0){
                    var slope=(Y*.61f-X*side*.737f).normalized;
                    var v0=Vector3.Lerp(a,b,.417f)-Y*.079f;
                    var v1=Vector3.Lerp(e,g,.417f)-Y*.079f;
                    var core=Vector3.Lerp((b+c)*.5f,(g+k)*.5f,.518f);
                    y.ShadePatch(core,.607f,.648f,.754f);
                    if(i>1&&i<n){
                        for(int q=0;q<4;q++){
                            var t=y.R(.066f,.927f);
                            var top=Vector3.Lerp(Vector3.Lerp(b,c,t),Vector3.Lerp(g,k,t),y.R(.041f,.98f));
                            float size=y.R(.258f,.81f);
                            if(q!=2||!Quest2)Grass(y,top-Y*.065f,size,++seed,q==1?Leaf.Dock:q==0?Leaf.Straw:Leaf.Rush,q==3);
                        }
                        if(i%5==1)Brier(y,core-Y*.119f,y.R(.514f,.923f),++seed,true);
                        var foot=Vector3.Lerp((a+e)*.5f,(v0+v1)*.5f,.91f);
                        var v=P(-side*.039f,.274f+.087f*Mathf.Cos(z*.679f),.017f);
                        y.Brush(i%3==0?Leaf.Rush:Leaf.Bend,foot+v*.361f,-Z*side*.663f,v,
                            "96895d",.041f,.064f,slope,.271f);
                    }
                    if(i%3==1) {
                        var p=Vector3.Lerp(a,e,.518f);
                        var plant=Rooted(p.x,p.z,.048f);
                        Grass(y,plant,y.R(.318f,.572f),++seed,Leaf.Rush,false);
                        if(i%2==0)Reeds(y,plant,seed);
                    }
                }
                a=e;b=g;c=k;
            }
            y.HeapedEarth(knots,side,n);
            float z0=low+.562f,z1=high-.562f;
            var pa=P(Yard.Ditch(z0)+side*1.402f,.375f*height,z0);
            var pb=P(Yard.Ditch(z1)+side*1.402f,.375f*height,z1);
            y.Barrier((pa+pb)*.5f,P(.756f,height*.864f+.056f,(pb-pa).magnitude),Quaternion.LookRotation(pb-pa));
            if(!braced)return;
            // Old retaining planks are not an uninterrupted rail. Rolled-out
            // boards and broken stakes leave low crossings into the yard.
            var norm=-X*side;
            int count=Mathf.CeilToInt((z1-z0)/1.851f);
            var prior=Vector3.zero;
            for(int i=0;i<=count;i++){
                float z=Mathf.Lerp(z0,z1,i/(float)count);
                var a0=P(Yard.Ditch(z)+side*.997f,-.051f,z);
                var end=a0+P(y.R(-.09f,.096f),height+y.R(.058f,.216f),y.R(-.053f,.094f));
                y.Rod(a0,end,.095f,"66523b",13);
                for(int j=0;j<3;j++){
                    float h=.086f+j*.167f;
                    if(h>height*1.07f)continue;
                    var face=Vector3.Lerp(a0,end,(h+.062f)/(end.y+.051f))+norm*.056f;
                    if(i>0){
                        Vector3 r=prior+Y*(h+.048f)+norm*.056f;
                        y.Rod(r,face,.063f,j==0?"554936":j==1?"765a3e":"82694a",2,depth:.151f);
                    }
                    y.Tube(face+norm*.024f,face+norm*.053f,.019f,.018f,"474638",0,6);
                }
                prior=a0;
            }
        }
        Bank(-1,-21.424f,-16.417f,.316f);
        Bank( 1,-20.691f,-13.717f,.571f,true);
        Bank(-1,-13.765f,-11.187f,.372f);
        Bank( 1,-12.08f,-6.435f,.443f);
        Bank(-1,-8.979f,-6.542f,.43f);
        Bank(-1,-5.13f,-.827f,.646f,true);
        Bank( 1,-5.688f,.316f,.674f,true);
        Bank(-1,-.48f,5.931f,.43f);
        Bank( 1,1.422f,5.359f,.481f);
        Bank( 1,8.364f,14.923f,.662f,true);
        Bank(-1,9.86f,13.811f,.34f);
        Bank(-1,15.841f,21.462f,.633f,true);
        Bank( 1,16.68f,23.132f,.409f);
        Culvert(y,1,6.876f,.539f);
        Culvert(y,-1,-5.918f,.398f);
        // The exposed clay below the waterline gets a moving film and rain
        // rings directly on the height field. There is no separate flat strip.
        for(int j=0;j<76;j++){
            float z=y.R(-23.6f,24.886f);
            float s=j%2==0?-1:1;
            float x=Yard.Ditch(z)+s*y.R(.652f,.936f);
            float a=y.R(.023f,.103f);
            var rock=Rooted(x,z,.025f);
            y.Tube(rock,rock+P(.007f,a*.834f,.003f),a,a*.601f,j%3==0?"655b45":"746951",1,5);
            y.ShadePatch(rock,.064f+a,.028f+a,.711f);
        }
        y.rng=source;
    }
    static void Reeds(Yard y,Vector3 p,int seed){
        // Cattails grow from muddy rhizomes in the splash zone. A few of the
        // leaves are folded over by the wind. Only mature heads carry seed.
        float clump=.694f+.19f*Mathf.Sin(seed*4.183f);
        for(int j=0;j<4;j++){
            float angle=seed*.91f+j*2.68f;
            var outwards=P(Mathf.Cos(angle),0,Mathf.Sin(angle));
            var foot=p+outwards*(.044f+.031f*j);
            foot.y=Yard.Grade(foot.x,foot.z)-.048f;
            var stem=foot+P(y.R(-.171f,.061f),y.R(.512f,1.234f),y.R(-.21f,.237f));
            Vector3 side=Vector3.Cross(Y,outwards);
            if(j<=Mathf.Abs(seed)%3){
                Vector3 axis=(stem-foot).normalized;
                var middle=Vector3.Lerp(foot,stem,.54f)+P(.029f,.021f,.014f);
                y.Hose(new[]{foot,middle,stem+axis*.049f},.0082f,"73643b",4,0,.932f,.454f);
                var head=stem-axis*.144f;
                y.Hose(new[]{head-axis*.021f,head,stem,stem+axis*.021f},.016f,
                    j==1?"5d452d":"5d402c",5,3,.91f,.481f);
                y.Tube(head-axis*.019f,head,.01f,.015f,"685032",0,5);
            }
            float h=clump*(.672f+.279f*Mathf.Sin(angle*2.816f));
            if(j==2)h+=.259f;
            var lean=outwards*(.088f+.073f*j)-X*.072f;
            var m=foot+Y*(h*.661f)+lean*.195f;
            var end=foot+Y*h+lean;
            var blade=foot+outwards*.02f+side*.014f;
            var baseTint=j%2==0?"5c5332":"555b39";
            y.Facet(blade-side*.014f,blade+side*.014f,m+side*.01f,m-side*.011f,baseTint,3,2.93f,.824f,true,(Y*.209f+outwards).normalized);
            y.Blade(m-side*.011f,m+side*.01f,end,j==2?"756437":"7b7045",true,(Y*.51f+outwards).normalized);
            if(j%2==1){
                var a=foot-side*.031f;
                var ridge=a+Y*.28f+side*.098f;
                var tip=ridge+side*.198f-Y*.128f;
                y.Facet(a-outwards*.011f,a+outwards*.011f,ridge+outwards*.014f,ridge-outwards*.014f,
                    "665837",3,1.48f,.853f,true,(Y*.447f-side).normalized);
                y.Blade(ridge-outwards*.014f,ridge+outwards*.014f,tip,"85734a",true,(Y+side*.719f).normalized);
            }
        }
        var cover=P(.052f,clump*.674f,.046f);
        var leanDir=Quaternion.Euler(0,seed*.397f,0)*X;
        y.Brush(Leaf.Rush,p+cover*.448f,leanDir*clump*1.51f,cover,"989971",clump*.227f,.043f,Y,.34f);
    }
    static void Culvert(Yard y,int side,float z,float radius){
        var p=P(Yard.Ditch(z)+side*1.149f,radius*.423f,z);
        var n=-X*side;
        var tangent=Z*side;
        Vector3 A(float u,float v,float d)=>p+(u*tangent+v*Y+d*n)*radius;
        string cement=side>0?"989380":"7e7764",oxide="815534";
        // Rounded spun-concrete outlet with a real recess, flood stain, bars
        // and one curled tine. Close off the back before the outer fence.
        y.Box(A(0,.072f,-.61f),P(.84f*radius,2.259f*radius,3.18f*radius),cement,1,true,scale:.726f);
        y.Box(A(0,1.183f,-.607f),P(1.082f*radius,.256f*radius,3.476f*radius),"91896c",1);
        y.Tube(A(0,.004f,-.235f),A(0,.004f,-.176f),radius*.89f,radius*.867f,"24251f",0,18);
        Casting(y,p,n,cement,1,18,-.157f*radius,.964f*radius,.123f*radius,.959f*radius,
            .161f*radius,.928f*radius,.162f*radius,.779f*radius,.134f*radius,.738f*radius,-.193f*radius,.748f*radius);
        for(int i=-2;i<=2;i++){
            float t=i*.246f,k=Mathf.Sqrt(.577f-t*t);
            var a=A(t,k,.115f);
            var b=A(t,-.839f,.115f);
            if(i==0||side<0&&i==1){
                if(i==1)y.Hose(new[]{a,A(t-.013f,.377f,.113f),A(t-.039f,.171f,.367f),
                    A(t-.052f,.017f,.413f),A(t-.189f,-.243f,.497f)},.019f,"73513a",6,0);
                else y.Hose(new[]{a,A(t+.037f,.427f,.113f),A(t+.138f,.191f,.231f),
                    A(t+.201f,.129f,.42f),A(t+.143f,-.127f,.486f)},.019f,oxide,6,0);
            }else y.Tube(b,a,.017f,.018f,"554d3d",0,6,capped:false);
        }
        y.Rod(A(-.75f,.33f,.137f),A(.764f,.33f,.137f),.057f,"6d5037",0);
        for(int k=-1;k<=1;k+=2){
            var a=A(1.345f*k,.214f,-.314f);
            var b=A(2.023f*k,-.047f,.351f);
            var d=b-a;
            y.BoxQ((a+b)*.5f,P(.163f,1.483f*radius,d.magnitude),Quaternion.LookRotation(d),
                "807b68",1,true);
            y.BoxQ((a+b)*.5f+Y*.676f*radius,P(.181f,.091f,d.magnitude+.071f),Quaternion.LookRotation(d),cement,1);
            var q=A(1.639f*k,-.52f,-.297f);
            q.y=Yard.Grade(q.x,q.z)-.021f;
            // Leave the scoured span below the grille open. The fronds
            // lean away from the outflow while the roots stay by the wing.
            var bank=tangent*k;
            Grass(y,q,.973f,k==1?919:956,Leaf.Rush,true,bank*(side==1?.371f:.437f));
            Reeds(y,q+bank*(side==1?.152f:.267f),1243+k*58);
            y.Brush(Leaf.Streak,A(1.119f*k,.037f,-.172f),tangent*.252f,Y*(1.783f*radius),"745136",0,0,n);
        }
        y.ShadePatch(p,.713f,1.641f,.811f);
        for(int k=-1;k<=1;k+=2)y.Brush(Leaf.Leak,A(.621f*k,-.583f,.536f),tangent*.379f,n*.732f,"65523a",0,0,Y,drape:true);
    }
}
}
