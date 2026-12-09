using UnityEditor;
using UnityEngine;

internal static class MobileLandscapeSettings
{
    [MenuItem("Tools/Story Mode/Configure Mobile Landscape")]
    private static void Configure()
    {
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        AssetDatabase.SaveAssets();
    }
}
