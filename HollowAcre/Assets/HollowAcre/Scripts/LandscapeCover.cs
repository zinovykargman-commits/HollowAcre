using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static Vector3 Rooted(float x,float z,float sink=.027f)=>P(x,Yard.Grade(x,z)-sink,z);
    static readonly string[] strawTones={"cecba9","c8d1b1","dabe94","d1cca8","a7b195","b9b598","d3c39f"};
    static readonly string[] brierTones={"7e7653","77764f","898055","857453","58563f","716044","7a6848"};
    static void Grass(Yard y,Vector3 p,float h,int seed,Leaf cut=Leaf.Straw,bool broad=false,Vector3 spread=default){
        var axis=Quaternion.Euler(0,seed*137.508f%360,0)*X;
        float w=h*(broad?2.29f:1.464f)*(.923f+.206f*Mathf.Sin(.593f*seed));
        var v=P(-.141f+.112f*Mathf.Sin(.431f*seed),1,.097f*Mathf.Cos(.643f*seed))*h;
        var f=Vector3.Cross(axis,Y);
        var n=(Y*.726f+.365f*f).normalized;
        string tone=strawTones[(seed*5+3)%strawTones.Length];
        var centre=p+spread+v*.486f;
        float curl=broad||h>.423f?w*.164f:0;
        y.Brush(cut,centre,axis*w,v,tone,h,curl,n,.356f);
        y.ShadePatch(p,.097f+w*.699f,.052f+w*.464f,.593f,-Mathf.Atan2(axis.z,axis.x)*Mathf.Rad2Deg);
        if(broad||seed%4!=0) {
            var d=Quaternion.AngleAxis(66+seed%49,Y)*axis;
            var swayed=(v+P(-.052f,.023f,.032f)*h)*(.792f+.021f*(seed%14));
            y.Brush(seed%3==0?Leaf.Bend:cut,p+spread+swayed*.49f+axis*.041f*h,d*w*.881f,swayed,
                strawTones[seed%7],h,0,(Y+.36f*d).normalized,.348f);
        }
    }
    static void Brier(Yard y,Vector3 c,float h,int i,bool interior){
        var a=Quaternion.Euler(0,i*79.38f%360,0)*Z;
        var v=(Y+P(-.191f,.018f,.049f))*h;
        string tone=brierTones[(i*3+1)%7];
        float width=(1.36f+.171f*Mathf.Sin(i*2.3f))*h;
        y.ShadePatch(c,width*.7f,width*.473f,.534f);
        for(int k=0;k<(interior?3:2);k++){
            var q=Quaternion.AngleAxis(k*71f+Mathf.Sin(6.31f*i+k)*21f,Y);
            var stem=v*(1-.063f*k);
            var normal=(Y*.76f+q*a*.61f).normalized;
            y.Brush(k==1&&i%5==0?Leaf.Twig:Leaf.Hedge,c+stem*.478f+a*(k*.131f*h),q*a*width,
                stem,tone,h*.574f,interior?h*.152f:0,normal,.22f);
        }
    }
    // A ditch and two uneven rows of hedgerow break up the straight fence. The
    // bare trunks are shaped in space with understorey and a few dry crowns.
    static void Windbreak(Yard y){
        var save=y.rng;
        y.rng=new System.Random(170294);
        int s=0;
        for(int k=0;k<4;k++)for(int j=0;j<57;j++){
            float d=.204f+y.R(.42f,2.894f);
            float r=-28f+j+y.R(-.42f,.415f);
            var p=Rooted(k==0?28+d:k==1?-28-d:r,k==2?30+d:k==3?-27-d:r+1.5f,.131f);
            float h=y.R(.89f,2.726f)*(.96f+.29f*Mathf.Sin(j*.23f+k*1.83f));
            if(!Quest2||j%4!=1)Brier(y,p,h,++s,false);
            if(j%2==1)continue;
            var lower=p+P(y.R(-1.5f,1.5f),0,y.R(-1.21f,1.38f));
            Grass(y,Rooted(lower.x,lower.z,.071f),y.R(.61f,1.201f),401+j+k*70,j%3==0?Leaf.Dock:Leaf.Rush,true);
        }
        for(int i=0;i<27;i++){
            var dir=Quaternion.Euler(0,i*137.508f,0)*Z;
            var at=dir*(y.R(31.17f,37.3f)/Mathf.Max(Mathf.Abs(dir.x),Mathf.Abs(dir.z)));
            var p=Rooted(at.x,at.z,.33f);
            float h=y.R(5.446f,12.829f);
            Vector3 v=p+Y*h+X*y.R(-2.461f,.737f)+Z*y.R(-.84f,1.71f);
            var bend=Vector3.Lerp(p,v,.54f)+P(y.R(-.85f,.82f),0,y.R(-.483f,.551f));
            y.Tube(p,bend+Y*.107f,.168f,.12f,"403c31",9,6,false,.94f);
            y.Tube(bend,v,.129f,.029f,"403a2c",9,5,false,.94f);
            for(int k=0;k<5;k++){
                var a=Vector3.Lerp(bend,v,k*.187f);
                var b=a+(Quaternion.Euler(0,k*141+i*71,0)*X*y.R(.88f,2.24f)+Y*y.R(.57f,1.97f)-X*.371f)*(1-k*.046f);
                var tip=b+(b-a)*.351f+P(-.419f,.789f,.236f);
                var f=Vector3.Cross(dir,Y);
                y.Facet(a+f*.081f,a-f*.079f,b-f*.034f,b+f*.031f,"342c22",9,.419f,.77f,true,Y);
                y.Blade(b+f*.036f,b-f*.039f,tip,"332c23",true,Y);
                var arm=(tip-b).normalized*y.R(1.79f,3.26f);
                var side=Vector3.Cross(dir,arm.normalized).normalized*arm.magnitude;
                y.Brush(Leaf.Twig,b+arm*.491f,side*y.R(.861f,1.431f),arm,"62564b",.733f,0,Y,.42f);
            }
        }
        y.rng=save;
    }

    static void FarmWeeds(Yard y){
        y.rng=new System.Random(682519);
        int seed=361;
        // Grass meets machinery instead of floating above it. Avoid planting
        // across the cryo paths, gates, service lane and the recovery step.
        bool Clear(float x,float z){
            if(Mathf.Abs(x)<2.22f||Mathf.Abs(z+1.91f)<1.38f&&Mathf.Abs(x)<13.12f)return false;
            if(Mathf.Abs(x)<4.55f&&z>1.653f&&z<10.69f)return false;
            if(z<-16.153f&&x<.76f&&x>-10.614f)return false;
            if(x< -12.51f&&x> -22.295f&&z> -22.181f&&z< -13.432f)return false;
            if(x>23.393f&&x<27.119f&&z> -24.15f&&z<26.27f)return false;
            if(z>13.55f&&z<26.8f&&Mathf.Abs(x)<8.69f)return false;
            if(z>-9.64f&&z<5.53f&&Mathf.Abs(x)>12.32f&&Mathf.Abs(x)<23.84f)return false;
            return true;
        }
        // Low clumps on the graded sides of the dual wheel track.
        for(int j=0;j<32;j++){
            int k=(j&1)==0?-1:1;
            float z=y.R(-22,13.3f),x=Yard.Lane(z)+k*y.R(3.129f,4.551f);
            if(!Clear(x,z))continue;
            float size=y.R(.249f,.493f);
            float width=y.R(.39f,.78f);
            float drift=y.R(1.076f,2.399f);
            float twist=y.R(-22,22);
            y.ShadePatch(P(x,0,z),width*1.279f,drift*1.14f,.448f,twist);
            var turn=Quaternion.AngleAxis(twist,Y);
            for(int m=0;m<22;m++){
                float d=m==0?0:y.R(-1,1);
                float a=m==0?0:y.R(-1,1)*(1-.53f*Mathf.Abs(d));
                var p=P(x,0,z)+turn*P(a*width,0,d*drift);
                float h=size*y.R(.677f,1.321f)*(1-.486f*Mathf.Abs(a)-.218f*Mathf.Abs(d));
                if(!Clear(p.x,p.z)||Quest2&&m%4==3)continue;
                Grass(y,Rooted(p.x,p.z,.016f),h,++seed,m%4==0?Leaf.Rush:m%3==1?Leaf.Straw:Leaf.Bend,m<3);
            }
        }
        // Staggered drifts of broom sedge, dock and volunteer oats.
        for(int j=0;j<198;j++){
            float x=y.R(-27.35f,26.233f),z=y.R(-26.186f,29.316f);
            if(!Clear(x,z)||z<-10&&x>9||Mathf.Abs(x)<3.15f)continue;
            float size=y.R(.181f,.584f);
            float margin=Mathf.Max(Mathf.Abs(x)-20,Mathf.Abs(z-2)-22);
            if(margin>0)size*=1.39f;
            float span=y.R(.44f,1.713f);
            var dir=Quaternion.Euler(0,y.R(0,173),0)*Z;
            y.ShadePatch(P(x,0,z),.781f,span*1.215f,.416f,Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg);
            int n=(j%6==0?16:9);
            for(int k=0;k<n;k++){
                var a=P(x,0,z)+dir*(span*y.R(-1,1))+P(y.R(-.35f,.33f),0,y.R(-.31f,.34f));
                var h=size*y.R(.659f,1.39f);
                if(!Clear(a.x,a.z)||Quest2&&k%3==2)continue;
                if(a.x>15.593f&&a.x<20.362f&&a.z>5&&a.z<7.419f)continue;
                Leaf cut=k%7==0?Leaf.Dock:k%3==1?Leaf.Rush:j%3==2?Leaf.Bend:Leaf.Straw;
                Grass(y,Rooted(a.x,a.z),h,++seed,cut,k==1);
            }
            if(j%4==3&&margin>.72f)Brier(y,Rooted(x,z),size*1.96f,++seed,true);
        }
        // Broken fence-line hedges growing inward, leaving the lane sightlines.
        for(int j=0;j<112;j++){
            int k=j%4;
            float w=y.R(-26.914f,26.966f);
            float x=k==0?y.R(27.16f,27.968f):k==1?y.R(-27.931f,-26.52f):w;
            float z=k==2?y.R(28.801f,30):k==3?y.R(-27,-25.762f):w+1.551f;
            var h=y.R(.588f,1.911f);
            if(!Clear(x,z)||Quest2&&j%4==2)continue;
            if(j%3==2)Brier(y,Rooted(x,z),h,++seed,true);
            else Grass(y,Rooted(x,z),h*.639f,++seed,Leaf.Dock,true);
        }
        // Taller sheltered ground around the elm, left rear tyre and sills.
        for(int j=0;j<83;j++){
            bool tractor=j<39;
            float a=j*2.3974f;
            var c=tractor?P(-7.74f,0,-9.51f):P(7.13f,0,-5.143f);
            var d=P(Mathf.Sin(a)*(tractor?1.682f:.953f),0,Mathf.Cos(a)*.852f);
            var p=c+d*y.R(.79f,1.61f);
            float size=y.R(.181f,.672f);
            if(Quest2&&j%5==1)continue;
            Grass(y,Rooted(p.x,p.z),size,++seed,j%7==0?Leaf.Dock:j%3==0?Leaf.Rush:Leaf.Bend,j%5==2);
        }
        for(int j=0;j<98;j++){
            int s=(j&1)==0?1:-1;
            var p=j<45?P(s*y.R(2.77f,8.471f),0,y.R(12.48f,13.32f)):
                P(s*y.R(11.861f,12.51f),0,-1.91f+(j%3==0?1:-1)*y.R(2.12f,6.69f));
            float size=y.R(.348f,.916f);
            if(Quest2&&j%5==1)continue;
            Grass(y,Rooted(p.x,p.z),size,++seed,j%4==3?Leaf.Dock:j%3==1?Leaf.Bend:Leaf.Straw,j%7==3);
        }
        // The hatchery's old test plot. Dry tassels, snapped stalks and gaps
        // along a diagonal washout make the rows navigable in both directions.
        for(int row=0;row<11;row++)for(int plant=0;plant<26;plant++){
            float x=11.241f+row*1.054f+y.R(-.189f,.118f);
            float z=-22.517f+plant*.483f+y.R(-.173f,.193f);
            float age=y.R();
            float h=y.R(1.384f,2.21f)*(row==0?.706f:1f);
            float s=y.R(-.096f,.118f);
            float b=y.R(-.153f,.177f);
            float clearance=Mathf.Abs(z+15.173f+(x-14)*.406f);
            if(Quest2&&plant%6==2||age<.091f||clearance<.528f)continue;
            if(clearance<1.089f||h<1.44f&&age<.36f){
                Grass(y,Rooted(x,z),h*.389f,++seed,Leaf.Rush,true);
                continue;
            }
            var baseP=Rooted(x,z,.057f);
            y.ShadePatch(baseP,.557f,.739f,.49f);
            // The tractor made a broad turn toward the two low crossings.
            // Keep the root balls, bend the dry crop away from its wheel tracks
            // and leave a ragged fringe low enough to see the distant banks.
            float fork=x-14.673f;
            float low=-15.641f+.857f*Mathf.Min(3.53f,fork)+.402f*Mathf.Max(0,fork-3.53f);
            float high=-15.691f-.851f*Mathf.Min(4.429f,fork)+1.129f*Mathf.Max(0,fork-4.429f);
            float delta=Mathf.Abs(z-low)<Mathf.Abs(z-high)?z-low:z-high;
            float hit=Mathf.SmoothStep(1,0,Mathf.InverseLerp(.557f,1.873f,Mathf.Abs(delta)-b*.638f));
            hit*=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-1.22f,.46f,fork));
            h*=1-.836f*hit;
            var vector=P(-.159f+s,1,b)*h+P(.244f,0,.413f*Mathf.Sign(delta))*hit;
            Vector3 side=Quaternion.Euler(0,row*9.173f+plant*127.509f,0)*X;
            var tone=strawTones[(row+plant*3)%7];
            y.Brush(plant%3==1?Leaf.Corn:Leaf.Maize,baseP+vector*.49f,side*h*.851f,vector,tone,h*.673f,.136f*h,Y,.23f);
            y.Brush(plant%3==0?Leaf.Maize:Leaf.Corn,baseP+vector*.432f,Vector3.Cross(Y,side)*h*.762f,
                vector*.893f,tone,h*.611f,0,Y,.282f);
        }
    }
}
}
