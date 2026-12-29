using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
public static partial class Site {
    // All the dressing uses the existing cell batches. The old bale volumes are kept
    // at the arrival landmarks so the pursuit lanes, physics and spawn map stay identical.
    static void BaleCollider(Yard y,Vector3 p,float d) {
        y.Barrier(p+Y*(.31f*d),P(d,.616f*d,.74f*d));
    }

    static void FarmPlate(Yard y,Vector3 p,float yaw,float w,float h,string text,string ink,string ground){
        var q=Quaternion.Euler(0,yaw,0);
        var x=q*X;var f=q*(-Z);
        y.BoxQ(p,P(w,h,.046f),q,ground,13,false,.96f,.86f,step:2.9f);
        var surface=p+f*.025f;
        y.Plane(surface-Y*(h*.438f),-x*(w*.981f),Y*.009f,"494035");
        y.Plane(surface+Y*(h*.432f),-x*(w*.981f),Y*.007f,"9e8768");
        for(int i=-1;i<=1;i+=2) {
            var m=surface+x*i*(w*.5f-h*.184f);
            y.Plane(m,-x*h*.069f,Y*h*.069f,"b09c7b");
        }
        var tx=Label(y.root,text,surface+f*.003f,Mathf.Min(.59f*h,w*1.16f/text.Length),ink,true,yaw:yaw);
        tx.transform.localRotation=q*Quaternion.Euler(0,0,Mathf.Sin(p.x+p.z)*.63f);
        // Faint chips across the edge and across the old enamel lettering.
        for(int j=0;j<12;j++){
            float g=Mathf.Sin(j*12.521f+p.z*.493f)*.419f;
            float v=j%3==1?.452f:j%3==0?-.434f:.122f*Mathf.Sin(j*2.81f);
            Vector3 a=surface+f*.006f+x*(g*w)+Y*(h*v);
            y.Blade(a,a+x*h*(.072f+(j%5)*.031f),a+Y*h*(.016f+.008f*(j%3)),j%2==0?"726354":ground,true,f);
        }
    }

    static readonly string[] strawColor={"a48a55","b7985e","856a3d","ceb780","b9a36a","82704a","967c48"};
    static void LooseStraw(Yard y,Vector3 p,float d){
        int key=Mathf.Abs(Mathf.RoundToInt(p.x*73+p.z*137+p.y*31));
        var q=Quaternion.Euler(0,Mathf.Sin(key)*5.8f,0);
        Vector3 axis=q*X*d,side=q*Z*d;
        Vector3 V(float x,float h,float z)=>p+axis*x+Y*(h*d)+side*z;
        var rim=new[]{V(0,.064f,-.368f),V(0,.011f,-.302f),V(0,.006f,.282f),
            V(0,.064f,.355f),V(0,.435f,.385f),V(0,.557f,.344f),V(0,.619f,.246f),
            V(0,.632f,-.203f),V(0,.592f,-.318f),V(0,.498f,-.369f),V(0,.291f,-.383f)};
        for(int j=0;j<rim.Length;j++){
            Vector3 u=rim[j],v=rim[(j+1)%rim.Length],center=(v+u)*.5f;
            var n=Vector3.Cross(axis,v-u).normalized;
            y.Plane(center,axis,v-u,j==0||j==1?"967a49":j>4&&j<8?"e2c98b":key%3==0?"bb9c61":"c9ae72",6,.54f,.92f,3);
            for(int s=-1;s<=1;s+=2){
                Vector3 off=axis*s*.497f;
                y.Blade(u+off,v+off,p+Y*d*.307f+off,"725d38",true,axis.normalized*s);
                y.Plane(center+axis*(s*.271f)+n*.006f,axis*.011f,v-u,"443c29",-1,.4f,.9f,3);
            }
        }
        // Straw cut ends are one continuous texture. Dark endcaps beneath the
        // irregular edges keep the volume closed when seen from floor height.
        for(int s=-1;s<=1;s+=2){
            Vector3 end=V(s*.502f,.308f,0);
            y.Plane(end,-side*s*.71f,Y*(d*.501f),"bca062",6,.892f,.91f,3);
            y.Plane(end-Y*(.27f*d),-side*s*.598f,Y*(d*.053f),"af8f54",6,.892f,.91f,3);
            y.Plane(end+Y*(.268f*d),-side*s*.601f,Y*(d*.051f),"c7a870",6,.892f,.91f,3);
            y.Plane(end+Y*(.302f*d),-side*s*.39f,Y*(d*.02f),"b79963",6,.892f,.91f,3);
        }
        // Compressed horizontal sheaves, frayed ends and broken straw tufts.
        for(int i=0;i<24;i++){
            float s=i%2==0?1:-1;
            float v=y.R(.064f,.555f);
            var a=V(y.R(-.464f,.235f),v,s*(.378f-.035f*Mathf.Abs(v-.287f)));
            y.Blade(a,a+Y*y.R(.005f,.025f),a+axis*y.R(.122f,.33f)+Y*y.R(-.023f,.031f),strawColor[i%7],true,(Y*.28f+side.normalized*s).normalized);
        }
        for(int i=0;i<42;i++){
            float s=i%2==0?1:-1;
            Vector3 a=i<22 ? V(y.R(-.49f,.49f),.602f,y.R(-.31f,.31f)) : V(.487f*s,y.R(.064f,.55f),y.R(-.311f,.311f));
            Vector3 tip=a+axis*y.R(.014f,.126f)*s+Y*y.R(i<22?.021f:-.082f,.084f)+side*y.R(-.093f,.086f);
            y.Blade(a,a+side*y.R(.006f,.025f),tip,strawColor[i%7],true,Y);
        }
    }

    static void FarmTraces(Yard y){
        DyingElm(y,P(7.13f,-.064f,-5.143f));
        RedTractor(y,P(-7.715f,.005f,-9.51f));
        ServiceDrop(y);
        FarmWeeds(y);
        y.rng=new System.Random(63607);
        AbandonedRooms(y);
        LastShift(y);
        RecoveryHardware(y);
    }

