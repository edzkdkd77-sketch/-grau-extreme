using UnityEngine;

/// <summary>
/// Audio layer for an individual motorcycle. Assign properly licensed clips in the Inspector
/// when the motorcycle is represented by a prefab. The prototype remains silent until clips
/// are assigned; it never substitutes an unrelated generic engine recording.
/// </summary>
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(MotorcycleController))]
public class MotorcycleAudioController : MonoBehaviour
{
    [Header("Licensed audio clips")]
    [SerializeField] private AudioClip engineLoop;
    [SerializeField] private AudioClip engineStart;
    [SerializeField] private AudioClip gearShift;
    [SerializeField] private AudioClip throttleRelease;

    [Header("Engine sound tuning")]
    [SerializeField] private float idlePitch = 0.78f;
    [SerializeField] private float highRpmPitch = 1.55f;
    [SerializeField] private float idleVolume = 0.35f;
    [SerializeField] private float throttleVolume = 0.8f;
    [SerializeField] private float pitchSmoothing = 7f;
    [SerializeField] private float volumeSmoothing = 5f;

    private AudioSource engineSource;
    private MotorcycleController motorcycle;
    private int previousGear;
    private float previousThrottle;
    private bool started;

    private void Awake()
    {
        motorcycle = GetComponent<MotorcycleController>();
        engineSource = GetComponent<AudioSource>();
        engineSource.playOnAwake = false;
        engineSource.loop = true;
        engineSource.spatialBlend = 0f;
        engineSource.dopplerLevel = 0f;
        engineSource.clip = engineLoop;
        previousGear = motorcycle.CurrentGear;
    }

    private void Start()
    {
        if (engineStart != null)
            engineSource.PlayOneShot(engineStart);

        if (engineLoop != null)
        {
            engineSource.clip = engineLoop;
            engineSource.loop = true;
            engineSource.Play();
        }

        started = true;
    }

    private void Update()
    {
        if (motorcycle == null) return;

        float rpm01 = Mathf.Clamp01(motorcycle.EngineRpm /
            Mathf.Max(1f, motorcycle.MaximumEngineRpm));
        float targetPitch = Mathf.Lerp(idlePitch, highRpmPitch, rpm01);
        float targetVolume = Mathf.Lerp(idleVolume, throttleVolume,
            Mathf.Clamp01(Mathf.Abs(motorcycle.ThrottleInput)));

        if (engineSource != null && engineSource.isPlaying && engineLoop != null)
        {
            engineSource.pitch = Mathf.Lerp(engineSource.pitch, targetPitch,
                Time.deltaTime * pitchSmoothing);
            engineSource.volume = Mathf.Lerp(engineSource.volume, targetVolume,
                Time.deltaTime * volumeSmoothing);
        }

        int gear = motorcycle.CurrentGear;
        if (started && gear != previousGear && gearShift != null)
            engineSource.PlayOneShot(gearShift, 0.7f);

        if (previousThrottle > 0.25f && motorcycle.ThrottleInput < 0.05f &&
            throttleRelease != null)
            engineSource.PlayOneShot(throttleRelease, 0.65f);

        previousGear = gear;
        previousThrottle = motorcycle.ThrottleInput;
    }
}
