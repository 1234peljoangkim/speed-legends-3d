using UnityEngine;

[DisallowMultipleComponent]
public class CarEngine : MonoBehaviour
{
    [Header("Engine Tuning")]
    [SerializeField] private float baseTorque = 1800f;
    [SerializeField] private float nitroMultiplier = 1.45f;
    [SerializeField] private float topSpeedKmh = 180f;

    public float ComputeMotorTorque(float throttleInput, float currentSpeedKmh, bool nitroActive)
    {
        float clampedThrottle = Mathf.Clamp(throttleInput, -1f, 1f);
        if (Mathf.Approximately(clampedThrottle, 0f)) return 0f;
        if (clampedThrottle > 0f && currentSpeedKmh >= topSpeedKmh) return 0f;

        float boost = (nitroActive && clampedThrottle > 0.05f) ? nitroMultiplier : 1f;
        return clampedThrottle * baseTorque * boost;
    }
}
