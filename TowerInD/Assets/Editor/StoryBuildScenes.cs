using System.Collections.Generic;
using UnityEditor;

internal static class StoryBuildScenes
{
    private static readonly string[] ScenePaths =
    {
        "Assets/Scenes/MainHub.unity",
        "Assets/Scenes/LevelSelect.unity",
        "Assets/Scenes/PlayGame.unity",
        "Assets/Scenes/CreateLS.unity"
    };

    [InitializeOnLoadMethod]
    private static void RegisterOnImport()
    {
        EditorApplication.delayCall += () => RegisterScenes(false);
    }

    [MenuItem("Tools/Story Mode/Register Required Scenes")]
    private static void RegisterFromMenu()
    {
        RegisterScenes(true);
    }

    private static void RegisterScenes(bool enableExisting)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool changed = false;
        foreach (string path in ScenePaths)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
                continue;

            int index = scenes.FindIndex(scene => scene.path == path);
            if (index < 0)
            {
                scenes.Add(new EditorBuildSettingsScene(path, true));
                changed = true;
            }
            else if (enableExisting && !scenes[index].enabled)
            {
                scenes[index] = new EditorBuildSettingsScene(path, true);
                changed = true;
            }
        }

        if (changed)
            EditorBuildSettings.scenes = scenes.ToArray();
    }
}
