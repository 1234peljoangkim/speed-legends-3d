using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CarController))]
public class AIOpponentController : MonoBehaviour
{
    [Header("Waypoint Path")]
    [SerializeField] private List<Transform> waypoints = new List<Transform>();
    [SerializeField] private float waypointReachRadius = 6f;
    [SerializeField] private bool loopWaypoints = true;

    [Header("AI Speed & Steering Tuning")]
    [SerializeField] private float targetSpeedKmh = 110f;
    [SerializeField] private float cornerSlowdownSpeedKmh = 65f;
    [SerializeField] private float sharpTurnAngleThreshold = 28f;
    [SerializeField] private float steerSensitivity = 1.6f;

    private CarController _carController;
    private int _currentWaypointIndex;

    private void Awake()
    {
        _carController = GetComponent<CarController>();
    }

    private void Update()
    {
        if (_carController == null || waypoints == null || waypoints.Count == 0)
        {
            StopCar();
            return;
        }

        Transform targetWaypoint = waypoints[_currentWaypointIndex];
        if (targetWaypoint == null)
        {
            AdvanceWaypoint();
            return;
        }

        Vector3 toWaypoint = targetWaypoint.position - transform.position;
        toWaypoint.y = 0f;

        float distanceToWaypoint = toWaypoint.magnitude;
        if (distanceToWaypoint <= waypointReachRadius)
        {
            AdvanceWaypoint();
            targetWaypoint = waypoints[_currentWaypointIndex];
            if (targetWaypoint == null) return;

            toWaypoint = targetWaypoint.position - transform.position;
            toWaypoint.y = 0f;
            distanceToWaypoint = toWaypoint.magnitude;
        }

        if (distanceToWaypoint < 0.01f) return;

        Vector3 flatForward = transform.forward;
        flatForward.y = 0f;
        flatForward.Normalize();

        Vector3 desiredDir = toWaypoint.normalized;
        float signedAngle = Vector3.SignedAngle(flatForward, desiredDir, Vector3.up);
        float absAngle = Mathf.Abs(signedAngle);

        float steerInput = Mathf.Clamp((signedAngle / 35f) * steerSensitivity, -1f, 1f);
        float desiredSpeed = absAngle >= sharpTurnAngleThreshold ? cornerSlowdownSpeedKmh : targetSpeedKmh;
        float currentSpeed = _carController.CurrentSpeedKmh;

        float throttleInput = 0f;
        float brakeInput = 0f;

        if (currentSpeed < desiredSpeed - 2f)
        {
            throttleInput = 1f;
        }
        else if (currentSpeed > desiredSpeed + 8f && absAngle >= sharpTurnAngleThreshold)
        {
            brakeInput = 0.5f;
        }
        else
        {
            throttleInput = 0.35f;
        }

        _carController.SetSteerInput(steerInput);
        _carController.SetThrottleInput(throttleInput);
        _carController.SetBrakeInput(brakeInput);
        _carController.SetHandbrakeInput(0f);
        _carController.SetNitroActive(false);
    }

    private void AdvanceWaypoint()
    {
        if (waypoints == null || waypoints.Count == 0) return;

        int nextIndex = _currentWaypointIndex + 1;
        if (nextIndex >= waypoints.Count)
        {
            _currentWaypointIndex = loopWaypoints ? 0 : waypoints.Count - 1;
        }
        else
        {
            _currentWaypointIndex = nextIndex;
        }
    }

    private void StopCar()
    {
        if (_carController == null) return;

        _carController.SetSteerInput(0f);
        _carController.SetThrottleInput(0f);
        _carController.SetBrakeInput(1f);
        _carController.SetHandbrakeInput(0f);
        _carController.SetNitroActive(false);
    }
}
