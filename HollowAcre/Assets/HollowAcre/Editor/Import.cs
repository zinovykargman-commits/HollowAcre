using UnityEngine;
using UnityEditor;

namespace HollowAcre.EditorTools {
class Import : AssetPostprocessor {
    void OnPreprocessTexture(){
        if(assetPath.EndsWith("Art/Ripstop.png")){
            var cloth=(TextureImporter)assetImporter;
            cloth.sRGBTexture=false;cloth.alphaIsTransparency=false;
            cloth.wrapMode=TextureWrapMode.Repeat;cloth.filterMode=FilterMode.Trilinear;
            cloth.textureCompression=TextureImporterCompression.CompressedHQ;
            cloth.maxTextureSize=512;cloth.anisoLevel=3;cloth.mipmapEnabled=true;
            var arm=cloth.GetPlatformTextureSettings("Android");
            arm.name="Android";arm.format=TextureImporterFormat.ASTC_4x4;
            arm.overridden=true;arm.compressionQuality=70;cloth.SetPlatformTextureSettings(arm);return;
        }
        if(assetPath.EndsWith("Art/Noise.png")){var noise=(TextureImporter)assetImporter;noise.textureShape=TextureImporterShape.Texture2D;noise.sRGBTexture=false;noise.textureCompression=TextureImporterCompression.Uncompressed;noise.wrapMode=TextureWrapMode.Repeat;return;}bool paper=assetPath.EndsWith("Art/Survey.png")||assetPath.EndsWith("Art/Spillway.png")||assetPath.EndsWith("Art/Canopy.png");if(!paper&&!assetPath.Contains("HollowAcre/Resources/Surfaces/")) return;
        var ti=(TextureImporter)assetImporter;
        ti.sRGBTexture=!assetPath.EndsWith("N.jpg")&&!assetPath.EndsWith("Canopy.png");
        ti.maxTextureSize=paper?2048:1024;ti.filterMode=FilterMode.Trilinear;ti.mipmapEnabled=true;ti.anisoLevel=3;
        ti.wrapMode=TextureWrapMode.Repeat;
        ti.isReadable=false;
        ti.textureCompression=TextureImporterCompression.Compressed;
        foreach(var platform in new[]{"Android","Standalone"}) {
            var ps=ti.GetPlatformTextureSettings(platform);
            ps.name=platform;
            ps.format=platform=="Android"?TextureImporterFormat.ASTC_6x6:TextureImporterFormat.DXT5;
            ps.maxTextureSize=paper?2048:1024;ps.overridden=true;ps.compressionQuality=45;ti.SetPlatformTextureSettings(ps);
        }
    }
    void OnPreprocessAudio(){
        if(!assetPath.Contains("HollowAcre/Resources/Audio/")) return;
        var ai=(AudioImporter)assetImporter;var cfg=ai.defaultSampleSettings;
        cfg.compressionFormat=AudioCompressionFormat.Vorbis;cfg.quality=.75f;
        cfg.loadType=assetPath.EndsWith("brief.wav")||assetPath.EndsWith("briefDeep.wav")||assetPath.EndsWith("lineHum.wav")||assetPath.EndsWith("sumpHall.wav")||assetPath.EndsWith("field.wav")?AudioClipLoadType.CompressedInMemory:AudioClipLoadType.DecompressOnLoad;
        ai.defaultSampleSettings=cfg;
    }
}
}

