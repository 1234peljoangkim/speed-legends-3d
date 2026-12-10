using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class GameplayHUD : MonoBehaviour
{
    [Header("Data Sources")]
    [SerializeField] private CarController playerCar;
    [SerializeField] private RaceManager raceManager;

    [Header("TextMeshPro UI Labels")]
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text lapText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text statusText;

    [Header("Display Formatting")]
    [SerializeField] private int totalLaps = 3;
    [SerializeField] private string speedFormat = "{0:0} KM/H";
    [SerializeField] private string lapFormat = "LAP {0}/{1}";

    private int _lastSpeedInt = -1;
    private int _lastLap = -1;
    private int _lastTimerCentiseconds = -1;
    private string _lastStatus = string.Empty;

    private void Update()
    {
        UpdateSpeedDisplay();
        UpdateLapDisplay();
        UpdateTimerAndStatusDisplay();
    }

    public void SetPlayerCar(CarController newCar)
    {
        playerCar = newCar;
        _lastSpeedInt = -1;
    }

    public void SetRaceManager(RaceManager newRaceManager)
    {
        raceManager = newRaceManager;
        _lastLap = -1;
        _lastTimerCentiseconds = -1;
        _lastStatus = string.Empty;
    }

    private void UpdateSpeedDisplay()
    {
        if (speedText == null) return;

        float speedKmh = playerCar != null ? Mathf.Max(0f, playerCar.CurrentSpeedKmh) : 0f;
        int roundedSpeed = Mathf.RoundToInt(speedKmh);

        if (roundedSpeed != _lastSpeedInt)
        {
            _lastSpeedInt = roundedSpeed;
            speedText.text = string.Format(speedFormat, roundedSpeed);
        }
    }

    private void UpdateLapDisplay()
    {
        if (lapText == null) return;

        int currentLap = raceManager != null ? Mathf.Max(1, raceManager.CurrentLap) : 1;
        if (currentLap != _lastLap)
        {
            _lastLap = currentLap;
            lapText.text = string.Format(lapFormat, currentLap, Mathf.Max(1, totalLaps));
        }
    }

    private void UpdateTimerAndStatusDisplay()
    {
        if (raceManager == null) return;

        if (timerText != null)
        {
            float displaySeconds = raceManager.CurrentState == RaceManager.RaceState.Countdown
                ? Mathf.Max(0f, raceManager.CountdownRemaining)
                : Mathf.Max(0f, raceManager.RaceElapsedTime);

            int centiseconds = Mathf.FloorToInt(displaySeconds * 100f);
            if (centiseconds != _lastTimerCentiseconds)
            {
                _lastTimerCentiseconds = centiseconds;
                timerText.text = FormatTime(displaySeconds);
            }
        }

        if (statusText != null)
        {
            string nextStatus = raceManager.CurrentState switch
            {
                RaceManager.RaceState.Countdown => $"GET READY {Mathf.CeilToInt(Mathf.Max(0f, raceManager.CountdownRemaining))}",
                RaceManager.RaceState.Finished => $"FINISHED - {FormatTime(raceManager.RaceElapsedTime)}",
                _ => string.Empty
            };

            if (nextStatus != _lastStatus)
            {
                _lastStatus = nextStatus;
                statusText.text = nextStatus;
                statusText.gameObject.SetActive(!string.IsNullOrEmpty(nextStatus));
            }
        }
    }

    private static string FormatTime(float totalSeconds)
    {
        float clamped = Mathf.Max(0f, totalSeconds);
        int minutes = Mathf.FloorToInt(clamped / 60f);
        int seconds = Mathf.FloorToInt(clamped % 60f);
        int hundredths = Mathf.FloorToInt((clamped * 100f) % 100f);
        return $"{minutes:00}:{seconds:00}.{hundredths:00}";
    }
}
