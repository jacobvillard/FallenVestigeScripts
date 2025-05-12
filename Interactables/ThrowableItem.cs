using System;
using System.Collections;
using System.Collections.Generic;
using Inventory;
using Managers.SingletonManagers;
using UnityEngine;

namespace Interactables
{
    /// <summary>
    /// This class handles the throwable items in the game. It allows the player to throw items such as grenades and molotovs.
    /// </summary>
    public class ThrowableItem : BaseExplosion
    {
        private Item _thowableItemType; // The type of throwable item
        [SerializeField] private ThrowableItemSO throwableItemSO; // The scriptable object that contains the data for the throwable item
        [SerializeField] private GameObject prefab; // The prefab for the throwable item
        private bool _cooking; // Flag to check if the item is being cooked
        private float _explosionDamage; // The damage of the explosion
        private float _explosionRadius; // The radius of the explosion
        private LayerMask _targetLayers; // The layers that the explosion will affect
        private LayerMask _layersToIgnore; // The layers that the explosion will ignore
        private AnimController _animController; // The animation controller for the throwable item
        
        
        [SerializeField] private bool canCook; // Flag to check if the item can be cooked
        private float _lifetime = 3f; // The lifetime of the item before it explodes

        private void Start()
        {
            GrabCinemachineImpulseSource(); // Grab the impulse source from cinemachine
            _thowableItemType = GetComponent<ItemComponent>().ItemData; // Get the item type
            _animController = GetComponent<AnimController>(); // Get the animation controller
            
            _explosionDamage = throwableItemSO.explosionDamage; // The damage of the explosion
            _explosionRadius = throwableItemSO.explosionRadius; // The radius of the explosion
            _targetLayers = throwableItemSO.targetLayers; // The layers that the explosion will affect
            _layersToIgnore = throwableItemSO.layersToIgnore; // The layers that the explosion will ignore
            
        }

        private void Update()
        {
            // Check if the player is in the inventory wheel and exit if they are
            if (GameManager.Instance.inInventoryWheel)
            {
                return;
            }
            
            // Check if the player player throws the item
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                InstantiateThrowable(_lifetime);
            }
            //Check for the cooking input
            else if (Input.GetKey(KeyCode.Mouse1) && canCook && !_cooking)
            {
                StartCoroutine(Cook());
            }
        }
        
        /// <summary>
        /// Cooks the item. If the item is not thrown before the lifetime expires, it will explode.
        /// </summary>
        /// <returns></returns>
        private IEnumerator Cook()
        {
            _cooking = true; // Set the cooking flag to true
            
            //While player is holding the right mouse button
            while (Input.GetKey(KeyCode.Mouse1))
            {
                // Decrease the lifetime of the item
                _lifetime -= Time.deltaTime;
                
                // Check if the lifetime is less than or equal to 0
                if (_lifetime <= 0)
                {
                    
                    Debug.Log("Should've exploded");
                    // TODO: Figure out why arg of range exception is being caused
                    Explode(_explosionRadius, _explosionDamage, _targetLayers, _layersToIgnore); //Explode the item
                    InventoryManager.Instance.HolsterItem(true); // Holster the item
                    InventoryManager.Instance.RemoveItem(_thowableItemType, 1, -1); // Remove the item from the inventory
                    yield break;
                }
                
                yield return null;
            }

            // Check if the player has released the right mouse button
            if (_lifetime > 0)
            {
                InstantiateThrowable(_lifetime);
            }
        }

        /// <summary>
        /// Instantiates the throwable item and sets its properties based on the type of item.
        /// </summary>
        /// <param name="lifetime">The lifetime left</param>
        private void InstantiateThrowable(float lifetime)
        {
            _animController.UseAnimation(); // Play the throw animation
            var spawnPosition = transform.position + transform.forward * -0.1f; //Spawn position of the item
            var instantiatedThrowable = Instantiate(prefab, spawnPosition, transform.rotation); // Instantiate the item
            
            // Set the properties of the item based on its type
            switch (throwableItemSO.name)
            {
                case "Grenade": //Explode after lifetime
                    Debug.Log("We have a grenade");
                    var grenade = instantiatedThrowable.GetComponent<Grenade>();
                    grenade.Lifetime = lifetime;
                    grenade.ExplosionDamage = _explosionDamage;
                    grenade.ExplosionRadius = _explosionRadius;
                    grenade.TargetLayers = _targetLayers;
                    grenade.LayersToIgnore = _layersToIgnore;
                    break;
                case "Molotov": //No special behaviour
                    Debug.Log("We have a molotov");
                    break;
                case "Nail bomb":
                    Debug.Log("We have a grenade");
                    var NailBomb = instantiatedThrowable.GetComponent<Grenade>();
                    NailBomb.Lifetime = lifetime;
                    NailBomb.ExplosionDamage = _explosionDamage;
                    NailBomb.ExplosionRadius = _explosionRadius;
                    NailBomb.TargetLayers = _targetLayers;
                    NailBomb.LayersToIgnore = _layersToIgnore;
                    break;
                    Debug.Log("We have a nail bomb");
                    break;
                default:
                    Debug.LogError("Throwable Item not found");
                    break;
            }
            
            // TODO: Figure out why arg of range exception is being caused
            InventoryManager.Instance.HolsterItem(true); // Holster the item
            InventoryManager.Instance.RemoveItem(_thowableItemType, 1, InventoryManager.Instance.currentItemIndex); // Remove the item from the inventory
        }
    }
}