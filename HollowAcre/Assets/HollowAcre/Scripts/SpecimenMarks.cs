using UnityEngine;

namespace HollowAcre {
public sealed partial class Specimen {
    // Use a coarse surface for glancing misses and the evidence seal.
    // Actual entry marks come from a ray against the posed triangles.
    struct SkinPoint {
        public Vector3 rest;
        public int bone;
    }
    static SkinPoint[] surface;
    static Vector3[] centers;
    static readonly int SplashA=Shader.PropertyToID("_WoundA"),SplashB=Shader.PropertyToID("_WoundB"),SplashC=Shader.PropertyToID("_WoundC");
    readonly Vector4[] wounds=new Vector4[3];
    readonly MaterialPropertyBlock marks=new MaterialPropertyBlock();
    Transform[] joints;
    Vector3[] lookup;
    int nextWound;
    void PrepareSkin(){
        joints=model.skin.bones;
        lookup=new Vector3[joints.Length];
        if(surface!=null)return;
        var skin=MeshFile.Read("Art/Specimen")["Skin"];
        var shape=skin.mesh.vertices;
        BuildSkinIndex(skin.mesh.triangles,skin.weights,shape,skin.center,joints.Length);
        var bind=skin.mesh.bindposes;
        centers=new Vector3[bind.Length];
        for(int j=0;j<bind.Length;j++)centers[j]=skin.center-bind[j].MultiplyPoint3x4(Vector3.zero);
        const int stride=13;
        surface=new SkinPoint[(shape.Length+stride-1)/stride];
        for(int k=0;k<surface.Length;k++){
            int v=k*stride;
            surface[k]=new SkinPoint{rest=shape[v],bone=skin.weights[v].boneIndex0};
        }
    }
    void ClearMarks(){
        if(nextWound==0)return;
        for(int i=0;i<3;i++)wounds[i]=Vector4.zero;
        nextWound=0;
        model.skin.SetPropertyBlock(null);distanceSkin.SetPropertyBlock(null);
    }
    public void Stain(Vector3 point,Vector3 direction,bool skull){
        Vector3 nearEntry=point-direction*(.083f*scale);
        bool exact=CutPoint(point,direction,out var q);
        if(!exact){
        for(int j=0;j<joints.Length;j++)lookup[j]=joints[j].InverseTransformPoint(nearEntry)+centers[j];
        int index=-1;float best=1.28f;
        for(int s=0;s<surface.Length;s++){
            var v=surface[s];float sq=(lookup[v.bone]-v.rest).sqrMagnitude;
            if(sq<best){best=sq;index=s;}
        }
        if(index<0)return;
        q=surface[index].rest;
        }
        int use=-1;
        for(int k=0;k<3;k++){
            if(wounds[k].w>0&&((Vector3)wounds[k]-q).sqrMagnitude<.00321f){use=k;break;}
        }
        float size=skull?.047f:.0605f;
        if(use<0)use=nextWound++%3;
        else size=Mathf.Min(skull?.068f:.092f,Mathf.Sqrt(1/wounds[use].w)+.007f);
        wounds[use]=new Vector4(q.x,q.y,q.z,1/(size*size));
        marks.SetVector(SplashA,wounds[0]);marks.SetVector(SplashB,wounds[1]);marks.SetVector(SplashC,wounds[2]);
        model.skin.SetPropertyBlock(marks);distanceSkin.SetPropertyBlock(marks);
    }
}
}
