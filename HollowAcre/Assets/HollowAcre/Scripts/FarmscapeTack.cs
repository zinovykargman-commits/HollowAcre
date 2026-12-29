using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public static partial class Site {
    static void TackRoom(Yard y){
        const string rust="6d3e2f",handle="8a6846",patina="635344",soot="3e3327",brass="aa8453";
        y.Box(P(-4.457f,2.431f,26.208f),P(4.851f,.226f,.176f),handle,13,step:2.5f);
        for(int i=0;i<7;i++){
            var a=P(-6.366f+i*.753f,2.43f,26.129f);
            y.Tube(a+Z*.051f,a-Z*.026f,.066f,.071f,patina,0,7);
            y.Hose(new[]{a,a-Z*.187f,a-Z*.231f+Y*.013f,a-Z*.249f+Y*.078f},.023f,soot,5,0);
        }
        // Repaired halters hang folded over their individual pegs.
        for(int i=0;i<3;i++){
            int index=i==0?0:i+3;
            var head=P(-6.366f+index*.753f,2.451f,25.958f);
            float length=i==0?.889f:i==1?1.253f:.731f;
            var buckle=head+P(i==1?.17f:-.143f,-length,-.043f);
            var other=buckle+X*(i==0?.343f:.279f);
            string hide=i==0?"4e3126":i==1?rust:"483627";
            y.Hose(new[]{buckle+Y*.037f,buckle+P(-.047f,.179f,-.042f),
                head+P(-.092f,-.22f,-.013f),head-X*.057f-Y*.016f,head+Y*.018f,
                head+P(.056f,-.024f,0),head+P(.092f,-.218f,-.071f),other+P(.051f,.173f,0),other},.026f,hide,5,0);
            y.Hose(new[]{buckle,Vector3.Lerp(buckle,other,.45f)-Y*.127f-Z*.113f,other,
                Vector3.Lerp(buckle,other,.53f)-Y*.086f+Z*.091f,buckle},.024f,hide,5,0);
            y.Hoop(buckle,X*.05f,Y*.049f,.009f,brass,10,4);
            y.Hoop(other,X*.049f,Y*.049f,.009f,patina,10,4);
            var cross=Vector3.Lerp(head,buckle,.579f);
            var finish=Vector3.Lerp(head,other,.604f);
            y.Rod(cross-X*.05f-Z*.033f,finish+X*.044f-Z*.046f,.017f,hide,0,depth:.046f);
            y.Box(cross-Z*.041f,P(.056f,.07f,.039f),brass,0);
        }
        // The wire hanger is still in the collar. A lined waxed coat has
        // continuous shoulders and bent weighted sleeves, not painted strips.
        var hook=P(-4.86f,2.449f,25.966f);
        var collar=hook+P(-.019f,-.105f,-.034f);
        y.Hose(new[]{hook+P(.045f,-.024f,.02f),hook+P(.018f,.038f,0),hook-X*.028f,collar,
            collar+P(-.245f,-.129f,0),collar+P(.221f,-.138f,.009f),collar},.007f,brass,4);
        Vector4 Fit(float h,float x,float z,float offset)=>new Vector4(h,x,z,offset);
        y.Loft(collar,Quaternion.identity,new[]{
            Fit(-.956f,.258f,.116f,-.043f),Fit(-.922f,.269f,.121f,-.041f),
            Fit(-.629f,.245f,.116f,-.053f),Fit(-.533f,.215f,.102f,-.016f),
            Fit(-.417f,.232f,.129f,-.026f),Fit(-.181f,.252f,.122f,-.029f),
            Fit(-.115f,.247f,.094f,-.023f),Fit(-.063f,.161f,.072f,-.007f),
            Fit(-.039f,.091f,.056f,0)
        },"886644",1,18,.594f,.012f,.961f,.934f);
        y.Loft(collar,Quaternion.identity,new[]{Fit(-.074f,.131f,.093f,-.024f),Fit(-.017f,.114f,.079f,-.007f),
            Fit(-.002f,.108f,.071f,0),Fit(-.022f,.085f,.055f,0),Fit(-.101f,.071f,.045f,-.016f)},
            "584231",1,12,.749f,.008f,.989f);
        for(int s=-1;s<=1;s+=2){
            var shoulder=collar+P(.201f*s,-.161f,.002f);
            var hang=collar+P(s*.318f,-.493f,s==1?-.088f:-.031f);
            var cuff=collar+P(s==1?.249f:-.28f,s==1?-.759f:-.817f,s==1?-.203f:-.133f);
            Vector3 half=Vector3.Lerp(shoulder,hang,.497f)-Z*.023f;
            var elbow=hang+P(.013f*s,-.08f,-.008f);
            y.Hose(new[]{shoulder-X*.073f*s,shoulder,half,hang+Y*.058f,hang,elbow,Vector3.Lerp(elbow,cuff,.533f),cuff},
                .097f,s==1?"856240":"805e3e",9,1,.893f,.672f);
            var axis=(cuff-elbow).normalized;
            y.Tube(cuff-axis*.061f,cuff+axis*.021f,.069f,.068f,"5b4330",1,9);
            y.Tube(cuff+axis*.02f,cuff+axis*.024f,.051f,.049f,"2d2923",-1,9);
            y.Tube(cuff-axis*.157f,cuff-axis*.117f,.081f,.08f,"b6a475",1,9,capped:false);
            var pocket=collar+P(s*.147f,-.719f,-.179f);
            y.Press(pocket,X*.151f,Y*.173f,.008f,.009f,"795638","624831",1);
            y.Press(pocket+P(0,.076f,-.012f),X*.162f,Y*.056f,.006f,.009f,"996e47","6a4a33",1);
            y.Tube(pocket+P(0,.068f,-.023f),pocket+P(0,.068f,-.028f),.009f,.009f,patina,-1,6);
            var flap=collar+P(.047f*s,-.152f,-.142f);
            y.Blade(collar+P(.136f*s,-.062f,-.054f),flap,flap+P(.091f*s,-.074f,.016f),
                "b4865a",true,-Z);
        }
        y.Hose(new[]{collar+P(.022f,-.109f,-.13f),collar+P(-.011f,-.311f,-.156f),collar+P(.006f,-.512f,-.141f),
            collar+P(.022f,-.674f,-.173f),collar+P(-.014f,-.91f,-.17f)},.011f,"46362b",4,0);
        for(int j=0;j<5;j++){
            var v=collar+P(.023f,-.253f-.119f*j,-.171f);
            y.Tube(v+Z*.022f,v-Z*.011f,.014f,.016f,brass,0,6);
        }
        y.Hose(new[]{collar+P(-.236f,-.386f,-.093f),collar+P(-.133f,-.386f,-.155f),
            collar+P(-.013f,-.379f,-.169f),collar+P(.136f,-.399f,-.146f),collar+P(.224f,-.389f,-.116f)},
            .018f,"b5a578",4,1);
        // Hand lamp was put down on a spare extended hook.
        var support=P(-4.108f,2.448f,25.681f);
        y.Rod(P(-4.106f,2.431f,26.113f),support,.041f,patina,0);
        y.Rod(P(-4.113f,2.173f,26.273f),support+Z*.093f,.029f,patina,0);
        Lantern(y,P(-4.112f,2.038f,25.673f),support,.203f,"e7a467");
    }

    static void StormDoors(Yard y){
        const string strap="63534a",oak="8a6545",bolt="978367",black="382d26",tin="756349";
        var wall=P(0,0,26.312f);
        y.Box(wall+Y*1.517f,P(3.326f,3.021f,.099f),"654937",2,false,.58f,turn:1,step:3.5f);
        y.Box(wall+P(0,3.14f,-.06f),P(3.718f,.24f,.201f),"806245",13,step:4);
        for(int s=-1;s<=1;s+=2){
            var a=wall+X*(1.619f*s);
            y.Rod(a,a+Y*3.26f,.187f,oak,13);
            y.Box(wall+P(s*.064f,1.504f,-.101f),P(.103f,2.972f,.089f),"594131",13,step:3.218f);
            y.Rod(a-Y*.021f-Z*.12f,wall+P(s*.12f,2.947f,-.128f),.128f,"866b4a",13,depth:.197f);
            for(int j=0;j<6;j++){
                float x=s*(.187f+j*.248f);
                y.Plane(wall+P(x,1.51f,-.055f),-X*.015f,Y*2.968f,black,step:3.2f);
            }
            for(int j=0;j<3;j++){
                var hinge=a+P(-s*.219f,.431f+j*1.144f,-.199f);
                y.Box(hinge,P(.449f,.061f,.041f),strap,0);
                y.Tube(a+P(0,.279f+j*1.144f,-.199f),a+P(0,.527f+j*1.144f,-.199f),.043f,.041f,black,0,7);
                for(int k=-1;k<2;k+=2) {
                    var fastener=hinge+X*(.137f*k)-Z*.021f;
                    y.Tube(fastener,fastener-Z*.016f,.014f,.017f,bolt,-1,6);
                }
            }
            var plate=wall+P(s*.209f,1.358f,-.169f);
            y.Box(plate,P(.108f,.284f,.062f),tin,0);
            y.Hose(new[]{plate+Y*.079f-Z*.026f,plate+Y*.077f-Z*.112f,plate-Y*.081f-Z*.112f,
                plate-Y*.084f-Z*.026f},.017f,black,6,0);
            var skirt=wall+P(s*4.936f,.154f,-.019f);
            y.Box(skirt,P(6.207f,.282f,.112f),"6d4e36",2,step:3.3f);
            y.Box(skirt+Y*.159f,P(6.213f,.055f,.126f),"8a6d4a",13,step:3.3f);
        }
        // Short run of alternating links and a lock. The outer bar is braced
        // inside the jamb, and one plank has torn away from its upper screws.
        for(int j=0;j<11;j++){
            float t=j/10f;
            Vector3 p=wall+P(.424f*(t-.5f),1.341f-.102f*Mathf.Sin(t*Mathf.PI),-.259f);
            var v=Quaternion.AngleAxis(j%2==1?62:-31,X)*Y;
            y.Hoop(p,X*.038f,v*.019f,.0065f,j%3==1?"816849":"635440",7,4);
        }
        var pad=wall+P(.029f,1.157f,-.277f);
        y.Box(pad,P(.139f,.115f,.073f),"8e6c43",0);
        y.Hoop(pad+Y*.069f,X*.046f,Y*.046f,.011f,"867962",9,4,-1,0,180);
        y.Tube(pad-Z*.043f,pad-Z*.051f,.022f,.021f,black,0,8);
        y.Rod(wall+P(-1.851f,1.76f,-.236f),wall+P(1.824f,2.114f,-.236f),.097f,"846448",2,depth:.232f);
        y.Rod(wall+P(-1.814f,.727f,-.277f),wall+P(.378f,.498f,-.282f),.095f,"735139",2,depth:.192f);
        y.Rod(wall+P(1.891f,.77f,-.201f),wall+P(.813f,.62f,-.261f),.092f,oak,2,depth:.192f);
        for(int j=0;j<8;j++){
            float h=.42f+j*.0217f;
            var stub=wall+P(.373f,h,-.308f);
            y.Blade(stub,stub+Y*.037f,stub+P(.069f+.143f*Mathf.Sin(2.146f*j),-.028f,-.011f),"997451",true,-Z);
        }
        for(int s=-1;s<=1;s+=2){
            var staple=wall+P(s*1.689f,1.937f+.162f*s,-.263f);
            y.Box(staple,P(.079f,.42f,.096f),strap,0);
            y.Tube(staple+P(0,-.132f,-.046f),staple+P(0,-.132f,-.066f),.025f,.024f,bolt,0,6);
        }
    }
}
}
