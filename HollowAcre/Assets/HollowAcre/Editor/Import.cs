using UnityEngine;
using UnityEditor;

namespace HollowAcre.EditorTools {
class Import : AssetPostprocessor {
    void OnPreprocessTexture(){
        if(assetPath.EndsWith("Art/Noise.png")){var noise=(TextureImporter)assetImporter;noise.textureShape=TextureImporterShape.Texture2D;noise.sRGBTexture=false;noise.textureCompression=TextureImporterCompression.Uncompressed;noise.wrapMode=TextureWrapMode.Repeat;return;}if(!assetPath.Contains("HollowAcre/Resources/Surfaces/")) return;
        var ti=(TextureImporter)assetImporter;
        ti.sRGBTexture=!assetPath.EndsWith("N.jpg");
        ti.maxTextureSize=1024;ti.filterMode=FilterMode.Trilinear;ti.mipmapEnabled=true;ti.anisoLevel=3;
        ti.wrapMode=TextureWrapMode.Repeat;
        ti.isReadable=false;
        ti.textureCompression=TextureImporterCompression.Compressed;
        foreach(var platform in new[]{"Android","Standalone"}) {
            var ps=ti.GetPlatformTextureSettings(platform);
            ps.name=platform;
            ps.format=platform=="Android"?TextureImporterFormat.ASTC_6x6:TextureImporterFormat.DXT5;
            ps.maxTextureSize=1024;ps.overridden=true;ps.compressionQuality=45;ti.SetPlatformTextureSettings(ps);
        }
    }
    void OnPreprocessAudio(){
        if(!assetPath.Contains("HollowAcre/Resources/Audio/")) return;
        var ai=(AudioImporter)assetImporter;var cfg=ai.defaultSampleSettings;
        cfg.compressionFormat=AudioCompressionFormat.Vorbis;cfg.quality=.75f;
        cfg.loadType=assetPath.EndsWith("brief.wav")||assetPath.EndsWith("field.wav")?AudioClipLoadType.CompressedInMemory:AudioClipLoadType.DecompressOnLoad;
        ai.defaultSampleSettings=cfg;
    }
}
}

