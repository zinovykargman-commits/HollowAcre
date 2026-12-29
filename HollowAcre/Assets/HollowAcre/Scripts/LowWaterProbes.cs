#if ACRE_QA
using System;
using System.IO;
using UnityEngine;
namespace HollowAcre {
public sealed partial class LowWater {
    // Optional source-authoring hook. The packaged Quest application never
    // creates a mirror camera and never writes any captures to disk.
    void BakeProbePass(){
        if(Environment.GetEnvironmentVariable("ACRE_DRAIN_CAPTURE")!="1")return;
        var source=new GameObject("Offline / Cinder Vale lens");
        try{
            var lens=source.AddComponent<Camera>();lens.enabled=false;
            lens.nearClipPlane=.03f;lens.farClipPlane=130;
            lens.allowHDR=false;lens.clearFlags=CameraClearFlags.Skybox;
            CaptureCells(lens,Review.Dir);
        }finally{UnityEngine.Object.Destroy(source);}
    }
    internal void CaptureCells(Camera cam,string where){
        Directory.CreateDirectory(where);
        bool msaa=cam.allowMSAA,wet=water.gameObject.activeSelf,aerosol=motes.gameObject.activeSelf;
        var pos=cam.transform.position;var rot=cam.transform.rotation;
        var mask=cam.cullingMask;
        var keys=new[]{"_EyeLamp","_LampAxis","_LampRight","_Emergency","_Haze","_ShotPosition"};
        var values=new Vector4[keys.Length];
        for(int i=0;i<values.Length;i++)values[i]=Shader.GetGlobalVector(keys[i]);
        var renderers=root.GetComponentsInChildren<MeshRenderer>(true);
        var layers=new int[renderers.Length];
        var occlusion=new bool[renderers.Length];
        for(int i=0;i<renderers.Length;i++){
            layers[i]=renderers[i].gameObject.layer;
            occlusion[i]=renderers[i].forceRenderingOff;
        }
        var visible=new bool[yard.halos.Count];
        for(int k=0;k<visible.Length;k++)visible[k]=yard.halos[k].gameObject.activeSelf;
        const int studio=29;
        try{
            water.gameObject.SetActive(false);motes.gameObject.SetActive(false);
            for(int k=0;k<visible.Length;k++)yard.halos[k].gameObject.SetActive(false);
            cam.allowMSAA=false;
            for(int k=0;k<renderers.Length;k++){
                renderers[k].gameObject.layer=studio;
                // Leave the static diffuser and cage. The moving silhouette
                // is evaluated in the water pass using the live rotor angle.
                renderers[k].forceRenderingOff=renderers[k].transform.IsChildOf(spindle);
            }
            cam.cullingMask=1<<studio;
            Shader.SetGlobalVector("_EyeLamp",Vector4.zero);
            Shader.SetGlobalVector("_LampAxis",Vector3.forward);
            Shader.SetGlobalVector("_LampRight",Vector3.right);
            Shader.SetGlobalVector("_Emergency",Vector4.zero);
            Shader.SetGlobalVector("_ShotPosition",Vector4.zero);
            Shader.SetGlobalVector("_Haze",new Vector4(.025f,.035f,.043f,.0144f));
            using(var w=new BinaryWriter(File.Create(Path.Combine(where,"LowWaterSky.bytes")))){
                w.Write(sourceMark);w.Write(probeWidth);w.Write(drains.Length);
                for(int i=0;i<drains.Length;i++){
                    var rig=drains[i];
                    var cell=new Cubemap(probeWidth,TextureFormat.RGBA32,false);
                    try{
                        cam.transform.position=rig.origin;cam.transform.rotation=Quaternion.identity;
                        if(!cam.RenderToCubemap(cell))throw new InvalidOperationException("Room cubemap render unavailable");
                        for(int j=0;j<6;j++){
                            var face=(CubemapFace)j;
                            var pixels=cell.GetPixelData<byte>(0,face);
                            w.Write(pixels.ToArray());
                        }
                    }finally{UnityEngine.Object.Destroy(cell);}
                }
            }
            Debug.Log("LOW_RADIANCE "+drains.Length);
        }finally{
            water.gameObject.SetActive(wet);motes.gameObject.SetActive(aerosol);
            for(int k=0;k<visible.Length;k++)yard.halos[k].gameObject.SetActive(visible[k]);
            for(int k=0;k<renderers.Length;k++){
                renderers[k].gameObject.layer=layers[k];
                renderers[k].forceRenderingOff=occlusion[k];
            }
            for(int k=0;k<values.Length;k++)Shader.SetGlobalVector(keys[k],values[k]);
            cam.cullingMask=mask;cam.allowMSAA=msaa;
            cam.transform.SetPositionAndRotation(pos,rot);
        }
    }
}
}
#endif
