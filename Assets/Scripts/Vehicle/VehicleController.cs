using UnityEngine;

/// <summary>
/// Raycast-wheel vehicle foundation. Local forward is +Z, local up is +Y.
/// Assign wheels in order: front-left, front-right, rear-left, rear-right.
/// Values are starting estimates only; calibrate against measured vehicle data.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public sealed class VehicleController : MonoBehaviour
{
    [Header("References")]
    public Rigidbody body;
    public Transform vehicleBody;
    public WheelUnit[] wheels = new WheelUnit[4];

    [Header("Vehicle data — replace with measured specs")]
    [Min(100f)] public float massKg = 1450f;
    [Min(0.1f)] public float wheelbaseM = 2.65f;
    [Min(0.1f)] public float trackM = 1.58f;
    [Range(0.2f, 0.8f)] public float frontWeightFraction = 0.56f;
    [Min(0.01f)] public float maxSteerAngle = 32f;
    [Min(0f)] public float aeroDragArea = 0.68f; // CdA (m²), estimate
    [Min(0f)] public float rollingResistance = 0.014f;

    [Header("Powertrain")]
    public float[] gearRatios = { 3.6f, 2.1f, 1.4f, 1.0f, 0.82f };
    [Min(1f)] public float finalDrive = 3.9f;
    [Min(0.1f)] public float enginePeakTorqueNm = 220f;
    [Min(100f)] public float idleRpm = 850f;
    [Min(1000f)] public float redlineRpm = 6500f;
    [Min(0.1f)] public float drivetrainEfficiency = 0.88f;
    [Min(0.01f)] public float engineInertia = 0.24f;
    public bool automatic = true;

    [Header("Assists")]
    public bool absEnabled = true;
    public bool tcsEnabled = true;
    [Range(0.05f, 0.5f)] public float absSlipTarget = 0.18f;
    [Range(0.05f, 0.5f)] public float tcsSlipTarget = 0.16f;

    [Header("Environment")]
    public bool wetRoad;
    public float airDensity = 1.225f;

    public VehicleInput Input { get; set; }
    public float EngineRpm { get; private set; }
    public int Gear { get; private set; }
    public float SpeedKmh => body ? body.velocity.magnitude * 3.6f : 0f;
    public float DistanceMeters { get; private set; }
    public float AverageSlip { get; private set; }

    private Vector3 previousPosition;
    private float shiftTimer;
    private const float ShiftDuration = 0.28f;

    void Awake()
    {
        if (!body) body = GetComponent<Rigidbody>();
        body.mass = massKg;
        body.centerOfMass = new Vector3(0f, -0.32f, 0.02f);
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.maxAngularVelocity = 7f;
        previousPosition = body.position;
        Gear = 1;
        EngineRpm = idleRpm;
    }

    void FixedUpdate()
    {
        if (!body || wheels == null || wheels.Length != 4) return;
        DistanceMeters += Vector3.Distance(body.position, previousPosition);
        previousPosition = body.position;

        float speed = body.velocity.magnitude;
        float wheelOmega = AverageDrivenWheelOmega();
        UpdatePowertrain(wheelOmega, Time.fixedDeltaTime);

        float steer = Input.steering * maxSteerAngle;
        float totalSlip = 0f;
        int valid = 0;

        for (int i = 0; i < wheels.Length; i++)
        {
            WheelUnit w = wheels[i];
            if (!w) continue;
            bool front = i < 2;
            bool driven = i >= 2;
            bool rear = !front;
            float steerAngle = front ? steer : 0f;
            float driveTorque = driven ? GetDriveTorque() * 0.5f : 0f;
            float brakeTorque = Input.brake * w.maxBrakeTorque;
            if (rear) brakeTorque += Input.handbrake * w.maxBrakeTorque * 1.8f;

            w.Simulate(body, steerAngle, driveTorque, brakeTorque,
                wetRoad, absEnabled, tcsEnabled, absSlipTarget, tcsSlipTarget,
                Time.fixedDeltaTime, out float slip);
            totalSlip += slip;
            valid++;
        }

        AverageSlip = valid > 0 ? totalSlip / valid : 0f;

        // Aerodynamic drag and rolling resistance oppose velocity.
        Vector3 v = body.velocity;
        if (speed > 0.15f)
        {
            Vector3 drag = -0.5f * airDensity * aeroDragArea * speed * v.normalized;
            Vector3 rolling = -v.normalized * (massKg * 9.81f * rollingResistance);
            body.AddForce(drag + rolling, ForceMode.Force);
        }
    }

    void UpdatePowertrain(float wheelOmega, float dt)
    {
        shiftTimer = Mathf.Max(0f, shiftTimer - dt);
        float ratio = gearRatios[Mathf.Clamp(Gear - 1, 0, gearRatios.Length - 1)] * finalDrive;
        float coupledRpm = Mathf.Abs(wheelOmega) * ratio * 60f / (2f * Mathf.PI);
        float targetRpm = Mathf.Clamp(Mathf.Max(idleRpm, coupledRpm), idleRpm, redlineRpm);
        EngineRpm = Mathf.Lerp(EngineRpm, targetRpm, 1f - Mathf.Exp(-dt * 5f));

        if (automatic && shiftTimer <= 0f && gearRatios.Length > 1)
        {
            if (EngineRpm > redlineRpm * 0.88f && Gear < gearRatios.Length) Shift(Gear + 1);
            else if (EngineRpm < redlineRpm * 0.34f && Gear > 1) Shift(Gear - 1);
        }
    }

    void Shift(int next)
    {
        Gear = Mathf.Clamp(next, 1, gearRatios.Length);
        shiftTimer = ShiftDuration;
    }

    float GetDriveTorque()
    {
        if (shiftTimer > 0f || gearRatios.Length == 0) return 0f;
        float rpm01 = Mathf.InverseLerp(idleRpm, redlineRpm, EngineRpm);
        // Smooth broad torque curve placeholder. Replace with measured dyno curve.
        float torqueFactor = Mathf.Lerp(0.78f, 1f, Mathf.Sin(rpm01 * Mathf.PI));
        float ratio = gearRatios[Mathf.Clamp(Gear - 1, 0, gearRatios.Length - 1)] * finalDrive;
        return enginePeakTorqueNm * torqueFactor * ratio * drivetrainEfficiency * Input.throttle;
    }

    float AverageDrivenWheelOmega()
    {
        if (wheels.Length < 4 || !wheels[2] || !wheels[3]) return 0f;
        return (wheels[2].AngularVelocity + wheels[3].AngularVelocity) * 0.5f;
    }
}