    static void RecoveryHardware(Yard y){
        Vector3 o=P(-5.96f,0,-20.4f);
        const string steel="777568",shadow="383831",worn="847a68";
        for(int s=-1;s<=1;s+=2){
            Quaternion r=Quaternion.Euler(0,s*-21f,0);
            Vector3 door=o+P(3.61f,1.766f,s*1.403f);
            Vector3 D(float x,float h,float side)=>door+r*P(x,h,side*s);
            for(int j=-1;j<=1;j+=2){
                y.BoxQ(D(.581f*j,0,-.078f),P(.072f,1.692f,.067f),r,steel,10,step:2);
                y.BoxQ(D(0,.771f*j,-.083f),P(1.263f,.074f,.077f),r,steel,10);
                y.BoxQ(D(.103f,.442f*j,-.076f),P(.986f,.053f,.047f),r,shadow,10);
                y.BoxQ(D(-.579f,.536f*j,-.117f),P(.207f,.122f,.057f),r,worn,10);
                var bolt=D(-.684f,.542f*j,-.109f);
                y.Tube(bolt-Y*.122f,bolt+Y*.122f,.046f,.047f,shadow,10,7);
                y.BoxQ(D(.398f,.552f*j,.086f),P(.129f,.115f,.044f),r,steel,10);
            }
            y.Tube(D(.396f,-.813f,.107f),D(.396f,.782f,.107f),.038f,.038f,steel,10,7);
            y.Rod(D(.402f,-.104f,.129f),D(.097f,-.222f,.165f),.046f,shadow);
            y.BoxQ(D(.086f,-.061f,-.096f),P(.602f,.262f,.044f),r,"525747",10);
            y.Rod(D(.044f,-.069f,-.166f),D(.314f,-.069f,-.166f),.039f,worn,10);
            y.Box(o+P(.907f,2.812f,1.287f*s),P(4.134f,.093f,.107f),shadow,10,step:4.3f);
            y.Box(o+P(.907f,.942f,1.287f*s),P(4.118f,.096f,.112f),steel,10,step:4.3f);
            for(int i=0;i<9;i++)
                y.Box(o+P(-.921f+.461f*i,1.041f,s*1.327f),P(.299f,.055f,.014f),
                    i%2==1?"a65d4a":"c1bca3",10);
            var cab=o+P(-2.601f,2.119f,s*1.544f);
            y.Rod(cab,o+P(-2.436f,2.266f,s*1.11f),.042f,shadow);
            y.Box(cab,P(.118f,.376f,.204f),shadow,11);
            y.Box(cab+X*.062f,P(.012f,.327f,.167f),"74817b",10);
            y.Box(o+P(-1.642f,1.492f,s*1.243f),P(.273f,.062f,.041f),shadow,10);
            y.Box(o+P(-1.55f,.548f,s*1.342f),P(.674f,.074f,.275f),steel,10);
        }
        y.Box(o+P(3.616f,.662f,0),P(.519f,.113f,2.65f),shadow,10,step:3);
        for(int k=-3;k<=3;k++)
            y.Box(o+P(3.86f,.668f,k*.389f),P(.047f,.062f,.228f),k%2==0?"b6ab8d":"934639",10);
        var box=o+P(3.714f,1.28f,0);
        y.Box(box+Y*.273f,P(.419f,.024f,.453f),worn,10);
        for(int i=0;i<3;i++)y.Box(box+P(.19f,-.156f+i*.034f,0),P(.033f,.016f,.211f),shadow,10);
        y.Wire(box+P(-.095f,.019f,.158f),o+P(3.12f,1.431f,.524f),.231f,.034f,"2c2925",7);
    }

    static void LastShift(Yard y){
        // Hanging canvas work coat next to the abandoned tack. Fold lines follow the weight of the sleeves.
        var collar=P(-5.071f,2.387f,25.941f);
        for(int s=-1;s<2;s+=2){
            var shoulder=collar+P(.207f*s,-.202f,.013f);
            var elbow=shoulder+P(.132f*s,-.327f,-.058f);
            var cuff=elbow+P(s==1?-.03f:.101f,-.357f,-.158f);
            y.Tube(shoulder,elbow,.103f,.089f,"89603a",2,7);
            y.Tube(elbow,cuff,.096f,.064f,"795237",2,7);
            y.Tube(Vector3.Lerp(elbow,cuff,.706f),Vector3.Lerp(elbow,cuff,.86f),.081f,.075f,"b4a67d",2,7);
            y.Rod(collar,shoulder,.062f,"725439");
            y.Rod(collar+P(.006f*s,-.034f,-.113f),collar+P(.081f*s,-.98f,-.124f),.042f,"604431");
            y.Box(collar+P(.139f*s,-.659f,-.172f),P(.136f,.149f,.029f),"644931",2);
            y.Box(collar+P(.139f*s,-.571f,-.182f),P(.148f,.051f,.028f),"a57943",2);
        }
        for(int j=0;j<9;j++){
            float u=(j-4)*.056f;
            float z=(j%2==1?-.12f:-.147f)+Mathf.Abs(u)*.112f;
            float h=.886f+.06f*Mathf.Sin(j*1.38f);
            var a=collar+P(u,-.087f-Mathf.Abs(u)*.42f,z);
            y.Plane(a-Y*h*.5f,-X*.07f,Y*h,j%3==0?"8a603a":"a77844",2,.843f);
            y.Plane(a+P(0,-.279f+Mathf.Abs(u)*.42f,-.015f),-X*.069f,Y*.074f,"b3aa82",2);
        }
        // A pair of leaning pallets, a hay fork and a wall rail to break up the empty side wall.
        for(int k=0;k<2;k++){
            Vector3 at=P(-7.926f+k*.121f,.027f,20.011f+k*1.065f);
            var slope=P(-.225f,1.311f,k==0?.147f:-.111f);
            for(int j=-1;j<2;j++)y.Rod(at+Z*j*.398f,at+slope+Z*j*.398f,.071f,"716049",13);
            for(int j=0;j<8;j++){
                if(k==1&&j==4)continue;
                var a=at+slope*((j+.46f)/8f)+X*.07f;
                y.BoxQ(a,P(.051f,.117f,1.047f),Quaternion.Euler(k==0?6:-4,0,9),j%3==0?"907856":"867256",13);
            }
        }
        var foot=P(-7.657f,.044f,21.31f);
        var neck=foot+P(-.091f,.34f,.077f);
        y.Rod(neck,neck+P(-.443f,1.594f,.336f),.042f,"c19a68",13);
        y.Rod(neck-Z*.18f,neck+Z*.18f,.039f,"685e4c");
        for(int i=-2;i<=2;i++)y.Rod(neck+Z*i*.078f,foot+Z*i*.09f,.022f,"655849",10);
        // Weathered distribution panel on the pump-house wall and drain runs behind the tanks.
        var panel=P(-23.173f,1.847f,1.091f);
        y.Box(panel,P(.214f,1.282f,1.054f),"6d7567",10);
        y.Box(panel+X*.124f,P(.045f,1.154f,.919f),"555e56",10);
        for(int i=-1;i<=1;i++){
            var p=panel+P(.163f,.297f,i*.224f);
            y.Tube(p,p+X*.039f,.084f,.082f,"b9bca2",10,9);
            y.Rod(p+X*.043f,p+P(.043f,.043f,i*.031f),.018f,"4e342a");
            y.Tube(panel+P(.026f,.591f,i*.169f),panel+P(.026f,1.47f,i*.169f),.041f,.041f,Iron,10,7);
            y.Rod(panel+P(.172f,-.201f,i*.211f),panel+P(.192f,-.329f,i*.211f),.079f,"392c24");
        }
        for(int j=0;j<2;j++){
            var a=P(-23.102f,.688f+.248f*j,-1.324f);
            y.Tube(a,a+Z*4.996f,.071f,.071f,j==0?"91563a":"677061",10,7);
            for(int i=0;i<4;i++)y.Tube(a+Z*(.399f+i*1.224f),a+Z*(.467f+i*1.224f),.101f,.102f,Iron,10,7);
        }
        // A feed-store dust cloth left hanging above a bank of torn enclosure doors.
        for(int j=0;j<10;j++){
            float t=(j-4.5f)*.132f;
            var top=P(21.42f+(j%2==0?.015f:-.027f),2.389f,-2.049f+t);
            float fall=.87f+.13f*Mathf.Sin(j*1.266f)+t*.548f;
            var fold=P(.035f*Mathf.Sin(j*1.55f),fall,.058f);
            string c=j%2==0?"8b7858":"a4906c";
            y.Plane(top+X*.385f,X*.834f,-Z*.139f,c,2,.63f);
            y.Plane(top-fold*.5f,Z*.143f,fold,c,2,.771f);
            y.Plane(top-fold*.912f-X*.012f,Z*.141f,Y*.029f,"684739",2);
        }
    }

