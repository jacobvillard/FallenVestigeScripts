using UnityEngine;

/// <summary>
/// Makes the tree collider work
/// </summary>
public class TreeCollider : MonoBehaviour
{
    /// <summary>
    /// On awake, enable the terrain collider to ensure it works properly
    /// </summary>
    private void Awake()
    {
        GetComponent<TerrainCollider>().enabled = false;
        GetComponent<TerrainCollider>().enabled = true;
    }
}
