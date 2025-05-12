using Inventory;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using Player;
using UnityEngine;

namespace UI {
    /// <summary>
    /// Controls the watch
    /// </summary>
    public class WatchSystem : Singleton<WatchSystem>,IRefreshKeybindings {
        [SerializeField] private KeyCode watchKey = KeyCode.X;
        [SerializeField] private KeyCode pauseKey = KeyCode.Escape;
        [SerializeField] private KeyCode objectiveKey = KeyCode.O;
        [SerializeField] private KeyCode dataKey = KeyCode.N;
        [SerializeField] private KeyCode backPackKey = KeyCode.B;
        [SerializeField] private KeyCode skillTreeKey = KeyCode.T;
        [SerializeField] private KeyCode mapKey = KeyCode.M;
        [SerializeField] private InputSO inputSo;
        
        [Header("Player References")]
        private PlayerController _playerController;
        private Player.Player _player;
        private Health _playerHealth;
        
        [Header("Watch References")]
        [SerializeField] private GameObject watchArm;
        [SerializeField] private GameObject watchFullscreenUI;
        [SerializeField] private GameObject compass;
        [SerializeField] private ItemFollowCamera itemFollowCamera;
        [SerializeField] private Transform needsDynamicSizing;
        [SerializeField] private GameObject objectiveMarkerImage;

        [Header("Animation")]
        [SerializeField] private GameObject screen;
        [SerializeField] private GameObject flickerGameObject;
        [SerializeField] private float screenOpenDuration = 0.4f;
        [SerializeField] private float flickerTime = 0.1f;
        
        private bool _watchActive;
        private bool _watchFullscreenActive;
        private bool _inAnim;
        private bool _shouldUnHolster;
        
        /// <summary>
        /// The watch navigation buttons
        /// </summary>
        public WatchNavigationButtons watchNavigationButtons;
        
        /// <summary>
        /// The objective game object
        /// </summary>
        public GameObject objective;
        
        // TODO: [RenameVariables]
        private bool _markerHolderEnabled = true;
        private bool tempDisable;
        
        /// <summary>
        /// Refresh the keybindings
        /// </summary>
        public void RefreshKeybindings()
        {
            watchKey = inputSo.GetKeyForAction("watch", watchKey);
            //fullScreenKey = inputSo.GetKeyForAction("fullScreen", fullScreenKey);
            pauseKey = inputSo.GetKeyForAction("pause", pauseKey);
            objectiveKey = inputSo.GetKeyForAction("objective", objectiveKey);
            dataKey = inputSo.GetKeyForAction("data", dataKey);
            //backPackKey = inputSo.GetKeyForAction("backPack", backPackKey);
            skillTreeKey = inputSo.GetKeyForAction("skillTree", skillTreeKey);
            //mapKey = inputSo.GetKeyForAction("map", mapKey);
        }

        /// <summary>
        /// Assign the relevant components and refresh the keybindings
        /// </summary>
        private void Start() {
            _playerController = GetComponent<PlayerController>();
            _player = GetComponent<Player.Player>();
            _playerHealth = GetComponent<Health>();
            
            _watchFullscreenActive = watchFullscreenUI.activeSelf;
            _watchActive = watchArm.activeSelf;
            
            if (itemFollowCamera == null) 
                itemFollowCamera = watchArm.GetComponent<ItemFollowCamera>();

            RefreshKeybindings();
        }

        /// <summary>
        /// Check for inputs and open the relevant menu
        /// </summary>
        private void Update() 
        {
            if (GameManager.Instance.inGameEndUI || GameManager.Instance.inDeathScreenUI || GameManager.Instance.playerIsDead || GameManager.Instance.inDecoderUI)
            {
                return;
            }
            
            // Toggle the objective UI
            if (Input.GetKeyDown(objectiveKey)) {
                if (_watchFullscreenActive) {
                    tempDisable = !tempDisable;
                }
                else {
                    TemporaryObjectiveMarkerToggle();
                }
            }
            
            // Close the watch if the player is swimming and already in the watch UI 
            if (_player.IsSwimming && GameManager.Instance.inWatchUi) {
                CloseWatch();
            }
            
            // Open the relevant menu if the player is not in the watch UI and the input is pressed
            if (!itemFollowCamera.isLerping && !GameManager.Instance.inInventoryWheel) {
                
                if (Input.GetKeyDown(watchKey)) {
                    if (!GameManager.Instance.inWatchUi) {
                        OpenWatch();
                    }
                    OpenFullscreenWatch("Pause");
                    
                }
                if (Input.GetKeyDown(pauseKey)) {
                    if (!GameManager.Instance.inWatchUi) {
                        OpenWatch();
                    }
                    OpenFullscreenWatch("Pause");
                }
                if (Input.GetKeyDown(dataKey)) {
                    if (!GameManager.Instance.inWatchUi) {
                        OpenWatch();
                    }
                    OpenFullscreenWatch("Data");
                }
                if (Input.GetKeyDown(skillTreeKey)) {
                    if (!GameManager.Instance.inWatchUi) {
                        OpenWatch();
                    }
                    OpenFullscreenWatch("SkillTree");
                }
            }
        }
        
