using UnityEngine;
using System;
#if ACRE_QA
using System.Collections;
using System.IO;
#endif
namespace HollowAcre {
internal sealed class VisorLight {
    internal const int glassSize=128,glassMagic=0x31534148;
    readonly Cubemap[] glassCells=new Cubemap[4];
    int lensZone=-1;
    bool readGlass;
    internal void Bind(int zone){
        if(lensZone==zone)return;
        lensZone=zone;
        if(!readGlass){
            readGlass=true;
            var asset=Resources.Load<TextAsset>("Art/GlassLight");
            if(asset){
                byte[] file=asset.bytes;
                int n=glassSize*glassSize*4;
                if(file.Length==12+4*6*n&&BitConverter.ToInt32(file,0)==glassMagic&&
                    BitConverter.ToInt32(file,4)==glassSize&&BitConverter.ToInt32(file,8)==4){
                    for(int k=0;k<4;k++){
                        var cell=glassCells[k]=new Cubemap(glassSize,TextureFormat.RGBA32,true){
                            name="Mask / "+k,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp};
                        for(int side=0;side<6;side++)cell.SetPixelData(file,0,(CubemapFace)side,12+(6*k+side)*n);
                        cell.Apply(true,true);
                    }
                }
                Resources.UnloadAsset(asset);
            }
        }
        if(glassCells[zone])Shader.SetGlobalTexture("_GlassSurvey",glassCells[zone]);
    }
}

public partial class Operation {
    readonly VisorLight visorLight=new VisorLight();
    void GlassRegion(int zone)=>visorLight.Bind(zone);
#if ACRE_QA
    const int glassSize=VisorLight.glassSize,glassMagic=VisorLight.glassMagic;
    // Capture only static geometry in a desktop build. The two farm cells
    // share the same environment but face different light conditions.
    void GlassCell(BinaryWriter stream,Transform site,Vector3 centre){
        var source=new GameObject("Mask survey");
        var lens=source.AddComponent<Camera>();lens.enabled=false;
        lens.nearClipPlane=.092f;lens.farClipPlane=111;
        lens.allowHDR=lens.allowMSAA=false;
        lens.clearFlags=CameraClearFlags.Skybox;
        lens.backgroundColor=new Color(.047f,.063f,.071f);
        var renderers=site.GetComponentsInChildren<MeshRenderer>(true);
        var layers=new int[renderers.Length];
        const int studio=29;
        for(int i=0;i<renderers.Length;i++){
            layers[i]=renderers[i].gameObject.layer;
            renderers[i].gameObject.layer=studio;
        }
        Shader.SetGlobalVector("_EyeLamp",Vector4.zero);
        Shader.SetGlobalVector("_ShotPosition",Vector4.zero);
        lens.cullingMask=1<<studio;
        var cell=new Cubemap(glassSize,TextureFormat.RGBA32,false);
        try{
            lens.transform.position=centre;lens.transform.rotation=Quaternion.identity;
            if(!lens.RenderToCubemap(cell))throw new InvalidOperationException("Visor capture failed");
            for(int j=0;j<6;j++)stream.Write(cell.GetPixelData<byte>(0,(CubemapFace)j).ToArray());
        }finally{
            for(int i=0;i<renderers.Length;i++)renderers[i].gameObject.layer=layers[i];
            UnityEngine.Object.Destroy(source);UnityEngine.Object.Destroy(cell);
        }
    }
    IEnumerator GlassProof(){
        Sim(53);ui.Hide();weather.fade=0;
        using(var file=new BinaryWriter(File.Create(Path.Combine(Review.Dir,"GlassLight.bytes")))){
            file.Write(glassMagic);file.Write(glassSize);file.Write(4);
            GlassCell(file,armory.root,Plan.Base+Z*2.48f+Y*1.62f);
            Session(Phase.Field,1);ApplyState();
            Position(new Vector3(1.87f,0,-9.22f),Plan.Trap);Sim(27);yield return null;
            GlassCell(file,farm.root,pilot.p.head);
            Position(new Vector3(-.34f,0,19.16f),Plan.Nests[2]);Sim(21);
            GlassCell(file,farm.root,pilot.p.head);
            world.deep=true;Session(Phase.Field,2);ApplyState();
            Position(new Vector3(-1.229f,0,-2.868f),new Vector3(0,2,4));Sim(21);
            GlassCell(file,drain.root,pilot.p.head);
        }
        Debug.Log("HA_GLASS_END cells=4");Application.Quit();
    }
#endif
}
}
