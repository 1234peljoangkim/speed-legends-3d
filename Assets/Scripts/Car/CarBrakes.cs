using UnityEngine;

[DisallowMultipleComponent]
public class CarBrakes : MonoBehaviour
{
    [Header("Brake Tuning")]
    [SerializeField] private float serviceBrakeTorque = 3000f;
    [SerializeField] private float handbrakeTorque = 4500f;

    public float ServiceBrakeTorque => serviceBrakeTorque;
    public float HandbrakeTorque => handbrakeTorque;

    public float ComputeServiceBrake(float brakeInput)
    {
        return Mathf.Clamp01(brakeInput) * serviceBrakeTorque;
    }

    public float ComputeHandbrake(float handbrakeInput)
    {
        return Mathf.Clamp01(handbrakeInput) * handbrakeTorque;
    }
}
