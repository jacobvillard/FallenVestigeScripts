using UnityEngine;

/// <summary>
/// Handles the watch navigation buttons.
/// </summary>
public class WatchNavigationButtons : MonoBehaviour {
    // TODO: [RenameVariables]
    public string currentMenu;
    public GameObject PauseMenu;
    public GameObject DataMenu;
    public GameObject SkillTreeMenu;
    public GameObject SettingsMenu;
    public GameObject KeybindsMenu;
    public GameObject SettingContainer;
    
    /// <summary>
    /// Update the current menu.
    /// </summary>
    /// <param name="menu">The current menu</param>
    public void UpdateMenus(string menu) {
        currentMenu = menu; 
    }

    /// <summary>
    /// Disables the menus.
    /// </summary>
    public void DisableMenus() {
        PauseMenu.SetActive(false);
        DataMenu.SetActive(false);
        SkillTreeMenu.SetActive(false);
    }
}
