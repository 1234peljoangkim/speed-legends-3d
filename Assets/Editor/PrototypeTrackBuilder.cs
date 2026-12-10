using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class PrototypeTrackBuilder
{
    [MenuItem("Speed Legends/Setup Checkpoints & AI Waypoints")]
    public static void SetupCheckpointsAndAIWaypoints()
    {
        GameObject playerCarGo = GameObject.Find("PlayerCar_Prototype");
        Transform racerRoot = playerCarGo != null ? playerCarGo.transform : null;

        GameObject raceSystemGo = GameObject.Find("RaceSystem");
        if (raceSystemGo == null)
        {
            raceSystemGo = new GameObject("RaceSystem");
            Undo.RegisterCreatedObjectUndo(raceSystemGo, "Create RaceSystem");
        }

        RaceManager raceManager = raceSystemGo.GetComponent<RaceManager>();
        if (raceManager == null)
        {
            raceManager = Undo.AddComponent<RaceManager>(raceSystemGo);
        }

        GameObject checkpointsParentGo = GameObject.Find("Checkpoints");
        if (checkpointsParentGo == null)
        {
            checkpointsParentGo = new GameObject("Checkpoints");
            Undo.RegisterCreatedObjectUndo(checkpointsParentGo, "Create Checkpoints Root");
        }

        for (int i = checkpointsParentGo.transform.childCount - 1; i >= 0; i--)
        {
            Undo.DestroyObjectImmediate(checkpointsParentGo.transform.GetChild(i).gameObject);
        }

        float[] checkpointZPositions = { 30f, 65f, 100f, 122f };
        List<Collider> checkpointColliders = new List<Collider>();

        for (int i = 0; i < checkpointZPositions.Length; i++)
        {
            string gateName = i == checkpointZPositions.Length - 1
                ? $"Checkpoint_{i + 1:00}_Finish"
                : $"Checkpoint_{i + 1:00}";

            GameObject gateGo = new GameObject(gateName);
            Undo.RegisterCreatedObjectUndo(gateGo, $"Create {gateName}");
            gateGo.transform.SetParent(checkpointsParentGo.transform, false);
            gateGo.transform.position = new Vector3(0f, 1.5f, checkpointZPositions[i]);

            BoxCollider box = gateGo.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(13f, 3f, 2.5f);

            CheckpointTrigger trigger = gateGo.AddComponent<CheckpointTrigger>();
            SerializedObject triggerSo = new SerializedObject(trigger);
            triggerSo.FindProperty("raceManager").objectReferenceValue = raceManager;
            triggerSo.ApplyModifiedProperties();

            checkpointColliders.Add(box);
        }

        SerializedObject raceSo = new SerializedObject(raceManager);
        if (racerRoot != null)
        {
            raceSo.FindProperty("racerRoot").objectReferenceValue = racerRoot;
        }
        raceSo.FindProperty("totalLaps").intValue = 3;
        raceSo.FindProperty("countdownDuration").floatValue = 3f;
        raceSo.FindProperty("autoStartOnPlay").boolValue = true;

        SerializedProperty checkpointsProp = raceSo.FindProperty("checkpointsInOrder");
        checkpointsProp.arraySize = checkpointColliders.Count;
        for (int i = 0; i < checkpointColliders.Count; i++)
        {
            checkpointsProp.GetArrayElementAtIndex(i).objectReferenceValue = checkpointColliders[i];
        }
        raceSo.ApplyModifiedProperties();
        EditorUtility.SetDirty(raceManager);

        GameObject waypointsParentGo = GameObject.Find("AIWaypoints");
        if (waypointsParentGo == null)
        {
            waypointsParentGo = new GameObject("AIWaypoints");
            Undo.RegisterCreatedObjectUndo(waypointsParentGo, "Create AIWaypoints Root");
        }

        for (int i = waypointsParentGo.transform.childCount - 1; i >= 0; i--)
        {
            Undo.DestroyObjectImmediate(waypointsParentGo.transform.GetChild(i).gameObject);
        }

        float[] waypointZPositions = { 20f, 45f, 70f, 95f, 118f };
        List<Transform> waypointTransforms = new List<Transform>();

        for (int i = 0; i < waypointZPositions.Length; i++)
        {
            GameObject wpGo = new GameObject($"Waypoint_{i + 1:00}");
            Undo.RegisterCreatedObjectUndo(wpGo, $"Create Waypoint_{i + 1:00}");
            wpGo.transform.SetParent(waypointsParentGo.transform, false);
            wpGo.transform.position = new Vector3(1.8f, 0.2f, waypointZPositions[i]);
            waypointTransforms.Add(wpGo.transform);
        }

        GameObject aiCarGo = GameObject.Find("AIOpponent_Prototype");
        if (aiCarGo == null)
        {
            aiCarGo = CreateBasicCarWithWheels("AIOpponent_Prototype", new Vector3(-2.2f, 1.0f, 5f), Color.red);
        }

        AIOpponentController aiController = aiCarGo.GetComponent<AIOpponentController>();
        if (aiController == null)
        {
            aiController = Undo.AddComponent<AIOpponentController>(aiCarGo);
        }

        CarController aiCarController = aiCarGo.GetComponent<CarController>();
        if (aiCarController != null)
        {
            SerializedObject aiCarSo = new SerializedObject(aiCarController);
            aiCarSo.FindProperty("allowKeyboardFallback").boolValue = false;
            aiCarSo.ApplyModifiedProperties();
        }

        SerializedObject aiSo = new SerializedObject(aiController);
        SerializedProperty wpProp = aiSo.FindProperty("waypoints");
        wpProp.arraySize = waypointTransforms.Count;
        for (int i = 0; i < waypointTransforms.Count; i++)
        {
            wpProp.GetArrayElementAtIndex(i).objectReferenceValue = waypointTransforms[i];
        }
        aiSo.FindProperty("loopWaypoints").boolValue = false;
        aiSo.ApplyModifiedProperties();
        EditorUtility.SetDirty(aiController);

        Selection.activeGameObject = aiCarGo;
        EditorUtility.DisplayDialog(
            "Speed Legends 3D",
            "Created 4 checkpoints, wired RaceManager, created 5 AI waypoints, and wired AIOpponentController on AIOpponent_Prototype.",
            "OK"
        );
    }

    private static GameObject CreateBasicCarWithWheels(string carName, Vector3 startPos, Color bodyColor)
    {
        GameObject carRoot = new GameObject(carName);
        Undo.RegisterCreatedObjectUndo(carRoot, $"Create {carName}");
        carRoot.transform.position = startPos;

        Rigidbody rb = carRoot.AddComponent<Rigidbody>();
        rb.mass = 1350f;
        rb.centerOfMass = new Vector3(0f, -0.35f, 0.1f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "BodyMesh";
        body.transform.SetParent(carRoot.transform, false);
        body.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        body.transform.localScale = new Vector3(1.8f, 0.7f, 4.0f);
        Object.DestroyImmediate(body.GetComponent<Collider>());

        Renderer bodyRenderer = body.GetComponent<Renderer>();
        if (bodyRenderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            if (mat.shader != null)
            {
                mat.color = bodyColor;
                bodyRenderer.sharedMaterial = mat;
            }
        }

        GameObject chassisColGo = new GameObject("ChassisCollider");
        chassisColGo.transform.SetParent(carRoot.transform, false);
        chassisColGo.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        BoxCollider chassisBox = chassisColGo.AddComponent<BoxCollider>();
        chassisBox.size = new Vector3(1.8f, 0.7f, 4.0f);

        carRoot.AddComponent<CarEngine>();
        carRoot.AddComponent<CarSteering>();
        carRoot.AddComponent<CarBrakes>();
        CarWheelSetup wheelSetup = carRoot.AddComponent<CarWheelSetup>();
        carRoot.AddComponent<CarController>();

        GameObject wheelsParent = new GameObject("Wheels");
        wheelsParent.transform.SetParent(carRoot.transform, false);

        string[] labels = { "Wheel_FL", "Wheel_FR", "Wheel_RL", "Wheel_RR" };
        Vector3[] positions =
        {
            new Vector3(-0.95f, 0.42f,  1.35f),
            new Vector3( 0.95f, 0.42f,  1.35f),
            new Vector3(-0.95f, 0.42f, -1.35f),
            new Vector3( 0.95f, 0.42f, -1.35f)
        };
        bool[] frontFlags = { true, true, false, false };
        bool[] drivenFlags = { false, false, true, true };

        SerializedObject so = new SerializedObject(wheelSetup);
        SerializedProperty wheelsProp = so.FindProperty("wheels");
        wheelsProp.arraySize = 4;

        for (int i = 0; i < 4; i++)
        {
            GameObject pivot = new GameObject(labels[i]);
            pivot.transform.SetParent(wheelsParent.transform, false);
            pivot.transform.localPosition = positions[i];

            WheelCollider wc = pivot.AddComponent<WheelCollider>();
            wc.radius = 0.42f;
            wc.suspensionDistance = 0.25f;

            GameObject mesh = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            mesh.name = "VisualWheel";
            mesh.transform.SetParent(pivot.transform, false);
            mesh.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            mesh.transform.localScale = new Vector3(0.18f, 0.42f, 0.84f);
            Object.DestroyImmediate(mesh.GetComponent<Collider>());

            SerializedProperty elem = wheelsProp.GetArrayElementAtIndex(i);
            elem.FindPropertyRelative("label").stringValue = labels[i];
            elem.FindPropertyRelative("collider").objectReferenceValue = wc;
            elem.FindPropertyRelative("visualMesh").objectReferenceValue = mesh.transform;
            elem.FindPropertyRelative("isFront").boolValue = frontFlags[i];
            elem.FindPropertyRelative("isDriven").boolValue = drivenFlags[i];
        }

        so.ApplyModifiedProperties();
        return carRoot;
    }
}
