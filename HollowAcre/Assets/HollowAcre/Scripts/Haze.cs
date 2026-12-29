using UnityEngine;
using static HollowAcre.Art;
namespace HollowAcre {
public static class Haze {
    public static void Build(Transform root){
        if(root.name!="02 / Hollow Acre"&&root.name!="01 / Forward station")return;
        var vapour=Art.Material("Suspension");
        void Rift(float x,float y,float z,float width,float h,float depth,string tone,float density){
            Solid(root,"Suspended dust",new Vector3(x,y,z),new Vector3(width,h,depth),tone,density,PrimitiveType.Cube,vapour);
        }
        if(root.name=="01 / Forward station"){
            Rift(-.31f,1.966f,-76.405f,3.26f,1.878f,1.32f,"f6ecd0",.017f);
            Rift(-1.826f,1.228f,-76.413f,.929f,.949f,.862f,"ffbf7b",.027f);
            Rift(-2.147f,1.836f,-73.257f,3.064f,2.19f,1.183f,"95c1d5",.016f);
        }else{
            Rift(-7.56f,3.143f,-12.41f,4.585f,4.367f,4.58f,"ffd498",.061f);
            Rift(-11.926f,1.989f,-2.02f,2.2f,2.12f,2.252f,"fdd094",.048f);
            Rift(12.092f,1.936f,-2.039f,2.04f,2.174f,2.305f,"dcdac3",.042f);
            Rift(-.121f,2.6f,13.05f,3.041f,2.857f,2.28f,"fcc684",.053f);
            Rift(-3.8f,2.672f,20.41f,3.029f,3.011f,2.73f,"f2c37c",.045f);
            Rift(17.4f,1.99f,-6.43f,1.923f,1.623f,1.867f,"efbe9a",.035f);
            Rift(-17.9f,1.969f,2f,2.186f,2.195f,2.304f,"bccfca",.048f);
        }
    }
}
}
