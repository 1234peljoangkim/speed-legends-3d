using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneSetupBuilder
{
    private const string ScenesFolder = "Assets/Scenes";

    [MenuItem("Speed Legends/Create & Register Scenes (MainMenu, Garage, RaceTrack)")]
    public static void CreateAndRegisterScenes()
    {
        if (!AssetDatabase.IsValidFolder(ScenesFolder))
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Scenes"));
            AssetDatabase.Refresh();
        }

        string raceTrackPath = $"{ScenesFolder}/RaceTrack.unity";
        string mainMenuPath = $"{ScenesFolder}/MainMenu.unity";
        string garagePath = $"{ScenesFolder}/Garage.unity";

        Scene activeScene = SceneManager.GetActiveScene();
        bool activeIsRaceTrack = activeScene.IsValid() && activeScene.path == raceTrackPath;

        if (!activeIsRaceTrack)
        {
            if (activeScene.IsValid())
            {
                EditorSceneManager.SaveScene(activeScene, raceTrackPath);
            }
            else
            {
                Scene rtScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                EditorSceneManager.SaveScene(rtScene, raceTrackPath);
            }
        }
        else
        {
            EditorSceneManager.SaveScene(activeScene, raceTrackPath);
        }

        CreateStarterScene(mainMenuPath, "GameManagerHolder");
        CreateStarterScene(garagePath, "GarageSystem");

        EditorSceneManager.OpenScene(raceTrackPath, OpenSceneMode.Single);

        RegisterScenesInBuildSettings(new[] { mainMenuPath, garagePath, raceTrackPath });

        EditorUtility.DisplayDialog(
            "Speed Legends 3D",
            "Saved MainMenu.unity, Garage.unity, and RaceTrack.unity under Assets/Scenes and added them to Build Settings.",
            "OK"
        );
    }

    private static void CreateStarterScene(string scenePath, string managerObjectName)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        GameObject holder = new GameObject(managerObjectName);
        if (managerObjectName == "GameManagerHolder")
        {
            holder.AddComponent<GameManager>();
        }
        else if (managerObjectName == "GarageSystem")
        {
            holder.AddComponent<GarageController>();
        }

        EditorSceneManager.SaveScene(scene, scenePath);
    }

    private static void RegisterScenesInBuildSettings(string[] orderedScenePaths)
    {
        List<EditorBuildSettingsScene> updatedScenes = new List<EditorBuildSettingsScene>();

        foreach (string path in orderedScenePaths)
        {
            if (File.Exists(Path.GetFullPath(path)))
            {
                updatedScenes.Add(new EditorBuildSettingsScene(path, true));
            }
        }

        foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
        {
            bool alreadyIncluded = false;
            foreach (EditorBuildSettingsScene added in updatedScenes)
            {
                if (added.path == existing.path)
                {
                    alreadyIncluded = true;
                    break;
                }
            }

            if (!alreadyIncluded)
            {
                updatedScenes.Add(existing);
            }
        }

        EditorBuildSettings.scenes = updatedScenes.ToArray();
    }
}
