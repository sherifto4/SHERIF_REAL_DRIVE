#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Creates the saved Main test scene and registers it in Android build settings.</summary>
public static class DriveTestSceneCreator
{
    [MenuItem("SHERIF REAL DRIVE/Create Main Test Scene")]
    public static void CreateMainTestScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("SHERIF DRIVE TEST");
        root.AddComponent<DriveTestBootstrap>();
        const string path = "Assets/Scenes/Main.unity";
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, path);

        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(x => x.path == path);
        scenes.Insert(0, new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        Selection.activeGameObject = root;
        Debug.Log("SHERIF REAL DRIVE: Main test scene created and added to Build Settings.");
    }
}
#endif