        /// <summary>
        /// Handles the closing of the watch
        /// </summary>
        public void CloseWatch() 
        {
            // Resume sounds from pause state
            AudioManager.Instance.ResumeAllSounds();
            
            // Reset flags
            _watchActive = false;
            _watchFullscreenActive = false;
            GameManager.Instance.inWatchUi = false;
            
            // Lock the cursor
            GameManager.Instance.SetCursorState(CursorLockMode.Locked, false);
            
            // Set animator flags
            var animator = GameManager.Instance.armsAnimator;
            animator.SetBool("WatchOpen", false);
            
            // Unpause
            if(GameManager.Instance.gameIsPaused) GameManager.Instance.ToggleGamePauseState();
            
            // Handle camera, arm, fullscreen UI, compass, and nav buttons
            itemFollowCamera.ResetOffsets(new Vector3(-0.31f,-0.20f,0.39f), new Vector3(9.66f,-8.8f,-6f));
            itemFollowCamera.isLerping = false;
            watchArm.SetActive(false);
            watchFullscreenUI.SetActive(false);
            compass.SetActive(true);
            watchNavigationButtons.DisableMenus();

            // Toggle the objective marker
            if (tempDisable) {
                TemporaryObjectiveMarkerToggle();
            }
        }
    
        /// <summary>
        /// Handles opening the watch
        /// </summary>
        private void OpenWatch() 
        {
            // Pause all sounds
            AudioManager.Instance.PauseAllSounds();
            
            // Handle flags
            _watchActive = true;
            GameManager.Instance.inWatchUi = true;
            var animator = GameManager.Instance.armsAnimator;
            animator.SetBool("WatchOpen", true);
            watchArm.SetActive(true);
            
            // Holster item if needed
            HandleItemHolstering();
        }
        
        /// <summary>
        /// Handles the opening of the fullscreen watch
        /// </summary>
        /// <param name="menuName">The menu to open</param>
        private void OpenFullscreenWatch(string menuName) 
        {
            if (_watchFullscreenActive && watchNavigationButtons.currentMenu == menuName) {
                CloseWatch();
                return;
            }

            // Disable object marker UI whilst in fullscreen watch
            if (_markerHolderEnabled) {
                tempDisable = true;
                TemporaryObjectiveMarkerToggle();
            }
            else {
                tempDisable = false;
            }
            
            // Handle flag
            _watchFullscreenActive = true;
            
            // Pause the game if it is not paused
            if(!GameManager.Instance.gameIsPaused) GameManager.Instance.ToggleGamePauseState();
            
            // Update the fullscreen objectives UI
            ProgressionManager.Instance.UpdateObjectiveShortlist();
            compass.SetActive(false);
            watchFullscreenUI.SetActive(true);
            GameManager.Instance.SetCursorState(CursorLockMode.None, true);
            itemFollowCamera.StartLerpToNewPositionAndRotation(new Vector3(-0.13f,-0.02f,0.2f), new Vector3(8.62f,11.29f,-15.39f), 0.5f);
            
            // Update the menus
            watchNavigationButtons.UpdateMenus(menuName);
            watchNavigationButtons.DisableMenus();
            
            switch (menuName) { 
                case "Pause":
                    watchNavigationButtons.PauseMenu.SetActive(true);
                    watchNavigationButtons.SettingContainer.SetActive(true);
                    watchNavigationButtons.SettingsMenu.SetActive(false);
                    watchNavigationButtons.KeybindsMenu.SetActive(false);
                    break;
                case "Data":
                    watchNavigationButtons.DataMenu.SetActive(true);
                    break;
                case "SkillTree":
                    watchNavigationButtons.SkillTreeMenu.SetActive(true);
                    break;
                default:
                    break;
            }
        }
        
        /// <summary>
        /// Holster the item
        /// </summary>
        private void HandleItemHolstering() {
            if (InventoryManager.Instance.CurrentEquippedItem != null) {
                InventoryManager.Instance.HolsterItem(false);
            } 
        }
        
        /// <summary>
        /// Toggle the objectives UI
        /// </summary>
        public void TemporaryObjectiveMarkerToggle()
        {
            _markerHolderEnabled = !_markerHolderEnabled;

            objectiveMarkerImage.SetActive(_markerHolderEnabled);
            objective.SetActive(_markerHolderEnabled);
        }
    }
}
