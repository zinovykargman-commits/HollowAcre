using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR.Features.Interactions;

namespace HollowAcre.EditorTools {
public static class Build {
    const string ScenePath="Assets/HollowAcre/Operation.unity";
    const string Loader="UnityEngine.XR.OpenXR.OpenXRLoader";
    static string Work => Environment.GetEnvironmentVariable("HA_WORK") ?? Path.GetFullPath("..");
    static void Log(string msg)=>Debug.Log("HA_BUILD "+msg);
    public static void Configure() { Setup(false); }
    public static void ConfigureAndroid() { Setup(false); }
    public static void ConfigurePCVR() { Setup(true); }
    static void Setup(bool pcvr,bool xrtest=false) {
        if (!File.Exists(ScenePath)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene,ScenePath);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        PlayerSettings.companyName="Night Survey";
        PlayerSettings.productName="Hollow Acre";
        PlayerSettings.bundleVersion="1.4.0";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.nightsurvey.hollowacre");
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone,"com.nightsurvey.hollowacre");
        PlayerSettings.Android.bundleVersionCode=10400;
        PlayerSettings.Android.minSdkVersion=(AndroidSdkVersions)29;
        PlayerSettings.Android.targetSdkVersion=(AndroidSdkVersions)36;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        PlayerSettings.Android.forceInternetPermission=true;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android,ManagedStrippingLevel.Low);
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android,Il2CppCompilerConfiguration.Release);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.Vulkan});
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{GraphicsDeviceType.Direct3D11});
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1440;
        PlayerSettings.defaultScreenHeight=900;
        PlayerSettings.runInBackground=true;
        PlayerSettings.stripEngineCode=true;
        Insignia.Configure();
        PlayerSettings.SplashScreen.show=false;
        PlayerSettings.SplashScreen.showUnityLogo=false;
        PlayerSettings.meshDeformation=MeshDeformation.GPUBatched;
        PlayerSettings.use32BitDisplayBuffer=true;
        EditorUserBuildSettings.buildAppBundle=false;
        var xrper=typeof(XRGeneralSettingsPerBuildTarget);
        var settings=(XRGeneralSettingsPerBuildTarget)xrper.GetMethod("GetOrCreate",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
        var package=typeof(FeatureHelpers).Assembly.GetType("UnityEditor.XR.OpenXR.OpenXRPackageSettings");
        if(package!=null)package.GetMethod("GetOrCreateInstance",BindingFlags.Public|BindingFlags.Static)?.Invoke(null,null);
        foreach(var group in new[]{BuildTargetGroup.Android,BuildTargetGroup.Standalone}){
            if(!settings.HasSettingsForBuildTarget(group))settings.CreateDefaultSettingsForBuildTarget(group);
            if(!settings.HasManagerSettingsForBuildTarget(group))settings.CreateDefaultManagerSettingsForBuildTarget(group);
            var general=settings.SettingsForBuildTarget(group);
            general.InitManagerOnStart=group==BuildTargetGroup.Android||pcvr;
            var manager=settings.ManagerSettingsForBuildTarget(group);
            if(!manager.activeLoaders.Any(x=>x!=null&&x.GetType().FullName==Loader)){
                if(!XRPackageMetadataStore.AssignLoader(manager,Loader,group))throw new Exception("OpenXR loader assignment failed: "+group);
            }
            FeatureHelpers.RefreshFeatures(group);
            var ox=OpenXRSettings.GetSettingsForBuildTargetGroup(group);
            if(ox==null) throw new Exception("OpenXR settings absent for "+group);
            foreach(var feature in ox.GetFeatures<OpenXRFeature>()) {
                if(!feature)continue;
                var name=feature.GetType().Name;
                if(name=="MockRuntime" || name=="ConformanceAutomationFeature"){
                    feature.enabled=xrtest&&group==BuildTargetGroup.Standalone&&name=="ConformanceAutomationFeature";
                    EditorUtility.SetDirty(feature);
                }
                if(name=="OculusTouchControllerProfile" || name=="MetaQuestTouchPlusControllerProfile" || (name=="MetaQuestFeature" && group==BuildTargetGroup.Android)) {
                    feature.enabled=true;
                    EditorUtility.SetDirty(feature);
                }
                if(feature.enabled)Log(group+" feature "+name);
            }
            ox.renderMode=OpenXRSettings.RenderMode.SinglePassInstanced;
            EditorUtility.SetDirty(ox);EditorUtility.SetDirty(general);EditorUtility.SetDirty(manager);
            Log(group+" XR "+general.InitManagerOnStart+" loaders "+manager.activeLoaders.Count);
        }
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
        Log("configured, Android module="+BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android));
    }
    public static void Inspect(){Log("editor "+Application.unityVersion+" android="+BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android));}
    public static void Android()=>Package(BuildTarget.Android,false);
    public static void XrQa()=>Package(BuildTarget.StandaloneWindows64,true,true);
    public static void Qa()=>Package(BuildTarget.StandaloneWindows64,false,true);
    public static void Windows()=>Package(BuildTarget.StandaloneWindows64,false);
    public static void PCVR()=>Package(BuildTarget.StandaloneWindows64,true);
    static void Package(BuildTarget target,bool pcvr,bool qa=false) {
        Setup(pcvr,qa&&pcvr);
        bool mobile=target==BuildTarget.Android;
        string file=Path.Combine(Work,mobile?"apk/HollowAcre.apk":(qa?(pcvr?"xrtest":"playtest"):pcvr?"pcvr":"desktop")+"/HollowAcre.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        if (mobile) {
            EditorUserBuildSettings.androidBuildSystem=AndroidBuildSystem.Gradle;
            var keyfile=Path.Combine(Work,"signing","hollow-acre.keystore");
            if(File.Exists(keyfile)){
                string secret=File.ReadAllText(Path.Combine(Work,"signing","key.txt")).Trim();
                PlayerSettings.Android.useCustomKeystore=true;
                PlayerSettings.Android.keystoreName=keyfile;
                PlayerSettings.Android.keystorePass=secret;
                PlayerSettings.Android.keyaliasName="hollowacre";
                PlayerSettings.Android.keyaliasPass=secret;
            }
        }
        var args=new BuildPlayerOptions {scenes=new[]{ScenePath},locationPathName=file,target=target,
            options=BuildOptions.CompressWithLz4HC,extraScriptingDefines=qa?new[]{"ACRE_QA"}:Array.Empty<string>()};
        Log("building "+file);
        string original=PlayerSettings.GetAdditionalIl2CppArgs();
        BuildReport r;
        try{
            // Keep the local build path out of __FILE__ in native runtime diagnostics.
            if(mobile){
                var local=Path.GetFullPath(Work).Replace('\\','/').TrimEnd('/');
                if(!local.Contains(" ")){
                    PlayerSettings.SetAdditionalIl2CppArgs((original+" --compiler-flags=-ffile-prefix-map="+local+"=.").Trim());
                }
            }
            r=BuildPipeline.BuildPlayer(args);
        }finally{
            if(mobile)PlayerSettings.SetAdditionalIl2CppArgs(original??"");
        }
        Log("result="+r.summary.result+" bytes="+r.summary.totalSize+" time="+r.summary.totalTime+" errors="+r.summary.totalErrors);
        if(r.summary.result!=BuildResult.Succeeded||r.summary.totalErrors!=0)throw new Exception("Build failed "+r.summary.result+" / "+r.summary.totalErrors+" errors");
    }
}
}
