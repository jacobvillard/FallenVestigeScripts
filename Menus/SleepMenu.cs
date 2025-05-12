using System.Collections.Generic;
using Managers.SingletonManagers;
using UnityEngine;

namespace Menus
{
    public delegate void DayReset();
    public delegate void SaveFileAction();

    /// <summary>
    /// Manages the cryo bed sleep logic such as skipping time and setting the menu [Obsolete]
    /// </summary>
 
    public class SleepMenu : MonoBehaviour
    {
        //Event for resetting the day
        public static event DayReset SleepDayReset;
    
        //Event for saving the file
        public event SaveFileAction SaveFile;
    
        //List of beds
        [SerializeField]  private List<SleepBed> bedObjects;
    
        //File menu
        [SerializeField] private FileMenu fileMenu;
    
        //Bool for checking if the sleep menu is active
        private bool _isSleepMenuActive;
    
        /// <summary>
        /// Start is called before the first frame update
        /// </summary>
        private void Start()
        {
            _isSleepMenuActive = false; // Unset the sleep menu active
            gameObject.SetActive(false); // Deactivate the sleep menu
            bedObjects = new List<SleepBed>(FindObjectsOfType<SleepBed>()); // Find all beds in the scene
            
            //Subscribe to the sleep menu event
            foreach (var bed in bedObjects)
            {
                bed.SleepMenuSwitch += SleepMenuOpen;
            }
            
            GameManager.Instance.inSleepMenu = false;
            
            //Subscribe to the file menu event
            fileMenu.OnEndMenuPause += EndMenuPause;
        }

        /// <summary>
        /// Activates upon bed interaction and sets the sleep menu to active whilst unhiding and unlocking the mouse
        /// </summary>
        private void SleepMenuOpen()
        { 
            if (!_isSleepMenuActive)
            {
                Debug.Log("sleep menu open ");
                //sleep menu event on
                gameObject.SetActive(true);
                GameManager.Instance.inSleepMenu = true;
             
                // GameManager.Instance.ToggleGamePauseState();
                GameManager.Instance.SleepMenuOpened();
            }
        }
    
        /// <summary>
        /// de-activates the menu, Hides and locks the mouse
        /// </summary>
        public void CloseMenu()
        { 
            Debug.Log($"{name}");
        
            gameObject.SetActive(false);
            _isSleepMenuActive = false;
            GameManager.Instance.inSleepMenu = false;
            GameManager.Instance.SleepMenuClosed();
        }
    
        /// <summary>
        ///  de-activates the menu, Hides and locks the mouse and set the time to morning.
        /// </summary>
        public void ConfirmSleep()
        {  
            gameObject.SetActive(false);
            _isSleepMenuActive = false;
        
            SleepDayReset?.Invoke();
            SaveFile?.Invoke();
        }

        /// <summary>
        /// Closes the sleep menu
        /// </summary>
        private void EndMenuPause()
        { 
            GameManager.Instance.SleepMenuClosed();
        }
    }
}