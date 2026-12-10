using UnityEditor;
using UnityEngine;

public static class SpeedLegendsSetupMenu
{
    [MenuItem("Speed Legends/Create Prototype Test Track & Car")]
    public static void CreatePrototypeSceneContent()
    {
        GameObject trackGroup = new GameObject("PrototypeTrack");

        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "FlatTrackRoad";
        road.transform.SetParent(trackGroup.transform);
        road.transform.position = new Vector3(0f, -0.25f, 60f);
        road.transform.localScale = new Vector3(14f, 0.5f, 140f);

        GameObject leftWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        leftWall.name = "LeftBarrier";
        leftWall.transform.SetParent(trackGroup.transform);
        leftWall.transform.position = new Vector3(-7.5f, 0.5f, 60f);
        leftWall.transform.localScale = new Vector3(0.5f, 1.5f, 140f);

        GameObject rightWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rightWall.name = "RightBarrier";
        rightWall.transform.SetParent(trackGroup.transform);
        rightWall.transform.position = new Vector3(7.5f, 0.5f, 60f);
        rightWall.transform.localScale = new Vector3(0.5f, 1.5f, 140f);

        GameObject carRoot = new GameObject("PlayerCar_Prototype");
        carRoot.transform.position = new Vector3(0f, 1.0f, 5f);
        Rigidbody rb = carRoot.AddComponent<Rigidbody>();
        rb.mass = 1350f;
        rb.centerOfMass = new Vector3(0f, -0.35f, 0.1f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "BodyMesh";
        body.transform.SetParent(carRoot.transform);
        body.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        body.transform.localScale = new Vector3(1.8f, 0.7f, 4.0f);

        Object.DestroyImmediate(body.GetComponent<Collider>());

        GameObject chassisCollider = new GameObject("ChassisCollider");
        chassisCollider.transform.SetParent(carRoot.transform);
        chassisCollider.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        BoxCollider box = chassisCollider.AddComponent<BoxCollider>();
        box.size = new Vector3(1.8f, 0.7f, 4.0f);

        carRoot.AddComponent<CarEngine>();
        carRoot.AddComponent<CarSteering>();
        carRoot.AddComponent<CarBrakes>();
        carRoot.AddComponent<CarWheelSetup>();
        carRoot.AddComponent<CarController>();

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            CameraFollow follow = mainCam.GetComponent<CameraFollow>();
            if (follow == null)
            {
                follow = mainCam.gameObject.AddComponent<CameraFollow>();
            }
            follow.SetTarget(carRoot.transform);
        }

        Selection.activeGameObject = carRoot;
        EditorUtility.DisplayDialog(
            "Speed Legends 3D",
            "Created PrototypeTrack and PlayerCar_Prototype. Assign your 4 WheelColliders and wheel meshes in CarWheelSetup.",
            "OK"
        );
    }
}
