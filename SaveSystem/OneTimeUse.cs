using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One time use item that destroys itself if the player has it in their inventory
/// </summary>
public class OneTimeUse : MonoBehaviour
{
    
    [SerializeField] private int itemIdentifier;

    /// <summary>
    /// Starts the coroutine to check if the item is in the inventory
    /// </summary>
    private void Start()
    {
        StartCoroutine(DelayedCheckAndDestroy());
    }

    /// <summary>
    /// calls CheckAndDestroy after a frame
    /// </summary>
    /// <returns></returns>
    private IEnumerator DelayedCheckAndDestroy()
    {
        yield return new WaitForEndOfFrame();
        CheckAndDestroy();
    }

    /// <summary>
    /// checks if the item is in the inventory and destroys it if it is
    /// </summary>
    private void CheckAndDestroy()
    {
        if (Managers.CompletionManager.Instance.OneTimeWeapons.Contains(itemIdentifier))
        {
            Destroy(gameObject);
        }
    }
}
