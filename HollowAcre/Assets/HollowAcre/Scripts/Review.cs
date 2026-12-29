#if ACRE_QA
using UnityEngine;
using System;
using System.Collections;
using System.IO;
using static HollowAcre.Art;
namespace HollowAcre {
public partial class Review:MonoBehaviour {
    public static string Dir=>Environment.GetEnvironmentVariable("ACRE_SHOTS")??Path.Combine(Application.temporaryCachePath,"AcreShots");
    public static void Shoot(Camera cam,string name,int w=1380,int h=920) {
        Directory.CreateDirectory(Dir);
        var prev=RenderTexture.active;
        var tar=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB){antiAliasing=4};
        var old=cam.targetTexture;
        cam.targetTexture=tar;cam.Render();RenderTexture.active=tar;
        var img=new Texture2D(w,h,TextureFormat.RGB24,false);
        img.ReadPixels(new Rect(0,0,w,h),0,0);img.Apply(false);
        File.WriteAllBytes(Path.Combine(Dir,name+".png"),img.EncodeToPNG());
        cam.targetTexture=old;RenderTexture.active=prev;tar.Release();Destroy(tar);Destroy(img);
        Debug.Log("HA_CAPTURE "+name);
    }
    Camera c;
    public void Aim(Vector3 p,Vector3 focus,float fov=57,float power=1f) {
        c.transform.position=p;c.transform.LookAt(focus);c.fieldOfView=fov;
        Shader.SetGlobalVector("_EyeLamp",new Vector4(p.x,p.y-.1f,p.z,power));
        Shader.SetGlobalVector("_LampAxis",c.transform.forward);
        Shader.SetGlobalVector("_LampRight",c.transform.right);
    }
    IEnumerator Start(){
        c=gameObject.AddComponent<Camera>();c.nearClipPlane=.025f;c.farClipPlane=150;c.allowHDR=false;
        var m=MeshFile.Read("Art/Specimen").Spawn(null,Specimen.Tissue);
        m.root.localRotation=Quaternion.Euler(0,156,0);
        m.Parent("Eye.L","Head");m.Parent("Eye.R","Head");m.Parent("Jaw","Head");m["Head"].localRotation=Quaternion.Euler(18,17,-4);
        m["Jaw"].localRotation=Quaternion.Euler(2,0,0);
        var yard=new Yard("Camera test");
        yard.Light(new Vector3(-1,4,1),"c7e9ff",1.2f,6);
        yard.Box(new Vector3(0,-.11f,0),new Vector3(16,.22f,17),"84756c",2);
        yard.Box(new Vector3(0,2,3),new Vector3(16,5,.26f),"745542",3);
        for(int j=-4;j<5;j++)yard.Box(new Vector3(j*1.7f,2,2.72f),new Vector3(.2f,5,.29f),"604336",13);
        yard.Dump();
        var sh=SoftShadow(null,1.9f,1.3f);
        yield return null;
        Aim(new Vector3(0,1.48f,-3.77f),new Vector3(0,1.53f,0),55,.64f);
        Shoot(c,"field-study",1050,1120);
        Aim(new Vector3(.37f,2.51f,-1.14f),new Vector3(.12f,2.554f,-.2f),37,.26f);
        Shoot(c,"specimen-face",1000,840);
        m.root.localRotation=Quaternion.Euler(0,90,0);
        Aim(new Vector3(0,1.5f,-3.3f),new Vector3(0,1.5f,0),53,.43f);Shoot(c,"specimen-side",850,1050);
        Destroy(yard.root.gameObject);Destroy(m.root.gameObject);Destroy(sh.gameObject);yield return null;
        yield return More();
        Debug.Log("HA_GALLERY_DONE");Application.Quit();
    }
    IEnumerator More(){
        var lenses=new VisorLight();lenses.Bind(0);
        var room=Site.Station();var range=new Range(room.root);
        var shot=new Vector3(0,1.429f,-79.33f);
        for(int i=0;i<3;i++)Check(range.Trace(shot,(Range.Position(i)-shot).normalized,5,out _),"practice plate "+i);
        Check(range.Centers==3&&range.Total==3&&range.Hits==3,"practice center counter");
        Check(!range.Trace(shot,Vector3.forward,5,out _)&&range.Total==3,"ignore shots away from rack");
        Check(!range.Trace(shot,(new Vector3(.71f,1.43f,-83.17f)-shot).normalized,5,out _)&&range.Total==4,"practice miss");
        range.Reset();
        Check(range.Hits==0&&range.Total==0&&range.Centers==0,"practice reset");
        yield return null;yield return Bench(room);
        void Shot(Yard y,string name,Vector3 p,Vector3 look,float angle=60,float lamp=.6f){
            Aim(p,look,angle,lamp);y.UpdateHalos(p);Shoot(c,name,1190,739);
        }
        Shot(room,"practice",new Vector3(.34f,1.65f,-79.03f),Range.Position(1)-Vector3.up*.22f,54,0);
        Shot(room,"station",Plan.Base+Vector3.up*1.65f,new Vector3(0,1.49f,-76),57,0);
        Shot(room,"stationside",new Vector3(-3.9f,1.65f,-79),new Vector3(.42f,1.41f,-75.5f),52,0);
        room.root.gameObject.SetActive(false);
        lenses.Bind(1);
        var f=Site.Farm();yield return null; yield return MotionProof(f);MissionProof(f);
        Shot(f,"exterior",Plan.Arrival+Vector3.up*1.65f,new Vector3(0,2.63f,-.77f),65);
        Shot(f,"barn",new Vector3(-4.7f,1.61f,6.3f),new Vector3(.1f,3.71f,15.1f),67,.476f);
        Shot(f,"pen",new Vector3(6,1.67f,-5.63f),new Vector3(.4f,2.186f,5),50,.33f);
        Shot(f,"pump",new Vector3(-13.9f,1.65f,-1.56f),new Vector3(-19.3f,1.05f,-.72f),63,.621f);
        Shot(f,"hatchery",new Vector3(13.41f,1.65f,-1.61f),new Vector3(19.29f,1.05f,-3.1f),65,.67f);
        Shot(f,"barn-interior",new Vector3(1.64f,1.65f,15.2f),new Vector3(-1.69f,1.47f,22),67,.72f);
        Shot(f,"silo",new Vector3(-6.48f,1.65f,-11.58f),new Vector3(-15.26f,2.5f,1),57,.51f);
        Shot(f,"truck",new Vector3(2,1.6f,-15.5f),Plan.Truck,48,.329f);
        Shot(f,"plan",new Vector3(0,46,1),new Vector3(0,0,1.06f),68,0);
        yield return null;
    }
}
}
#endif