    static void ServiceDrop(Yard y){
        // The rusted transformer and the lower, slack service cable break the repeated pole rhythm.
        Vector3 origin=P(-8.63f,0,-12.4f);
        var tank=origin+P(.13f,5.98f,.39f);
        y.Tube(tank-Y*.32f,tank+Y*.404f,.284f,.286f,"898778",10,13);
        y.Tube(tank+Y*.378f,tank+Y*.447f,.311f,.302f,"665d4e",10,13);
        for(int i=-1;i<=1;i+=2){
            var pin=tank+P(i*.116f,.444f,.027f);
            y.Tube(pin,pin+Y*.165f,.048f,.033f,"a7a391",10,7);
            y.Wire(origin+P(i*1.059f,7.49f,0),pin+Y*.149f,.251f,.022f,"262321",5);
            y.Rod(origin+P(0,6.563f,0),origin+P(i*1.032f,7.24f,0),.057f,Iron);
        }
        var hook=P(12.66f,4.49f,-8.985f);
        y.Rod(hook-Y*.95f,hook+Y*.24f,.084f,"655e50",10);
        y.Wire(origin+P(1.059f,7.482f,0),hook+Y*.198f,1.026f,.036f,"252725",16);
        y.Wire(origin+P(1.034f,7.33f,0),hook+Y*.015f,1.216f,.023f,"312d28",16);
        y.Wire(tank-Y*.23f,P(-13.46f,3.967f,-9.05f),.86f,.029f,"28241f",8);
        var p=P(-10.33f,6.61f,8.41f);
        y.Wire(p,P(-4.73f,6.956f,13.76f),1.18f,.034f,"302a24");
        y.Wire(P(11.3f,6.89f,7.9f),P(7.4f,5.5f,13.764f),.919f,.025f,"332a20");
    }

    static readonly string[] bark={"493f35","4f4437","534638","52483e","5d5142","514437"};
    static void DyingElm(Yard y,Vector3 origin){
        // Hand-shaped windward scaffold. The lighter distal twigs each divide along
        // their own bend instead of repeating a radial branch pattern.
        int seed=0;
        void Spray(Vector3 o,Vector3 velocity,int depth,float size){
            Vector3 d=velocity.normalized;
            var bent=(velocity+P(y.R(-.38f,.22f),y.R(-.28f,.38f),y.R(-.35f,.35f))).normalized;
            Vector3 turn=o+(bent+d)*velocity.magnitude*.27f;
            Vector3 tip=turn+bent*velocity.magnitude*.54f;
            int k=(++seed)%6;
            if(depth>=2){
                y.Tube(o-d*.04f,turn+d*.027f,size,size*.71f,bark[k],9,5);
                y.Tube(turn-d*.028f,tip,size*.77f,size*.43f,bark[(k+1)%6],9,5);
            } else {
                turn=Vector3.Lerp(o,tip,.53f);
                float line=Mathf.Max(depth==0?.011f:.016f,size);
                Vector3 r=Vector3.Cross(bent,Z).normalized*line;
                Vector3 h=Vector3.Cross(bent,r).normalized*line;
                y.Blade(o-r,o+r,tip,bark[k],true,Y);
                y.Blade(o-h,o+h,tip,bark[(k+2)%6],true,X);
            }
            if(depth<=0)return;
            var dir=Quaternion.Euler(y.R(-39,28),y.R(-44,41),y.R(-36,44))*bent;
            float length=velocity.magnitude;
            Spray(tip,(dir+P(-.13f,.175f,.035f)).normalized*length*y.R(.61f,.85f),depth-1,size*.58f);
            Vector3 axis=Vector3.Cross(bent,P(y.R(-1,1),y.R(-1,1),y.R(-1,1))).normalized;
            Spray(Vector3.Lerp(turn,tip,y.R(.03f,.71f)),(axis*.89f+bent*.397f+Y*.33f-X*.08f).normalized*
                length*y.R(.51f,.89f),depth-1,size*.461f);
        }
        void Limb(float a,float b,int forks,params Vector3[] pts){
            for(int i=1;i<pts.Length;i++){
                float r0=Mathf.Lerp(a,b,(i-1f)/(pts.Length-1));
                float r1=Mathf.Lerp(a,b,i/(pts.Length-1f));
                Vector3 start=origin+pts[i-1],end=origin+pts[i],v=(end-start).normalized;
                int n=r0>.28f?10:r0>.108f?8:6;
                string barkTone=bark[seed++%6];
                Vector3 before=i>1 ? origin+pts[i-2] : start-(end-start);
                Vector3 after=i+1<pts.Length ? origin+pts[i+1] : end+(end-start);
                Vector3 middle=(start+end)*.5f+((start-before)-(after-end))*.0625f;
                float rm=(r0+r1)*.5f;
                if(a>.1f){
                    y.Tube(start-v*r0*.4f,middle+v*rm*.158f,r0,rm,barkTone,9,n,false,.88f,.54f);
                    y.Tube(middle-v*rm*.158f,end+v*r1*.376f,rm,r1,barkTone,9,n,false,.88f,.54f);
                }else y.Tube(start-v*r0*.4f,end+v*r1*.374f,r0,r1,barkTone,9,n,false,.88f,.54f);
                if(i>=2&&forks>0){
                    float s=(i+seed)%2==0?1:-1;
                    var lateral=P(v.y*s,-v.x*s,y.R(-.53f,.49f));
                    Spray(Vector3.Lerp(start,end,y.R(.29f,.76f)),
                        (.43f*v+lateral+P(-.23f,.55f,0)).normalized*y.R(.64f,1.28f),forks-1,r0*.327f);
                }
            }
            if(forks>0)Spray(origin+pts[pts.Length-1],(pts[pts.Length-1]-pts[pts.Length-2]).normalized*y.R(.82f,1.33f),forks,b*.913f);
        }
        for(int i=0;i<9;i++){
            var dir=Quaternion.Euler(0,i*41+y.R(-9,9),0)*X;
            Limb(.279f,.018f,0,P(0,.47f,0),dir*y.R(.44f,.88f)+Y*.186f,dir*y.R(.93f,1.71f)+Y*.039f);
        }
        Limb(.657f,.242f,0,P(.05f,-.14f,0),P(-.176f,1.284f,-.08f),P(.166f,2.34f,.078f),
            P(.14f,3.25f,.18f),P(-.617f,4.19f,.043f),P(-1.024f,5.63f,.24f),P(-1.82f,6.36f,.27f));
        Limb(.306f,.064f,3,P(-1.74f,6.209f,.27f),P(-2.04f,7.41f,.87f),P(-1.894f,8.63f,.85f),
            P(-2.634f,9.57f,1.102f),P(-2.924f,10.79f,1.3f),P(-3.828f,11.81f,1.258f));
        Limb(.279f,.06f,3,P(-1.01f,5.41f,.174f),P(-2.18f,5.697f,-.104f),P(-3.288f,6.21f,-.06f),
            P(-4.62f,6.36f,.14f),P(-5.21f,6.938f,.06f),P(-6.603f,7.19f,.28f));
        Limb(.17f,.056f,3,P(-3.11f,6.127f,0),P(-3.74f,7.366f,-.37f),P(-4.713f,7.959f,-.751f),P(-5.202f,9.016f,-.756f));
        Limb(.15f,.056f,2,P(-4.45f,6.358f,.11f),P(-5.49f,6.12f,-.56f),P(-6.34f,6.383f,-1.16f),P(-7.81f,6.162f,-1.1f));
        Limb(.367f,.067f,3,P(.151f,2.799f,.107f),P(1.01f,3.924f,-.048f),P(1.36f,5.188f,-.12f),
            P(1.129f,6.308f,-.481f),P(1.689f,7.66f,-.916f),P(1.341f,8.96f,-1.103f),P(1.75f,9.805f,-1.372f));
        Limb(.234f,.061f,3,P(1.24f,5.01f,-.068f),P(2.37f,5.778f,.24f),P(3.32f,5.65f,.41f),P(4.337f,6.43f,.197f),P(5.44f,6.73f,.091f));
        Limb(.171f,.044f,3,P(1.524f,7.34f,-.884f),P(2.496f,7.78f,-.524f),P(2.931f,8.69f,-.227f),P(3.733f,9.974f,-.29f));
        Limb(.219f,.046f,3,P(-.446f,4.008f,.097f),P(-.117f,5.29f,1.167f),P(-.37f,6.27f,2.281f),P(-.124f,7.333f,3.203f),P(-1.524f,8.473f,3.828f));
        Limb(.226f,.053f,3,P(-.913f,5.082f,.144f),P(-.366f,6.427f,-.819f),P(-.559f,7.376f,-1.59f),P(-.21f,8.516f,-1.83f),P(-.882f,9.684f,-2.21f));
        Limb(.119f,.032f,2,P(-1.97f,8.346f,.888f),P(-3.423f,8.781f,.312f),P(-4.246f,9.78f,.66f),P(-5.721f,10.45f,1.206f));
        Limb(.206f,.045f,2,P(.156f,3.236f,.116f),P(1.551f,3.483f,1.1f),P(2.16f,3.297f,1.95f),P(3.035f,3.828f,2.699f));
        // A torn bough near the trunk and grey, curling strips of bark.
        Limb(.236f,.137f,0,P(-.07f,2.413f,-.067f),P(-.618f,2.78f,-.521f),P(-.929f,3.267f,-.664f));
        for(int i=0;i<12;i++){
            var d=Quaternion.Euler(0,i*30,0)*X;
            var a=origin+P(-.926f,3.249f,-.66f)+d*.097f;
            y.Blade(a,a+Z*.06f,a+P(y.R(-.213f,-.03f),y.R(.06f,.339f),-.066f),"96805c");
        }
        for(int i=0;i<13;i++){
            var n=Quaternion.Euler(0,i*28.13f,0)*X;
            var side=Vector3.Cross(n,Y);
            var a=origin+n*.54f+P(-.12f,1.22f,0);
            y.Blade(a-side*.089f,a+side*.064f,origin+n*.729f+Y*.04f,bark[i%6],true,n);
        }
    }

