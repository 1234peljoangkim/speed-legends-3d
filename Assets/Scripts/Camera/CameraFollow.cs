using UnityEngine;

[DisallowMultipleComponent]
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow & Look Offsets")]
    [SerializeField] private Vector3 followOffset = new Vector3(0f, 3.2f, -7.5f);
    [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.2f, 4.0f);

    [Header("Smoothing")]
    [SerializeField] private float positionSmoothSpeed = 8f;
    [SerializeField] private float rotationSmoothSpeed = 10f;
    [SerializeField] private bool followYawOnly = true;

    private void LateUpdate()
    {
        if (target == null) return;

        Quaternion referenceRotation = followYawOnly
            ? Quaternion.Euler(0f, target.eulerAngles.y, 0f)
            : target.rotation;

        Vector3 desiredPosition = target.position + (referenceRotation * followOffset);
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            1f - Mathf.Exp(-positionSmoothSpeed * Time.deltaTime)
        );

        Vector3 lookTarget = target.position + (referenceRotation * lookAtOffset);
        Vector3 toTarget = lookTarget - transform.position;
        if (toTarget.sqrMagnitude > 0.0001f)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredRotation,
                1f - Mathf.Exp(-rotationSmoothSpeed * Time.deltaTime)
            );
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
