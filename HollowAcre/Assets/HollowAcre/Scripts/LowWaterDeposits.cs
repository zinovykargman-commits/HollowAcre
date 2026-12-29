using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {
public sealed partial class LowWater {
    enum Mark { Tide,Runoff,Scale,Soot,Fan,Stencil,Palm,Shear }
    readonly System.Random deposits=new System.Random(6591);
    Yard.Batch distress=new Yard.Batch();
    float Grain(float a=0,float b=1)=>a+(b-a)*(float)deposits.NextDouble();
    void Marking(Mark item,Vector3 center,Vector3 right,Vector3 top,string tint,float opacity,bool reverse=false){
        // The decal only modulates reflected colour. Existing flashlight
        // occlusion, emergency response and baked light remain intact.
        var b=distress;
        var n=Vector3.Cross(top,right).normalized;
        int i=(int)item,first=b.p.Count;
        var color=(Color32)Hex(tint);
        color.a=(byte)RoundToInt(Clamp01(opacity)*255);
        float tx=(i%2)*512+6,ty=(i/2)*256+5;
        for(int k=0;k<4;k++){
            int x=k%2,y=k/2;
            var p=center+right*(x-.5f)+top*(y-.5f);
            b.p.Add(p);b.n.Add(n);b.c.Add(color);b.b.Add(Vector4.zero);
            b.uv.Add(P((tx+500*(reverse?1-x:x))/1024f,(ty+246*y)/1024f,0));
        }
        b.tri.Add(first);b.tri.Add(first+2);b.tri.Add(first+1);
        b.tri.Add(first+1);b.tri.Add(first+2);b.tri.Add(first+3);
    }
    void Strata(Vector3 p,Vector3 u,float width,float height,float paint){
        var n=Normal(u);p+=n*.006f;
        int count=Max(1,RoundToInt(width/3.041f));
        float w=width/count;
        for(int j=0;j<count;j++){
            var a=p+u*(w*(j-(count-1)*.5f));
            Marking(Mark.Tide,a+Y*.37f,u*w,Y*.813f,"331f13",Grain(.611f,.899f),j%2!=0);
            float type=Grain();
            if(type<.36f){
                var leak=a+Y*(height*.641f);
                Marking(Mark.Runoff,leak,u*Min(Grain(1.041f,2.997f),w),Y*(height*.712f),"543517",Grain(.385f,.86f),type<.2f);
            }
            if(type>.37f&&type<.773f){
                var blotter=a+Y*(paint+.009f);
                Marking(Mark.Scale,blotter,u*w,Y*Grain(.513f,1.346f),"382c1a",Grain(.253f,.626f));
            }
            if(type>.59f){
                Marking(Mark.Soot,a+Y*(height*.747f),u*w,Y*height*.471f,"25312a",Grain(.317f,.672f),type>.774f);
            }
            if(type<.172f||type>.812f){
                var drag=a+Y*Grain(.537f,1.389f);
                Marking(Mark.Shear,drag,u*Min(w,2.733f),Y*Grain(.47f,1.065f),"2e241c",Grain(.452f,.705f),type>.5f);
            }
        }
    }
    void Scrape(Vector3 p,Vector3 u){
        var n=Normal(u);
        Marking(Mark.Runoff,p-Y*1.24f+n*.009f,u*1.818f,Y*1.347f,"421508",.89f);
        Marking(Mark.Fan,p-Y*.839f+n*.012f,u*1.006f,Y*.674f,"7c0a04",.791f);
        var axis=(u+Y*.366f).normalized;
        Marking(Mark.Shear,p-Y*.578f+u*1.024f+n*.014f,axis*.868f,Vector3.Cross(axis,n)*.732f,"190e06",.823f);
    }
    partial void History(){
        Scrape(P(8.82f,2.72f,1.3f),-Z);
        Scrape(P(-21.82f,2.48f,-1),Z);
        Scrape(P(21.82f,2.48f,5),-Z);
        Scrape(P(2.5f,2.58f,24.82f),X);
        Marking(Mark.Palm,P(-16.167f,.911f,12.192f),-X*.534f,Y*.322f,"8f0e06",.974f);
        Marking(Mark.Shear,P(-16.537f,.676f,12.193f),-X*1.044f,Y*.921f,"5a1109",.852f);
        Marking(Mark.Runoff,P(-6.342f,3.407f,11.81f),X*2.419f,Y*2.411f,"391705",.679f);
        Marking(Mark.Scale,P(-6.684f,.93f,11.811f),X*2.739f,Y*1.316f,"504b36",.661f);
        Marking(Mark.Fan,P(-6.416f,.01f,5.353f),X*.713f,Z*.517f,"6b0702",.956f);
        Marking(Mark.Fan,P(15.163f,.011f,17.876f),X*.617f,Z*.353f,"570607",.921f);
        Marking(Mark.Fan,P(-14.95f,.013f,17.283f),X*.937f,Z*.639f,"670403",.879f,true);
        Marking(Mark.Shear,P(-7.317f,.011f,5.912f),P(1.194f,0,-.794f),P(.274f,0,.411f),"391211",.863f);
        Marking(Mark.Stencil,P(0,.045f,cageCenter+cageDepth*.5f-.191f),X*4.603f,Z*.189f,"242216",.944f);
        Marking(Mark.Stencil,P(0,.031f,-22.229f),X*4.681f,Z*.213f,"242216",.837f);
        Marking(Mark.Runoff,P(-16.843f,1.663f,24.568f),X*1.643f,Y*1.713f,"432817",.682f,true);
        Marking(Mark.Palm,P(12.491f,1.408f,24.806f),X*.574f,Y*.32f,"8d0e07",.975f,true);
        for(int j=0;j<2;j++){
            var p=Pumps[j];
            var foot=Flat(p);
            Marking(Mark.Runoff,foot+P(.291f,.236f,.024f),X*.813f,Y*.412f,"27180b",.785f);
            Marking(Mark.Shear,p+P(.437f,-.357f,.111f),X*.378f,Y*.318f,"291b12",.697f);
            Marking(Mark.Scale,p+P(-.493f,-.297f,.112f),X*.285f,Y*.418f,"5d3e21",.689f,true);
            Marking(Mark.Fan,p+P(j==0?.313f:-.383f,-.145f,.109f),X*.461f,Y*.285f,"771b0b",j==0?.513f:.91f,j==1);
            if(j==1)Marking(Mark.Palm,p+P(-.463f,-.284f,.107f),X*.417f,Y*.297f,"82130a",.807f);
            var rim=P(j==0?-4.38f:4.21f,.34f,j==0?-.19f:2.519f);
            Marking(Mark.Scale,rim,X*2.827f,Y*.423f,"35251b",.806f);
        }
        var image=CaptureFile("LowWaterWear");
        if(image==null||image.Length!=1024*1024)throw new System.IO.InvalidDataException("Invalid station wear atlas");
        var layer=new Texture2D(1024,1024,TextureFormat.R8,true,true){
            name="Runoff / hydraulic deposits",filterMode=FilterMode.Trilinear,anisoLevel=2,wrapMode=TextureWrapMode.Clamp};
        layer.SetPixelData(image,0);layer.Apply(true,true);
        var mat=Art.Material("LowWaterWear");
        mat.SetTexture("_Flake",layer);
        distress.Bake(root,"Deposits / runoff",mat);
        yard.triangles+=distress.tri.Count/3;yard.batches++;
        distress=null;
        Airborne();
    }
    partial void Airborne();

    void Fanlight(Vector3 p,float r){
        const int steps=44;
        var points=new Vector3[steps+1];
        var uv=new Vector2[steps+1];
        var indices=new int[steps*3];
        for(int j=0;j<steps;j++){
            float theta=j*PI*2/steps;
            var d=new Vector2(Cos(theta),Sin(theta));
            points[j+1]=P(d.x*r,d.y*r,0);uv[j+1]=d;
            indices[j*3]=0;indices[j*3+1]=(j+1)%steps+1;indices[j*3+2]=j+1;
        }
        var disc=new Mesh{name="Rough cast glass"};
        disc.vertices=points;disc.uv=uv;disc.triangles=indices;disc.RecalculateBounds();disc.UploadMeshData(true);
        var lens=Art.Material("LowWaterLens");
        lens.SetTexture("_Glass",Resources.Load<Texture2D>("Art/Noise"));
        Draw(Node("Reeded fanlight / bridge span",root,p-Z*.03f),disc,lens);
        var shaft=P(-.93f,4.343f,6.362f);
        var glow=Solid(root,"Light through the intake",p-shaft*.5f,P(4.462f,shaft.magnitude,4.817f),"84c0ce",.053f,
            PrimitiveType.Cube,Art.Material("Suspension"));
        glow.localRotation=Quaternion.FromToRotation(Y,shaft.normalized);
    }
}
}
