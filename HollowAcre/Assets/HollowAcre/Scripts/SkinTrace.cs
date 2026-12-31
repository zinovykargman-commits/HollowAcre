using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
namespace HollowAcre {
public sealed partial class Specimen {
    // A one-time rest-space index shared by the entire brood. Each bucket
    // travels on its dominant bone. Skin only the faces close to an impact.
    sealed class Patch {
        public Vector3 center;
        public float radius;
        public int joint;
        public readonly List<int> faces=new List<int>(48);
    }
    static Patch[] cells;
    static Vector3[] bindPoints,deformed;
    static int[] visited,face;
    static Matrix4x4[] boneMatrix;
    static BoneWeight[] influence;
    static int serial;
    static void BuildSkinIndex(int[] triangles,BoneWeight[] weights,Vector3[] points,Vector3 offset,int jointCount){
        face=triangles;influence=weights;bindPoints=points;
        visited=new int[points.Length];deformed=new Vector3[points.Length];
        var map=new Dictionary<Vector4,Patch>();
        for(int j=0;j<points.Length;j++)points[j]+=offset;
        for(int j=0;j<triangles.Length;j+=3){
            int i=triangles[j],bone=weights[i].boneIndex0;
            var avg=(points[i]+points[triangles[j+1]]+points[triangles[j+2]])*(1f/3f);
            var key=new Vector4(Floor(avg.x*6),Floor(avg.y*6),Floor(avg.z*6),bone);
            if(!map.TryGetValue(key,out var item)){
                item=new Patch{center=new Vector3(key.x+.5f,key.y+.5f,key.z+.5f)/6,joint=bone};
                map.Add(key,item);
            }
            item.faces.Add(j);
            for(int k=0;k<3;k++){
                int v=triangles[j+k];
                float padding=weights[v].weight0>.99f&&weights[v].boneIndex0==bone?.015f:.134f;
                item.radius=Max(item.radius,(points[v]-item.center).magnitude+padding);
            }
        }
        cells=new Patch[map.Count];map.Values.CopyTo(cells,0);
        boneMatrix=new Matrix4x4[jointCount];
    }
    // Shared scratch space is used only during a synchronous impact.
    static Vector3 Posed(int v){
        if(visited[v]==serial)return deformed[v];
        var p=bindPoints[v];var w=influence[v];
        var value=boneMatrix[w.boneIndex0].MultiplyPoint3x4(p)*w.weight0;
        if(w.weight1>0)value+=boneMatrix[w.boneIndex1].MultiplyPoint3x4(p)*w.weight1;
        if(w.weight2>0)value+=boneMatrix[w.boneIndex2].MultiplyPoint3x4(p)*w.weight2;
        if(w.weight3>0)value+=boneMatrix[w.boneIndex3].MultiplyPoint3x4(p)*w.weight3;
        visited[v]=serial;return deformed[v]=value;
    }
    bool CutPoint(Vector3 impact,Vector3 direction,out Vector3 rest){
        rest=default;
        if(direction.sqrMagnitude<.001f)return false;
        ++serial;
        for(int i=0;i<joints.Length;i++){
            var m=joints[i].localToWorldMatrix;
            Vector3 t=m.MultiplyPoint3x4(-centers[i]);
            m.m03=t.x;m.m13=t.y;m.m23=t.z;boneMatrix[i]=m;
        }
        Vector3 ray=direction.normalized;
        var origin=impact-ray*(.732f*scale);
        float stop=1.55f*scale;bool found=false;
        for(int j=0;j<cells.Length;j++){
            var item=cells[j];
            var separation=boneMatrix[item.joint].MultiplyPoint3x4(item.center)-origin;
            float radius=item.radius*scale;
            float d=Clamp(Vector3.Dot(separation,ray),0,stop);
            if((separation-ray*d).sqrMagnitude>radius*radius)continue;
            var list=item.faces;
            for(int m=0;m<list.Count;m++){
                int k=list[m],a=face[k],b=face[k+1],c=face[k+2];
                var p=Posed(a);var e1=Posed(b)-p;var e2=Posed(c)-p;
                var cross=Vector3.Cross(ray,e2);
                float det=Vector3.Dot(e1,cross);
                if(Abs(det)<.00000001f)continue;
                var v=origin-p;
                float u=Vector3.Dot(v,cross)/det;
                if(u<0||u>1)continue;
                var q=Vector3.Cross(v,e1);
                float w=Vector3.Dot(ray,q)/det;
                if(w<0||u+w>1)continue;
                float t=Vector3.Dot(e2,q)/det;
                if(t<0||t>=stop)continue;
                stop=t;found=true;
                rest=bindPoints[a]*(1-u-w)+bindPoints[b]*u+bindPoints[c]*w;
#if ACRE_QA
                skinError=(p+e1*u+e2*w-(origin+ray*t)).magnitude;
#endif
            }
        }
#if ACRE_QA
        if(found)traced++;
        Debug.Log($"HA_SURFACE cut={found} residual_mm={skinError*1000:F4} depth={stop/scale-.732f:F4} rest={rest:F3}");
#endif
        return found;
    }
#if ACRE_QA
    internal int traced;
    float skinError;
#endif
}
}