    static void RedTractor(Yard y,Vector3 center){
        // A small early open-cab row-crop tractor, left with its steering kicked over.
        var rot=Quaternion.Euler(0,13,0);
        Vector3 V(float x,float h,float z)=>center+rot*P(x,h,z);
        const string red="aa4432",rust="873829",chip="c36443",dark="3e362d",iron="645e52",rubber="292824",milk="d1bb8c";
        void Block(float x,float h,float z,float l,float t,float w,string c,int tex=10,float angle=0){
            y.BoxQ(V(x,h,z),P(l,t,w),rot*Quaternion.Euler(0,0,angle),c,tex,false,.68f,.65f,step:4);
        }
        void Pipe(Vector3 a,Vector3 b,float width,string col,int n=7){
            y.Tube(a,b,width,width,col,10,n);
        }
        void Wheel(Vector3 hub,float r,float w,int s,bool big,bool bent){
            var turn=bent?rot*Quaternion.Euler(-16,27,4):rot;
            var lateral=turn*(Z*s);var axle=hub+lateral*(w*.5f);
            int sides=big?19:14;
            var lip=hub+lateral*(w*.396f);
            y.Tube(hub-lateral*w*.404f,lip,r*.947f,r*.947f,rubber,-1,sides,false,.94f);
            y.Tube(lip,axle,r*.948f,r*.816f,"34332e",-1,sides,false,.95f);
            y.Tube(axle,axle+lateral*.026f,r*.578f,r*.533f,"8d7451",10,sides);
            y.Tube(axle+lateral*.027f,axle+lateral*.045f,r*.503f,r*.417f,"c6ae80",10,sides);
            y.Tube(axle+lateral*.046f,axle+lateral*.084f,r*.23f,r*.167f,rust,10,10);
            y.Tube(axle+lateral*.084f,axle+lateral*.128f,r*.147f,r*.138f,iron,10,8);
            for(int j=0;j<6;j++){
                var v=turn*Quaternion.Euler(0,0,j*60)*Y*r*.314f;
                Pipe(axle+lateral*.044f+v,axle+lateral*.069f+v,big?.026f:.018f,dark,5);
            }
            for(int k=0;k<sides;k++){
                var spin=turn*Quaternion.Euler(0,0,k*360f/sides);
                if(big){
                    for(int a=-1;a<=1;a+=2){
                        var p=hub+spin*(Y*r*.963f+Z*a*w*.21f+X*a*.035f);
                        y.BoxQ(p,P(.077f,.076f,w*.598f),spin*Quaternion.Euler(0,a*39,0),
                            (k+a)%5==0?"504637":"34322b",-1,rough:.94f);
                    }
                }else y.BoxQ(hub+spin*Y*(r*.967f),P(.044f,.041f,w*.834f),spin*Quaternion.Euler(0,7,0),"39342e",11);
            }
        }
        Block(-.042f,.628f,0,2.862f,.254f,.586f,dark);
        Pipe(V(-.881f,.724f,-.737f),V(-.881f,.724f,.737f),.15f,"474136",9);
        Pipe(V(1.137f,.45f,-.732f),V(1.137f,.45f,.77f),.085f,"5e5343");
        Block(1.178f,.545f,0,.374f,.298f,.486f,iron);
        Block(.633f,.891f,0,1.447f,.388f,.63f,"4d473b");
        Block(.671f,1.257f,0,1.633f,.35f,.701f,"be5037");
        Block(.622f,1.474f,0,1.54f,.113f,.596f,"cb5d40");
        for(int s=-1;s<=1;s+=2){
            Wheel(V(-.874f,.733f,s*.707f),.77f,.379f,s,true,false);
            Wheel(V(1.147f,s<0?.401f:.445f,s*.618f),.449f,.235f,s,false,s<0);
            // Shoulder bevel, faded factory stripe, punched vents and surviving fender arcs.
            y.BoxQ(V(.64f,1.444f,s*.319f),P(1.554f,.117f,.114f),rot*Quaternion.Euler(42,0,0),chip,10);
            Block(.715f,1.353f,s*.354f,1.487f,.056f,.015f,milk);
            Block(.022f,1.223f,s*.353f,.213f,.111f,.016f,rust);
            for(int j=0;j<11;j++) Block(.657f+.059f*j,1.185f,s*.354f,.024f,.17f,.014f,"4b2a1d",10,-14);
            Block(-.844f,1.081f,s*.463f,1.062f,.61f,.059f,rust);
            Block(-.89f,1.57f,s*.591f,.968f,.059f,.403f,red,10);
            Block(-1.438f,1.458f,s*.591f,.343f,.074f,.407f,rust,10,38);
            Block(-.335f,1.475f,s*.591f,.297f,.071f,.413f,red,10,-41);
            Block(-.799f,1.6f,s*.663f,.469f,.018f,.028f,"ca7153");
            Block(-.269f,.626f,s*.459f,.675f,.064f,.331f,"564a3a");
            Block(-.237f,.418f,s*.621f,.463f,.049f,.182f,iron);
            for(int a=-1;a<=1;a+=2)Block(-.233f+a*.187f,.517f,s*.537f,.043f,.202f,.041f,"3f3a30");
            var lamp=V(1.219f,1.399f,s*.42f);
            Pipe(lamp-rot*X*.105f,lamp+rot*X*.084f,.123f,rust,11);
            Pipe(lamp+rot*X*.068f,lamp+rot*X*.105f,.111f,iron,11);
            Pipe(lamp+rot*X*.108f,lamp+rot*X*.116f,.084f,s<0?"d6c494":"736343",11);
            for(int j=0;j<4;j++){
                var a=V(.04f+j*.137f,.962f,s*.313f);
                var b=a+rot*P(.034f,-.176f,s*.102f);
                Pipe(a,b,.041f,"39332c");
                Pipe(b,b+rot*X*.121f,.041f,"746552");
            }
            for(int j=0;j<18;j++){
                var a=V(y.R(-.042f,1.341f),y.R(1.108f,1.424f),s*.365f);
                y.Blade(a,a+rot*X*y.R(.023f,.124f),a+Y*y.R(.006f,.029f),j%3==0?"6c3928":"995838",true,rot*(Z*s));
            }
        }
        Block(1.451f,1.01f,0,.14f,.801f,.682f,rust);
        Block(1.537f,1.043f,0,.037f,.647f,.591f,"282721");
        for(int j=-6;j<=6;j++){
            Block(1.562f,1.04f,j*.042f,.026f,.585f,.017f,j%3==0?"aca183":"8f8066");
        }
        Block(1.579f,1.084f,0,.034f,.092f,.157f,red);
        Block(1.579f,.603f,0,.188f,.133f,.963f,"685744");
        Block(-1.461f,.454f,0,.38f,.087f,.264f,iron);
        // Slumped vinyl seat, instrument pod, gear stick and thin steering wheel.
        Block(-.917f,1.172f,0,.235f,.557f,.188f,iron);
        Block(-.902f,1.375f,0,.475f,.116f,.478f,"413a31",11,-7);
        Block(-1.145f,1.538f,0,.094f,.398f,.479f,"514234",11,11);
        Block(-.173f,1.268f,0,.212f,.416f,.536f,rust,10,9);
        var hand=V(-.408f,1.62f,0);
        Pipe(V(-.136f,1.262f,0),hand,.034f,iron);
        Vector3 RimPt(int i)=>hand+rot*Quaternion.Euler(0,0,31)*Quaternion.Euler(0,i*30,0)*Z*.214f;
        for(int j=0;j<12;j++){
            y.Rod(RimPt(j),RimPt(j+1),.025f,"28271f");
            if(j%4==0)y.Rod(RimPt(j),hand,.019f,iron);
        }
        Pipe(V(-.453f,.756f,-.207f),V(-.48f,1.175f,-.252f),.017f,iron);
        Pipe(V(-.48f,1.158f,-.252f),V(-.48f,1.22f,-.252f),.039f,dark,8);
        Pipe(V(.42f,1.495f,-.184f),V(.42f,2.44f,-.184f),.053f,"52453b",9);
        Pipe(V(.42f,1.641f,-.184f),V(.42f,2.228f,-.184f),.102f,"53473b",10);
        Pipe(V(.42f,2.435f,-.184f),V(.336f,2.526f,-.184f),.055f,"372e27",8);
        Pipe(V(.998f,1.48f,.157f),V(.998f,1.757f,.157f),.047f,iron);
        y.Tube(V(.998f,1.746f,.157f),V(.998f,1.808f,.157f),.128f,.085f,iron,10,9);
        // A ground stain follows the old chassis rather than the eye line.
        for(int i=0;i<11;i++){
            Vector3 a=V(y.R(-1.26f,1.24f),-.033f,y.R(-.63f,.63f));
            y.Blade(a-rot*X*y.R(.15f,.57f),a+rot*X*.434f,a+rot*Z*y.R(.18f,.49f),"413b31",true,Y);
        }
    }

