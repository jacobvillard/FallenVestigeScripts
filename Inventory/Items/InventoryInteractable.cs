using System;
using System.Collections;
using Managers;
using Managers.Interfaces;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Inventory.Items {
    
    /// <summary>
    /// The type of ammo
    /// </summary>
    public enum AmmoType
    {
        Pistol,
        Rifle,
        Shotgun
    }
    
    /// <summary>
    /// Adds a magazine to the player's inventory when interacted with
    /// </summary>
    public class InventoryInteractable : MonoBehaviour, IInteractable {
    
        [SerializeField] private float disableDuration = 80f; // Duration to disable the interaction
        [SerializeField] private AmmoType type;                // The type of item to add
        [SerializeField] private int amt = 1;                 // The amount of the item to add
        [SerializeField] private GameObject intCircle;
        [SerializeField] private bool canRespawn = false;
    
        private Collider[] _colliders;                       // The collider of the object
        private MeshRenderer[] _meshRenderers;               // The mesh renderers of the object

        public bool hasBeenPickedUp;
        public static Action ammoPickedUp;

        private void Start() {
            // Get the components
            _colliders = GetComponents<Collider>();
            _meshRenderers = GetComponentsInChildren<MeshRenderer>(true);
        }
    
    
        /// <summary>
        /// Handles the interaction with the magazine
        /// </summary>
        public void Interact() {
            switch (type) {
                // Switch statement to check the type of item
                case AmmoType.Pistol: {
                    //Add the ammo to the player's inventory
                    ResourceHolder.Instance.PistolAmmoAmount++; 
                    
                    // Check if the ammo amount is greater than the max amount
                    if(ResourceHolder.Instance.PistolAmmoAmount > ResourceHolder.Instance.MaxPistolAmmoAmount) 
                    {
                        ResourceHolder.Instance.PistolAmmoAmount  = ResourceHolder.Instance.MaxPistolAmmoAmount;
                    }

                    break;
                }
                case AmmoType.Rifle: {
                    // Add the ammo to the player's inventory
                    ResourceHolder.Instance.RifleAmmoAmount++;
                    
                    // Check if the ammo amount is greater than the max amount
                    if(ResourceHolder.Instance.RifleAmmoAmount > ResourceHolder.Instance.MaxRifleAmmoAmount) 
                    {
                        ResourceHolder.Instance.RifleAmmoAmount  = ResourceHolder.Instance.MaxRifleAmmoAmount;
                    }

                    break;
                }
                case AmmoType.Shotgun: {
                    // Add the ammo to the player's inventory
                    ResourceHolder.Instance.ShotgunAmmoAmount++;
                    
                    // Check if the ammo amount is greater than the max amount
                    if(ResourceHolder.Instance.ShotgunAmmoAmount > ResourceHolder.Instance.MaxShotgunAmmoAmount) 
                    {
                        ResourceHolder.Instance.ShotgunAmmoAmount  = ResourceHolder.Instance.MaxShotgunAmmoAmount;
                    }

                    break;
                }
            }

            ammoPickedUp?.Invoke(); // Notify any listeners that ammo has been picked up
            
            //InventoryManager.Instance.ChangeInventoryItemAmount(type,amt);

            // Play the sound
            //AudioManager.Instance.PlayClipAtPoint(AudioManager.Instance.sounds[Random.Range(13, 15)], gameObject.transform.position);

            // Play the pickup sound
            string[] pickupClips = { "Pickup01", "Pickup02", "Pickup03" };
            var randomName = pickupClips[Random.Range(0, pickupClips.Length)];
            AudioManager.Instance.PlayClipAtPoint(AudioManager.Instance.asset.GetAudioClipByName(randomName), transform.position);

            //Disable the object
            DisableMesh();
        }


        /// <summary>
        /// Disables the mesh renderers and colliders of the object
        /// </summary>
        public void DisableMesh() { 
            hasBeenPickedUp = true; // Set the picked up flag to true
            // Disable the object
            StartCoroutine(DisableGameObject());
        }
    
        /// <summary>
        /// Disables the game object for a specified duration
        /// </summary>StartCoroutine(DisableGameObject());
        /// <returns></returns>
        private IEnumerator DisableGameObject() {
            intCircle.SetActive(false); // Disable the interaction circle
            
            // Disable the mesh renderers
            foreach (var meshRenderer in _meshRenderers) {
                meshRenderer.enabled = false;
                
            }

            // Disable the colliders
            foreach (var col in _colliders) {
                col.enabled = false;
            }

            // If the object can respawn
            if (canRespawn)
            {
                // Wait for the specified duration
                yield return new WaitForSeconds(disableDuration);

                // Re-enable the mesh renderers
                foreach (var meshRenderer in _meshRenderers) {
                    meshRenderer.enabled = true;
                }
            
                // Re-enable the colliders
                foreach (var col in _colliders) {
                    col.enabled = true;
                }
                
                intCircle.SetActive(true); // Enable the interaction circle
                hasBeenPickedUp = false; // Set the picked up flag to false
            }
        }
    }
}