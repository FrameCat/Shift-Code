using UnityEngine;

public class BallTrailController : MonoBehaviour
{
    [Header("References")]
    public ParticleSystem trailParticles;
    public Rigidbody rb;

    [Header("Emission")]
    public float minSpeed = 0.5f;
    public float maxSpeed = 10f;
    public float minEmission = 5f;
    public float maxEmission = 45f;

    private ParticleSystem.EmissionModule emission;

    private void Awake()
    {
        emission = trailParticles.emission;

        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;

        float intensity = Mathf.InverseLerp(
            minSpeed,
            maxSpeed,
            speed
        );

        float rate = Mathf.Lerp(
            minEmission,
            maxEmission,
            intensity
        );

        emission.rateOverTime = speed < minSpeed ? 0f : rate;
    }
}