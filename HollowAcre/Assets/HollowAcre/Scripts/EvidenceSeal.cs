using UnityEngine;
using static UnityEngine.Mathf;
using static HollowAcre.Art;
using static HollowAcre.Letter;

namespace HollowAcre {
public sealed partial class Specimen {
    // Sample the same bind cloud used for wounds once as the body settles.
    // Restrict the candidate to the thorax, away from an arm across the chest.
    internal void TagSurface(out Vector3 point,out Vector3 outward){
        Vector3 middle=(hips.position+chest.position)*.5f;
        var aim=Vector3.Lerp(middle,chest.position,.137f)+Vector3.up*.81f;
        for(int i=0;i<joints.Length;i++)lookup[i]=joints[i].InverseTransformPoint(aim)+centers[i];
        int closest=-1;float best=10;
        for(int i=0;i<surface.Length;i++){
            var v=surface[i];var link=joints[v.bone];
            if(link!=hips&&link!=chest&&link!=spine&&link!=gut)continue;
            float d=(lookup[v.bone]-v.rest).sqrMagnitude;
            if(d<best){best=d;closest=i;}
        }
        point=aim;
        if(closest>=0){
            var v=surface[closest];point=joints[v.bone].TransformPoint(v.rest-centers[v.bone]);
        }
        outward=(Vector3.up*.61f+(point-middle).normalized*.39f).normalized;
    }
}
sealed class EvidenceSeal {
    public readonly Transform root,plunger,lamp,seal;
    readonly TextMesh id;
    public bool ready;
    bool on,click;
    int prepared;
    public Vector3 contact;
    Vector3 normal;
    float nextSample;
    public EvidenceSeal(Transform parent){
        root=Node("Asset beacon",parent);
        seal=Node("Press plate",root);
        Transform Plate(Vector3 p,Vector3 size,string ink,float grain=.59f)=>Solid(seal,"Casing",p,size,ink,grain);
        Plate(new Vector3(0,0,.011f),new Vector3(.154f,.108f,.041f),"242724");
        Plate(new Vector3(0,0,-.013f),new Vector3(.139f,.099f,.014f),"b87f32");
        Plate(new Vector3(-.021f,0,-.021f),new Vector3(.089f,.07f,.008f),"dbca9d");
        for(int j=0;j<2;j++){
            float s=j*2-1;
            Plate(new Vector3(.059f*s,0,.039f),new Vector3(.011f,.074f,.11f),"636453",.32f);
            Plate(new Vector3(.045f,.041f*s,-.021f),new Vector3(.046f,.008f,.005f),"302f2d");
        }
        id=Label(seal,"3199",new Vector3(-.021f,.008f,-.027f),.029f,"282921",true);
        Label(seal,"RECOVERY",new Vector3(-.021f,-.018f,-.027f),.0091f,"282921",true);
        plunger=Solid(root,"Catch",new Vector3(.045f,0,-.02f),new Vector3(.03f,.055f,.022f),"787765",.246f);
        lamp=Solid(plunger,"Latched",new Vector3(0,.13f,-.53f),new Vector3(.52f,.33f,.13f),"66ffbd",1.31f);
        Reset();
    }
    public void Reset(){
        root.gameObject.SetActive(false);prepared=0;on=ready=click=false;nextSample=0;
    }
    public void Tick(Mission w,Specimen animal,Soundscape sound){
        if(!w.AdultDown||w.ice!=7||w.beings[0].age<.79f)return;
        if(!ready||w.beings[0].age<3.16f&&w.time>=nextSample){
            animal.TagSurface(out contact,out normal);ready=true;nextSample=w.time+.096f;
            root.SetPositionAndRotation(contact+normal*.018f,Quaternion.FromToRotation(Vector3.back,normal)*Quaternion.Euler(0,0,23));
        }
        float press=w.trapped?1:w.gate;
        if(press<=0){
            if(on){root.gameObject.SetActive(false);on=false;}
            click=false;return;
        }
        if(!on){
            on=true;root.gameObject.SetActive(true);
            if(press<.914f)sound.Play("take",contact,.367f,.873f,6);
        }
        if(prepared==0){Change(id,"3199");prepared=w.run+1;}
        seal.localPosition=Vector3.back*(.029f*(1-press));
        plunger.localPosition=new Vector3(.045f,0,-.061f+.041f*press);
        bool lit=w.trapped||Repeat(press*7,1)<.38f;
        if(lamp.gameObject.activeSelf!=lit)lamp.gameObject.SetActive(lit);
        if(!click&&press>.59f&&press<.98f){click=true;sound.Play("seat",contact,.682f,.876f,11);}
    }
}
public partial class Operation {
    EvidenceSeal seal;
}
}
