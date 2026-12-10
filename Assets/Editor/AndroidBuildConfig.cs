using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class AndroidBuildConfig
{
    [MenuItem("Speed Legends/Configure Android Build (IL2CPP + ARM64 + Landscape)")]
    public static void ConfigureAndroidBuild()
    {
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        NamedBuildTarget androidNamedTarget = NamedBuildTarget.Android;
        PlayerSettings.SetScriptingBackend(androidNamedTarget, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        if ((int)PlayerSettings.Android.minSdkVersion < 24)
        {
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        }

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            if (!switched)
            {
                EditorUtility.DisplayDialog(
                    "Speed Legends 3D",
                    "Updated Android PlayerSettings (IL2CPP, ARM64, Landscape), but switching active target to Android did not complete. Verify the Android Build Support module is installed in Unity Hub.",
                    "OK"
                );
                return;
            }
        }

        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog(
            "Speed Legends 3D",
            "Active target set to Android with Landscape orientation, IL2CPP scripting backend, and ARM64 target architecture.",
            "OK"
        );
    }
}
