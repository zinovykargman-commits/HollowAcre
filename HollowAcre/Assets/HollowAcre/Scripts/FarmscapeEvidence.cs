using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // A broken shell under the dirty window and a second set of pieces on
    // the berm mark an old escape. Fresh footsteps belong to the live creature.
    static void ShedClues(Yard y){
        var spill=P(-15.714f,.011f,-14.606f);
        y.Brush(Leaf.Leak,spill,X*1.226f,Z*.891f,"934d35",0,0,Y,drape:true);
        y.Brush(Leaf.Feathers,spill+P(.384f,.004f,-.154f),X*1.053f,Z*.871f,"c4b992",0,0,Y);
        SplitShell(y,spill,.171f,.79f);
        y.Brush(Leaf.Streak,P(-15.491f,.622f,-13.938f),X*1.043f,Y*1.241f,"8a4f31",0,0,-Z);
        // Scattered mud and smears, with open air between them. They never
        // form a continuous trail from the player to an objective.
        for(int j=0;j<10;j++){
            var p=spill+P(-.207f*j-.202f,.001f,-.078f*j-.337f+.056f*Mathf.Sin(j*1.881f));
            if(j==3||j==7)continue;
            var q=Quaternion.AngleAxis(18+j*7,Y);
            y.Brush(j%3==0?Leaf.Streak:Leaf.Leak,p,q*X*y.R(.194f,.427f),q*Z*y.R(.161f,.39f),"73382a",0,0,Y,drape:true);
        }
        var timber=P(-15.816f,.244f,-13.948f);
        y.BoxQ(timber,P(.741f,.102f,.127f),Quaternion.Euler(0,-3,32),"735740",2);
        var nail=timber+P(.279f,.176f,-.047f);
        y.Tube(nail,nail-Z*.043f,.008f,.011f,"4c3e34",0,5);
        y.Box(timber+P(.254f,.174f,.049f),P(.098f,.071f,.12f),"585342",0);
        // The heel from a torn rubber boot is wedged under the bench.
        Gumboot(y,P(-19.931f,.105f,-14.231f),Quaternion.Euler(4,116,-89),"4e5142",true);
        y.Interior(0);
        var topside=Rooted(24.839f,7.756f,-.008f);
        SplitShell(y,topside,.142f,4.147f);
        y.Brush(Leaf.Leak,topside,X*.884f,Z*1.042f,"795336",0,0,Y,drape:true);
        for(int j=0;j<7;j++){
            var f=Quaternion.AngleAxis(23.6f+23*Mathf.Sin(j*.991f),Y);
            var p=Rooted(-4.977f+.404f*j,10.884f+.256f*j,-.008f);
            y.ShadePatch(p,.427f,.262f,.695f,-23f);
            y.Brush(Leaf.Leak,p,f*X*.487f,f*Z*.422f,"5a4632",0,0,Y,drape:true);
            for(int m=0;m<6;m++){
                var c=p+P(y.R(-.157f,.279f),0,y.R(-.281f,.214f));
                var a=Rooted(c.x,c.z,.009f);
                float r=y.R(.025f,.076f);
                y.Tube(a,a+P(.011f,r*.53f,.009f),r,.64f*r,m==1?"4d3d2d":"574333",7,5);
            }
        }
        // Broken fluke of a lifting clamp, hanging lower than its mate.
        y.Interior(6,3);
        var link=P(-15.535f,3.486f,-17.146f);
        y.Box(link+Y*.048f,P(.23f,.15f,.27f),"514735",0);
        y.Suspended("Loose lifting chain",link,P(.128f,0,.983f),8.417f,1.176f,part=>{
            const string metal="564936";
            var grip=link+P(.054f,-1.13f,.044f);
            for(int i=0;i<17;i++){
                var p=Vector3.Lerp(link,grip,i/16f);
                var across=(i%2==0?X:Z)*.023f;
                part.Hoop(p,across,Y*.047f,.008f,i%3==0?"766547":metal,7,4);
            }
            part.Tube(grip-Y*.146f,grip-Y*.034f,.044f,.031f,"695238",0,7);
            part.Hose(new[]{grip-Y*.129f,grip-P(.079f,.168f,0),grip-P(.077f,.24f,.003f),
                grip+P(-.021f,-.271f,.004f),grip+P(.046f,-.251f,.004f),grip+P(.063f,-.189f,.008f)},
                .024f,"8d6940",7,0,end:.449f);
        });
    }

    static void SplitShell(Yard y,Vector3 o,float r,float seed){
        const int N=23;
        float tau=2*Mathf.PI;
        Vector3 Rad(int i)=>P( Mathf.Cos(i*tau/N+seed),0,Mathf.Sin(i*tau/N+seed));
        Vector3 Spot(int i,int k,bool inlay){
            float t=i*tau/N;
            float tear=.924f+.419f*Mathf.Sin(t+seed)+.171f*Mathf.Sin(t*7+seed)+.119f*Mathf.Cos(t*4-seed)+.082f*Mathf.Sin(t*11);
            float h=k==0?.029f:k==1?.236f:k==2?Mathf.Min(.696f,tear*.8f):Mathf.Max(tear,.427f);
            float width=k==0?.183f:k==1?.623f:k==2?.854f+.069f*Mathf.Sin(t+seed):.93f+.057f*Mathf.Sin(t*6+seed)+.146f*Mathf.Sin(t+seed);
            if(k==3)width-=Mathf.Max(0,h-1.3f)*.232f;
            if(inlay)width-=.059f;
            return o+Rad(i)*width*r+Y*h*r+X*(h*.141f*r);
        }
        for(int i=0;i<N;i++){
            var outwards=(Rad(i)+Rad(i+1)).normalized;
            for(int k=0;k<3;k++){
                var n=(outwards+Y*(k==0?-.92f:k==1?-.417f:-.143f)).normalized;
                y.Facet(Spot(i,k,false),Spot(i,k+1,false),Spot(i+1,k+1,false),Spot(i+1,k,false),
                    i%5==0?"c8aa7e":"dabc88",1,1.29f,.497f,false,n);
                y.Facet(Spot(i,k,true),Spot(i+1,k,true),Spot(i+1,k+1,true),Spot(i,k+1,true),
                    k==0?"672f21":k==1?"905238":"b08056",3,1.37f,.32f,false,-n);
            }
            y.Facet(Spot(i,3,false),Spot(i,3,true),Spot(i+1,3,true),Spot(i+1,3,false),"e0bf8d",0,.68f,.6f,true,Y);
            if((i%6)==2&&Spot(i,3,true).y>o.y+r*.77f){
                var start=Spot(i,3,true);
                var end=Spot(i+4,2,true);
                y.Bend(start,(start+end)*.5f-Y*.113f,end,.0031f,"b57c58",5,4);
            }
        }
        y.Tube(o+Y*.002f,o+Y*r*.18f,r*.491f,r*.49f,"6b3420",0,13,false,.197f);
        y.ShadePatch(o,r*2.49f,r*1.94f,.782f);
        // Three larger pieces retain the curve of the shell. Narrow chips
        // scatter outward from the crushed lip instead of forming a ring.
        for(int j=0;j<3;j++){
            var ray=Rad(j==0?14:j==1?16:11);
            var sideways=Vector3.Cross(ray,Y);
            var center=o+ray*r*(j==0?1.47f:j==1?2.263f:1.194f);
            center.y=Yard.Grade(center.x,center.z)+.006f;
            float size=r*(j==0?.758f:j==1?.533f:.392f);
            Vector3 Frag(float a,float b,float height){
                var p=center+size*(sideways*a+ray*b);
                p.y=Yard.Grade(p.x,p.z)+.006f+size*height;
                return p;
            }
            var edges=new[]{Frag(-.538f,-.142f,.158f),Frag(-.178f,-.427f,.059f),Frag(-.138f,-.295f,.048f),
                Frag(.221f,-.591f,.16f),Frag(.579f,-.376f,.193f),Frag(.39f,.295f,.259f),Frag(-.19f,.641f,.347f)};
            for(int i=0;i<edges.Length;i++){
                var a=edges[i];var b=edges[(i+1)%edges.Length];
                var n=Vector3.Cross(b-center,a-center).normalized;
                if(n.y<0)n=-n;
                var lip=Y*.0051f;
                y.Blade(center,a,b,j==0?"aa7554":"bea074",true,n);
                y.Facet(a,b,b-lip,a-lip,"dbb485",1,3.2f,.634f,true,n);
            }
            y.ShadePatch(center,size*.98f,size*.857f,.627f);
        }
        for(int i=0;i<13;i++){
            var axis=Rad(i*15+7);
            var lateral=Vector3.Cross(Y,axis);
            var center=o+axis*(r*y.R(1.077f,2.317f));
            center.y=Yard.Grade(center.x,center.z)+.008f;
            float w=y.R(.008f,.029f);
            var a=center+axis*w;
            var b=center+lateral*w*.613f;
            var c=center-axis*w*1.589f+Y*w*.367f;
            var d=center-lateral*w*.574f+Y*w*.602f;
            y.Blade(a,b,c,i%3==0?"a47c55":"c9a77e",true,Y);
            if((i&1)==1)y.Blade(a,c,d,"aa7c56",true,(Y+axis*.492f).normalized);
        }
    }
}
}
