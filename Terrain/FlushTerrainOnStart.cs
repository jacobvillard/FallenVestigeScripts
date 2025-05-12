using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Flushes the terrain on start to ensure it is updated and refreshed.
/// </summary>
public class FlushTerrainOnStart : MonoBehaviour
{
    /// <summary>
    /// // Start is called before the first frame update
    /// </summary>
    void Start()
    {
        // Get the terrain component attached to this GameObject
        UnityEngine.Terrain terrain = GetComponent<UnityEngine.Terrain>();
        
        // This forces the terrain to update and refresh
        terrain.Flush(); 

    }
    
}