    static void WeatheredBarn(Yard y){
        const string trim="bfab8d",soot="302b24",dull="695342",faded="8a5944";
        // A worn threshold, track and double hangers keep the door panels on the facade.
        y.Box(P(0,.025f,13.664f),P(4.112f,.046f,.352f),"74695c",10,step:3);
        for(int s=-1;s<=1;s+=2){
            float x=s*4.24f;
            for(int j=-1;j<=1;j+=2) {
                float roller=x+j*1.491f;
                y.Box(P(roller,3.941f,13.484f),P(.106f,.529f,.043f),"463b2f",10);
                y.Tube(P(roller,4.192f,13.461f),P(roller,4.192f,13.531f),.127f,.131f,soot,10,10);
                y.Box(P(roller,4.193f,13.444f),P(.075f,.078f,.038f),Iron,10);
            }
            for(int j=0;j<13;j++){
                float dx=x-1.806f+j*.301f;
                y.Plane(P(dx,1.997f,13.648f),-X*.016f,Y*3.78f,j%3==0?"5a4032":"6e503c",step:4);
                var a=P(dx,.134f,13.643f);
                var rise=y.R(.045f,.25f);
                y.Plane(a+Y*rise*.5f,-X*.067f,Y*rise,j%3==0?"70523b":"79553a",2);
            }
            var handle=P(s*2.627f,1.35f,13.555f);
            y.Rod(handle-.19f*Y,handle+.19f*Y,.046f,soot);
            for(int i=-1;i<=1;i+=2)y.Rod(handle+i*.172f*Y,handle+i*.172f*Y+Z*.11f,.042f,Iron);
            y.Box(P(s*8.368f,2.297f,13.796f),P(.223f,4.564f,.196f),trim,13,step:3.3f);
            y.Box(P(s*7.308f,.292f,13.83f),P(2.04f,.581f,.211f),"74695c",1,step:4);
            y.Rod(P(0,9.886f,13.171f),P(5.46f*s,7.658f,13.171f),.173f,trim,13,depth:.234f);
            y.Rod(P(5.46f*s,7.658f,13.171f),P(8.884f*s,4.21f,13.171f),.154f,"aa9273",13,depth:.236f);
            y.Rod(P(s*5.43f,7.547f,13.782f),P(s*5.43f,7.547f,13.166f),.174f,dull,13);
            for(int j=0;j<7;j++){
                float xx=s*(2.72f+j*.76f);
                float top=xx*s<5.37f?9.83f-xx*s*.416f:7.595f-(xx*s-5.37f)*.935f;
                y.Box(P(xx,(4.72f+top)*.5f,13.858f),P(.052f,top-4.718f,.048f),j%2==1?faded:"9d654b",13,step:3);
            }
        }
        // High hay door, one shutter shoved to the left, split and missing boards.
        float bay=-.318f;
        y.Box(P(bay,6.756f,13.833f),P(3.04f,2.367f,.122f),"171b19",11,step:2.9f);
        for(int k=0;k<7;k++){
            if(k==1||k==2)continue;
            float x=bay-1.135f+k*.373f;
            y.Box(P(x,6.71f,13.742f),P(.069f,2.078f,.053f),"4b3a2d",13,step:3);
        }
        y.Box(P(bay,6.183f,13.703f),P(2.943f,.103f,.064f),dull,13,step:3.5f);
        y.Box(P(bay,7.329f,13.703f),P(2.96f,.082f,.064f),dull,13,step:3.5f);
        for(int s=-1;s<=1;s+=2){
            y.Box(P(bay+s*1.49f,6.736f,13.642f),P(.159f,2.428f,.172f),trim,13,step:3);
            y.Box(P(bay,6.736f+s*1.142f,13.641f),P(3.16f,.166f,.188f),trim,13,step:4);
        }
        var panel=P(bay-1.923f,6.718f,13.485f);
        y.Box(panel,P(1.507f,2.313f,.114f),"845343",3,turn:1,step:3);
        for(int k=0;k<6;k++)y.Box(panel+P(-.686f+k*.27f,0,-.072f),P(.035f,2.261f,.045f),dull,13,step:3);
        y.Rod(panel+P(-.697f,-1.038f,-.121f),panel+P(.651f,.935f,-.121f),.134f,"97775d",13);
        y.Box(P(-1.103f,7.941f,13.394f),P(5.421f,.061f,.101f),soot,10,step:6);
        var tip=P(bay,8.683f,12.048f);
        y.Box(tip+Z*.997f,P(.217f,.254f,2.148f),Wood,13,step:3);
        y.Rod(tip+Z*1.791f-Y*.662f,tip+Z*.329f-Y*.066f,.152f,dull,13);
        y.Tube(tip-X*.088f-Y*.261f,tip+X*.088f-Y*.261f,.186f,.186f,soot,10,11);
        y.Wire(tip-Y*.383f,tip+P(-.054f,-2.004f,.064f),.026f,.026f,"756447",4);
        var end=tip+P(-.054f,-2.004f,.064f);
        y.Rod(end,end+P(.061f,-.107f,0),.033f,Iron);
        y.Rod(end+P(.061f,-.107f,0),end+P(.128f,-.026f,0),.033f,Iron);
        FarmPlate(y,P(3.35f,5.267f,13.677f),0,1.952f,.504f,"BARN","bfad93","784b39");
        // Ridge vent with a pitched cap and a thin, off-axis weathervane.
        var c=P(0,9.537f,17.164f);
        y.Box(c+Y*.743f,P(1.722f,1.578f,1.939f),"817667",2,turn:1,step:3);
        for(int s=-1;s<=1;s+=2){
            y.Box(c+P(0,.991f,s*.982f),P(1.362f,.841f,.046f),soot,11,step:3);
            y.Box(c+P(s*.877f,.991f,0),P(.054f,.842f,1.613f),soot,11,step:3);
            for(int j=0;j<5;j++){
                y.Box(c+P(0,.694f+j*.156f,s*1.04f),P(1.379f,.059f,.104f),dull,13,step:3);
                y.Box(c+P(s*.953f,.694f+j*.156f,0),P(.114f,.059f,1.617f),dull,13,step:3);
            }
        }
        y.Box(c+Y*1.523f,P(2.164f,.113f,2.232f),"685546",13,step:3);
        Vector3 peak=c+Y*2.459f;
        for(int i=0;i<4;i++){
            Vector3 a=c+Y*1.576f+Quaternion.Euler(0,90*i,0)*P(1.102f,0,1.102f);
            Vector3 b=c+Y*1.576f+Quaternion.Euler(0,90*(i+1),0)*P(1.102f,0,1.102f);
            y.Blade(a,b,peak,i%2==0?"605a4c":"45493f",true,Y);
            y.Rod(a,peak,.04f,"756858");
        }
        y.Rod(peak-Y*.019f,peak+Y*.963f,.041f,soot);
        Vector3 bar=peak+Y*.663f;
        y.Rod(bar-X*.671f,bar+X*.741f,.039f,soot);
        y.Blade(bar-X*.756f,bar-X*.451f+Y*.126f,bar-X*.473f-Y*.125f,soot);
        y.Blade(bar+X*.38f,bar+X*.762f+Y*.165f,bar+X*.653f-Y*.125f,soot);
    }

