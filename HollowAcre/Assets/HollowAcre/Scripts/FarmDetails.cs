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

    static readonly string[] strawColor={"a48a55","b7985e","856a3d","ceb780","b9a36a","82704a","967c48"};
    static void LooseStraw(Yard y,Vector3 p,float d){
        int key=Mathf.Abs(Mathf.RoundToInt(p.x*73+p.z*137+p.y*31));
        var q=Quaternion.Euler(0,Mathf.Sin(key)*5.8f,0);
        Vector3 axis=q*X*d,side=q*Z*d;
        Vector3 V(float x,float h,float z)=>p+axis*x+Y*(h*d)+side*z;
        var rim=new[]{V(0,.064f,-.368f),V(0,.011f,-.302f),V(0,.006f,.282f),
            V(0,.064f,.355f),V(0,.435f,.385f),V(0,.557f,.344f),V(0,.619f,.246f),
            V(0,.632f,-.203f),V(0,.592f,-.318f),V(0,.498f,-.369f),V(0,.291f,-.383f)};
        y.Sheaf(p,axis,side,rim,key);
        // Bound twice in sun-bleached polypropylene twine.
        for(int j=0;j<rim.Length;j++){
            Vector3 u=rim[j],v=rim[(j+1)%rim.Length],center=(v+u)*.5f;
            var n=Vector3.Cross(axis,v-u).normalized;
            for(int s=-1;s<=1;s+=2)
                y.Plane(center+axis*(s*.271f)+n*.003f,axis*.008f,(v-u)*1.015f,"75654a",-1,.4f,.9f,3);
        }
        // Compressed horizontal sheaves, frayed ends and broken straw tufts.
        if(p.y<.3f)y.ShadePatch(p,d*.65f,d*.536f,.73f);
        for(int s=-1;s<=1;s+=2){
            y.Brush(Leaf.Chaff,V(.235f*s,.635f,0),axis*.475f,side*.467f,"eec492",0,0,Y);
            if(p.y<.3f){
                var ground=V(s*.186f,.008f,.482f*s);
                bool drape=Plan.Building(ground)==0;
                y.Brush(Leaf.Chaff,ground,axis*.793f,side*.455f,"bca77d",0,0,Y,drape:drape);
            }
        }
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
        y.Detail(2);
        DyingElm(y,P(7.13f,-.064f,-5.143f));
        y.Detail(3);
        RedTractor(y,P(-7.715f,.005f,-9.51f));
        y.Detail(0);
        ServiceDrop(y);
        FarmWeeds(y);
        y.rng=new System.Random(63607);
        y.Interior(3);
        AbandonedRooms(y);
        LastShift(y);
        y.Interior(0);
        y.Detail(1);
        RecoveryHardware(y);
        y.Detail(0);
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
        y.Interior(3,3);
        TackRoom(y);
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
            if(depth<=0){
                // Add the thread-fine spray beyond the modelled last fork. The
                // twig plane follows its bearing, with wind fixed at the stem.
                Vector3 v=(bent+P(-.26f,.14f,.03f)).normalized*(.63f+velocity.magnitude*.91f);
                Vector3 side=Vector3.Cross(v,k%3==2?X:Z);
                if(side.sqrMagnitude>.03f){
                    side=Quaternion.AngleAxis(seed*37f%65-32f,v)*side.normalized;
                    var at=Vector3.Lerp(turn,tip,.11f);
                    y.Brush(Leaf.Twig,at+v*.49f,side*v.magnitude*(.63f+.062f*k),v,"6c635a",.93f,0,Y,.51f);
                }
                return;
            }
            var dir=Quaternion.Euler(y.R(-39,28),y.R(-44,41),y.R(-36,44))*bent;
            float length=velocity.magnitude;
            Spray(tip,(dir+P(-.13f,.175f,.035f)).normalized*length*y.R(.61f,.85f),depth-1,size*.58f);
            Vector3 axis=Vector3.Cross(bent,P(y.R(-1,1),y.R(-1,1),y.R(-1,1))).normalized;
            Spray(Vector3.Lerp(turn,tip,y.R(.03f,.71f)),(axis*.89f+bent*.397f+Y*.33f-X*.08f).normalized*
                length*y.R(.51f,.89f),depth-1,size*.461f);
        }
        void Limb(float a,float b,int forks,params Vector3[] pts){
            y.Bole(origin,pts,a,b,seed,bark[seed%6]);
            for(int i=1;i<pts.Length;i++){
                float r0=Mathf.Lerp(a,b,(i-1f)/(pts.Length-1));
                Vector3 start=origin+pts[i-1],end=origin+pts[i],v=(end-start).normalized;
                seed++;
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
            var side=Vector3.Cross(dir,Y);
            float reach=y.R(.99f,1.811f);
            Limb(.278f,.047f,0,P(0,.61f,0),dir*y.R(.44f,.682f)+Y*.231f,
                dir*reach*.742f+side*(.118f*Mathf.Sin(i*1.817f))+Y*.043f,dir*reach-Y*.129f);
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
        y.ShadePatch(origin,2.71f,2.113f,.585f,61);
        y.ShadePatch(origin,1.327f,1.053f,.798f,-18);
        // Old creeper and broken stems follow one side of the lower trunk.
        for(int i=0;i<5;i++){
            var d=Quaternion.Euler(0,13+i*15.4f,0)*X;
            var u=Vector3.Cross(d,Y);
            var basePoint=origin+d*.517f-X*.128f+Y*.376f;
            Vector3 v=Y*(.911f+.278f*Mathf.Sin(i*3.46f))+u*.086f;
            y.Brush(Leaf.Vine,basePoint+v*.5f,u*.699f,v,"93875f",.057f,.081f,d,.474f);
        }
        // A warped branch collar and a few torn pieces of wood near the split.
        var split=origin+P(-.537f,2.757f,-.557f);
        y.Hoop(split,X*.244f-Z*.118f,Y*.169f-X*.054f,.025f,"49402f",12,5,9,19,216);
        for(int i=0;i<12;i++){
            float a=i*2.388f;
            var dir=P(Mathf.Sin(a),0,Mathf.Cos(a));
            var p=origin+dir*(1.14f+.071f*(i%3));
            var q=Quaternion.AngleAxis(30+i*131f,Y);
            if(i%3==0)y.Brush(Leaf.Chaff,p,q*X*.617f,q*Z*.489f,"6c5c49",0,0,Y,drape:true);
        }
    }
    static void RedTractor(Yard y,Vector3 center){
        // A small early open-cab row-crop tractor, left with its steering kicked over.
        var rot=Quaternion.Euler(0,13,0);
        Vector3 V(float x,float h,float z)=>center+rot*P(x,h,z);
        const string red="aa4432",rust="873829",chip="c36443",dark="3e362d",iron="645e52",milk="d1bb8c";
        void Block(float x,float h,float z,float l,float t,float w,string c,int tex=10,float angle=0){
            y.BoxQ(V(x,h,z),P(l,t,w),rot*Quaternion.Euler(0,0,angle),c,tex,false,.68f,.65f,step:4);
        }
        void Pipe(Vector3 a,Vector3 b,float width,string col,int n=7){
            y.Tube(a,b,width,width,col,10,n);
        }
        y.ShadePatch(center,2.259f,1.219f,.773f,13);
        y.ShadePatch(center+rot*P(.622f,0,-.149f),.683f,.684f,.809f,43);
        Block(-.042f,.628f,0,2.862f,.254f,.586f,dark);
        Pipe(V(-.881f,.724f,-.737f),V(-.881f,.724f,.737f),.15f,"474136",9);
        Pipe(V(1.137f,.45f,-.732f),V(1.137f,.45f,.77f),.085f,"5e5343");
        Block(1.178f,.545f,0,.374f,.298f,.486f,iron);
        Block(.633f,.891f,0,1.447f,.388f,.63f,"4d473b");
        Block(.671f,1.257f,0,1.633f,.35f,.701f,"be5037");
        Block(.622f,1.474f,0,1.54f,.113f,.596f,"cb5d40");
        for(int s=-1;s<=1;s+=2){
            WheelAssembly(y,V(-.874f,.733f,s*.707f),rot,.77f,.379f,s,Axle.Drive);
            WheelAssembly(y,V(1.147f,.421f,s*.618f),s<0?rot*Quaternion.Euler(-12,14,2):rot,.449f,.235f,s,Axle.Steer);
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
                var a=V(y.R(-.042f,1.341f),y.R(1.108f,1.424f),s*.355f);
                float w=y.R(.013f,.068f),h=y.R(.002f,.009f);
                y.Facet(a,a+rot*X*w,a+rot*X*w*.814f+Y*h,a+rot*X*w*.38f+Y*h*.673f,j%3==0?"693a2a":"8c4530",3,.792f,.792f,true,rot*(Z*s));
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
        var pad=V(-.902f,1.328f,0);
        y.Loft(pad,rot*Quaternion.Euler(0,0,-7),new[]{new Vector4(0,.21f,.219f,0),new Vector4(.013f,.236f,.235f,0),
            new Vector4(.089f,.244f,.247f,0),new Vector4(.117f,.208f,.206f,0),new Vector4(.104f,.012f,.012f,0)},
            "4a4235",3,14,.626f,.003f,.829f);
        y.Loft(V(-1.102f,1.397f,0),rot*Quaternion.Euler(0,0,10),new[]{new Vector4(0,.026f,.172f,0),
            new Vector4(.038f,.052f,.232f,0),new Vector4(.246f,.058f,.251f,0),new Vector4(.297f,.041f,.204f,0),
            new Vector4(.307f,.012f,.035f,0)},"5f4d3b",3,14,.721f,.003f);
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
        // The oil and crushed soil follow the grade of the verge.
        y.Brush(Leaf.Leak,V(.428f,0,-.28f),rot*X*1.079f,rot*Z*.768f,"776754",0,0,Y,drape:true);
        for(int j=0;j<5;j++){
            var p=V(-1.294f-.453f*j,0,-.723f+.085f*j);
            y.ShadePatch(p,.511f,.273f,.464f,18);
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
                y.Tube(face-Z*.09f,face-Z*.13f,.924f,.92f,"252921",11,16);
                y.Hoop(face-Z*.198f,X*.941f,Y*.941f,.034f,"655d4c",18,4,0);
                var m=face-Z*.155f;
                void Vanes(Yard part){
                    for(int r=0;r<5;r++){
                        var dir=Quaternion.Euler(0,0,r*72)*Y;
                        var u=Vector3.Cross(dir,Z);
                        var a=m+dir*.126f+u*.026f;
                        var b=m+dir*.176f-u*.128f;
                        var c=m+dir*.69f-u*.22f-Z*.052f;
                        var d=m+dir*.612f+u*.153f;
                        part.Facet(a,b,c,d,"695c4a",0,.812f,.578f,true,(-Z+u*.247f).normalized);
                        part.Facet(d,c,m+dir*.861f-u*.057f-Z*.027f,m+dir*.769f+u*.221f,"716650",0,.811f,.608f,true,(-Z+dir*.441f).normalized);
                    }
                }
                if(j==0)Vanes(y);else y.Rotor(m,Z,-131,27,Vanes);
                y.Tube(face-Z*.149f,face-Z*.266f,.225f,.178f,Iron,10,9);
                for(int r=-3;r<=3;r++)y.Box(face+P(0,r*.245f,-.272f),P(1.894f,.041f,.046f),drab,10,step:2);
                for(int r=-1;r<=1;r+=2){
                    var bracket=face+P(.888f*r,0,-.244f);
                    y.Box(bracket,P(.056f,1.948f,.127f),"6f674e",0,step:2.138f);
                    y.Rod(bracket+Y*.848f,bracket+P(0,.848f,.125f),.108f,drab,0);
                    y.Rod(bracket-Y*.848f,bracket+P(0,-.848f,.125f),.108f,drab,0);
                }
            }
        }
    }

    static void AbandonedRooms(Yard y){
        y.Interior(3,4);
        StormDoors(y);
        y.Interior(3,2);
        FeedAndTackle(y);
    }
}
}
