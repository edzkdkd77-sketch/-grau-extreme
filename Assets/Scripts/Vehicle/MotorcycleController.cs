using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MotorcycleController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float acceleration = 18f;
    [SerializeField] private float reverseAcceleration = 7f;
    [SerializeField] private float maxSpeed = 32f;
    [SerializeField] private float brakeStrength = 24f;
    [SerializeField] private float steeringStrength = 75f;

    [Header("Wheelie and balance")]
    [SerializeField] private float wheelieTorque = 22f;
    [SerializeField] private float leanAngle = 22f;
    [SerializeField] private float balanceAssist = 5f;

    private Rigidbody body;
    private float throttle;
    private float steering;
    private bool braking;
    private bool wheelie;

    public float SpeedKmh => body == null ? 0f : body.velocity.magnitude * 3.6f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 180f;
        body.drag = 0.08f;
        body.angularDrag = 2.2f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        body.constraints = RigidbodyConstraints.FreezeRotationZ;
    }

    // These methods can be connected to mobile UI buttons.
    public void SetThrottle(float value) => throttle = Mathf.Clamp(value, -1f, 1f);
    public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
    public void SetBraking(bool value) => braking = value;
    public void SetWheelie(bool value) => wheelie = value;

    private void FixedUpdate()
    {
        ApplyDrive();
        ApplySteering();
        ApplyWheelie();
        ApplyBalanceAssist();
    }

    private void ApplyDrive()
    {
        float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);

        if (throttle > 0f && forwardSpeed < maxSpeed)
            body.AddForce(transform.forward * (throttle * acceleration), ForceMode.Acceleration);
        else if (throttle < 0f && forwardSpeed > -5f)
            body.AddForce(transform.forward * (throttle * reverseAcceleration), ForceMode.Acceleration);

        if (braking && body.velocity.sqrMagnitude > 0.2f)
            body.AddForce(-body.velocity.normalized * brakeStrength, ForceMode.Acceleration);
    }

    private void ApplySteering()
    {
        float speedFactor = Mathf.Clamp01(body.velocity.magnitude / 4f);
        float yaw = steering * steeringStrength * speedFactor * Time.fixedDeltaTime;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));

        float targetLean = -steering * leanAngle * speedFactor;
        Quaternion leanRotation = Quaternion.Euler(0f, transform.eulerAngles.y, targetLean);
        body.MoveRotation(Quaternion.Slerp(body.rotation, leanRotation, 0.025f));
    }

    private void ApplyWheelie()
    {
        if (wheelie && body.velocity.magnitude > 2f)
            body.AddRelativeTorque(Vector3.right * -wheelieTorque, ForceMode.Acceleration);
    }

    private void ApplyBalanceAssist()
    {
        Vector3 localUp = transform.InverseTransformDirection(Vector3.up);
        body.AddTorque(Vector3.Cross(transform.up, Vector3.up) * balanceAssist, ForceMode.Acceleration);
    }
}