    static void ServiceFacades(Yard y,Vector3 o,int s){
        bool pump=s<0;
        Vector3 F(float along,float height,float outwards=0)=>o+P(-s*(5.306f+outwards),height,along);
        const string drab="635a49",patina="6c6957",rust="80482e";
        for(int k=-1;k<=1;k+=2){
            y.Box(F(k*4.28f,.175f,.126f),P(.112f,.37f,5.54f),pump?"7c7669":"6a6155",1,step:3.4f);
            y.Box(F(k*4.25f,3.09f,.14f),P(.119f,.083f,5.72f),"726753",10,step:3);
            var sill=F(k*4.62f,1.185f,.217f);
            if(k>0 && pump || k<0 && !pump){
                y.Rod(sill+P(-s*.133f,.338f,-1.266f),sill+P(-s*.133f,1.519f,1.321f),.085f,Wood,2,depth:.242f);
                y.Rod(sill+P(-s*.13f,1.194f,-1.364f),sill+P(-s*.134f,.858f,1.287f),.082f,"927459",2,depth:.181f);
            }else{
                var a=F(k*4.62f-.866f,1.788f,.201f);
                y.Blade(a-Z*.25f-Y*.266f,a+Z*.259f-Y*.241f,a+P(0,.17f,.019f),"101715",true,-X*s);
                y.Blade(a+Y*.261f-Z*.231f,a+Y*.268f+Z*.209f,a-Y*.247f+Z*.096f,"1d1f1b",true,-X*s);
            }
            for(int j=0;j<10;j++){
                var a=F(k*y.R(1.7f,6.97f),3.036f,.147f);
                float length=y.R(.064f,.369f);
                y.Plane(a-Y*length*.5f,Z*s*y.R(.012f,.041f),Y*length,pump?"675246":"706351",10);
            }
        }
        var down=F(pump?6.67f:-6.773f,0,.237f);
        y.Tube(down+Y*.301f,down+Y*3.525f,.063f,.082f,patina,10,8);
        y.Tube(down+Y*.308f,down-X*s*.297f+Y*.121f,.069f,.073f,"5c5343",10,8);
        for(int k=0;k<3;k++)y.Box(down+Y*(.52f+1.34f*k),P(.151f,.054f,.193f),rust,10);
        if(pump){
            // Raised brick flue, banded masonry cap and the feed from the power pole.
            var a=o+P(1.924f,4.396f,-4.32f);
            y.Box(a+Y*1.884f,P(.932f,4.01f,1.077f),"988066",8,false,.5f,step:2.5f);
            y.Box(a+Y*3.701f,P(1.045f,.144f,1.199f),"94826a",8);
            y.Box(a+Y*3.973f,P(1.122f,.138f,1.312f),"786e60",1);
            y.Tube(a+Y*3.984f,a+Y*4.361f,.392f,.385f,"4a3d34",10,11);
            var box=F(-2.3f,1.416f,.214f);
            y.Box(box,P(.269f,.746f,.545f),"776d5b",10);
            y.Box(box-X*s*.16f,P(.073f,.646f,.465f),"57594f",10);
            y.Box(box-X*s*.21f+Y*.146f,P(.068f,.141f,.312f),"272a26",11);
            y.Tube(box+Y*.334f,box+Y*1.677f,.031f,.031f,Steel,10,6);
            y.Wire(box+Y*.266f,box+P(-s*.069f,.881f,-.709f),.847f,.042f,"312b23",7);
            for(int k=-1;k<=1;k+=2){
                var v=o+P(.614f+k*.283f,0,-7.241f);
                y.Tube(v+Y*.179f,v+Y*4.458f,.046f,.046f,Iron,10,7);
                if(k==1)for(int j=0;j<15;j++)y.Rod(v-X*.574f+Y*(.33f+j*.289f),v+Y*(.33f+j*.289f),.035f,Iron);
            }
        } else {
            // A long poultry-shed monitor with screened clerestory and two unequal ventilators.
            var cap=o+P(.322f,5.283f,.191f);
            y.Box(cap,P(3.227f,1.386f,13.793f),"91816b",4,step:3.7f);
            y.BoxQ(cap+Y*.794f,P(3.972f,.134f,14.29f),Quaternion.Euler(0,0,-5),"785946",4,step:3.4f);
            y.Box(cap+P(-1.643f,.248f,0),P(.103f,.614f,13.435f),"282e2c",11,step:4);
            for(int j=0;j<13;j++)y.Box(cap+P(-1.705f,.217f,-6.412f+j*1.073f),P(.047f,.684f,.095f),Tin,10);
            for(int j=0;j<3;j++)y.Box(cap+P(-1.731f,.007f+j*.191f,0),P(.095f,.046f,13.38f),"8b7c64",10,step:4);
            for(int j=0;j<2;j++){
                var v=cap+P(.457f,.722f,-4.43f+j*8.12f);
                float h=j==1?.658f:1.165f;
                y.Tube(v,v+Y*h,.331f,.328f,"6d695e",4,12);
                y.Tube(v+Y*h,v+Y*(h+.348f),.589f,.166f,"907966",10,12);
                var face=o+P(-3.24f+j*2.622f,2.133f,-7.198f);
                y.Box(face,P(2.052f,2.05f,.177f),"736953",10,step:3);
                y.Tube(face-Z*.09f,face-Z*.13f,.924f,.92f,"353830",11,16);
                for(int r=0;r<5;r++){
                    var dir=Quaternion.Euler(0,0,r*72)*Y;
                    var u=Vector3.Cross(dir,Z);
                    var m=face-Z*.155f;
                    y.Blade(m+u*.092f,m+dir*.871f-u*.225f,m+dir*.755f+u*.257f,"83796a",true,-Z);
                }
                y.Tube(face-Z*.149f,face-Z*.266f,.225f,.178f,Iron,10,9);
                for(int r=-3;r<=3;r++)y.Box(face+P(0,r*.245f,-.272f),P(1.894f,.041f,.046f),drab,10,step:2);
            }
        }
    }

