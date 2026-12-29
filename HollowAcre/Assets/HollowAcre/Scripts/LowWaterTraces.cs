using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class LowWater {
    partial void FieldNotes(){
        yard.Subgroup(25);TornKit();
        yard.Subgroup(26);ScreenTools();
        yard.Subgroup(27);MeterBag();
        yard.Subgroup(0);
    }
    void TornKit(){
        // The pack feeds at the end of this trace. Its mouth is centred
        // on the split in the gauntlet, clear of the worker rescue paths.
        var boot=P(-6.556f,.088f,5.249f);
        var q=Quaternion.Euler(-5,137,86);
        var up=q*Y;
        var forward=q*Z;
        var right=q*X;
        var sole=new[]{
            Section(-.011f,.077f,.159f,.068f),Section(.007f,.084f,.166f,.068f),
            Section(.023f,.084f,.166f,.068f),Section(.028f,.072f,.149f,.068f)
        };
        yard.Loft(boot,q,sole,"302f26",Wall,11,.673f,0,.841f);
        var tread=boot-up*.017f;
        for(int k=-1;k<=1;k++)yard.BoxQ(tread+forward*(k*.109f+.062f),P(.121f,.029f,.083f),q,"35332a",Wall);
        var upper=new[]{
            Section(.018f,.078f,.154f,.064f),Section(.033f,.079f,.149f,.063f),
            Section(.062f,.076f,.142f,.059f),Section(.087f,.074f,.128f,.043f),
            Section(.116f,.068f,.107f,.024f),Section(.15f,.061f,.086f,.011f),
            Section(.171f,.064f,.073f,.012f),Section(.19f,.059f,.071f,.009f),
            Section(.218f,.069f,.075f),Section(.229f,.072f,.079f),
            Section(.242f,.069f,.074f),Section(.269f,.077f,.082f,.002f),
            Section(.282f,.078f,.076f,.005f),Section(.294f,.079f,.077f,.006f)};
        yard.Loft(boot,q,upper,"76634f",Base,14,.746f,.003f,.692f,3.731f);
        // A safety toe with a separate welt, gathered leather at the ankle
        // and dark soaked cord passed through ferrules on the two quarters.
        Vector3 Toe(int ring,int k){
            Vector4 r=upper[ring];
            float theta=(k-5)*(.248f-.033f*ring);
            float angle=Sign(Sin(theta))*Pow(Abs(Sin(theta)),.746f);
            float taper=Pow(Cos(theta),.746f);
            return boot+up*(r.x+.006f)+right*(angle*(r.y+.005f))+forward*(r.w+taper*(r.z+.005f));
        }
        for(int k=0;k<10;k++)for(int r=0;r<4;r++){
            var a=Toe(r,k);var b=Toe(r,k+1);
            var c=Toe(r+1,k+1);var d=Toe(r+1,k);
            yard.Facet(a,b,c,d,"655948",1,4.56f,.65f,true,(forward+up*(.24f*r)).normalized);
            if(r==3)yard.Rod(c,d,.006f,"463724");
        }
        yard.Hoop(boot+up*.025f+forward*.066f,right*.083f,forward*.158f,.007f,"443923",15,4,1);
        var cuff=boot+up*.288f+forward*.005f;
        yard.Hoop(cuff,right*.079f,forward*.076f,.012f,"51402d",14,5,9);
        yard.Hoop(cuff-up*.012f,right*.081f,forward*.079f,.005f,"322d24",14,4,1);
        Ferrule(cuff-up*.012f,up,.003f,.076f,"160e0b",13);
        yard.Hoop(cuff-up*.008f,right*.07f,forward*.069f,.007f,"371a14",14,4,1);
        var heights=new[]{.117f,.144f,.172f,.197f,.218f};
        var reach=new[]{.131f,.106f,.088f,.083f,.076f};
        var cord=new Vector3[3];
        for(int s=-1;s<2;s+=2){
            var eyelets=new Vector3[heights.Length];
            for(int k=0;k<heights.Length;k++){
                var a=boot+up*heights[k]+forward*(reach[k]-.007f)+right*(.036f*s);
                var normal=(forward+right*(s*.39f)+up*(k<2?.742f:.186f)).normalized;
                Ferrule(a,normal,.006f,.008f,"6a5740",6,.518f);
                eyelets[k]=a;
                if(k==0)continue;
                var end=a-right*(s*.067f);
                cord[0]=eyelets[k-1];cord[1]=(cord[0]+end)*.5f+forward*(.009f+s*.002f);cord[2]=end;
                yard.Hose(cord,.0034f,"342c20",4,Wall,.76f);
            }
            yard.Hose(eyelets,.0041f,"473727",4,Wall,.693f);
            var fold=boot+right*(.054f*s);
            yard.Hose(new[]{fold+up*.056f+forward*.161f,fold+up*.083f+forward*.119f,
                fold+up*.142f+forward*.053f,fold+up*.218f+forward*.049f,fold+up*.266f+forward*.051f},
                .005f,"4c3c2f",4,Wall,.731f);
        }
        var glove=P(-6.781f,.056f,5.138f);
        var g=Quaternion.Euler(7,12,-4);
        var palm=new[]{
            Section(-.031f,.052f,.083f,.009f),Section(.004f,.061f,.096f,.011f),
            Section(.021f,.056f,.083f,.021f),Section(.029f,.012f,.031f,.029f)
        };
        yard.Loft(glove,g,palm,"925735",Wall,9,.768f,.002f,.531f);
        yard.Tube(glove-Z*.084f,glove-Z*.161f,.059f,.076f,"643222",Wall,9);
        for(int k=0;k<4;k++){
            var start=glove+Z*.087f+X*((k-1.5f)*.027f);
            float l=.116f-Abs(k-1)*.018f;
            yard.Hose(new[]{start,start+P(0,.022f,l*.419f),start+P(-.006f,.062f,l*.711f),start+P(-.019f,.079f,l)},
                .015f,k==1?"804126":"744835",6,Wall,.592f,.841f);
        }
        yard.Hose(new[]{glove-X*.044f,glove+P(-.078f,.066f,.016f),glove+P(-.063f,.115f,.023f)},.022f,"925130",6,Wall,.572f,.75f);
        var shreds=P(-6.693f,.148f,5.302f);
        for(int j=0;j<5;j++){
            var strip=shreds+P(j*.017f-.061f,.016f*Sin(2.11f*j),.026f*Cos(1.614f*j));
            var end=strip+P(-.086f,-.138f,.102f+.034f*j);
            yard.Hose(new[]{strip,strip+Z*.027f-Y*.01f,strip+Z*.064f-Y*.058f,end},.015f,
                j==2?"af7857":"773126",5,Wall,.424f,.794f);
        }
    }
    void Spanner(Vector3 origin,Vector3 along){
        var v=Vector3.Cross(Y,along);
        var end=origin+along*.239f;
        yard.Rod(origin,end,.021f,Bare,Wall,false,.034f);
        for(int j=-1;j<2;j+=2){
            var hub=j<0?origin:end;
            yard.Hoop(hub,v*.033f,along*.037f,.009f,Bare,11,5,Wall,j<0?0:148,j<0?360:238);
        }
    }
    void ScreenTools(){
        var tray=P(-15.431f,.178f,17.942f);
        var q=Quaternion.Euler(0,19,0);
        var u=q*X;var n=q*Z;
        yard.BoxQ(tray-Y*.095f,P(.574f,.166f,.266f),q,"88432e",Wall);
        yard.BoxQ(tray-Y*.029f,P(.492f,.064f,.227f),q,Tar,Wall);
        for(int j=-1;j<2;j+=2){
            yard.BoxQ(tray+u*(.268f*j),P(.042f,.128f,.269f),q,"88432e",Wall);
            yard.BoxQ(tray+n*(.116f*j),P(.486f,.071f,.041f),q,"a96439",Wall);
        }
        yard.Hose(new[]{tray-u*.161f,tray-u*.159f+Y*.138f,tray-u*.112f+Y*.174f,tray+u*.11f+Y*.174f,
            tray+u*.161f+Y*.129f,tray+u*.161f},.017f,Tar,6,0);
        Spanner(tray-u*.076f+Y*.026f+n*.046f,u);
        Spanner(Flat(tray)+P(.316f,.029f,-.114f),P(.62f,0,-.785f));
        HardHat(P(-15.124f,.008f,16.197f),Quaternion.Euler(0,41,0)*X,"967740");
        var cover=P(-16.857f,.941f,18.826f);
        yard.GaugeStamp(Gauge.Voss,cover,Quaternion.Euler(0,-18,0)*(X*.148f),Quaternion.Euler(0,-18,0)*(Z*.091f),.069f);
    }
    void MeterBag(){
        var bag=P(15.069f,0,17.032f);
        var q=Quaternion.Euler(0,-37,0);
        var profile=new[]{Section(.013f,.208f,.117f),Section(.054f,.253f,.139f),Section(.215f,.223f,.116f),
            Section(.244f,.204f,.098f),Section(.247f,.017f,.016f)};
        yard.Loft(bag,q,profile,"796244",Wall,11,.337f,.003f,.617f);
        for(int k=-1;k<2;k+=2){
            var band=bag+q*P(k*.126f,.136f,0);
            yard.BoxQ(band,P(.052f,.249f,.27f),q,"46443a",Wall);
            yard.BoxQ(band+q*P(0,.024f,-.138f),P(.076f,.071f,.014f),q,Bare,Wall);
        }
        var reel=P(15.516f,.086f,17.341f);
        Ferrule(reel,Y,.16f,.193f,Midnight,14);
        for(int j=-1;j<2;j+=2){
            var shoulder=reel+Y*.071f*j;
            Ferrule(shoulder,Y,.024f,.242f,Ochre,16);
        }
        Ferrule(reel+Y*.082f,Y,.044f,.049f,Tar,8);
        var lead=new[]{reel-X*.189f,P(15.198f,.061f,17.681f),P(14.854f,.019f,17.523f),P(14.483f,.024f,16.859f),
            P(14.731f,.019f,16.487f),P(15.007f,.011f,16.526f),P(15.146f,.027f,16.712f),bag+P(.223f,.106f,-.051f)};
        yard.Hose(lead,.017f,"282822",6,0,.36f);
        var probe=bag+P(-.243f,.02f,-.769f);
        var d=P(.616f,0,.788f);
        Ferrule(probe,d,.231f,.023f,Ochre,7);
        Ferrule(probe+d*.16f,d,.147f,.009f,Bare,6);
    }
}
}
