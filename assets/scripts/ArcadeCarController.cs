using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ArcadeCarController : MonoBehaviour
{
    [Header("Performa Mesin")]
    public float maxSpeed = 240f; // KM/H
    public float acceleration = 28f;
    public float brakeForce = 35f;
    public float turnSpeed = 85f;
    public float driftFactor = 0.92f;

    [Header("Nitro (NOS)")]
    public float maxNitro = 100f;
    public float currentNitro = 100f;
    public float nitroBoostMultiplier = 1.65f;
    public float nitroDrainRate = 25f;
    public float nitroRegenRate = 8f; // terisi saat drift

    [Header("Efek Visual")]
    public ParticleSystem nitroFlame;
    public TrailRenderer[] tireTrails;

    [HideInInspector] public float throttleInput;
    [HideInInspector] public float steerInput;
    [HideInInspector] public bool isDrifting;
    [HideInInspector] public bool isUsingNitro;

    private Rigidbody rb;
    public float CurrentSpeedKmh => rb.linearVelocity.magnitude * 3.6f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.6f, 0); // agar stabil saat belok tajam
    }

    void FixedUpdate()
    {
        HandleMovement();
        HandleSteering();
        HandleNitro();
    }

    private void HandleMovement()
    {
        float speedKmh = CurrentSpeedKmh;
        float boost = (isUsingNitro && currentNitro > 0f) ? nitroBoostMultiplier : 1f;

        if (throttleInput > 0f && speedKmh < maxSpeed * boost)
        {
            rb.AddForce(transform.forward * throttleInput * acceleration * boost, ForceMode.Acceleration);
        }
        else if (throttleInput < 0f)
        {
            rb.AddForce(transform.forward * throttleInput * brakeForce, ForceMode.Acceleration);
        }

        // Redam kecepatan samping (drift vs grip normal)
        Vector3 localVel = transform.InverseTransformDirection(rb.linearVelocity);
        localVel.x *= isDrifting ? driftFactor : 0.78f;
        rb.linearVelocity = transform.TransformDirection(localVel);

        // Efek bekas ban saat drift
        if (tireTrails != null)
        {
            foreach (var trail in tireTrails)
                trail.emitting = isDrifting && speedKmh > 30f;
        }
    }

    private void HandleSteering()
    {
        if (CurrentSpeedKmh < 5f) return;
        float steerBoost = isDrifting ? 1.35f : 1f;
        float direction = Vector3.Dot(rb.linearVelocity, transform.forward) >= 0 ? 1f : -1f;
        float turn = steerInput * turnSpeed * steerBoost * direction * Time.fixedDeltaTime;
        transform.Rotate(0, turn, 0);
    }

    private void HandleNitro()
    {
        if (isUsingNitro && currentNitro > 0f && throttleInput > 0f)
        {
            currentNitro = Mathf.Max(0f, currentNitro - nitroDrainRate * Time.fixedDeltaTime);
            if (nitroFlame && !nitroFlame.isPlaying) nitroFlame.Play();
        }
        else
        {
            if (nitroFlame && nitroFlame.isPlaying) nitroFlame.Stop();
            if (isDrifting && CurrentSpeedKmh > 40f)
            {
                currentNitro = Mathf.Min(maxNitro, currentNitro + nitroRegenRate * Time.fixedDeltaTime);
            }
        }
    }

    // Fungsi untuk dihubungkan ke UI Button Touch Android
    public void SetThrottle(float value) => throttleInput = value;
    public void SetSteer(float value) => steerInput = value;
    public void SetDrift(bool active) => isDrifting = active;
    public void SetNitro(bool active) => isUsingNitro = active;
}
