using System.Collections;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.VFX;

/// <summary>
/// This class handles the grenade behaviour.
/// </summary>
public class Grenade : BaseExplosion
{
   [SerializeField] private float lifetime; // Lifetime of the grenade
   [SerializeField] private float explosionDamage; //Explosion damage
   [SerializeField] private float explosionRadius; //Explosion radius
   [SerializeField] private LayerMask targetLayers; //Layers to apply damage to
   [SerializeField] private LayerMask layersToIgnore; //Layers to ignore when applying damage
   
   private VisualEffect _fireEffect; // The fire visual effect
   [SerializeField] private GameObject explosionParent; // The explosion parent object
   [SerializeField] private AudioSource audioSource; // The audio source
   [SerializeField] private AudioClip explosionSound; // The explosion sound
   [SerializeField] private VisualEffect _explosionEffect; // The explosion visual effect
   
   /// <summary>
   /// Lifetime of the grenade
   /// </summary>
   public float Lifetime
   {
      get => lifetime;
      set => lifetime = value;
   }

   /// <summary>
   /// Explosion damage
   /// </summary>
   public float ExplosionDamage
   {
      get => explosionDamage;
      set => explosionDamage = value;
   }

   /// <summary>
   /// Explosion radius
   /// </summary>
   public float ExplosionRadius
   {
      get => explosionRadius;
      set => explosionRadius = value;
   }

   /// <summary>
   /// Target layers to apply damage to
   /// </summary>
   public LayerMask TargetLayers
   {
      get => targetLayers;
      set => targetLayers = value;
   }

   /// <summary>
   /// Layers to ignore when applying damage
   /// </summary>
   public LayerMask LayersToIgnore
   {
      get => layersToIgnore;
      set => layersToIgnore = value;
   }
   
   private Rigidbody _rb;// The rigidbody component
   private MeshRenderer _meshRenderer; // The mesh renderer component
   private float _throwForce = 20f; // The force applied to the grenade when thrown

   private void Start()
   {
      // If audio source is null
      if(audioSource == null)
      {
         // Try to get the audio source from the children
         audioSource = GetComponentInChildren<AudioSource>();
      }
      
      
      GrabCinemachineImpulseSource(); // Grab the impulse source
      StartCoroutine(WaitOutLifetime()); // Start the coroutine to wait out the lifetime
      
      _rb = GetComponent<Rigidbody>(); // Grab the rigidbody component
      _meshRenderer = GetComponent<MeshRenderer>(); // Grab the mesh renderer component

      StartCoroutine(StartWait()); // Start the coroutine to wait for the
   }

   /// <summary>
   /// Starts the grenade wait time
   /// </summary>
   /// <returns></returns>
   private IEnumerator StartWait()
   {
      //yiels wait for a fixed update
      yield return new WaitForFixedUpdate();

      if (_rb != null)
      {
         var ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2.03f, Screen.height / 2f)); // Ray from the camera to the center of the screen
         var direction = ray.direction.normalized; // Normalized direction of the ray

         var combinedForce = direction * _throwForce + Vector3.up * 5f; // Combined force of the ray direction and up vector
         _rb.AddForce(combinedForce, ForceMode.Impulse); // Add the force to the rigidbody
      }
   }

   /// <summary>
   /// Starts the coroutine to wait out the lifetime of the grenade
   /// </summary>
   /// <returns></returns>
   private IEnumerator WaitOutLifetime()
   {

      // While the lifetime is greater than 0
      while (lifetime > 0)
      {
         // Decrease the lifetime by the time since the last frame
         lifetime -= Time.deltaTime;
         yield return null;
      }
      
      // If the lifetime is less than or equal to 0 explode the grenade
      if (lifetime <= 0)
      {
         explosionParent.SetActive(true); // Activate the explosion parent
         _explosionEffect.enabled = true;  // Enable the explosion effect
         audioSource.PlayOneShot(explosionSound); // Play the explosion sound
         Explode(explosionRadius, explosionDamage, targetLayers, layersToIgnore); // Explode the grenade
    
         _meshRenderer.enabled = false; // Disable the mesh renderer
         _rb.constraints = RigidbodyConstraints.FreezeAll; // Freeze the rigidbody
         transform.rotation = Quaternion.Euler(0, 0, 0); // Set the rotation to zero
         StartCoroutine(ExplosionEnd());  // Start the coroutine to end the explosion
         
         Destroy(gameObject, 2f); // Destroy the grenade after 2 seconds
      }
      else
      {
         Debug.LogError("Im missing lifetime");
      }
   }

   /// <summary>
   /// Ends the explosion effect after a delay
   /// </summary>
   /// <returns></returns>
   IEnumerator ExplosionEnd()
   {
      // Wait for 0.9 seconds
      yield return new WaitForSeconds (0.9f);
      
      // Enable the explosion effect
      _explosionEffect.enabled = true; 
   }
   
#if UNITY_EDITOR
   /// <summary>
   /// Draws a wiresphere representing the explosion radius in the editor
   /// </summary>
   private void OnDrawGizmos()
   {
      Gizmos.color = Color.red;
      Gizmos.DrawWireSphere(transform.position, explosionRadius);
   }
    
#endif
}
