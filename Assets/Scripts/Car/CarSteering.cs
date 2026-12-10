using UnityEngine;

[DisallowMultipleComponent]
public class CarSteering : MonoBehaviour
{
    [Header("Steering Tuning")]
    [SerializeField] private float maxSteerAngle = 32f;
    [SerializeField] private float steerRateDegreesPerSec = 180f;

    private float _currentAngle;

    public float CurrentSteerAngle => _currentAngle;

    public float StepSteering(float steerInput, float deltaTime)
    {
        float targetAngle = Mathf.Clamp(steerInput, -1f, 1f) * maxSteerAngle;
        _currentAngle = Mathf.MoveTowards(_currentAngle, targetAngle, steerRateDegreesPerSec * deltaTime);
        return _currentAngle;
    }
}
