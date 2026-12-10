using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CarWheelSetup))]
public class CarController : MonoBehaviour
{
    [Header("Driving Tuning")]
    [SerializeField] private float maxMotorTorque = 1800f;
    [SerializeField] private float nitroTorqueMultiplier = 1.45f;
    [SerializeField] private float maxSteerAngle = 32f;
    [SerializeField] private float steerSpeed = 8f;
    [SerializeField] private float brakeTorque = 3000f;
    [SerializeField] private float handbrakeTorque = 4500f;
    [SerializeField] private float maxSpeedKmh = 180f;

    [Header("Fallback Keyboard Input (Prototype Testing)")]
    [SerializeField] private bool allowKeyboardFallback = true;

    private Rigidbody _rb;
    private CarWheelSetup _wheelSetup;

    private float _throttleInput;
    private float _steerInput;
    private float _brakeInput;
    private float _handbrakeInput;
    private bool _nitroActive;
    private float _currentSteerAngle;

    public float CurrentSpeedKmh => _rb != null ? _rb.linearVelocity.magnitude * 3.6f : 0f;
    public bool IsNitroActive => _nitroActive;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _wheelSetup = GetComponent<CarWheelSetup>();
    }

    private void Update()
    {
        if (allowKeyboardFallback)
        {
            ReadKeyboardFallback();
        }
    }

    private void FixedUpdate()
    {
        float targetSteer = Mathf.Clamp(_steerInput, -1f, 1f) * maxSteerAngle;
        _currentSteerAngle = Mathf.MoveTowards(
            _currentSteerAngle,
            targetSteer,
            steerSpeed * maxSteerAngle * Time.fixedDeltaTime
        );
        _wheelSetup.ApplySteerAngle(_currentSteerAngle);

        float effectiveMotorTorque = 0f;
        if (CurrentSpeedKmh < maxSpeedKmh)
        {
            float nitroBoost = (_nitroActive && _throttleInput > 0.05f) ? nitroTorqueMultiplier : 1f;
            effectiveMotorTorque = Mathf.Clamp(_throttleInput, -1f, 1f) * maxMotorTorque * nitroBoost;
        }

        _wheelSetup.ApplyMotorTorque(effectiveMotorTorque);

        float appliedBrake = Mathf.Clamp01(_brakeInput) * brakeTorque;
        float appliedHandbrake = Mathf.Clamp01(_handbrakeInput) * handbrakeTorque;
        _wheelSetup.ApplyBrakeTorque(appliedBrake, appliedHandbrake);
    }

    public void SetThrottleInput(float value) => _throttleInput = Mathf.Clamp(value, -1f, 1f);
    public void SetSteerInput(float value) => _steerInput = Mathf.Clamp(value, -1f, 1f);
    public void SetBrakeInput(float value) => _brakeInput = Mathf.Clamp01(value);
    public void SetHandbrakeInput(float value) => _handbrakeInput = Mathf.Clamp01(value);
    public void SetNitroActive(bool active) => _nitroActive = active;

    private void ReadKeyboardFallback()
    {
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        bool spaceBrake = Input.GetKey(KeyCode.Space);
        bool shiftNitro = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        if (Mathf.Abs(horizontal) > 0.01f)
        {
            _steerInput = horizontal;
        }
        else if (!Input.GetMouseButton(0))
        {
            _steerInput = 0f;
        }

        if (Mathf.Abs(vertical) > 0.01f)
        {
            _throttleInput = vertical;
            _brakeInput = 0f;
        }
        else if (!Input.GetMouseButton(0))
        {
            _throttleInput = 0f;
        }

        _handbrakeInput = spaceBrake ? 1f : 0f;
        _nitroActive = shiftNitro;
    }
}