    static readonly string[] ditchColors={"8c784e","777146","5c5c39","7e7951","827149","a28c62","706845"};
    static void FarmWeeds(Yard y){
        // Concentrate stems in drifts around sheltered edges and leave the muddy routes open.
        void Clump(Vector3 p,float h,int n){
            Vector3 wind=P(-.289f,0,.116f);
            for(int j=0;j<n;j++){
                float a=y.R(-3.15f,3.15f);
                Vector3 dir=P(Mathf.Sin(a),0,Mathf.Cos(a)),r=Vector3.Cross(dir,Y);
                var b=p+dir*y.R(.01f,.317f);
                float size=h*y.R(.54f,1.26f);
                var knee=b+(Y*.61f+dir*.207f+wind*.27f)*size;
                var tip=knee+(Y*y.R(.13f,.619f)+dir*.224f+wind*.434f)*size;
                var col=ditchColors[(j+Mathf.RoundToInt(size*11))%ditchColors.Length];
                float w=y.R(.008f,.021f);
                y.Blade(b-r*w,b+r*w,knee+r*w*.53f,col,true,Y);
                y.Blade(b-r*w,knee+r*w*.53f,knee-r*w*.548f,col,true,Y);
                y.Blade(knee-r*w*.548f,knee+r*w*.53f,tip,col,true,Y);
                if(j%6==0){
                    var top=tip+(tip-knee).normalized*size*.187f;
                    y.Blade(tip-r*.022f,tip+r*.021f,top,"b39761",true,Y);
                    y.Blade(tip-r*.013f,tip+r*.012f,tip+(dir*.112f+Y*.101f)*size,"a99160",true,Y);
                }
            }
        }
        for(int j=0;j<(Quest2?48:73);j++){
            int s=(j&1)==0?1:-1;
            float z=y.R(-19.8f,12.8f);
            if(Mathf.Abs(z+1.91f)<1.96f || z>2.21f && z<10.9f) continue;
            Clump(P(s*y.R(2.63f,4.91f),-.047f,z),y.R(.127f,.428f),6);
        }
        for(int j=0;j<44;j++){
            var t=j<23?P(-7.74f,0,-9.51f):P(7.13f,0,-5.143f);
            float a=j*2.3974f;
            var dir=P(Mathf.Sin(a)*(j<23?1.69f:1.011f),0,Mathf.Cos(a)*.826f);
            Clump(t+dir*y.R(.971f,1.51f)-Y*.046f,y.R(.203f,.723f),7);
        }
        for(int j=0;j<(Quest2?41:57);j++){
            int s=(j&1)==0?1:-1;
            var p=j<21?P(s*y.R(2.77f,8.471f),-.046f,y.R(12.48f,13.32f)):
                P(s*y.R(11.91f,12.47f),-.046f,-1.91f+(j%3==0?1:-1)*y.R(2.12f,6.69f));
            Clump(p,y.R(.328f,.896f),6);
        }
        // Ragged corn stubble outside the chicken sheds. Leaf knees turn back toward the wind.
        for(int j=0;j<57;j++){
            var c=P(y.R(13.24f,23.51f),-.046f,y.R(-19.61f,-9.41f));
            var h=y.R(.549f,1.45f);
            var tip=c+P(-.22f,h,.17f);
            y.Blade(c-X*.031f,c+X*.032f,tip,"a88e5e",true,Y);
            for(int i=0;i<3;i++){
                Vector3 b=Vector3.Lerp(c,tip,.24f+i*.209f);
                Vector3 d=Quaternion.Euler(0,i*141+j*35,0)*Z,r=Vector3.Cross(Y,d);
                var m=b+d*.263f+Y*h*.197f;
                y.Blade(b,m-r*.053f,m+r*.053f,"7f744a",true,Y);
                y.Blade(m-r*.053f,m+r*.053f,m+d*.323f-Y*y.R(.12f,.476f),"8d7950",true,Y);
            }
        }
    }

