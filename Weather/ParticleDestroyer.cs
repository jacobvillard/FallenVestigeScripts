using UnityEngine;

/// <summary>
/// Destroys particles that are inside a building
/// </summary>
public class ParticleDestroyer : MonoBehaviour
{
    private ParticleSystem _particleSystem;
    [SerializeField] private LayerMask indoors; 
    [SerializeField][Range(0.1f, 1f)] private float checkRadius = 0.1f;
    
    private Collider[] _colliders = new Collider[10];

    /// <summary>
    /// Grabs the particle system component
    /// </summary>
    private void Start()
    {
        _particleSystem = GetComponent<ParticleSystem>();
    }

    /// <summary>
    /// Destroys particles that are inside a building
    /// </summary>
    private void Update()
    {
        var particles = new ParticleSystem.Particle[_particleSystem.particleCount];
        var numParticlesAlive = _particleSystem.GetParticles(particles);

        for (var i = 0; i < numParticlesAlive; i++)
        {
            // Calculate world position of each particle
            var particleWorldPosition = particles[i].position + _particleSystem.transform.position;

            // Check if any collider in the building layer is overlapping with the particle position
            var numColliders = Physics.OverlapSphereNonAlloc(particleWorldPosition, checkRadius, _colliders, indoors);

            // If at least one collider was found, destroy the particle
            if (numColliders > 0)
            {
                particles[i].remainingLifetime = 0;
            }
        }
        
        // Apply the modified particle data back to the particle system
        _particleSystem.SetParticles(particles, numParticlesAlive);
    }
}