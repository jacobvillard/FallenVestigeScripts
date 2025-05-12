using System.Collections;
using System.Collections.Generic;
using Managers.SingletonManagers;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Class used by the SpawnPrefabOnCollision script to store the prefab and the location it should be spawned at.
/// </summary>
[System.Serializable]
public class PrefabEntry
{
    /// <summary>
    /// Prefab to spawn
    /// </summary>
    public GameObject prefab;
    
    /// <summary>
    /// Transform to spawn the prefab at
    /// </summary>
    public Transform spawnLocation;
    
    /// <summary>
    /// Parent transform to set the prefab to
    /// </summary>
    public Transform parent;
    
    /// <summary>
    /// Rotation to spawn the prefab at
    /// </summary>
    public Vector3 rotation;
}

/// <summary>
/// Spawns enemies when the player enters the collider.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
public class SpawnPrefabOnCollision : MonoBehaviour
{
    //List of prefabs to spawn
    [FormerlySerializedAs("prefabEntries")] [SerializeField] private List<PrefabEntry> prefabEntriesToSpawn = new ();
    private Rigidbody _rb; 
    private BoxCollider _boxCollider;
    
    /// <summary>
    /// Spawn delay for the prefabs
    /// </summary>
    public float spawnDelay = 0f;
    
    //Flag to check if the object has been collided with
    [SerializeField] private bool beenCollidedWith = false;
    
    [Header("Objective Handling")]
    [SerializeField] private bool handlingObjective;
    [SerializeField] private int objectiveIdentifier = 9000;

    /// <summary>
    /// Flag to check if the object has been collided with
    /// </summary>
    public bool BeenCollidedWith
    {
        get => beenCollidedWith;
        set => beenCollidedWith = value;
    }

    /// <summary>
    /// On start, set the rigidbody and colliders
    /// </summary>
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _boxCollider = GetComponent<BoxCollider>();
        
        // TODO: box collider trigger
        _boxCollider.isTrigger = true;
        
        // TODO: gravity off
        _rb.useGravity = false;
        _rb.freezeRotation = true;

        StartCoroutine(CheckWithDelay());
    }

    /// <summary>
    /// Checks if the object has been collided with and if so, spawns the objects after a delay.
    /// </summary>
    /// <returns></returns>
    private IEnumerator CheckWithDelay()
    {
        yield return new WaitForSeconds(1f);
        if (beenCollidedWith)
        {
            Invoke(nameof(SpawnObjects), spawnDelay);
        }
    }
    
    /// <summary>
    /// Handles the player entering the collider.
    /// </summary>
    /// <param name="other">The gameobject that is collided with</param>
    private void OnTriggerEnter(Collider other)
    {
        //If the object has been collided with, return
        if (beenCollidedWith)
        {
            return;
        }
        
        // We collide with the player
        if (other.gameObject.layer == 6)
        {
            if (handlingObjective)
            {
                // Does not support mini objective completion
                var obj = ProgressionManager.Instance.objectiveList.Find(objective => objective.objectiveIdentifier == objectiveIdentifier);
                if (obj != null)
                {
                    ProgressionManager.Instance.BeginObjective(objectiveIdentifier);
                }
                else
                {
                    Debug.LogError($"Objective with ID {objectiveIdentifier} not found.");
                }
            }

            // Spawn the objects after a delay
            Invoke(nameof(SpawnObjects), spawnDelay);
        }
    }

    /// <summary>
    /// Spawns the objects in the prefab entries list.
    /// </summary>
    [Button]
    public void SpawnObjects()
    {
        foreach (var prefab in prefabEntriesToSpawn)
        {
            // Instantiate the prefab at the specified location and rotation
            var spawnedPrefab = Instantiate(prefab.prefab, prefab.spawnLocation.position, prefab.spawnLocation.rotation);
            if(prefab.parent == null)  spawnedPrefab.transform.SetParent(null);
            if (prefab.rotation != Vector3.zero)
            {
                spawnedPrefab.transform.rotation = Quaternion.Euler(prefab.rotation);
            }
            else spawnedPrefab.transform.SetParent(prefab.parent);
        }
        
        // Dont delete as we want to save data regarding this object
        beenCollidedWith = true;
        _boxCollider.enabled = false;
    }
}
