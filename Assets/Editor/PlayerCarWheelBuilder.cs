using UnityEditor;
using UnityEngine;

public static class PlayerCarWheelBuilder
{
    private const string TargetCarName = "PlayerCar_Prototype";

    private struct WheelSpec
    {
        public string label;
        public Vector3 localPosition;
        public float radius;
        public bool isFront;
        public bool isDriven;

        public WheelSpec(string label, Vector3 localPosition, float radius, bool isFront, bool isDriven)
        {
            this.label = label;
            this.localPosition = localPosition;
            this.radius = radius;
            this.isFront = isFront;
            this.isDriven = isDriven;
        }
    }

    [MenuItem("Speed Legends/Auto-Wire Prototype Wheels")]
    public static void AutoWirePrototypeWheels()
    {
        GameObject carGo = GameObject.Find(TargetCarName);
        if (carGo == null && Selection.activeGameObject != null)
        {
            carGo = Selection.activeGameObject;
        }

        if (carGo == null)
        {
            EditorUtility.DisplayDialog(
                "Speed Legends 3D",
                $"Could not find '{TargetCarName}' in the open scene. Run 'Speed Legends -> Create Prototype Test Track & Car' first or select the car.",
                "OK"
            );
            return;
        }

        CarWheelSetup wheelSetup = carGo.GetComponent<CarWheelSetup>();
        if (wheelSetup == null)
        {
            wheelSetup = Undo.AddComponent<CarWheelSetup>(carGo);
        }

        Transform wheelsParent = carGo.transform.Find("Wheels");
        if (wheelsParent == null)
        {
            GameObject wheelsGo = new GameObject("Wheels");
            Undo.RegisterCreatedObjectUndo(wheelsGo, "Create Wheels Root");
            wheelsGo.transform.SetParent(carGo.transform, false);
            wheelsParent = wheelsGo.transform;
        }

        float wheelRadius = 0.42f;
        WheelSpec[] specs =
        {
            new WheelSpec("Wheel_FL", new Vector3(-0.95f, 0.42f,  1.35f), wheelRadius, true,  false),
            new WheelSpec("Wheel_FR", new Vector3( 0.95f, 0.42f,  1.35f), wheelRadius, true,  false),
            new WheelSpec("Wheel_RL", new Vector3(-0.95f, 0.42f, -1.35f), wheelRadius, false, true),
            new WheelSpec("Wheel_RR", new Vector3( 0.95f, 0.42f, -1.35f), wheelRadius, false, true)
        };

        SerializedObject so = new SerializedObject(wheelSetup);
        SerializedProperty wheelsProp = so.FindProperty("wheels");
        wheelsProp.arraySize = specs.Length;

        for (int i = 0; i < specs.Length; i++)
        {
            WheelSpec spec = specs[i];

            Transform existingPivot = wheelsParent.Find(spec.label);
            GameObject wheelPivot = existingPivot != null ? existingPivot.gameObject : new GameObject(spec.label);
            if (existingPivot == null)
            {
                Undo.RegisterCreatedObjectUndo(wheelPivot, $"Create {spec.label}");
                wheelPivot.transform.SetParent(wheelsParent, false);
            }

            wheelPivot.transform.localPosition = spec.localPosition;
            wheelPivot.transform.localRotation = Quaternion.identity;

            WheelCollider col = wheelPivot.GetComponent<WheelCollider>();
            if (col == null)
            {
                col = Undo.AddComponent<WheelCollider>(wheelPivot);
            }
            col.radius = spec.radius;
            col.suspensionDistance = 0.25f;

            Transform visualMeshTransform = wheelPivot.transform.Find("VisualWheel");
            GameObject visualMeshGo;
            if (visualMeshTransform == null)
            {
                visualMeshGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visualMeshGo.name = "VisualWheel";
                Undo.RegisterCreatedObjectUndo(visualMeshGo, $"Create {spec.label} Mesh");
                visualMeshGo.transform.SetParent(wheelPivot.transform, false);

                Collider primCollider = visualMeshGo.GetComponent<Collider>();
                if (primCollider != null)
                {
                    Object.DestroyImmediate(primCollider);
                }
            }
            else
            {
                visualMeshGo = visualMeshTransform.gameObject;
            }

            // Unity's built-in Cylinder stands vertically (height along Y, radius in XZ).
            // Rotate 90 degrees around Z so its cylinder axis aligns horizontally across the axle (X).
            visualMeshGo.transform.localPosition = Vector3.zero;
            visualMeshGo.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            float diameter = spec.radius * 2f;
            visualMeshGo.transform.localScale = new Vector3(0.18f, spec.radius, diameter);

            SerializedProperty element = wheelsProp.GetArrayElementAtIndex(i);
            element.FindPropertyRelative("label").stringValue = spec.label;
            element.FindPropertyRelative("collider").objectReferenceValue = col;
            element.FindPropertyRelative("visualMesh").objectReferenceValue = visualMeshGo.transform;
            element.FindPropertyRelative("isFront").boolValue = spec.isFront;
            element.FindPropertyRelative("isDriven").boolValue = spec.isDriven;
        }

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(wheelSetup);
        Selection.activeGameObject = carGo;

        EditorUtility.DisplayDialog(
            "Speed Legends 3D",
            $"Wired 4 WheelColliders and visual wheel meshes on '{carGo.name}'. Press Play to test drive.",
            "OK"
        );
    }
}
