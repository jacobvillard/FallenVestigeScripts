using UnityEngine;

/// <summary>
/// Disables and enables the fog to fix a bug where the fog is not rendered correctly [Obsolete]
/// </summary>
public class FogEnabler : MonoBehaviour
{
    /// <summary>
    /// Disables and enables the fog
    /// </summary>
    private void Start()
    {
        gameObject.SetActive(false);
        gameObject.SetActive(true);
    }
}
