using System;
using System.Collections.Generic;
using SaveSystem.NewSaveScripts;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace Inventory {
    /// <summary>
    /// This class is responsible for spawning items in the world [Obsolete]
    /// </summary>
    [RequireComponent(typeof(ItemSpawnerSaveComponent))]
    public class ItemSpawner : MonoBehaviour
    {
        /// <summary>
        /// Class for spawnable items
        /// </summary>
        [System.Serializable]
        public class SpawnableItems 
        {
            /// <summary>
            /// The item prefab to spawn
            /// </summary>
            public GameObject ItemPrefab;
            
            
            /// <summary>
            /// The position to spawn the item
            /// </summary>
            public Vector3 SpawnPositionOffset;
            
            /// <summary>
            /// Rotation to spawn the item
            /// </summary>
            public Quaternion SpawnRotation;
            
            /// <summary>
            /// The chance for an item to spawn(The higher the number the higher the chance)
            /// </summary>
            [Range(0f, 100f)] 
            public float SpawnChance;
            
        }
        
        /// <summary>
        /// The items to spawn, placing an item higher in the list will increase its spawn chance
        /// </summary>
        [SerializeField] private List<SpawnableItems> itemsToSpawn = new ();
        [SerializeField] private bool oneTimeUsage; // If the item can only be used once
        [SerializeField] private bool spawnOnSceneChange; // If the item should spawn on scene change
        [SerializeField] private bool spawnOnStart; // If the item should spawn on start
        public bool spawnOnInteraction; // Flag to check if the item should spawn on interaction
        [SerializeField] public int timeToRespawn; // The time to respawn the item
        public bool canUse; // Flag to check if the item can be used

        private GameObject _newItem; // The new item that is spawned
        public List<GameObject>  _newItems = new (); // The list of new items that are spawned
        public List<SpawnableItems> CurrentSpawnedItem = new (); // The list of current spawned items
        



        /// <summary>
        /// Awake is called when the script instance is being loaded
        /// </summary>
        void Awake()
        {
            canUse = true; //Set the canUse flag to true
            
            //If the item should spawn on start, spawn the item
            if (spawnOnStart)
            {
                SpawnItem();
            }

       
        }

        /// <summary>
        /// Spawns items based on their  probability
        /// </summary>
        [Button]
        public void SpawnItem() {
            if(!canUse) {
                return;
            }
            
            //If the item is spawn on interaction
            if (spawnOnInteraction) {
                canUse = false; //Set the canUse flag to false
                Invoke(nameof(ReenableSpawners), timeToRespawn); // Call the ReenableSpawners method after the time to respawn
                
                //Destroy the loot interaction component
                var _lootInteraction = gameObject.GetComponent<LootInteraction>();
                Destroy(_lootInteraction);
                
            }
            
            // Loop through the items to spawn, the higher the item in the list the higher the chance
            foreach (var item in itemsToSpawn)
            {
                    
                // Loop through the items and spawn them based on their spawn chance, the higher the number the higher the chance
                if (Random.Range(0, 101) <= item.SpawnChance) 
                {
                    _newItem = Instantiate(item.ItemPrefab, transform.position+item.SpawnPositionOffset, item.SpawnRotation); // Instantiate the item prefab
                    _newItem.transform.SetParent(null); // Set the parent to null
                    
                    //Destroy the dropped item save component if it exists
                    var  droppedItemSaveComponent = _newItem.GetComponent<DroppedItemSaveComponent>(); 
                    if (droppedItemSaveComponent != null) { 
                        Destroy(droppedItemSaveComponent);
                    }

                    //Add the spawned item component to the itemspawner and spawned list
                    var spawnedItem = _newItem.AddComponent<SpawnedItem>();
                    spawnedItem.itemSpawner = this;
                    _newItems.Add(_newItem);
                    CurrentSpawnedItem.Add(item);
                }
            }
            
        }

        /// <summary>
        /// Spawns a specific item
        /// </summary>
        /// <param name="item"></param>
        public void SpawnSpecificItem(SpawnableItems item) 
        {
            //Instantiate the item prefab
            _newItem = Instantiate(item.ItemPrefab, transform.position+item.SpawnPositionOffset, item.SpawnRotation);
            _newItem.transform.SetParent(null);
            
            //Destroy the dropped item save component if it exists
            var  droppedItemSaveComponent = _newItem.GetComponent<DroppedItemSaveComponent>();
            if (droppedItemSaveComponent != null) {
                Destroy(droppedItemSaveComponent);
            }

            //Add the spawned item component to the itemspawner and spawned list
            var spawnedItem = _newItem.AddComponent<SpawnedItem>();
            spawnedItem.itemSpawner = this;
            _newItems.Add(_newItem);
            CurrentSpawnedItem.Add(item) ;
        } 
        
        /// <summary>
        /// Clears all items from the spawner
        /// </summary>
        [Button]
        public void ClearItems()
        {
            CurrentSpawnedItem.Clear();
            _newItems.Clear();
        }
        
        /// <summary>
        /// Respawns the item
        /// </summary>
        private void RespawnItem(float time) {
            if (oneTimeUsage)
            {
                Debug.Log("Respawn prevented due to oneTimeUsage being enabled.");
                return;
            }

            if (time <= 0)
            {
                Debug.LogWarning("Respawn time is invalid. Setting default respawn time to 5 seconds.");
                time = 5f; 
            }

            Debug.Log($"Respawning item in {time} seconds.");
            Invoke(nameof(SpawnItem), time);
        }

        /// <summary>
        /// Handles the item being picked up
        /// </summary>  
        /// <exception cref="NotImplementedException"></exception>
        public void ItemPickedUp(GameObject itemGO) {
            
            for (int i = 0; i < _newItems.Count; i++) {
                if (_newItems[i] == itemGO) {
                    _newItems.RemoveAt(i);
                    CurrentSpawnedItem.RemoveAt(i);
                    break;
                }
            }
           
            
            //ClearItems();
            
            //Call another item spawn
            if (spawnOnInteraction) {
                //canUse = false;
                //Invoke(nameof(ReenableSpawners), timeToRespawn);
            }
            else {
                RespawnItem(timeToRespawn);
            }
 
                
            
        }

        /// <summary>
        /// Reenables the spawners
        /// </summary>
        public void ReenableSpawners() {
            canUse = true;
            gameObject.AddComponent<LootInteraction>();
        }
        
        /// <summary>
        /// Subscribes to the scene loaded event
        /// </summary>
        private void OnEnable() {
            SceneManager.sceneLoaded += OnSceneChange;
        }
        
        /// <summary>
        /// Unsubscribes from the scene loaded event
        /// </summary>
        private void OnDisable() {
            SceneManager.sceneLoaded -= OnSceneChange;
        }

        private void OnSceneChange(Scene arg0, LoadSceneMode arg1) {
            if (spawnOnSceneChange) {
                SpawnItem();
            }
        }

    
        
    }
    
    

    
}
