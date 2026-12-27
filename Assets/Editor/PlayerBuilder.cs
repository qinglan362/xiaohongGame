using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// The player and the editor both start from this one scene. No scene or package download is needed.
public static class PlayerBuilder {
    const string Main = "Assets/Scenes/南门.unity";
    public static void Setup() {
        if (!File.Exists(Main)) {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("Same Way Tomorrow");
            var camera = go.AddComponent<Camera>();
            go.tag = "MainCamera";
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(245,243,222,255);
            camera.orthographic = true;
            camera.allowHDR = false;
            camera.allowMSAA = true;
            go.AddComponent<AudioListener>();
            go.AddComponent<SameWay.Game>();
            EditorSceneManager.SaveScene(scene, Main);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Main,true) };
        PlayerSettings.companyName = "Qinglan";
        PlayerSettings.productName = "明天也顺路";
        PlayerSettings.bundleVersion = "1.1.0";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone,"studio.qinglan.sameway");
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.WebGL,"studio.qinglan.sameway");
        PlayerSettings.defaultScreenWidth = 1440;
        PlayerSettings.defaultScreenHeight = 810;
        PlayerSettings.defaultWebScreenWidth = 1600;
        PlayerSettings.defaultWebScreenHeight = 900;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = false;
        PlayerSettings.SplashScreen.show = false;
        PlayerSettings.WebGL.template = "PROJECT:SameWay";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.WebGL.dataCaching = false;
        PlayerSettings.WebGL.nameFilesAsHashes = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL,ManagedStrippingLevel.Medium);
        PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL,Il2CppCodeGeneration.OptimizeSize);
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{GraphicsDeviceType.Direct3D11});
        QualitySettings.vSyncCount = 0;
        QualitySettings.antiAliasing = 4;
        QualitySettings.shadows = ShadowQuality.Disable;
        var logo = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Editor/App.png");
        if (logo != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] {logo}, IconKind.Any);
        AssetDatabase.SaveAssets();
    }
    [MenuItem("顺路/构建网页版")]
    public static void Web() => Run(BuildTarget.WebGL,"Builds/Web");
    [MenuItem("顺路/构建 Windows 版")]
    public static void Windows() => Run(BuildTarget.StandaloneWindows64,"Builds/Windows/SameWayTomorrow.exe");
    public static void Proof() => Run(BuildTarget.StandaloneWindows64,"Builds/Proof/SameWayProof.exe",true);
    static void Run(BuildTarget target,string output,bool proof=false) {
        Setup();
        SameWay.Script.Verify();
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[]{Main}, locationPathName=output, target=target, options=BuildOptions.None,
            extraScriptingDefines=proof ? new[]{"SAMEWAY_PROOF"} : Array.Empty<string>()
        });
        if(report.summary.result!=BuildResult.Succeeded)
            throw new Exception("Build failed: "+report.summary.result+" "+report.summary.totalErrors);
        var root=target==BuildTarget.WebGL ? output : Path.GetDirectoryName(output);
        Directory.CreateDirectory(Path.Combine(root,"Licenses"));
        foreach (var p in Directory.GetFiles("Documentation","*-OFL.txt"))
            File.Copy(p,Path.Combine(root,"Licenses",Path.GetFileName(p)),true);
        Debug.Log("SAMEWAY BUILD OK "+target+" "+report.summary.totalSize);
    }
}
public class PaperImport : AssetPostprocessor {
    void OnPreprocessTexture() {
        if (!assetPath.StartsWith("Assets/Resources/Ink/") && !assetPath.StartsWith("Assets/Editor/App.")) return;
        var i=(TextureImporter)assetImporter;
        i.textureType=TextureImporterType.Default; i.mipmapEnabled=false; i.npotScale=TextureImporterNPOTScale.None;
        i.wrapMode=TextureWrapMode.Clamp; i.filterMode=FilterMode.Bilinear;
        i.textureCompression=TextureImporterCompression.Uncompressed;
        i.maxTextureSize=2048; i.alphaIsTransparency=true;
        i.isReadable=assetPath.StartsWith("Assets/Editor/");
    }
    void OnPreprocessFont() {
        if(!assetPath.StartsWith("Assets/Resources/Fonts/"))return;
        var i=(TrueTypeFontImporter)assetImporter;
        i.fontTextureCase=FontTextureCase.Dynamic;
        i.includeFontData=true;
    }
}
