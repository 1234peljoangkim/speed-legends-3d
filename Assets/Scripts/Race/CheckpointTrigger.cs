using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public class CheckpointTrigger : MonoBehaviour
{
    [SerializeField] private RaceManager raceManager;

    private Collider _triggerCollider;

    private void Awake()
    {
        _triggerCollider = GetComponent<Collider>();
        if (_triggerCollider != null && !_triggerCollider.isTrigger)
        {
            _triggerCollider.isTrigger = true;
        }

        if (raceManager == null)
        {
            raceManager = FindFirstObjectByType<RaceManager>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (raceManager == null || _triggerCollider == null) return;

        raceManager.NotifyCheckpointTriggered(_triggerCollider, other);
    }
}
