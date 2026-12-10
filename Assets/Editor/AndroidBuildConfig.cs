using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AndroidBuildConfig
{
    private const string ApkOutputRelativePath = "Builds/Android/SpeedLegends3D.apk";

    [MenuItem("Speed Legends/Configure Android Build (IL2CPP + ARM64 + Landscape)")]
    public static void ConfigureAndroidBuild()
    {
        ApplyAndroidPlayerSettings();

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

    // Invoked from PowerShell via: -executeMethod AndroidBuildConfig.BuildAndroidApkBatch
    public static void BuildAndroidApkBatch()
    {
        ApplyAndroidPlayerSettings();
        EditorUserBuildSettings.buildAppBundle = false;

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled && !string.IsNullOrWhiteSpace(s.path))
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            scenes = new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Garage.unity",
                "Assets/Scenes/RaceTrack.unity"
            }.Where(File.Exists).ToArray();
        }

        if (scenes.Length == 0)
        {
            throw new InvalidOperationException("No scenes found in EditorBuildSettings or Assets/Scenes.");
        }

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string apkFullPath = Path.Combine(projectRoot, ApkOutputRelativePath.Replace('/', Path.DirectorySeparatorChar));
        string outputFolder = Path.GetDirectoryName(apkFullPath);
        if (!string.IsNullOrEmpty(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apkFullPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new InvalidOperationException($"Android APK build failed with result: {report.summary.result}");
        }

        Debug.Log($"[SpeedLegends3D] APK built successfully: {apkFullPath} ({report.summary.totalSize} bytes)");
    }

    private static void ApplyAndroidPlayerSettings()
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
    }
}