    static void AbandonedRooms(Yard y){
        const string steel="686a60",dark="393832",paper="cfc49d",rust="854433",handle="947653";
        void File(Vector3 a,float angle,bool marked){
            var q=Quaternion.Euler(0,angle,0);
            var u=q*X;var v=q*(-Z);
            y.Plane(a,u*.227f,v*.304f,paper);
            y.Plane(a+v*.109f+Y*.002f,u*.171f,v*.014f,marked?rust:"6c7063");
            for(int j=0;j<4;j++)y.Plane(a+v*(.058f-.029f*j)-u*.014f+Y*.002f,u*(j==3?.092f:.145f),v*.004f,"777363");
            y.Blade(a+u*.114f+v*.153f,a+u*.074f+v*.154f,a+u*.112f+v*.096f+Y*.023f,"a08c6b",true,Y);
        }
        void TinCan(Vector3 p,float r,float h,string c){
            y.Tube(p,p+Y*h,r,r,c,10,9);
            y.Tube(p+Y*h,p+Y*(h+.014f),r*1.017f,r,steel,10,9);
            y.Tube(p+Y*(h+.014f),p+Y*(h+.018f),r*.822f,r*.809f,dark,-1,8);
        }
        void Boots(Vector3 p,float degrees){
            for(int i=-1;i<2;i+=2) {
                var q=Quaternion.Euler(0,degrees+i*11,0);
                var b=p+q*X*(.113f*i);
                y.BoxQ(b+Y*.036f+q*Z*.054f,P(.131f,.064f,.309f),q,"322f27",11);
                y.BoxQ(b+Y*.095f+q*Z*.061f,P(.123f,.064f,.287f),q,"66543e",11);
                var shaft=b-q*Z*.019f;
                y.Tube(shaft+Y*.097f,shaft+Y*.338f,.079f,.103f,"6f6342",11,8);
                y.Tube(shaft+Y*.338f,shaft+Y*.342f,.082f,.083f,"302c23",11,8);
                y.Tube(shaft+Y*.281f,shaft+Y*.305f,.102f,.103f,"ae935d",10,8);
            }
        }
        // Barn back wall. A visible closed exit, split planking and long disused tack rail.
        Vector3 wall=P(0,0,26.312f);
        y.Box(wall+Y*1.517f,P(3.326f,3.021f,.099f),"6d5141",2,false,.58f,turn:1,step:3.5f);
        for(int i=-1;i<=1;i+=2){
            var a=wall+X*(1.619f*i);
            y.Rod(a,a+Y*3.26f,.187f,handle,13);
            y.Rod(a-Y*.021f-Z*.133f,wall+P(i*.12f,2.947f,-.133f),.132f,"a28861",13);
            y.Box(wall+P(i*.052f,1.455f,-.112f),P(.081f,2.956f,.09f),"44382b",13,step:3.5f);
            y.Box(wall+P(i*.307f,1.49f,-.182f),P(.51f,.09f,.064f),steel,10);
        }
        y.Box(wall+P(0,3.14f,-.06f),P(3.718f,.24f,.201f),Wood,13,step:4);
        y.Box(P(-4.457f,2.434f,26.208f),P(4.851f,.222f,.153f),"826748",13,step:4);
        for(int i=0;i<7;i++){
            var a=P(-6.365f+i*.636f,2.434f,26.13f);
            y.Rod(a,a+P(.013f,.091f,-.247f),.046f,steel);
            if(i==2||i==6)continue;
            var end=a+P(.171f,-1.023f-i*.092f,-.212f);
            y.Wire(a-Z*.136f,end,.227f,.035f,i==0?rust:"513d2d",5);
            y.Wire(end,a+P(.199f,0,-.183f),.169f,.032f,"54412f",5);
        }
        for(int s=-1;s<2;s+=2){
            var k=P(s*4.936f,.154f,26.291f);
            y.Box(k,P(6.207f,.282f,.112f),"6d4e36",2,step:3.3f);
            y.Box(k+Y*.159f,P(6.213f,.055f,.126f),"8a6d4a",13,step:3.3f);
            for(int j=0;j<5;j++){
                var a=k+X*(j*1.304f-2.57f)-Z*.067f;
                y.Plane(a,-X*.053f,Y*.196f,"423a2c",10);
            }
        }
        // An old sloping ladder fixed against the inside of the loft.
        var ladder=P(5.236f,.053f,17.467f);
        for(int s=-1;s<=1;s+=2)y.Rod(ladder+X*s*.294f,ladder+P(s*.294f,3.782f,.437f),.078f,Wood,13);
        for(int i=0;i<11;i++){
            var a=ladder+P(0,.218f+.328f*i,.021f+i*.038f);
            y.Rod(a-X*.315f,a+X*.317f,.057f,"96704d",13);
        }
        // Several distinct heaps of spilled straw leave the movement lanes clear.
        for(int i=0;i<353;i++){
            var v=P(i<148?-5.68f:5.236f,.017f,i<148?17.83f:19.28f);
            var a=v+P(y.R(-1.854f,1.624f),0,y.R(-1.334f,2.026f));
            var dir=Quaternion.Euler(0,y.R(-167,175),0)*X;
            y.Blade(a,a+Vector3.Cross(dir,Y)*.016f,a+dir*y.R(.053f,.311f)+Y*y.R(0,.032f),strawColor[i%7],true,Y);
        }
        // A break in the shift. A tipped metal pail, its loose handle and a trail of spilled grain.
        var m=P(-6.267f,.241f,22.539f);
        var roll=P(.724f,.067f,.686f).normalized;
        y.Tube(m-roll*.167f,m+roll*.217f,.176f,.232f,"8d8b74",10,12);
        y.Tube(m+roll*.211f,m+roll*.231f,.245f,.239f,"afa282",10,12);
        y.Tube(m+roll*.231f,m+roll*.234f,.211f,.207f,"26261e",10,12);
        y.Wire(m+P(.195f,.042f,-.154f),m+P(-.113f,.097f,.188f),.266f,.012f,steel,7);
        for(int i=0;i<101;i++){
            float l=y.R(.17f,1.116f);
            var a=Flat(m)+Y*.021f+P(l,y.R(-.004f,.008f),y.R(-.357f,.314f)*l+.27f);
            y.Blade(a,a+X*.024f,a+Z*.017f+Y*.008f,strawColor[i%7],true,Y);
        }
        // Pump-house shelves, clockwork gauges and a hastily unhooked red hose.
        Vector3 top=P(-21.94f,1.002f,4.63f);
        for(int i=0;i<2;i++){
            var r=top+P(0,.591f+i*.58f,.216f);
            y.Box(r,P(2.664f,.087f,.436f),handle,13,step:3);
            for(int s=-1;s<=1;s+=2)y.Rod(r+X*s*1.111f-Z*.176f,r+P(s*1.111f,-.31f,.191f),.053f,steel);
            for(int j=0;j<5-i;j++)TinCan(r+P(-1.031f+j*.382f,.044f,y.R(-.04f,.031f)),y.R(.075f,.13f),y.R(.188f,.341f),j==1?rust:"a2946e");
        }
        File(top+P(.649f,.004f,-.127f),21,true);
        TinCan(top+P(-.719f,0,-.113f),.09f,.172f,"c2b692");
        Boots(P(-21.537f,.013f,4.026f),156);
        for(int i=0;i<3;i++){
            Vector3 d=P(-20.993f,2.172f,-6.62f+i*2.344f);
            y.Tube(d-X*.096f,d+X*.019f,.164f,.164f,dark,10,11);
            y.Tube(d+X*.019f,d+X*.034f,.138f,.14f,"b9b298",10,11);
            y.Rod(d+X*.043f,d+P(.043f,.082f,i*.067f-.069f),.016f,rust);
        }
        var reel=P(-18.68f,1.58f,4.891f);
        y.Box(reel+Z*.086f,P(.29f,.58f,.213f),steel,10);
        y.Tube(reel-Z*.277f,reel+Z*.069f,.234f,.237f,"513b30",10,13);
        for(int i=0;i<5;i++)y.Tube(reel-Z*(.284f-i*.067f),reel-Z*(.225f-i*.067f),.384f,.381f,i%2==0?"934533":"703727",10,13);
        y.Wire(reel-X*.364f-Z*.264f,reel+P(-1.182f,-1.432f,-.653f),.26f,.049f,"7e392b",7);
        // Cage room. Feeding cards knocked loose, abandoned ledger and a broken tray.
        Vector3 desk=P(18.855f,.921f,-8.283f);
        File(desk+P(-.218f,0,0),-27,false);File(desk+P(-.091f,.004f,.026f),6,true);
        for(int i=0;i<4;i++)TinCan(desk+P(1.21f-i*.166f,0,-.171f),.065f,i==1?.347f:.189f,i==1?"8f452b":"9b987f");
        y.Box(desk+P(-1.073f,.187f,.056f),P(.566f,.382f,.415f),"9a8058",2);
        y.Box(desk+P(-1.073f,.388f,.056f),P(.533f,.045f,.402f),dark,11);
        for(int j=0;j<9;j++){
            var a=P(y.R(16.551f,20.241f),.021f+j*.0007f,y.R(-7.635f,-5.896f));
            File(a,y.R(-165,175),j==3);
        }
        var gate=P(15.236f,1.303f,-5.716f);
        for(int i=0;i<8;i++){
            Vector3 a=gate+P(-i*.045f,.063f-i*.006f,i*.116f);
            y.Rod(a,a+Y*.569f,.016f,"938976");
            if(i==0||i==7)y.Rod(a,gate+P(-.315f,.021f,.812f),.035f,steel);
        }
        y.Rod(gate+Y*.632f,gate+P(-.315f,.59f,.812f),.034f,steel);
        for(int i=0;i<76;i++){
            float f=y.R(0,1);
            var stem=P(15.191f+f*2.573f,.023f,-5.346f+y.R(-.96f,.871f)+f*.438f);
            var dir=Quaternion.Euler(0,y.R(0,360),0)*Z;
            var tip=stem+dir*y.R(.056f,.188f)+Y*y.R(.001f,.034f);
            var mid=(tip+stem)*.5f+Vector3.Cross(dir,Y)*.018f;
            y.Blade(stem,mid,tip,i%3==1?"e4d7bd":"b4ac99",true,Y);
        }
    }
}
}
