using UnityEngine;
using UnityEngine.SceneManagement;

// TEMP SCRIPT - TO BE CONSOLIDATED INTO GAMEMANAGER.CS
namespace TempEnd
{
    /// <summary>
    /// Handle player input in the GameEnd scene
    /// </summary>
    public class GameEndManager : MonoBehaviour
    {
        /// <summary>
        /// Ensures the cursor is shown
        /// </summary>
        private void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        /// <summary>
        /// Loads the main menu
        /// </summary>
        public void LoadMainMenu()
        {
            SceneManager.LoadScene(0);
        }
    }
}
