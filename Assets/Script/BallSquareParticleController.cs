using UnityEngine;

public class BallSquareParticleController : MonoBehaviour
{
    [Header("References")]
    public ParticleSystem particles;
    public Rigidbody rb;

    [Header("Emission")]
    public float minSpeed = 0.5f;
    public float maxSpeed = 10f;
    public float maxEmission = 35f;

    private ParticleSystem.EmissionModule emission;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        emission = particles.emission;

        // Keep the particles where they are born. Because the emitter moves
        // with the ball, world-space particles stay behind along its path and
        // draw a trail instead of being dragged behind the ball.
        var main = particles.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSpeed = 0f;

        // These two modules were making the particles move with the ball.
        var velocityModule = particles.velocityOverLifetime;
        velocityModule.enabled = false;

        var inherit = particles.inheritVelocity;
        inherit.enabled = false;
    }

    private void Update()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0;

        float speed = velocity.magnitude;

        if (speed > minSpeed)
        {
            float intensity = Mathf.InverseLerp(
                minSpeed, maxSpeed, speed
            );

            emission.rateOverTime = intensity * maxEmission;
        }
        else
        {
            emission.rateOverTime = 0;
        }
    }
}