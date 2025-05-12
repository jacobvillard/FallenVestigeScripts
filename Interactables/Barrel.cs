using System;
using System.Collections;
using System.Net;
using Behaviours;
using Managers;
using Managers.Interfaces;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.VFX;
public delegate void UpdateBarrelState(int barrelIndex);


/// <summary>
/// Handles the logic for the barrel object, including the explosion timer, explosion radius, and the explosion itself.
/// </summary>
public class Barrel : BaseExplosion
{
    //Event for when the barrel state changes
    public event UpdateBarrelState UpdateBarrelState;
    
    [Header("Explosion Settings")]
    [SerializeField] private float barrelExplosionDamage = 100f;    // The amount of damage the barrel explosion will deal
    [SerializeField] private float barrelExplosionTimer = 2.0f;     // The time before the barrel explodes
    [SerializeField] private float barrelExplosionRadius = 5.0f;    // The radius of the barrel explosion
    [SerializeField] private LayerMask layersToIgnore;              // The layers to ignore when applying damage
    [SerializeField] private LayerMask targetLayers;                // The layers to apply damage to
    [SerializeField] private GameObject barrel;                     // The barrel object
    private bool _inExplosionCoroutine;                             // Flag to check if the explosion coroutine is running
    private bool _inEffectHandlerCoroutine;                         // Flag to check if the effect coroutine is running
    private VisualEffect[] _visualEffects;                          // Array of visual effects
    private VisualEffect _fireEffect;                               // The fire visual effect
    private VisualEffect _explosionEffect;                          // The explosion visual effect
    private Light _spotLight;                                       // The spotlight
    private Collider _barrelCollider;                               // The barrel collider
    
    [Space][Header("Lighting")]
    [SerializeField] private GameObject floorFireLight;             // The floor fire light
    [SerializeField] private GameObject explosionLight;             // The explosion light

    [SerializeField] private bool hasExploded;                      // Flag to check if the barrel has exploded
    
    /// <summary>
    /// Flag to check if the barrel has exploded
    /// </summary>
    public bool HasExploded
    {
        get => hasExploded;
        set => hasExploded = value;
    }

    private void Awake()
    {
        var health = GetComponent<Health>(); //Get the health component
        health.SetDamageBehaviour(new BarrelDamageBehaviour()); //Set the damage behaviour
        health.SetDeathBehaviour(new BarrelDeathBehaviour()); //Set the death behaviour
        health.SetRegenerationBehaviour(new DefaultRegenerationBehaviour()); //Set the regeneration behaviour
        health.SetHealBehaviour(new DefaultHealBehaviour()); //Set the heal behaviour
        health.SetImmunityFrameBehaviour(new DefaultImmunityFrameBehaviour()); //Set the immunity frame behaviour
        
        targetLayers = LayerMask.GetMask("Player", "Enemy", "Barrel"); //Set the target layers
        GrabCinemachineImpulseSource(); //Grab the impulse source from cinemachine
    }
    
    
    /// <summary>
    /// Subscribe to relevant events and assign the necessary components.
    /// </summary>
    private void Start()
    {
        BarrelDamageBehaviour.OnHealthChanged += BarrelExplosionTimer; // Subscribe to the health changed event
        BarrelDamageBehaviour.OnBarrelDeath += BarrelExplosion; // Subscribe to the barrel death event
        
        _visualEffects = GetComponentsInChildren<VisualEffect>(); // Get the visual effects
        _fireEffect = _visualEffects[0]; // The fire visual effect
        _explosionEffect = _visualEffects[1]; // The explosion visual effect
        _spotLight = GetComponentInChildren<Light>(); // Get the spotlight
        _spotLight.enabled = false; // Disable the spotlight
        _barrelCollider = GetComponent<Collider>(); // Get the barrel collider
        
        StartCoroutine(FirstTimeLoadInitialise()); // Start the first time load initialise coroutine
    }
    
