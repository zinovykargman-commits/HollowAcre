using System.Collections.Generic;
using UnityEngine;
using static HollowAcre.Art;
using static UnityEngine.Mathf;
namespace HollowAcre {
public sealed partial class LowWater {
    struct Fitting {
        public Vector3 point,axis;
        public float high,dust;
        public string colour;
    }
    const string Sodium="ffc680",TubeWhite="c5e2df",BlueWhite="8bbfc5",Signal="ff723d";
    readonly List<Fitting> fixtures=new List<Fitting>();
    partial void Lamps(){
        void Hang(float x,float y,float z,float roof,string rgb,float output,float reach,float haze=0,Vector3 axis=default){
            var p=P(x,y,z);
            fixtures.Add(new Fitting{point=p,high=roof,colour=rgb,dust=haze,axis=axis});
            yard.Light(p-Y*.151f,rgb,output,reach);
        }
        Hang(-3.04f,3.026f,-19.63f,4.31f,Sodium,3.7f,6.59f,.044f,Z);
        Hang(3.31f,3.37f,-20.47f,4.31f,TubeWhite,2.64f,6.32f);
        Hang(-1.46f,3.02f,-12.6f,3.73f,"c5ddcb",4.42f,7.3f,.039f,X);
        Hang(6.14f,3.22f,-13.82f,3.73f,Sodium,4.38f,7.91f,0,Z);
        Hang(-10.22f,3.06f,-13.31f,3.73f,"e7ab64",4.87f,8.142f,.059f);
        Hang(-17.59f,2.91f,-12.85f,3.73f,BlueWhite,1.618f,5.1f,0,X);
        Hang(15.36f,3.09f,-12.16f,3.73f,TubeWhite,3.118f,7.49f,.043f,X);
        // The crane bay has just two surviving sodium fixtures. At the cold
        // end of the hall the difference in colour comes from the old fanlight.
        Hang(-5.47f,5.99f,-4.17f,9.58f,"ffbb6e",11.51f,13.06f,.076f);
        Hang(2.67f,6.53f,7.83f,9.58f,Sodium,11.43f,11.4f,.073f);
        Hang(6.43f,4.74f,-3.68f,9.58f,TubeWhite,6.29f,8.129f,.033f,Z);
        yard.Light(P(-2.06f,5.89f,9.71f),"79bdd5",14.16f,10.68f);
        yard.Light(P(.6f,1.58f,10.65f),"7ba6ad",2.35f,4.13f);
        yard.Light(P(-7.287f,2.931f,5.375f),Signal,4.722f,6.57f);
        yard.Light(P(3.413f,2.311f,-16.817f),TubeWhite,1.631f,3.31f);
        yard.Light(P(-4.282f,2.243f,-16.957f),Sodium,1.612f,2.651f);
        yard.Light(P(-11.612f,2.334f,24.017f),"c1d898",1.216f,3.327f);
        yard.Light(P(-3.04f,2.173f,-.091f),"c3d1ad",1.88f,4.36f);
        Hang(-14.71f,3.47f,-3.42f,4.45f,Sodium,5.819f,7.294f,.057f,X);
        Hang(-18.95f,3.31f,4.14f,4.45f,"aebea9",3.8f,7.06f,0,Z);
        Hang(-12.16f,3.39f,8.53f,4.45f,TubeWhite,3.457f,6.7f,.046f);
        Hang(14.62f,3.49f,2.43f,4.66f,"dbe3c7",4.76f,7.26f,.052f,X);
        Hang(17.05f,3.18f,-4.93f,4.66f,"86babb",4.26f,8.83f,0,Z);
        Hang(19.69f,3.53f,8.87f,4.66f,"efa35e",4.28f,7.87f,.033f);
        Hang(-12.72f,3.13f,15.58f,4.04f,"b5d6c2",3.57f,7.123f,.027f,X);
        Hang(-18.62f,3.16f,22.69f,4.04f,"ffa64e",3.1f,6.14f,.018f);
        Hang(-3.15f,3.925f,19.2f,5.86f,"95c8ce",5.42f,7.467f,.06f);
        Hang(5.42f,4.09f,15.77f,5.86f,"ffab68",4.19f,7.67f,0,Z);
        Hang(14.93f,3.74f,18.87f,5.18f,"fca75a",5.17f,8.59f,.064f);
        Hang(19.64f,3.53f,13.78f,5.12f,TubeWhite,3.06f,7.29f,0,X);
        yard.Light(P(10.77f,1.29f,22.07f),"929d9c",1.074f,5.285f);
        yard.Light(Exit-Z*.21f,"e97936",1.37f,2.98f);
    }
    void MountLights(){
        Material dust=Art.Material("Suspension");
        foreach(var lamp in fixtures){
            var p=lamp.point;
            ShellBatch(p);
            var tone=lamp.colour;
            var top=p+Y*(lamp.high-p.y);
            if(lamp.axis!=default){
                Vector3 u=lamp.axis,v=Normal(u);
                var q=Frame(u);
                yard.BoxQ(p+Y*.138f,P(1.637f,.169f,.317f),q,"676756",Wall);
                yard.BoxQ(p+Y*.037f,P(1.69f,.081f,.373f),q,"a29f8a",Wall);
                yard.BoxQ(p+Y*.005f,P(1.47f,.031f,.287f),q,"a5a690",Wall);
                for(int s=-1;s<2;s+=2){
                    var mount=p+u*(s*.704f);
                    yard.BoxQ(mount+Y*.07f,P(.106f,.205f,.314f),q,"494d41",Wall);
                    yard.Tube(mount+Y*.13f,top+u*s*.704f,.014f,.018f,Tar,-1,5,false,.683f,capped:false);
                    var tube=p+v*(s*.082f)-Y*.021f;
                    yard.Tube(tube-u*.697f,tube+u*.697f,.031f,.031f,tone,-1,7,false,1.1f,capped:false);
                }
            }else{
                yard.Tube(p+Y*.356f,top,.022f,.019f,Tar,-1,5,false,.561f,capped:false);
                yard.Tube(p+Y*.22f,p+Y*.403f,.129f,.089f,Ferro,Wall,8);
                yard.Tube(p+Y*.079f,p+Y*.263f,.267f,.126f,Ferro,Wall,14,false,.413f);
                yard.Tube(p+Y*.046f,p+Y*.083f,.269f,.277f,"b4af8d",0,14);
                yard.Tube(p+Y*.024f,p+Y*.057f,.113f,.202f,tone,-1,11,false,1.1f);
                yard.Tube(p-Y*.119f,p+Y*.028f,.061f,.112f,tone,-1,10,false,1.1f);
                for(int k=0;k<4;k++){
                    var a=Tooth(.121f,.037f,k*1.570796f);
                    yard.Rod(p+a,p+.581f*a-Y*.159f,.013f,Tar);
                }
                yard.Tube(p-Y*.156f,p-Y*.132f,.084f,.079f,Bare,-1,9);
            }
            if(lamp.dust>0){
                float h=Min(p.y-.112f,lamp.axis==default?5.38f:2.83f);
                var size=P(h*1.17f,h,h*1.17f);
                Solid(root,"Steam in the light well",p-Y*(h*.443f),size,tone,lamp.dust,PrimitiveType.Cube,dust);
                yard.Halo(p-Y*.087f,lamp.axis==default?1.95f:1.54f,tone,.377f);
            }
        }
    }
}
}
