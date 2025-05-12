using System.Collections.Generic;
using Managers;
using Managers.SingletonManagers;
using UnityEngine;

/// <summary>
/// Temporary class to destroy objects when the player enters the collider and lock off areas. [Obsolete]
/// </summary>
public class LockOffArea : SpawnPrefabOnCollision
{
    //Variable 
    [SerializeField] private List<GameObject> objectsToDestroy = new();
    [SerializeField] private bool playSoundOnDestroy = false;
    [SerializeField] private int soundToPlay = 0;
 
    /// <summary>
    /// Calls IsDestroyed to check if the bridge is destroyed
    /// </summary>
    private void Start()
    {
        IsDestroyed();
    }

    /// <summary>
    /// Destroy the objects when the player enters the collider.
    /// </summary>
    /// <param name="other">The Gameobject that is collided with</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 6)
        {
            if (playSoundOnDestroy)
            {
                PlaySound();
            }
            
            foreach (var objToDestroy in objectsToDestroy)
            {
                if (objToDestroy.gameObject.name == "Bridge")
                {
                    GameManager.Instance.isBridgeDestroyed = true;
                    Destroy(objToDestroy);
                }
                else
                {
                    Destroy(objToDestroy); 
                }
            }
            CompletionManager.Instance.PlayerBrokeBridge();
            if (SaveData.Instance != null)
            {
                SaveData.Instance.BridgeWentBust();
            }
            else
            {
            
                #if UNITY_EDITOR
                
                    var devSaveData = FindObjectOfType<DevSaveData>();
                    if (devSaveData!=null)
                    {
                       devSaveData.DevBridgeWentBust();
                    }
                    else
                    {
                        Debug.LogWarning("A major issues has occured");
                    }
                #endif
            }
        }
    }
    
    /// <summary>
    /// Plays a sound when we lock off an area
    /// </summary>
    private void PlaySound()
    {
        //AudioManager.Instance.PlayClipAtPoint(AudioManager.Instance.sounds[soundToPlay], gameObject.transform.position);
    }
    
    /// <summary>
    /// Check if the bridge is destroyed and destroy the objects if it is
    /// </summary>
    private void IsDestroyed()
    {
        if ( CompletionManager.Instance.isBridgeDestroyed)
        {
            // If there is objects to spawn, spawn them
            SpawnObjects();
            
            foreach (var objToDestroy in objectsToDestroy)
            {
                
                if (objToDestroy.gameObject.name == "Bridge")
                {
                    GameManager.Instance.isBridgeDestroyed = true;
                    Destroy(objToDestroy);
                }
                else
                {
                    Destroy(objToDestroy); 
                }
            }
            
            // might be destroying the wrong object
        }
    }
}
