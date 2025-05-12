using UnityEngine;

/// <summary>
/// Manages disabling the nav bar
/// </summary>
public class OnDisableNavBarLogic : MonoBehaviour{
    
    [SerializeField] private GameObject navBar;
    
    /// <summary>
    /// Whether the nav bar should be disabled
    /// </summary>
    public bool shouldDisableNavBar = false;
    
    /// <summary>
    /// If the nav bar should be disabled, disable it
    /// </summary>
    private void OnDisable() {
        if(shouldDisableNavBar)navBar.SetActive(false);
        shouldDisableNavBar = false;
    }

    /// <summary>
    /// If the nav bar is not active, enable it
    /// </summary>
    private void OnEnable() {
        if(!navBar.activeSelf)navBar.SetActive(true);
    } 
}
