using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MotorcycleController : MonoBehaviour
{
    [Header("Drive")]
    [SerializeField] private float acceleration = 18f;
    [SerializeField] private float reverseAcceleration = 6f;
    [SerializeField] private float maxSpeedKmh = 115f;
    [SerializeField] private float brakeStrength = 28f;

    [Header("Manual gearbox")]
    [SerializeField] private float[] gearPull = { 1.65f, 1.35f, 1.12f, 0.96f, 0.82f };
    [SerializeField] private float[] gearSpeedLimitKmh = { 28f, 48f, 70f, 92f, 115f };
    [SerializeField] private int startingGear = 1;

    [Header("Clutch and engine")]
    [SerializeField] private float idleRpm = 1400f;
    [SerializeField] private float maxRpm = 10500f;
    [SerializeField] private float rpmRiseSpeed = 6200f;
    [SerializeField] private float rpmFallSpeed = 4300f;
    [SerializeField] private float clutchLaunchForce = 10f;
    [SerializeField] private float clutchLaunchTorque = 8f;
    [SerializeField] private float clutchLaunchDuration = 0.22f;

    [Header("Steering")]
    [SerializeField] private float steeringStrength = 85f;
    [SerializeField] private float leanAngle = 24f;

    [Header("Wheelie arcade handling")]
    [SerializeField] private float minimumWheelieSpeedKmh = 3f;
    [SerializeField] private float targetWheelieAngle = 32f;
    [SerializeField] private float wheelieTorqueGain = 5.5f;
    [SerializeField] private float wheelieDamping = 1.8f;
    [SerializeField] private float balanceAssist = 3.5f;
    [SerializeField] private float frontDownTorque = 4f;
    [SerializeField] private float maxWheelieAngle = 48f;
    [SerializeField] private float lowGearLiftBonus = 1.25f;

    private Rigidbody body;
    private float throttle;
    private float steering;
    private bool braking;
    private bool wheelieHeld;
    private bool wheelieActive;
    private int currentGear;
    private float engineRpm;
    private bool clutchHeld;
    private float clutchKickTimer;

    public float SpeedKmh => body == null ? 0f : body.velocity.magnitude * 3.6f;
    public bool IsWheelieActive => wheelieActive;
    public int CurrentGear => currentGear + 1;
    public float EngineRpm => engineRpm;
    public float MaximumEngineRpm => maxRpm;
    public float ThrottleInput => throttle;
    public bool IsClutchHeld => clutchHeld;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 180f;
        body.drag = 0.08f;
        body.angularDrag = 1.5f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        body.constraints = RigidbodyConstraints.FreezeRotationZ;
        body.maxAngularVelocity = 7f;

        currentGear = Mathf.Clamp(startingGear - 1, 0, gearPull.Length - 1);
        engineRpm = idleRpm;
    }

    public void SetThrottle(float value) => throttle = Mathf.Clamp(value, -1f, 1f);
    public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
    public void SetBraking(bool value) => braking = value;
    public void SetWheelie(bool value) => wheelieHeld = value;

    public void SetClutch(bool value)
    {
        // Releasing a held clutch under throttle creates a short launch pulse.
        if (clutchHeld && !value && throttle > 0.15f)
            clutchKickTimer = clutchLaunchDuration;

        clutchHeld = value;
    }

    public void ShiftUp()
    {
        if (currentGear < gearPull.Length - 1 && SpeedKmh > 2f)
            currentGear++;
    }

    public void ShiftDown()
    {
        if (currentGear > 0 && SpeedKmh < gearSpeedLimitKmh[currentGear - 1] * 1.15f)
            currentGear--;
    }

    private void FixedUpdate()
    {
        UpdateEngineRpm();
        if (clutchKickTimer > 0f) clutchKickTimer = Mathf.Max(0f, clutchKickTimer - Time.fixedDeltaTime);
        ApplyDrive();
        ApplySteering();
        ApplyWheelieAssist();
        ApplyUprightAssist();
    }

    private void UpdateEngineRpm()
    {
        float speedRatio = Mathf.Clamp01(SpeedKmh / Mathf.Max(1f, gearSpeedLimitKmh[currentGear]));
        float throttleTarget = Mathf.Lerp(idleRpm, maxRpm * 0.92f, Mathf.Clamp01(throttle));
        float loadTarget = Mathf.Lerp(idleRpm, throttleTarget, clutchHeld ? 1f : Mathf.Max(0.18f, speedRatio));
        float rate = loadTarget > engineRpm ? rpmRiseSpeed : rpmFallSpeed;
        engineRpm = Mathf.MoveTowards(engineRpm, loadTarget, rate * Time.fixedDeltaTime);
        engineRpm = Mathf.Clamp(engineRpm, idleRpm, maxRpm);
    }

    private void ApplyDrive()
    {
        float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
        float gearLimit = gearSpeedLimitKmh[Mathf.Clamp(currentGear, 0, gearSpeedLimitKmh.Length - 1)] / 3.6f;
        float speedLimit = Mathf.Min(maxSpeedKmh / 3.6f, gearLimit);

        if (!clutchHeld && throttle > 0f && forwardSpeed < speedLimit)
        {
            float pull = gearPull[Mathf.Clamp(currentGear, 0, gearPull.Length - 1)];
            body.AddForce(transform.forward * (throttle * acceleration * pull), ForceMode.Acceleration);
        }
        else if (throttle < 0f && forwardSpeed > -4f)
        {
            body.AddForce(transform.forward * (throttle * reverseAcceleration), ForceMode.Acceleration);
        }

        if (braking && body.velocity.sqrMagnitude > 0.15f)
            body.AddForce(-body.velocity.normalized * brakeStrength, ForceMode.Acceleration);
    }

    private void ApplySteering()
    {
        float speedFactor = Mathf.Clamp01(body.velocity.magnitude / 3f);
        float yaw = steering * steeringStrength * speedFactor * Time.fixedDeltaTime;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));

        float lean = wheelieActive ? leanAngle * 0.35f : leanAngle;
        Vector3 localAngular = transform.InverseTransformDirection(body.angularVelocity);
        body.AddRelativeTorque(Vector3.forward * (-steering * lean * speedFactor - localAngular.z * 1.4f),
            ForceMode.Acceleration);
    }

    private void ApplyWheelieAssist()
    {
        float pitch = Mathf.DeltaAngle(0f, transform.eulerAngles.x);
        float pitchRate = transform.InverseTransformDirection(body.angularVelocity).x;
        float targetPitch = -targetWheelieAngle;

        // Lower gears provide stronger rear-wheel pull and a lighter-feeling front end.
        float gearFactor = lowGearLiftBonus * (gearPull[Mathf.Clamp(currentGear, 0, gearPull.Length - 1)] / gearPull[0]);
        gearFactor = Mathf.Clamp(gearFactor, 0.65f, 1.45f);
        wheelieActive = wheelieHeld && SpeedKmh >= minimumWheelieSpeedKmh && !braking && throttle > 0f;

        if (wheelieActive)
        {
            float error = Mathf.Clamp(targetPitch - pitch, -maxWheelieAngle, maxWheelieAngle);
            float clutchAssist = clutchKickTimer > 0f ? clutchLaunchTorque * (clutchKickTimer / Mathf.Max(0.01f, clutchLaunchDuration)) : 0f;
            float torque = (error * wheelieTorqueGain * gearFactor) - pitchRate * wheelieDamping - clutchAssist;
            body.AddRelativeTorque(Vector3.right * torque, ForceMode.Acceleration);

            if (pitch < -maxWheelieAngle)
                body.AddRelativeTorque(Vector3.right * frontDownTorque, ForceMode.Acceleration);
        }
        else
        {
            float recovery = Mathf.Clamp(-pitch * balanceAssist - pitchRate * wheelieDamping,
                -frontDownTorque * 3f, frontDownTorque * 3f);
            body.AddRelativeTorque(Vector3.right * recovery, ForceMode.Acceleration);
        }
    }

    private void ApplyUprightAssist()
    {
        Vector3 correctionAxis = Vector3.Cross(transform.up, Vector3.up);
        body.AddTorque(correctionAxis * balanceAssist, ForceMode.Acceleration);
    }
}
