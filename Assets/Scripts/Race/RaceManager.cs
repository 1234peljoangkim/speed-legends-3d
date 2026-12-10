using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class RaceManager : MonoBehaviour
{
    public enum RaceState
    {
        Countdown,
        Racing,
        Finished
    }

    [Header("Race Setup")]
    [SerializeField] private Transform racerRoot;
    [SerializeField] private List<Collider> checkpointsInOrder = new List<Collider>();
    [SerializeField] private int totalLaps = 3;
    [SerializeField] private float countdownDuration = 3f;
    [SerializeField] private bool autoStartOnPlay = true;

    public RaceState CurrentState { get; private set; } = RaceState.Countdown;
    public int CurrentLap { get; private set; } = 1;
    public int NextCheckpointIndex { get; private set; }
    public float CountdownRemaining { get; private set; }
    public float RaceElapsedTime { get; private set; }
    public bool IsRaceFinished => CurrentState == RaceState.Finished;

    public event Action<int, int> OnLapChanged;
    public event Action<int, int> OnCheckpointPassed;
    public event Action<float> OnRaceFinished;

    private void Start()
    {
        if (autoStartOnPlay)
        {
            StartNewRace();
        }
    }

    private void Update()
    {
        if (CurrentState == RaceState.Countdown)
        {
            CountdownRemaining -= Time.deltaTime;
            if (CountdownRemaining <= 0f)
            {
                CountdownRemaining = 0f;
                CurrentState = RaceState.Racing;
            }
        }
        else if (CurrentState == RaceState.Racing)
        {
            RaceElapsedTime += Time.deltaTime;
        }
    }

    public void StartNewRace()
    {
        CurrentLap = 1;
        NextCheckpointIndex = 0;
        RaceElapsedTime = 0f;
        CountdownRemaining = Mathf.Max(0f, countdownDuration);
        CurrentState = CountdownRemaining > 0f ? RaceState.Countdown : RaceState.Racing;

        OnLapChanged?.Invoke(CurrentLap, totalLaps);
    }

    public void NotifyCheckpointTriggered(Collider checkpointCollider, Collider otherCollider)
    {
        if (CurrentState != RaceState.Racing) return;
        if (checkpointsInOrder == null || checkpointsInOrder.Count == 0) return;
        if (!IsRacerCollider(otherCollider)) return;

        int triggeredIndex = checkpointsInOrder.IndexOf(checkpointCollider);
        if (triggeredIndex < 0 || triggeredIndex != NextCheckpointIndex) return;

        OnCheckpointPassed?.Invoke(triggeredIndex + 1, checkpointsInOrder.Count);
        NextCheckpointIndex++;

        if (NextCheckpointIndex >= checkpointsInOrder.Count)
        {
            NextCheckpointIndex = 0;

            if (CurrentLap >= totalLaps)
            {
                CurrentState = RaceState.Finished;
                OnRaceFinished?.Invoke(RaceElapsedTime);
            }
            else
            {
                CurrentLap++;
                OnLapChanged?.Invoke(CurrentLap, totalLaps);
            }
        }
    }

    private bool IsRacerCollider(Collider candidate)
    {
        if (candidate == null) return false;
        if (racerRoot == null) return true;

        return candidate.transform == racerRoot || candidate.transform.IsChildOf(racerRoot);
    }
}
