using Inventory;
using Managers.SingletonManagers;
using UnityEngine;

namespace Interactables
{
    /// <summary>
    /// Handles the placement of items in the world
    /// </summary>
    public class PlaceableItem : MonoBehaviour
    { 
        private Item _placeableItemType; //The item data for the placeable item
        [SerializeField] private GameObject prefab; //The prefab to spawn
        [SerializeField] private float placementDistance = 20f; //The distance to place the item
        [SerializeField] private GameObject spawnMarker; //The spawn marker to show where the item will be placed
        [SerializeField] private float lifetime = 20f; //The lifetime of the item
   
        //Vector3 to store the last spawn position
        private Vector3 _lastSpawnPosition;

        /// <summary>
        /// Grabs the item data from the item component and instantiates the spawn marker
        /// </summary>
        private void Start()
        {
            //Get the item data from the item component
            _placeableItemType = GetComponent<ItemComponent>().ItemData;
            
            //Check if the spawn marker is not null
            if (spawnMarker != null)
            {
                spawnMarker = Instantiate(spawnMarker);
                spawnMarker.SetActive(false); 
            }
        }

        /// <summary>
        /// Checks if the player is in the inventory wheel, if not, it checks for input to place the item
        /// </summary>
        private void Update()
        {
            //Check if the player is in the inventory wheel return
            if (GameManager.Instance.inInventoryWheel)
            {
                return;
            }
        
            //If the player is not in the inventory wheel, check for input to place the item
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                //Spawn the item
                InstantiatePlaceable();
            }
            else
            {
                UpdateSpawnPosition();
            }
        }
        
        /// <summary>
        /// Instantiates the placeable item at the spawn position
        /// </summary>
        private void InstantiatePlaceable()
        {
            //Ray to check if the player is looking at a valid position to place the item
            var ray = new Ray(transform.position, transform.forward);
            
            if (Physics.Raycast(ray, out var hit, placementDistance))
            {
                //Spawn position is the position of the hit point
                var spawnPosition = new Vector3(
                    transform.position.x + transform.forward.x * 6f,  
                    transform.position.y  -0.5f,   
                    transform.position.z + transform.forward.z * 6f   
                );

                //Flat rotation to ensure the item is placed flat on the ground
                var flatRotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);

                //Create the item at the spawn position
                var placedItem = Instantiate(prefab, spawnPosition, flatRotation);
                Destroy(placedItem, lifetime);//Destroy the item after a certain amount of time
                
                InventoryManager.Instance.HolsterItem(true); //Holster the item in the inventory
                InventoryManager.Instance.RemoveItem(_placeableItemType, 1, -1); //Remove the item from the inventory
                spawnMarker.SetActive(false); //Set the spawn marker to inactive
            }
        }
        
        /// <summary>
        /// Updates the spawn position of the item based on the player's position and rotation
        /// </summary>
        private void UpdateSpawnPosition()
        {
            //Ray to check if the player is looking at a valid position to place the item
            var ray = new Ray(transform.position, transform.forward);
            
            if (Physics.Raycast(ray, out var hit, placementDistance))
            {
                //Spawn position is the position of the hit point
                var spawnPosition = new Vector3(
                    transform.position.x + transform.forward.x * 6f,  
                    transform.position.y  -0.5f, 
                    transform.position.z + transform.forward.z * 6f   
                );
            
                //Flat rotation to ensure the item is placed flat on the ground
                var flatRotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);

                //Check if the spawn position is not the same as the last spawn position
                if (spawnPosition != _lastSpawnPosition)
                {
                    //Set the spawn marker to the spawn position
                    _lastSpawnPosition = spawnPosition;
                    
                    if (spawnMarker != null)
                    {
                        //Set the spawn marker to the spawn position and rotation
                        spawnMarker.transform.position = spawnPosition;
                        spawnMarker.transform.rotation = flatRotation;

                        //Set the spawn marker to active
                        spawnMarker.SetActive(true); 
                    }
                }
            }
            else
            {
                if (spawnMarker != null)
                {
                    spawnMarker.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Deactivates the spawn marker when the script is disabled
        /// </summary>
        private void OnDisable()
        {
            spawnMarker.SetActive(false);
        }
    }
}
