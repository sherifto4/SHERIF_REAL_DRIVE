using UnityEngine;

public sealed class VehicleCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 localOffset = new Vector3(0f, 3.2f, -7.5f);
    [Range(0.1f, 15f)] public float positionResponsiveness = 5f;
    [Range(0.1f, 15f)] public float rotationResponsiveness = 7f;
    [Range(35f, 85f)] public float fieldOfView = 62f;
    public LayerMask obstructionMask = ~0;
    public float collisionRadius = 0.22f;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.TransformPoint(localOffset);
        Vector3 origin = target.position + Vector3.up * 1.3f;
        Vector3 direction = desired - origin;
        float distance = direction.magnitude;
        if (Physics.SphereCast(origin, collisionRadius, direction.normalized, out RaycastHit hit,
            distance, obstructionMask, QueryTriggerInteraction.Ignore))
            desired = origin + direction.normalized * Mathf.Max(0.5f, hit.distance - 0.15f);

        transform.position = Vector3.Lerp(transform.position, desired,
            1f - Mathf.Exp(-positionResponsiveness * Time.deltaTime));
        Quaternion look = Quaternion.LookRotation(target.position + Vector3.up - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, look,
            1f - Mathf.Exp(-rotationResponsiveness * Time.deltaTime));
        Camera cam = GetComponent<Camera>();
        if (cam) cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fieldOfView, Time.deltaTime * 2f);
    }
}
