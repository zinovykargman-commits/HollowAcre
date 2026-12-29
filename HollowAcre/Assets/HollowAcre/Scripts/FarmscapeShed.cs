using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    // The service bay predates the livestock buildings. The high face of the
    // shed carries the hoist rail. The roof falls away to the wash-water butt.
    static float Eave(float x)=>3.391f+.135f*(x+17.5f);
    static void MachineShed(Yard y){
        const string sheet="83847a",tan="846d4d",joist="706045",metal="545347",plinth="868273";
        var center=P(-17.5f,0,-17.8f);
        var tilt=Quaternion.AngleAxis(Mathf.Atan(.135f)*Mathf.Rad2Deg,Z);
        y.Box(center-Y*.053f,P(8.088f,.114f,8.092f),"a9a797",1,true,.432f,.589f);
        // Two-sided through-bay with separate openings, clear above tall heads.
        void End(float x,float from,float to,float low,float h,string tint){
            var w=to-from;
            y.Box(P(x,(h+low)*.5f,(from+to)*.5f),P(.156f,h-low,w),tint,4,true,.501f,.604f,turn:1);
            if(low>.1f)return;
            y.Box(P(x,.159f,(from+to)*.5f),P(.213f,.346f,w+.035f),plinth,1);
            for(int i=0;i<=Mathf.FloorToInt((w-.179f)/.894f);i++){
                float z=from+.136f+i*.891f;
                var rib=P(x,h*.5f+.118f,z);
                y.Box(rib,P(.217f,h-.271f,.061f),i%3==0?"6f6f60":"646457",3,step:3.97f);
            }
        }
        End(-13.5f,-21.8f,-19.837f,-.032f,3.915f,sheet);
        End(-13.5f,-15.641f,-13.8f,-.032f,3.915f,"76776a");
        End(-13.5f,-19.837f,-15.641f,2.826f,3.915f,"858372");
        End(-21.5f,-21.8f,-17.495f,-.036f,2.834f,"796c57");
        End(-21.5f,-15.302f,-13.8f,-.036f,2.834f,"68675b");
        End(-21.5f,-17.495f,-15.302f,2.583f,2.834f,joist);
        foreach(float z in new[]{-21.73f,-19.861f,-15.601f,-13.85f}){
            y.Box(P(-13.569f,1.911f,z),P(.231f,3.971f,.181f),tan,13,step:2.01f);
            y.Box(P(-13.578f,.195f,z),P(.258f,.41f,.207f),"595747",0);
        }
        foreach(float z in new[]{-21.743f,-17.521f,-15.231f,-13.838f})
            y.Box(P(-21.447f,1.422f,z),P(.261f,2.879f,.154f),joist,13,step:3);
        y.Box(P(-21.48f,2.656f,-16.405f),P(.341f,.179f,2.517f),tan,2);
        y.Box(P(-21.54f,.005f,-16.394f),P(.301f,.024f,2.17f),metal,0,rough:.397f);
        y.Box(P(-13.459f,.005f,-17.748f),P(.312f,.023f,4.237f),metal,0,rough:.35f);
        // Sidewalls have a poured kick course, rectangular sheets below the
        // girt and a cut profile up to the sloping rafters.
        for(int k=-1;k<=1;k+=2){
            float z=-17.8f+4*k;
            y.Barrier(P(-17.515f,1.417f,z),P(7.929f,2.911f,.165f));
            y.Box(P(-17.5f,.143f,z),P(8.116f,.331f,.216f),plinth,1);
            if(k<0)y.Box(P(-17.5f,1.526f,z),P(7.929f,2.479f,.151f),"846f5d",4,turn:1);
            else{
                y.Box(P(-17.5f,.862f,z),P(7.926f,1.154f,.149f),"8e8978",4,turn:1);
                y.Box(P(-17.5f,2.635f,z),P(7.926f,.266f,.149f),sheet,4,turn:1);
                y.Box(P(-21.14f,1.961f,z),P(.708f,1.113f,.149f),sheet,4);
                y.Box(P(-14.736f,1.968f,z),P(2.52f,1.101f,.149f),"706d60",4);
                var glass=P(-18.391f,1.959f,z);
                for(int side=-1;side<=1;side+=2){
                    y.Plane(glass+Z*side*.014f,X*side*4.744f,Y*1.088f,side>0?"aaaa97":"b6c1b1",-4,.687f,.272f);
                    y.Box(glass+Y*side*.534f,P(4.933f,.087f,side<0?.33f:.214f),metal,3);
                    y.Box(glass+X*side*2.391f,P(.105f,1.176f,.231f),joist,13);
                }
                y.Box(glass+Y*.098f,P(4.832f,.047f,.111f),"47493d",3);
                for(int i=-3;i<=3;i++)y.Box(glass+X*(i*.596f),P(.034f,1.043f,.102f),i%2==1?metal:"535347",3);
                y.BoxQ(glass+Z*.144f+X*.763f,P(1.893f,.167f,.068f),Quaternion.Euler(0,0,-26),tan,2);
                y.Brush(Leaf.Streak,glass+X*1.596f+Z*.082f-Y*.811f,X*.657f,Y*.681f,"736047",0,0,Z);
            }
            for(int side=-1;side<=1;side+=2){
                float at=z+side*.072f;
                y.Facet(P(-21.472f,2.739f,at),P(-13.504f,2.739f,at),P(-13.504f,3.929f,at),
                    P(-21.472f,2.853f,at),k>0?"6a6956":"786b53",4,.544f,.711f,true,Z*side);
            }
            for(int j=0;j<5;j++){
                float x=-21.426f+j*1.97f,h=Eave(x);
                y.Box(P(x,.5f*h,z),P(.109f,h,.219f),j==2?"776445":joist,13,step:2.12f);
                y.Box(P(x,.159f,z),P(.191f,.278f,.252f),metal,0);
                if(j==4)continue;
                var corner=P(x,h-.211f,z-.156f*k);
                y.Rod(corner+X*.631f+Y*.083f,corner-Y*.614f,.127f,tan,13);
            }
            var girt=P(-17.534f,2.773f,z);
            y.Box(girt,P(8.269f,.124f,.238f),joist,13,step:2.8f);
            y.BoxQ(P(-17.5f,3.277f,z),P(8.832f,.191f,.227f),tilt,tan,13,step:2.96f);
            y.BoxQ(P(-17.47f,3.387f,z+(.316f*k)),P(9.079f,.17f,.1f),tilt,"535545",3,step:2.984f);
            if(k<0){
                y.Rod(P(-15.701f,.387f,z-.129f),P(-13.725f,2.714f,z-.129f),.161f,tan,2);
                y.BoxQ(P(-19.185f,1.234f,z-.134f),P(1.725f,1.721f,.064f),Quaternion.Euler(0,0,1.35f),"685443",4);
            }
        }
        // Standing seams and a patched roof, including an open rafter end.
        y.BoxQ(P(-17.444f,3.474f,-17.8f),P(9.158f,.134f,8.754f),tilt,"5b5c4f",4,scale:.601f);
        for(int j=0;j<9;j++){
            float z=-21.731f+j*.984f;
            y.BoxQ(P(-17.477f,3.577f,z),P(9.117f,.061f,.062f),tilt,"454941",0,step:4.62f);
        }
        y.BoxQ(P(-18.892f,3.372f,-19.535f),P(2.086f,.028f,1.824f),tilt,"855c42",4);
        for(int i=0;i<5;i++){
            float x=-21.404f+i*1.955f,h=Eave(x);
            var beam=P(x,h-.157f,-17.802f);
            y.Box(beam,P(.144f,.258f,8.56f),i%2==0?tan:"745f41",2,step:2.32f);
            if(i%2==0)y.Box(beam-Y*.122f,P(.216f,.057f,8.631f),metal,0,step:3.2f);
        }
        y.Box(P(-13.114f,4.002f,-17.78f),P(.126f,.224f,8.731f),"605c4c",13);
        y.Box(P(-21.96f,2.836f,-17.802f),P(.174f,.141f,8.782f),"565947",0);
        y.Box(P(-13.476f,2.852f,-17.741f),P(.407f,.202f,4.731f),tan,13);
        for(int j=0;j<5;j++){
            var a=P(-13.383f,3.458f,-19.431f+.814f*j);
            y.Box(a,P(.179f,.492f,.091f),"605a46",2);
            y.Box(a+X*.064f,P(.11f,.156f,.13f),"49493d",0);
        }
        // Tall old flue has an uneven stovepipe cap and stays; it is visible
        // above the service truck and distinguishes the new route in silhouette.
        var pipe=P(-18.669f,3.112f,-19.627f);
        y.Tube(pipe,pipe+Y*2.338f,.143f,.116f,"4a4539",0,11);
        y.Tube(pipe+Y*.253f,pipe+Y*.489f,.307f,.164f,"6a5d41",3,11);
        y.Tube(pipe+Y*1.212f,pipe+Y*1.379f,.152f,.149f,"826a44",0,10);
        var cap=pipe+Y*2.329f;
        y.Tube(cap-Y*.147f,cap,.174f,.166f,"655343",10,10);
        y.Tube(cap+Y*.138f,cap+Y*.269f,.272f,.025f,"4f5147",0,10);
        for(int j=0;j<3;j++){
            var a=cap+Quaternion.AngleAxis(j*120,Y)*X*.135f;
            y.Rod(a,a+Y*.197f,.021f,metal,0);
            y.Wire(cap-Y*.379f,(pipe+Quaternion.AngleAxis(j*120+30,Y)*X*1.413f)+Y*(.273f+Mathf.Sin(j)*.108f),.066f,.011f,metal,5);
        }
        // Clip-on bulb outside, caged shade in the bay and an enamel task light.
        y.Wire(P(-8.798f,6.901f,-12.46f),P(-13.362f,3.799f,-14.429f),.52f,.029f,"36352c");
        y.Wire(P(-13.627f,3.47f,-14.981f),P(-16.237f,3.338f,-18.336f),.492f,.024f,"37372b");
        y.Wire(P(-16.237f,3.338f,-18.336f),P(-19.625f,2.744f,-14.212f),.385f,.019f,"37372b");
        y.Box(P(-13.223f,3.197f,-16.569f),P(.494f,.072f,.108f),metal,0);
        Lantern(y,P(-13.071f,2.998f,-16.531f),P(-13.071f,3.211f,-16.531f),.147f,"d4c8a2");
        Lamp(y,P(-16.227f,2.841f,-18.329f),"f2be83",.285f);
        var task=P(-19.693f,2.202f,-14.524f);
        Lantern(y,task,P(-19.682f,2.699f,-14.513f),.208f,"c5d2cd");
        y.Rod(P(-19.662f,2.717f,-13.928f),P(-19.682f,2.699f,-14.571f),.055f,metal,0);
        y.Wire(P(-19.682f,2.699f,-14.513f),P(-19.621f,2.757f,-14.194f),.077f,.021f,metal);
        var down=P(-21.95f,2.796f,-20.611f);
        y.Hose(new[]{down,down-Y*.194f,down+P(.048f,-.263f,0),down+P(.096f,-.299f,0),
            down+P(.096f,-1.592f,0),down+P(.014f,-1.692f,0),down+P(-.089f,-1.7f,0)},.072f,"61583e",Quest2?8:11,0);
        var butt=P(-22.16f,-.039f,-20.637f);
        int slats=Quest2?16:22;
        Casting(y,butt,Y,"735638",2,slats,0,.296f,.067f,.331f,.737f,.331f,.86f,.307f,.876f,.324f,.891f,.321f,.891f,.282f,.804f,.282f);
        y.Tube(butt+Y*.795f,butt+Y*.81f,.287f,.282f,"292c26",7,slats,false,.176f);
        for(int k=0;k<3;k++){
            float radius=k==2?.327f:.331f;
            var h=butt+Y*(.109f+k*.338f);
            y.Hose(Band(h,radius,.028f,slats),.0068f,metal,4,0);
            Casting(y,h,Y,k==2?"746148":"646154",0,slats,-.026f,radius-.007f,-.025f,radius+.005f,
                .026f,radius+.005f,.027f,radius-.007f);
        }
        y.Barrier(butt+Y*.43f,P(.611f,.905f,.612f));
        y.ShadePatch(butt,.549f,.543f,.875f);
        for(int k=0;k<23;k++){
            var a=Rooted(y.R(-21.657f,-13.475f),-22.174f-y.R(0,.579f),.041f);
            Grass(y,a,y.R(.369f,.714f),350+k,k%4==0?Leaf.Dock:Leaf.Bend,k%5==0);
        }
        ShedSlider(y);
        y.Interior(6,1);
        BenchAndDrawers(y);
        y.Interior(6,2);
        ShedEngine(y);
        WeldingTrolley(y);
        y.Interior(6,4);
        SpareDrive(y);
        y.Interior(6,3);
        ShedClues(y);
        y.Interior(0);
        BayServices(y);
    }
    static void ShedSlider(Yard y){
        const string rail="504d3d",upper="7d6749";
        y.Box(P(-13.252f,2.952f,-18.845f),P(.143f,.109f,6.423f),rail,0);
        y.Box(P(-13.246f,3.031f,-18.842f),P(.18f,.044f,6.476f),upper,0);
        for(int j=0;j<6;j++){
            var bracket=P(-13.343f,2.993f,-21.887f+j*1.188f);
            y.Box(bracket,P(.256f,.213f,.073f),"5a503e",0);
            y.Rod(bracket+X*.068f,bracket+Y*.295f-X*.061f,.043f,rail,0);
        }
        var d=P(-13.223f,.018f,-18.813f);
        var grip=d+P(.195f,1.121f,.852f);
        var rear=d+P(-.143f,1.121f,.852f);
        y.Mechanism("Workshop door","slideDoor",d,grip,-Z*1.727f,Quaternion.identity,1.25f,door=>{
            door.Box(d+Y*1.369f,P(.105f,2.698f,2.087f),"7f533e",3,true,.503f,.702f,turn:1);
            for(int j=0;j<9;j++){
                var rib=d+P(.055f,1.384f,-.908f+.228f*j);
                door.Box(rib,P(.041f,2.656f,.032f),j%3==0?"6e4635":"936a49",13,step:3);
            }
            door.Box(d+P(-.057f,1.405f,.006f),P(.023f,2.547f,1.978f),"715039",2,turn:1);
            for(int k=-1;k<=1;k+=2){
                door.Box(d+P(.011f,1.37f,k*1.011f),P(.141f,2.731f,.086f),upper,13,step:2.9f);
                door.Box(d+P(.011f,1.37f+k*1.294f,0),P(.156f,.124f,2.025f),upper,13,step:2.96f);
                var axle=d+P(.028f,2.861f,.683f*k);
                door.Box(axle-Y*.186f,P(.111f,.479f,.096f),rail,0);
                door.Tube(axle-X*.132f,axle+X*.076f,.107f,.108f,"443c30",0,9);
                door.Tube(axle+X*.072f,axle+X*.092f,.056f,.052f,"9b7952",0,7);
            }
            door.Rod(d+P(.084f,.163f,-.914f),d+P(.084f,2.594f,.93f),.119f,"a37a4e",2,depth:.145f);
            door.Box(d+P(.092f,.422f,.027f),P(.019f,.541f,1.936f),"6d6b55",4,scale:.832f,turn:1);
            for(int k=0;k<6;k++){
                var p=d+P(.103f,k<3?.182f:.646f,(k%3-1)*.813f);
                door.Tube(p,p+X*.019f,.018f,.017f,"4c412f",0,6);
            }
            foreach(var h in new[]{grip,rear}){
                var face=h==grip?X:-X;
                var plate=h-face*(h==grip?.113f:.071f);
                door.Box(plate,P(.027f,.452f,.113f),rail,0);
                door.Hose(new[]{plate+Y*.152f,h+Y*.145f-face*.017f,h+Y*.109f,
                    h-Y*.121f,h-Y*.14f-face*.013f,plate-Y*.147f},.022f,"c0a16d",7,0);
            }
        },rear);
    }
}
}
