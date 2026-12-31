using UnityEngine;
using static HollowAcre.Art;
using static HollowAcre.Letter;
using static UnityEngine.Mathf;

namespace HollowAcre {
// On a folding survey tripod above the flood line. The pressure key travels
// with the copy head. The remaining tape runs from left to right.
sealed class WardRecorder {
    public Transform root;
    public readonly Transform obstacle;
    readonly Transform[] reels=new Transform[2],spokes=new Transform[2];
    readonly Transform lever,lamp,glint,clock;
    readonly TextMesh stencil;
    readonly Transform tape;
    public WardRecorder(Transform parent){
        root=Node("Ward / portable duplicator",parent);
        obstacle=Node("Survey tripod",parent);obstacle.gameObject.layer=8;
        var box=obstacle.gameObject.AddComponent<BoxCollider>();box.center=new Vector3(0,.505f,0);box.size=new Vector3(.42f,.975f,.222f);
        var frame=Node("Field kit",root);
        const string rubber="242421",brass="9e8255",khaki="69705b",metal="979581",black="111613",paint="b47032";
        Transform B(float x,float y,float z,float w,float h,float l,string c,float rough=.63f){
            return Solid(frame,"Casting",new Vector3(x,y,z),new Vector3(w,h,l),c,rough);
        }
        void Tube(Vector3 a,Vector3 b,float r,string c,float rough=.43f){
            var part=Solid(frame,"Steel",.5f*(a+b),new Vector3(r,(a-b).magnitude*.5f,r),c,rough,PrimitiveType.Cylinder);
            part.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
        }
        for(int j=0;j<3;j++){
            float a=j*2.094395f;
            Vector3 lateral=new Vector3(Sin(a),0,Cos(a));
            Vector3 foot=.294f*lateral,hinge=.069f*lateral+Vector3.up*.643f;
            var pole=Vector3.Lerp(foot,hinge,.475f);
            Tube(foot,pole,.026f,metal);Tube(pole,hinge,.037f,khaki);
            Tube(foot-Vector3.up*.048f,Vector3.Lerp(foot,hinge,.078f),.052f,rubber);
            Tube(Vector3.Lerp(foot,hinge,.439f),Vector3.Lerp(foot,hinge,.516f),.047f,brass);
            Bar(frame,"Spreader",Vector3.up*.374f,Vector3.Lerp(foot,hinge,.36f),.013f,metal);
            B(foot.x,.012f,foot.z,.085f,.023f,.061f,rubber);
        }
        Tube(Vector3.up*.348f,Vector3.up*.72f,.047f,"676558");
        Tube(Vector3.up*.575f,Vector3.up*.654f,.185f,rubber);
        Tube(Vector3.up*.666f,Vector3.up*.686f,.241f,brass);
        B(0,.698f,0,.414f,.046f,.253f,rubber);
        B(0,.715f,0,.456f,.008f,.195f,metal);
        B(0,.854f,0,.411f,.268f,.202f,khaki);
        B(0,.854f,-.097f,.404f,.255f,.028f,black);
        B(0,.854f,-.112f,.382f,.234f,.012f,"4d514b");
        B(-.064f,.88f,-.12f,.215f,.13f,.015f,rubber);
        B(-.064f,.88f,-.128f,.204f,.107f,.008f,"9e977a");
        B(-.064f,.88f,-.133f,.187f,.091f,.004f,"201b16");
        for(int j=0;j<2;j++){
            int sign=j==0?-1:1;
            float x=-.064f+sign*.048f;
            reels[j]=Solid(root,"Ferric spool",new Vector3(x,.88f,-.136f),new Vector3(.072f,.002f,.072f),"825637",.492f,PrimitiveType.Cylinder);
            reels[j].localEulerAngles=new Vector3(90,0,0);
            Tube(new Vector3(x,.88f,-.14f),new Vector3(x,.88f,-.145f),.037f,"b0ae92");
            Tube(new Vector3(x,.88f,-.145f),new Vector3(x,.88f,-.148f),.018f,black);
            spokes[j]=Solid(root,"Hub",new Vector3(x,.88f,-.15f),new Vector3(.006f,.034f,.004f),"e8dcb9");
            B(sign*.197f,.855f,.006f,.027f,.254f,.226f,"414238");
            B(sign*.211f,.859f,.006f,.008f,.185f,.179f,rubber);
            for(int m=-1;m<=1;m+=2){
                B(sign*.185f,.855f+m*.113f,.001f,.057f,.048f,.236f,rubber);
                Tube(new Vector3(sign*.178f,.855f+m*.109f,-.119f),new Vector3(sign*.178f,.855f+m*.109f,-.126f),.011f,metal);
            }
            B(.143f*sign,1.02f,.023f,.019f,.102f,.035f,metal);
            B(.143f*sign,.986f,.023f,.052f,.02f,.058f,rubber);
            B(.143f*sign,.85f,.109f,.039f,.235f,.022f,brass);
        }
        Tube(new Vector3(-.154f,1.067f,.023f),new Vector3(.154f,1.067f,.023f),.029f,"434035");
        Tube(new Vector3(-.092f,1.067f,.023f),new Vector3(.092f,1.067f,.023f),.04f,rubber);
        B(.107f,.868f,-.121f,.103f,.121f,.018f,rubber);
        B(.107f,.868f,-.129f,.09f,.102f,.014f,"90703d");
        lever=Solid(root,"Copy key",new Vector3(.107f,.87f,-.153f),new Vector3(.073f,.081f,.039f),"f6ad3a",.36f);
        Label(root,"COPY",new Vector3(.107f,.87f,-.175f),.0173f,"372218",true);
        B(.107f,.777f,-.119f,.114f,.053f,.017f,black);
        for(int i=0;i<8;i++)B(.062f+i*.013f,.777f,-.129f,.005f,.041f,.005f,"656855");
        B(-.063f,.78f,-.118f,.216f,.051f,.012f,"cbc4a4");
        stencil=Label(root,"E. WARD   01",new Vector3(-.064f,.78f,-.126f),.02f,"2d3027",true);
        B(-.061f,.957f,-.123f,.224f,.014f,.012f,black);
        tape=Solid(root,"Copy head",new Vector3(-.159f,.957f,-.131f),new Vector3(.023f,.008f,.005f),"fac674",1.08f);
        Tube(new Vector3(.169f,.976f,-.067f),new Vector3(.169f,1.056f,-.067f),.073f,black);
        Tube(new Vector3(.169f,1.047f,-.067f),new Vector3(.169f,1.103f,-.067f),.064f,paint);
        Tube(new Vector3(.169f,1.1f,-.067f),new Vector3(.169f,1.111f,-.067f),.07f,rubber);
        clock=Node("Signal",root,new Vector3(.169f,1.074f,-.067f));
        lamp=Solid(clock,"Strobe",Vector3.zero,new Vector3(.069f,.024f,.069f),"ff9230",1.34f,PrimitiveType.Cylinder);
        glint=Glow(clock,Vector3.zero,new Vector2(.42f,.42f),"ff8d29",1.227f);
        Tube(new Vector3(-.184f,.971f,-.042f),new Vector3(-.184f,1.098f,-.042f),.029f,rubber);
        Tube(new Vector3(-.184f,1.098f,-.042f),new Vector3(-.208f,1.327f,-.048f),.007f,metal);
        Tube(new Vector3(-.208f,1.323f,-.048f),new Vector3(-.209f,1.344f,-.048f),.014f,rubber);
        var pieces=frame.GetComponentsInChildren<MeshFilter>();
        var combine=new CombineInstance[pieces.Length];
        for(int i=0;i<pieces.Length;i++){combine[i].mesh=pieces[i].sharedMesh;combine[i].transform=root.worldToLocalMatrix*pieces[i].transform.localToWorldMatrix;}
        var mesh=new Mesh{name="Survey tripod and deck"};mesh.CombineMeshes(combine,true,true);
        Draw(root,mesh,iron);frame.gameObject.SetActive(false);Object.Destroy(frame.gameObject);
        SoftShadow(root,.91f,.837f);
        root.gameObject.SetActive(false);
    }
    public void Place(int n){
        root.SetPositionAndRotation(FieldArchive.Base(n),FieldArchive.Turn(n));
        obstacle.SetPositionAndRotation(root.position,root.rotation);obstacle.gameObject.SetActive(true);
        Change(stencil,"E. WARD      0"+(1+n));
        root.gameObject.SetActive(true);
    }
    public void Update(Mission w,Vector3 eye){
        float t=w.transfer,age=w.time-w.pulseAt;
        bool pulse=w.decoded<0&&(t>0||age>.07f&&age<.21f||age>.385f&&age<.546f);
        if(clock.gameObject.activeSelf!=pulse)clock.gameObject.SetActive(pulse);
        if(pulse){
            float size=Clamp((eye-clock.position).magnitude*.116f,.186f,.573f);
            glint.localScale=new Vector3(size,size,1);
            var normal=(eye-clock.position).normalized;
            glint.position=clock.position+normal*.048f;Face(glint,eye);
        }
        if((eye-root.position).sqrMagnitude>81)return;
        tape.localPosition=new Vector3(-.16f+t*.19f,.957f,-.131f);
        for(int j=0;j<2;j++){
            float f=j==0?1-t:t;
            float d=.044f+.037f*Sqrt(f);
            reels[j].localScale=new Vector3(d,.002f,d);
            spokes[j].localEulerAngles=new Vector3(0,0,594*t+(j==0?t*t:2*t-t*t)*335);
        }
        lever.localPosition=new Vector3(.107f,.87f,w.reader>=0?-.146f:-.153f);
    }
}
}
