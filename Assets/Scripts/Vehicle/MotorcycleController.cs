using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MotorcycleController : MonoBehaviour
{
    [Header("Drive")]
    [SerializeField] private float acceleration = 18f;
    [SerializeField] private float reverseAcceleration = 6f;
    [SerializeField] private float maxSpeedKmh = 115f;
    [SerializeField] private float brakeStrength = 28f;

    [Header("Steering")]
    [SerializeField] private float steeringStrength = 85f;
    [SerializeField] private float leanAngle = 24f;

    [Header("Wheelie arcade handling")]
    [SerializeField] private float minimumWheelieSpeedKmh = 12f;
    [SerializeField] private float targetWheelieAngle = 32f;
    [SerializeField] private float wheelieTorqueGain = 5.5f;
    [SerializeField] private float wheelieDamping = 1.8f;
    [SerializeField] private float balanceAssist = 3.5f;
    [SerializeField] private float frontDownTorque = 4f;
    [SerializeField] private float maxWheelieAngle = 48f;

    private Rigidbody body;
    private float throttle;
    private float steering;
    private bool braking;
    private bool wheelieHeld;
    private bool wheelieActive;

    public float SpeedKmh => body == null ? 0f : body.velocity.magnitude * 3.6f;
    public bool IsWheelieActive => wheelieActive;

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
    }

    // Connect these public methods to the mobile HUD.
    public void SetThrottle(float value) => throttle = Mathf.Clamp(value, -1f, 1f);
    public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
    public void SetBraking(bool value) => braking = value;
    public void SetWheelie(bool value) => wheelieHeld = value;

    private void FixedUpdate()
    {
        ApplyDrive();
        ApplySteering();
        ApplyWheelieAssist();
        ApplyUprightAssist();
    }

    private void ApplyDrive()
    {
        float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
        float speedLimit = maxSpeedKmh / 3.6f;

        if (throttle > 0f && forwardSpeed < speedLimit)
            body.AddForce(transform.forward * (throttle * acceleration), ForceMode.Acceleration);
        else if (throttle < 0f && forwardSpeed > -4f)
            body.AddForce(transform.forward * (throttle * reverseAcceleration), ForceMode.Acceleration);

        if (braking && body.velocity.sqrMagnitude > 0.15f)
            body.AddForce(-body.velocity.normalized * brakeStrength, ForceMode.Acceleration);
    }

    private void ApplySteering()
    {
        float speedFactor = Mathf.Clamp01(body.velocity.magnitude / 3f);
        float yaw = steering * steeringStrength * speedFactor * Time.fixedDeltaTime;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));

        // Arcade lean is intentionally subtle while the bike is doing a wheelie.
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

        wheelieActive = wheelieHeld && SpeedKmh >= minimumWheelieSpeedKmh && !braking;

        if (wheelieActive)
        {
            float error = Mathf.Clamp(targetPitch - pitch, -maxWheelieAngle, maxWheelieAngle);
            float torque = error * wheelieTorqueGain - pitchRate * wheelieDamping;
            body.AddRelativeTorque(Vector3.right * torque, ForceMode.Acceleration);

            if (pitch < -maxWheelieAngle)
                body.AddRelativeTorque(Vector3.right * frontDownTorque, ForceMode.Acceleration);
        }
        else
        {
            // Smoothly bring the front down after the player releases the wheelie button.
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
