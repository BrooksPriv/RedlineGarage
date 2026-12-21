using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class GarageBuild {
    const string SceneFile="Assets/Dock17.unity";
    static GarageBuild(){
        if(!Application.isBatchMode)EditorApplication.delayCall+=FirstOpen;
    }
    static void FirstOpen(){
        if(!System.IO.File.Exists(SceneFile)&&!EditorApplication.isPlayingOrWillChangePlaymode)Setup();
    }
    static ScriptableObject Asset(string type,string path){
        var asset=AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
        if(asset!=null)return asset;
        var klass=Type.GetType("UnityEngine.Rendering.Universal."+type+", Unity.RenderPipelines.Universal.Runtime",true);
        asset=ScriptableObject.CreateInstance(klass);
        AssetDatabase.CreateAsset(asset,path);
        return asset;
    }
    [MenuItem("Redline/Prepare garage")]
    public static void Setup(){
        var renderer=Asset("UniversalRendererData","Assets/GarageRenderer.asset");
        var pipeline=(RenderPipelineAsset)Asset("UniversalRenderPipelineAsset","Assets/GarageURP.asset");
        var config=new SerializedObject(pipeline);
        var renderers=config.FindProperty("m_RendererDataList");
        renderers.arraySize=1;
        renderers.GetArrayElementAtIndex(0).objectReferenceValue=renderer;
        config.ApplyModifiedPropertiesWithoutUndo();
        GraphicsSettings.defaultRenderPipeline=pipeline;
        QualitySettings.renderPipeline=pipeline;
        PlayerSettings.productName="Redline Garage";
        PlayerSettings.companyName="Dock 17";
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS,"com.landenbrooks.redlinegarage");
        PlayerSettings.iOS.targetOSVersionString="16.0";
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.iOS,ScriptingImplementation.IL2CPP);
        PlayerSettings.SetArchitecture(UnityEditor.Build.NamedBuildTarget.iOS,1);
        PlayerSettings.iOS.sdkVersion=iOSSdkVersion.DeviceSDK;
        PlayerSettings.bundleVersion="0.4.0";
        PlayerSettings.SplashScreen.show=false;
        if(!System.IO.File.Exists(SceneFile)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,Application.isBatchMode ? NewSceneMode.Single : NewSceneMode.Additive);
            var go=new GameObject("Dock 17",typeof(Camera),typeof(AudioListener));
            SceneManager.MoveGameObjectToScene(go,scene);
            go.tag="MainCamera";
            var game=go.AddComponent<Redline>();
            game.paintShader=Shader.Find("Universal Render Pipeline/Lit");
            if(!game.paintShader)throw new InvalidOperationException("Install Universal RP first.");
            if(!EditorSceneManager.SaveScene(scene,SceneFile))throw new Exception("Scene save failed");
            if(!Application.isBatchMode)EditorSceneManager.CloseScene(scene,true);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(SceneFile,true)};
        AssetDatabase.SaveAssets();
        if(!Application.isBatchMode&&EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(SceneFile);
    }
    [MenuItem("Redline/Export iOS")]
    public static void Export(){
        if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS,BuildTarget.iOS))
            throw new Exception("Add Unity iOS Build Support.");
        Setup();
        var report=BuildPipeline.BuildPlayer(new[]{SceneFile},"Build/iOS",BuildTarget.iOS,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception(report.summary.result.ToString());
        foreach(string file in new[]{"LaunchScreen-iPhonePortrait.png","LaunchScreen-iPad.png"})
            System.IO.File.Copy("Assets/Resources/Interface/Launch.png","Build/iOS/"+file,true);
    }
}
