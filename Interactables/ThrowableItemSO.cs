using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace Interactables
{
    /// <summary>
    /// This class is used to create a throwable item that can be thrown by the player.
    /// </summary>
    [CreateAssetMenu(fileName = "ThrowableItem", menuName = "ScriptableObjects/ThrowableItem", order = 1)]
    public class ThrowableItemSO : ScriptableObject
    {
        /// <summary>
        /// Name of the item
        /// </summary>
        public new string name; 
        
        /// <summary>
        /// Prefab of the item
        /// </summary>
        public GameObject prefab;
        
        /// <summary>
        /// If the item can be cooked
        /// </summary>
        public bool canCook;
        
        /// <summary>
        /// Lifetime of the item in seconds
        /// </summary>
        public float lifetime;
        
        /// <summary>
        /// Explosion damage of the item
        /// </summary>
        public float explosionDamage = 200; 
        
        /// <summary>
        /// Explosion radius of the item
        /// </summary>
        public float explosionRadius = 10; 
        
        /// <summary>
        /// Target layers to apply damage to
        /// </summary>
        public LayerMask targetLayers;
        
        /// <summary>
        /// Layers to ignore when applying damage
        /// </summary>
        public LayerMask layersToIgnore; 

        /// <summary>
        /// On enable, set the target layers and layers to ignore
        /// </summary>
        private void OnEnable()
        {
            targetLayers = LayerMask.GetMask("Player", "Enemy", "Barrel"); 
            layersToIgnore =LayerMask.GetMask("Ignore Raycast", "Bullet", "Takedown Area");
        }
    }
}