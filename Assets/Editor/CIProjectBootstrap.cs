using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Prepares a valid test scene and Android identity automatically on CI/editor startup.</summary>
[InitializeOnLoad]
public static class CIProjectBootstrap
{
    private const string MainScenePath = "Assets/Scenes/Main.unity";

    static CIProjectBootstrap()
    {
        EditorApplication.delayCall += EnsureProjectReady;
    }

    private static void EnsureProjectReady()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += EnsureProjectReady;
            return;
        }

        if (!File.Exists(MainScenePath))
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("SHERIF REAL DRIVE TEST");
            root.AddComponent<DriveTestBootstrap>();
            EditorSceneManager.SaveScene(scene, MainScenePath);
            Debug.Log("SHERIF REAL DRIVE: CI created the Main test scene.");
        }

        var scenes = EditorBuildSettings.scenes;
        bool hasMain = false;
        foreach (var scene in scenes)
            if (scene.path == MainScenePath && scene.enabled) hasMain = true;
        if (!hasMain)
        {
            var updated = new EditorBuildSettingsScene[scenes.Length + 1];
            updated[0] = new EditorBuildSettingsScene(MainScenePath, true);
            for (int i = 0; i < scenes.Length; i++) updated[i + 1] = scenes[i];
            EditorBuildSettings.scenes = updated;
        }

        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.sherifto.sherifrealdrive");
        PlayerSettings.companyName = "SHERIF TO";
        PlayerSettings.productName = "SHERIF REAL DRIVE";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
    }
}
