using System;
using UnityEngine;

[DisallowMultipleComponent]
public class CarWheelSetup : MonoBehaviour
{
    [Serializable]
    public struct WheelPair
    {
        public string label;
        public WheelCollider collider;
        public Transform visualMesh;
        public bool isFront;
        public bool isDriven;
    }

    [Header("Wheels (FL, FR, RL, RR)")]
    [SerializeField] private WheelPair[] wheels = new WheelPair[4];

    [Header("Optional Center of Mass Offset")]
    [SerializeField] private bool overrideCenterOfMass = true;
    [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.35f, 0.1f);

    private Rigidbody _rb;

    public WheelPair[] Wheels => wheels;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        if (_rb != null && overrideCenterOfMass)
        {
            _rb.centerOfMass = centerOfMassOffset;
        }
    }

    private void FixedUpdate()
    {
        SyncAllWheelVisuals();
    }

    public void SyncAllWheelVisuals()
    {
        if (wheels == null) return;

        for (int i = 0; i < wheels.Length; i++)
        {
            WheelCollider col = wheels[i].collider;
            Transform mesh = wheels[i].visualMesh;

            if (col == null || mesh == null) continue;

            col.GetWorldPose(out Vector3 worldPos, out Quaternion worldRot);
            mesh.SetPositionAndRotation(worldPos, worldRot);
        }
    }

    public void ApplySteerAngle(float steerAngleDegrees)
    {
        if (wheels == null) return;

        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i].isFront && wheels[i].collider != null)
            {
                wheels[i].collider.steerAngle = steerAngleDegrees;
            }
        }
    }

    public void ApplyMotorTorque(float torquePerWheel)
    {
        if (wheels == null) return;

        int drivenCount = 0;
        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i].isDriven && wheels[i].collider != null)
            {
                drivenCount++;
            }
        }

        if (drivenCount == 0) return;

        float splitTorque = torquePerWheel / drivenCount;
        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i].isDriven && wheels[i].collider != null)
            {
                wheels[i].collider.motorTorque = splitTorque;
            }
        }
    }

    public void ApplyBrakeTorque(float brakeTorque, float handbrakeTorque = 0f)
    {
        if (wheels == null) return;

        for (int i = 0; i < wheels.Length; i++)
        {
            WheelCollider col = wheels[i].collider;
            if (col == null) continue;

            float wheelBrake = brakeTorque;
            if (!wheels[i].isFront && handbrakeTorque > wheelBrake)
            {
                wheelBrake = handbrakeTorque;
            }

            col.brakeTorque = wheelBrake;
        }
    }
}