    /// <summary>
    /// Coroutine to handle the first time load initialise.
    /// </summary>
    /// <returns></returns>
    private IEnumerator FirstTimeLoadInitialise()
    {
        // Yield a frame to ensure the object is fully loaded
        yield return new WaitForEndOfFrame();
        
        // Check if the barrel has exploded
        if (hasExploded)
        {
            // Disable the barrel game object
            gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Unsubscribe from events when the object is destroyed.
    /// </summary>
    private void OnDestroy()
    {
        BarrelDamageBehaviour.OnHealthChanged -= BarrelExplosionTimer; 
        BarrelDamageBehaviour.OnBarrelDeath -= BarrelExplosion;
    }
    
    /// <summary>
    /// Start the barrel explosion timer coroutine.
    /// </summary>
    private void BarrelExplosionTimer(GameObject barrelObject)
    {
        // Check if the barrel object is the same as this object and if the explosion coroutine is not already running
        if (!_inExplosionCoroutine && barrelObject == gameObject)
        {
            // Start the barrel imminent explosion coroutine
            StartCoroutine(BarrelImminentExplosion());
        }
    }
    
    /// <summary>
    /// Enables the fire effect and spotlight, then waits for the explosion timer to elapse before calling BarrelExplosion().
    /// </summary>
    /// <returns>Wait time</returns>
    private IEnumerator BarrelImminentExplosion()
    {
        _inExplosionCoroutine = true; // Set the flag to true
        _fireEffect.enabled = true; // Enable the fire effect
        _spotLight.enabled = true; // Enable the spotlight
        
        //AudioManager.Instance.PlayClipAtPoint(AudioManager.Instance.sounds[22], transform.position);
        
        // Play the hiss sound
        AudioManager.Instance.PlayClipAtPoint(AudioManager.Instance.asset.GetAudioClipByName("BarrelHiss"), transform.position);
        
        // Wait for the explosion timer to elapse
        yield return new WaitForSeconds(barrelExplosionTimer);
        
        // Call the barrel explosion method
        BarrelExplosion(gameObject);
        
        // Reset the flag
        _inExplosionCoroutine = false;
    }

    
    /// <summary>
    /// Explodes the barrel, applying damage to any players or enemies within the explosion radius.
    /// </summary>
    /// <param name="explosionRadius">Radius of explosion</param>
    /// <param name="explosionDamage">Damage from explosion</param>
    /// <param name="targetLayers">Target layers to apply damage to</param>
    /// <param name="layersToIgnore">Layers to ignore</param>
    public override void Explode(float explosionRadius, float explosionDamage, LayerMask targetLayers, LayerMask layersToIgnore)
    {  
        // Call the base explosion method
        base.Explode(explosionRadius, explosionDamage, targetLayers, layersToIgnore);
     
        // If not in the effect handler coroutine, start it
        if (!_inEffectHandlerCoroutine)
        { 
            StartCoroutine(EffectHandler());
        }
    }
    
    
    /// <summary>
    /// Handles the explosion logic, including applying damage to any players or enemies within the explosion radius.
    /// </summary>
    private void BarrelExplosion(GameObject barrelObject)
    {
        // Check if the barrel object is the same as this object else return
        if (barrelObject != gameObject)
        {
            return;
        }
        
        // Explode the barrel
        Explode(barrelExplosionRadius, barrelExplosionDamage, targetLayers, layersToIgnore);
        
    }

    /// <summary>
    /// Handles the explosion effects, including disabling the barrel mesh renderer and collider.
    /// </summary>
    /// <returns></returns>
    private IEnumerator EffectHandler()
    {
        hasExploded = true; // Set the has exploded flag to true
        _inEffectHandlerCoroutine = true; // Set the flag to true
        _fireEffect.enabled = false; // Disable the fire effect
        _spotLight.enabled = false; // Disable the spotlight
        
        //AudioManager.Instance.PlayClipAtPoint(AudioManager.Instance.sounds[23], transform.position);
        
        // Play the explosion sound
        AudioManager.Instance.PlayClipAtPoint(AudioManager.Instance.asset.GetAudioClipByName("BarrelExplosion"), transform.position);

        // Disable the renderer and collider whilst the vfx and lights are doing their thing
        barrel.SetActive(false);
        _barrelCollider.enabled = false;
        
        //Enable the explosion effect
        _explosionEffect.enabled = true;

        //If lighting is null enable the lights
        if (floorFireLight != null && explosionLight != null)
        {
            floorFireLight.SetActive(true);
            explosionLight.SetActive(true);
        }
        
        // Wait for the explosion effect to finish
        yield return new WaitForSeconds(20f);
        
        // Set the barrel to inactive
        gameObject.SetActive(false);
    }
 
    //If the game is in the editor
    #if UNITY_EDITOR
    /// <summary>
    /// Draws a wiresphere representing the explosion radius in the editor
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, barrelExplosionRadius);
    }
    
    #endif
}
