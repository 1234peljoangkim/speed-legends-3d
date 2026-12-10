using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class MobileInputUI : MonoBehaviour
{
    [Header("Target Vehicle")]
    [SerializeField] private CarController targetCar;

    [Header("Steering Controls (Optional Slider or Left/Right Buttons)")]
    [SerializeField] private Slider steerSlider;
    [SerializeField] private Button steerLeftButton;
    [SerializeField] private Button steerRightButton;

    [Header("Action Buttons (Hold While Pressed)")]
    [SerializeField] private Button throttleButton;
    [SerializeField] private Button reverseButton;
    [SerializeField] private Button brakeButton;
    [SerializeField] private Button handbrakeButton;
    [SerializeField] private Button nitroButton;

    private bool _steerLeftHeld;
    private bool _steerRightHeld;
    private bool _throttleHeld;
    private bool _reverseHeld;

    private void OnEnable()
    {
        if (steerSlider != null)
        {
            steerSlider.minValue = -1f;
            steerSlider.maxValue = 1f;
            steerSlider.onValueChanged.AddListener(HandleSteerSliderChanged);
        }

        BindHoldButton(steerLeftButton, held => { _steerLeftHeld = held; RefreshSteerInput(); });
        BindHoldButton(steerRightButton, held => { _steerRightHeld = held; RefreshSteerInput(); });
        BindHoldButton(throttleButton, held => { _throttleHeld = held; RefreshThrottleInput(); });
        BindHoldButton(reverseButton, held => { _reverseHeld = held; RefreshThrottleInput(); });
        BindHoldButton(brakeButton, held => { if (targetCar != null) targetCar.SetBrakeInput(held ? 1f : 0f); });
        BindHoldButton(handbrakeButton, held => { if (targetCar != null) targetCar.SetHandbrakeInput(held ? 1f : 0f); });
        BindHoldButton(nitroButton, held => { if (targetCar != null) targetCar.SetNitroActive(held); });
    }

    private void OnDisable()
    {
        if (steerSlider != null)
        {
            steerSlider.onValueChanged.RemoveListener(HandleSteerSliderChanged);
        }

        ResetAllInputs();
    }

    public void SetTargetCar(CarController newCar)
    {
        ResetAllInputs();
        targetCar = newCar;
    }

    private void HandleSteerSliderChanged(float value)
    {
        if (targetCar != null)
        {
            targetCar.SetSteerInput(value);
        }
    }

    private void RefreshSteerInput()
    {
        if (targetCar == null) return;

        float steer = 0f;
        if (_steerLeftHeld) steer -= 1f;
        if (_steerRightHeld) steer += 1f;

        targetCar.SetSteerInput(Mathf.Clamp(steer, -1f, 1f));
    }

    private void RefreshThrottleInput()
    {
        if (targetCar == null) return;

        float throttle = 0f;
        if (_throttleHeld) throttle += 1f;
        if (_reverseHeld) throttle -= 1f;

        targetCar.SetThrottleInput(Mathf.Clamp(throttle, -1f, 1f));
    }

    private void ResetAllInputs()
    {
        _steerLeftHeld = false;
        _steerRightHeld = false;
        _throttleHeld = false;
        _reverseHeld = false;

        if (targetCar == null) return;

        targetCar.SetSteerInput(0f);
        targetCar.SetThrottleInput(0f);
        targetCar.SetBrakeInput(0f);
        targetCar.SetHandbrakeInput(0f);
        targetCar.SetNitroActive(false);
    }

    private static void BindHoldButton(Button button, System.Action<bool> onHoldStateChanged)
    {
        if (button == null) return;

        EventTrigger trigger = button.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = button.gameObject.AddComponent<EventTrigger>();
        }

        AddTriggerEntry(trigger, EventTriggerType.PointerDown, _ => onHoldStateChanged(true));
        AddTriggerEntry(trigger, EventTriggerType.PointerUp, _ => onHoldStateChanged(false));
        AddTriggerEntry(trigger, EventTriggerType.PointerExit, _ => onHoldStateChanged(false));
    }

    private static void AddTriggerEntry(EventTrigger trigger, EventTriggerType eventType, UnityEngine.Events.UnityAction<BaseEventData> callback)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = eventType };
        entry.callback.AddListener(callback);
        trigger.triggers.Add(entry);
    }
}
