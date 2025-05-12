using UnityEngine;

/// <summary>
/// Handles the molotov logic
/// </summary>
public class Molotov : BaseExplosion
{
   // TODO: [RenameVariables]
   [SerializeField] private float explosionDamage;
   [SerializeField] private float explosionRadius;
   [SerializeField] private GameObject explosionParent;
   
   private readonly KeyCode _useKey = KeyCode.Mouse0;
   private float _explosionDamage = 30;
   private float _explosionRadius = 10;
   
   [SerializeField] private LayerMask layersToIgnore;
   [SerializeField] private LayerMask targetLayers;
   [SerializeField] private GameObject MolotovFireAreaPrefab;
   [SerializeField] private GameObject molotovObject;

   /// <summary>
   /// The explosion damage of the molotov
   /// </summary>
   public float ExplosionDamage
   {
      get => explosionDamage;
      set => explosionDamage = value;
   }

   /// <summary>
   /// The explosion radius of the molotov
   /// </summary>
   public float ExplosionRadius
   {
      get => explosionRadius;
      set => explosionRadius = value;
   }

   /// <summary>
   /// The target layers of the molotov
   /// </summary>
   public LayerMask TargetLayers
   {
      get => targetLayers;
      set => targetLayers = value;
   }

   /// <summary>
   /// The layers to ignore when exploding
   /// </summary>
   public LayerMask LayersToIgnore
   {
      get => layersToIgnore;
      set => layersToIgnore = value;
   }

   private Rigidbody _rb;
   private MeshRenderer _meshRenderer;
   private float _throwForce = 20f;

   /// <summary>
   /// Grabs the impulse source, rigidbody, and the mesh renderer
   /// Then applies a force to the rigidbody
   /// </summary>
   private void Start()
   {
      GrabCinemachineImpulseSource();


      _rb = GetComponent<Rigidbody>();
      _meshRenderer = GetComponent<MeshRenderer>();

      // Apply force to the rigidbody
      if (_rb != null)
      {
         var ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2.03f, Screen.height / 2f));
         var direction = ray.direction.normalized;

         var combinedForce = direction * _throwForce + Vector3.up * 5f;
         _rb.AddForce(combinedForce, ForceMode.Impulse);
      }
   }

   /// <summary>
   /// On collision, explode the molotov
   /// </summary>
   /// <param name="other">The collider that is collided with</param>
   private void OnCollisionEnter(Collision other)
   {
      Debug.Log($"{name} collided with {other.gameObject.name}", gameObject);
      explosionParent.SetActive(true);
      
      // Explore
      Explode(explosionRadius, explosionDamage, targetLayers, layersToIgnore);

      // Disable the renderer and the object
      _meshRenderer.enabled = false;
      molotovObject.SetActive(false);
      
      // Freeze the rigidbody
      _rb.constraints = RigidbodyConstraints.FreezeAll;
      transform.rotation = Quaternion.Euler(0, 0, 0);
      
      // Instantiate the fire area
      var instantiatedArea = Instantiate(MolotovFireAreaPrefab, transform.position, Quaternion.identity);
      Destroy(instantiatedArea, 7f);
      Destroy(gameObject, 7f);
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
