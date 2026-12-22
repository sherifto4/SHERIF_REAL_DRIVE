using UnityEngine;

/// <summary>Single raycast wheel with spring/damper and friction-circle tire forces.</summary>
public sealed class WheelUnit : MonoBehaviour
{
    [Header("Geometry")]
    [Min(0.05f)] public float radius = 0.32f;
    [Min(0.05f)] public float suspensionRestLength = 0.28f;
    [Min(0.01f)] public float suspensionTravel = 0.16f;
    [Min(0.01f)] public float springRate = 32000f;
    [Min(0f)] public float damperRate = 4200f;
    [Min(0.01f)] public float wheelInertia = 1.2f;

    [Header("Tire")]
    [Min(0.01f)] public float tireLongitudinalStiffness = 9500f;
    [Min(0.01f)] public float tireLateralStiffness = 12500f;
    [Min(0.1f)] public float peakFriction = 1.0f;
    [Min(100f)] public float maxBrakeTorque = 1800f;
    public SurfaceProfile defaultSurface;

    [Header("Visuals")]
    public Transform wheelVisual;
    public bool drivenWheel;
    public float AngularVelocity { get; private set; }
    public float LastNormalLoad { get; private set; }
    public float LastSlipRatio { get; private set; }

    private float previousCompression;
    private float spinAngle;
    private RaycastHit hit;

    public void Simulate(Rigidbody rb, float steerDeg, float driveTorque, float brakeTorque,
        bool wet, bool abs, bool tcs, float absTarget, float tcsTarget, float dt, out float slipAbs)
    {
        Vector3 up = transform.up;
        Vector3 down = -up;
        float rayLength = suspensionRestLength + suspensionTravel + radius;
        bool grounded = Physics.Raycast(transform.position, down, out hit, rayLength,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        Vector3 wheelForward = Quaternion.AngleAxis(steerDeg, up) * transform.forward;
        Vector3 wheelRight = Vector3.Cross(up, wheelForward).normalized;

        if (!grounded)
        {
            LastNormalLoad = 0f;
            AngularVelocity = Mathf.MoveTowards(AngularVelocity, 0f, dt * 3f);
            UpdateVisual(steerDeg, dt);
            slipAbs = 0f;
            return;
        }

        float compression = Mathf.Clamp(suspensionRestLength + radius - hit.distance, 0f, suspensionTravel + suspensionRestLength);
        float compressionVelocity = (compression - previousCompression) / Mathf.Max(dt, 0.0001f);
        previousCompression = compression;
        float springForce = Mathf.Max(0f, compression * springRate + compressionVelocity * damperRate);
        LastNormalLoad = springForce;
        rb.AddForceAtPosition(up * springForce, hit.point, ForceMode.Force);

        Vector3 pointVelocity = rb.GetPointVelocity(hit.point);
        float longitudinalSpeed = Vector3.Dot(pointVelocity, wheelForward);
        float lateralSpeed = Vector3.Dot(pointVelocity, wheelRight);
        float wheelSurfaceSpeed = AngularVelocity * radius;
        float slipDenom = Mathf.Max(2f, Mathf.Abs(longitudinalSpeed));
        float slipRatio = (wheelSurfaceSpeed - longitudinalSpeed) / slipDenom;
        LastSlipRatio = slipRatio;

        SurfaceProfile surface = defaultSurface;
        float muLong = peakFriction * (surface ? surface.Grip(wet, false) : (wet ? 0.78f : 1f));
        float muLat = peakFriction * (surface ? surface.Grip(wet, true) : (wet ? 0.78f : 1f));
        float maxFriction = Mathf.Max(0f, hit.collider.material ? hit.collider.material.dynamicFriction : 0.6f);
        muLong *= maxFriction / 0.6f;
        muLat *= maxFriction / 0.6f;

        float fx = tireLongitudinalStiffness * slipRatio;
        float fy = -tireLateralStiffness * Mathf.Atan2(lateralSpeed, Mathf.Max(2f, Mathf.Abs(longitudinalSpeed)));
        float limitX = muLong * springForce;
        float limitY = muLat * springForce;
        float ellipse = Mathf.Sqrt((fx * fx) / Mathf.Max(1f, limitX * limitX) + (fy * fy) / Mathf.Max(1f, limitY * limitY));
        if (ellipse > 1f) { fx /= ellipse; fy /= ellipse; }

        float tcsScale = (tcs && drivenWheel && slipRatio > tcsTarget) ? 0.35f : 1f;
        float absScale = (abs && brakeTorque > 0f && slipRatio < -absTarget) ? 0.35f : 1f;
        fx *= tcsScale * absScale;
        rb.AddForceAtPosition(wheelForward * fx + wheelRight * fy, hit.point, ForceMode.Force);

        float tireTorque = -fx * radius;
        float brakeSign = Mathf.Abs(AngularVelocity) > 0.1f ? Mathf.Sign(AngularVelocity) : Mathf.Sign(driveTorque);
        float netTorque = driveTorque + tireTorque - brakeSign * brakeTorque * absScale;
        AngularVelocity += netTorque / wheelInertia * dt;
        if (brakeTorque > 0f && Mathf.Abs(AngularVelocity) < 1f && Mathf.Abs(longitudinalSpeed) < 0.5f)
            AngularVelocity = 0f;

        UpdateVisual(steerDeg, dt);
        slipAbs = Mathf.Abs(slipRatio);
    }

    void UpdateVisual(float steerDeg, float dt)
    {
        if (!wheelVisual) return;
        wheelVisual.localRotation = Quaternion.Euler(0f, steerDeg, 0f) *
                                    Quaternion.Euler(spinAngle, 0f, 0f);
        spinAngle += AngularVelocity * Mathf.Rad2Deg * dt;
    }
}
