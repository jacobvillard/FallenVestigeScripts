using System.Collections;
using UnityEngine;

/// <summary>
/// Handles the barbed wire logic, including the lifetime of the barbed wire. [Obsolete]
/// </summary>
public class BarbedWire : MonoBehaviour
{
    /// <summary>
    /// Calls the coroutine to destroy the barbed wire after a certain amount of time
    /// </summary>
    private void Start()
    {
        StartCoroutine(LifeTime());
    }
    
    /// <summary>
    /// Destroys the barbed wire after a certain amount of time
    /// </summary>
    /// <returns>Enumerator that waits for 20f before continuing</returns>
    private IEnumerator LifeTime()
    { 
        yield return new WaitForSeconds(20);
        gameObject.SetActive(false);
    }
}
