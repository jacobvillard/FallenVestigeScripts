using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using Behaviours;
using Cinemachine;
using Enemies;
using Managers.Interfaces;
using Player;
using SaveSystem.NewSaveScripts;
using TMPro;
using UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Managers.SingletonManagers
{
    public delegate void AnywhereSaveClicked();

    /// <summary>
    /// Controls the game state
    /// </summary>
    public class GameManager : Singleton<GameManager> 
    {
        /// <summary>
        /// Event that is called when the player clicks the anywhere save button
        /// </summary>
        public event AnywhereSaveClicked AnywhereSaveClicked;
        
        /// <summary>
        /// The player objec
        /// </summary>
        [Header("Player")]
        public GameObject player;
        
        /// <summary>
        /// The player camera
        /// </summary>
        public Camera playerCam;
        [SerializeField] private GameObject crosshair;//The crosshair object
        [SerializeField] private Image crosshairImage; //Crosshair image
        [SerializeField] private Sprite crosshairSprite; //Crosshair sprite

        // public bool _confirmNotPressed;
        // Awaiting SplatMap implementation
        
        /// <summary>
        /// Biome types
        /// </summary>
        public enum BiomeType 
        {
            Snow,
            Forest,
            Volcano,
            Ruins,
            Town,
            Crater,
            Beach,
            Spaceship
        }
      
    
        /// <summary>
        /// The key to pause the game
        /// </summary>
        [SerializeField] private InputSO inputSo;
        
        /// <summary>
        /// If the game is paused
        /// </summary>
        public bool gameIsPaused = false; 

        /// <summary>
        /// If the settings menu is open
        /// </summary>
        public bool inSettings = false;     
        
        /// <summary>
        /// If the confirmation box is open
        /// </summary>
        public bool inConfirmationBox = false;  
        
        /// <summary>
        /// If the inventory wheel is open
        /// </summary>
        [FormerlySerializedAs("inWeaponWheel")] public bool inInventoryWheel = false;
        
        /// <summary>
        /// If the watch UI is open
        /// </summary>
        public bool inWatchUi = false;      
        
        /// <summary>
        /// If the watch UI is in fullscreen  
        /// </summary>
        public bool inFullscreenWatchUi = false;    
        
        /// <summary>
        /// If the death screen UI is open
        /// </summary>
        public bool inDeathScreenUI = false;               
        
        /// <summary>
        /// If the game end UI is open
        /// </summary>
        public bool inGameEndUI = false;      
        
        /// <summary>
        /// If the decoder UI is open
        /// </summary>
        public bool inDecoderUI = false; 
        
        /// <summary>
        /// If the player is dead
        /// </summary>
        public bool playerIsDead = false;       
        
        /// <summary>
        /// Spawn position for the player
        /// </summary>
        public Vector3 spawnPosition = Vector3.zero;
        
        //[Obsolete]
        #region CaveStuff

        // Will be moved!
    
        /// <summary>
        /// Event that is called when the player enters or exits a cave
        /// </summary>
        public delegate void InCaveChangeDelegate(bool inCave);
        
        /// <summary>
        /// Event that is called when the player enters or exits a cave
        /// </summary>
        public event InCaveChangeDelegate InCave;

        /// <summary>
        /// Called when the player enters or exits a cave
        /// </summary>
        /// <param name="inCave">whether the player is in a cave or not</param>
        public void CaveStatusChange(bool inCave)
        {
            InCave?.Invoke(inCave);
        }

        #endregion
    
        // Menu
        [Header("UI")]
        [SerializeField] private GameObject mainMenuCanvas;
        [SerializeField] private GameObject ErrorCanvas;
        [SerializeField] private TextMeshProUGUI ErrorText;
        
        /// <summary>
        /// Ammo text
        /// </summary>
        public TextMeshProUGUI ammoText;
        
        /// <summary>
        /// Magazine text
        /// </summary>
        public TextMeshProUGUI magazineText;
        
        /// <summary>
        /// Pause canvas
        /// </summary>
        public GameObject pauseCanvas;
        
        [SerializeField] private GameObject areYouSureCanvas;
        // For both scenes
        [SerializeField] private GameObject settingsCanvas;
        [SerializeField] private Image overlayImage;
    
        /// <summary>
        /// Player death UI
        /// </summary>
        [Header("Notifications")]
        public GameObject playerDeathUI;      
        
        /// <summary>
        /// The notification UI
        /// </summary>
        public GameObject NotifcationUI;     
        
        /// <summary>
        /// The notification UI prefab
        /// </summary>
        public GameObject NotifcationUIPrefab;
    
        /// <summary>
        /// Radial health
        /// </summary>
        [Header("Radials")]
        public GameObject radialHealth;

    
        /// <summary>
        /// The escape point for the enemy to run to when low health
        /// </summary>
        public Vector3 escapePoint; 
        
        //Menu cinematic
        [SerializeField] private GameObject MenuCinematic; 

        //Save button
        [SerializeField] private Button SaveButton;

        /// <summary>
        /// Indicates if the player is in the sleep menu
        /// </summary>
        public bool inSleepMenu;
 

        //Save data
        [SerializeField] private SaveData saveData;
        
        //Menu save load object
        [SerializeField] private GameObject MenuSaveLoadObject;

        //[SerializeField] private GameObject panel;
        [SerializeField] private DevSaveData DevSaveData;

        //Can pause flag
        private bool _canPause;
    
        /// <summary>
        /// Reference to the player class
        /// </summary>
        public Player.Player playerClass;
        
        // [SerializeField] private List<GameObject> saveFilesObjects;

        /// <summary>
        /// Game end UI
        /// </summary>
        [SerializeField] private GameObject gameEndUI;
        
        /// <summary>
        /// Game end UI
        /// </summary>
        public GameObject GameEndUI
        {
            get => gameEndUI;
            set => gameEndUI = value;
        }

        /// <summary>
        /// The takedown prompt
        /// </summary>
        public GameObject TakedownPrompt
        {
            get => takedownPrompt;
            set => takedownPrompt = value;
        }

        /// <summary>
        /// Arms animator
        /// </summary>
        public Animator armsAnimator;
        
        //Decoder
        [SerializeField] private GameObject decoderObj;
        
        //Takedown prompt
        [SerializeField] private GameObject takedownPrompt;

        /// <summary>
        /// Hides the pause menu on load in
        /// </summary>
        /// <returns></returns>
        private IEnumerator HidePauseMenuOnLoadIn()
        {
            
            yield return new WaitForSeconds(1f);
            /*if (pauseCanvas != null)
            {
                pauseCanvas.SetActive(false);
            }*/
        }
        
        /// <summary>
        /// Subscribes to the scene loaded event
        /// </summary>
        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        
        // IT RUNS IN OTHER SCENES - NEEDS FIXING THOUGH
        /// <summary>
        /// On scene loaded, this method is called too close the watch UI
        /// </summary>
        /// <param name="scene"></param>
        /// <param name="mode"></param>
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StartCoroutine(HidePauseMenuOnLoadIn());


            var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

            if (currentSceneIndex != 0)
            {
                WatchSystem.Instance.CloseWatch();
            }
        }

        /// <summary>
        /// Locks the cursor and hides it in every scene except the main menu.
        /// Provides validation in the inspector.
        /// </summary>
        private void Start()
        {
            playerClass = FindObjectOfType<Player.Player>(); //Find the player class
            //Set player cam

            //If not in main menu, set the player cam
            if (SceneManager.GetActiveScene().name != "Main Menu")
            {
                playerCam = player.transform.GetChild(0).GetComponent<Camera>();
                SetCursorState(CursorLockMode.Locked, false); //set the cursor state to locked
            
                //Set cinemachine
                cineBasicMultiChannelPerlin = cine.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
                Debug.Log(cineBasicMultiChannelPerlin);
                
                //Set enemy damage and death events
                EnemyDamageBehaviour.onEnemyDamage += OnEnemyDamage;
                EnemyDeathBehaviour.onEnemyDeath += OnEnemyDeath;
            }
            else
            {
                //Timescale is set to 1 in the main menu
                Time.timeScale = 1;
                
                //Set the cursor state to none
                SetCursorState(CursorLockMode.None, true); 
                
                //AudioManager.Instance.Play(AudioManager.Instance.sounds[0]);
                //AudioManager.Instance.PlaySoundByName("MainMenuTrack", 1, null);
            }

#if UNITY_EDITOR
            //Ensure player camera is set
            if (playerCam == null && SceneManager.GetActiveScene().name != "Main Menu")
            {
                EditorUtility.DisplayDialog("Error", "Could not assign player camera!", "OK");
                ExitPlayMode();
            }
#endif

            // When going from scene to main menu to scene, the time scale needs to be reset
            if (SceneManager.GetActiveScene().name == "MenuWireframingTest")
            {
                Time.timeScale = 1;
            }

            #region Inspector Validation
#if UNITY_EDITOR
        
            //If the scene is not the main menu, check the canvases are set
            if (SceneManager.GetActiveScene().name == "Main Menu")
            {
                if (mainMenuCanvas == null)
                {
                    EditorUtility.DisplayDialog("Error", "Main Menu Canvas is not set in the inspector in the Game Manager!", "OK");
                    Debug.LogError("Main Menu Canvas is not set in the inspector in the Game Manager!");
                    ExitPlayMode();
                }

                if (settingsCanvas == null)
                {
                    EditorUtility.DisplayDialog("Error", "Settings Canvas is not set in the inspector in the Game Manager!", "OK");
                    Debug.LogError("Settings Canvas is not set in the inspector in the Game Manager!");
                    ExitPlayMode();
                }
            }
        
            // Replace with actual game scene name when ready
            if (SceneManager.GetActiveScene().name == "MenuWireframingTest")
            {
                if (pauseCanvas == null)
                {
                    EditorUtility.DisplayDialog("Error", "Pause Canvas is not set in the inspector in the Game Manager!", "OK");
                    Debug.LogError("Pause Canvas is not set in the inspector in the Game Manager!");
                    ExitPlayMode();
                }
            
                if (settingsCanvas == null)
                {
                    EditorUtility.DisplayDialog("Error", "Settings Canvas is not set in the inspector in the Game Manager!", "OK");
                    Debug.LogError("Settings Canvas is not set in the inspector in the Game Manager!");
                    ExitPlayMode();
                }

                if (areYouSureCanvas == null)
                {
                    EditorUtility.DisplayDialog("Error", "AreYouSure Canvas is not set in the inspector in the Game Manager!", "OK");
                    Debug.LogError("Are You Sure Canvas is not set in the inspector in the Game Manager!");
                    ExitPlayMode();
                }
            }
        
            //If scene is enemy test, check the player is set
            if (SceneManager.GetActiveScene().name == "Enemy Test")
            {
                if (player == null)
                {
                    EditorUtility.DisplayDialog("Error", "player is not set in the inspector in the Game Manager!", "OK");
                    Debug.LogError("player is not set in the inspector in the Game Manager!");
                    ExitPlayMode();
                }
            }

#endif
            #endregion
        }
    
        /// <summary>
        /// Reference to cinemachine
        /// </summary>
        [SerializeField] private CinemachineVirtualCamera  cine;
        private CinemachineBasicMultiChannelPerlin cineBasicMultiChannelPerlin;

        /// <summary>
        /// Error handler for the game manager
        /// </summary>
        /// <param name="error">The error</param>
        private void ErrorHandler(string error)
        {
            ErrorCanvas.SetActive(true); //Show the error canvas
            ErrorText.SetText($"Error: {error}"); //Set the error text
        }
        
        /// <summary>
        /// Toggles the pause state depending on player input if the scene is not the main menu
        /// </summary>
        private void Update()
        {
            //Return if the scene is the main menu
            if (SceneManager.GetActiveScene().name == "Main Menu")
            {
                return;
            }

            //If overlayed image is set
            if (overlayedImage) {
                //Clear the overlay image if the player is not near the source transform or its null
                if(sourceTransform == null) {
                    overlayClearImageFX();
                }
                else {
                    if (Vector3.Distance(player.transform.position, sourceTransform.position) > 2f) {
                        overlayClearImageFX();
                    }
                }
               
            }
            

        
            // Toggle the cinemachine cam noise depending on the watch UI state
            if (inFullscreenWatchUi || inWatchUi)
            {
                cineBasicMultiChannelPerlin.m_AmplitudeGain = 0f;
                cineBasicMultiChannelPerlin.m_FrequencyGain = 0f;
            }
            else if (!inFullscreenWatchUi || !inWatchUi)
            {
                cineBasicMultiChannelPerlin.m_AmplitudeGain = 0.5f;
                cineBasicMultiChannelPerlin.m_FrequencyGain = 0.3f;
            }
        }
    
        /// <summary>
        /// Locks and hides the cursor whilst pausing the game when the sleep menu is up
        /// </summary>
        public void SleepMenuOpened()
        {
            //SetCursorState(CursorLockMode.None, true);
            Debug.Log("menu Unpause called");
            Time.timeScale = 0;
            inSleepMenu = true;
        }
    
        /// <summary>
        /// Unlocks and unhides the cursor whilst unpausing the game when the sleep menu is closed
        /// </summary>
        public void SleepMenuClosed()
        {
            //SetCursorState(CursorLockMode.Locked, false);
            Debug.Log("menu pause called");
        
            if (!gameIsPaused)
            {
                Time.timeScale = 1;
            }
            else
            {
                //SetCursorState(CursorLockMode.None, true);
            }
        }

        /// <summary>
        /// Loads a game save
        /// </summary>
        public void OpenSaveMenu()
        {
            MenuSaveLoadObject.SetActive(true);
            //panel.SetActive(false);
            MenuCinematic.SetActive(false);
        }
    
        /// <summary>
        /// Closes the save menu
        /// </summary>
        public void CloseSaveMenu()
        {
            MenuSaveLoadObject.SetActive(false);
            //panel.SetActive(true);
            MenuCinematic.SetActive(true);
        }

        #region tempPlayerDeathHandler
        
        /// <summary>
        /// Tracks if bridge is destroyed
        /// </summary>
        public bool isBridgeDestroyed;
        
        /// <summary>
        /// Death text
        /// </summary>
        [SerializeField] private TMP_Text deathText;
        private bool deathTextActive;

        /// <summary>
        /// Temporary method that handles the death of the player
        /// </summary>
        public void PlayerDeath()
        {
            Debug.Log("inside pd");

            //Get variables
            var characterController = player.GetComponent<CharacterController>();
            var playerController = player.GetComponent<PlayerController>();
            var playerPlayerClass = player.GetComponent<Player.Player>();

            //Disable the player controller and character controller
            characterController.enabled = false;
            playerController.enabled = false;

            //Set the player to the spawn position
            var sceneSpawnPositionUpdater = FindObjectOfType<SceneSpawnPositionUpdater>();
            if(sceneSpawnPositionUpdater == null)
            {
                Debug.LogError("SceneSpawnPositionUpdater is null, Attempting to find spawn points");
                var spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPos")
                                                         .Select(sp => sp.transform)
                                                         .ToList();
                if (spawnPoints.Count == 0)
                {
#if UNITY_EDITOR
                    EditorUtility.DisplayDialog("Error", "No spawn points found in the scene!", "OK");
#endif
                    ErrorHandler("p_spawn");
                    return;
                }
                
                // Find the closest spawn point to the player and apply it
                var closestSpawnPoint = spawnPoints.OrderBy(sp => Vector3.Distance(player.transform.position, sp.position)).First();
                player.transform.position = closestSpawnPoint.position;
                
            }
            else {
                playerController.gameObject.transform.position = sceneSpawnPositionUpdater.spawnLocation;
            }
            
            takedownPrompt.SetActive(false); // Ensure that if the player dies whilst the prompt is up, it gets disabled
            
            //Enable the controller and the player class
            characterController.enabled = true;
            playerController.enabled = true;

            playerDeathUI.SetActive(false); //Player death UI
            SetCursorState(CursorLockMode.Locked, false); //Set cursor state to locked    
            inDeathScreenUI = false; //Update flag
            
            //Reset player vars
            playerPlayerClass.Stamina = playerPlayerClass.MaxStamina;
            playerPlayerClass.IsSlowed = false;
            
            //Update radials
            RadialUpdate(0, 1);
            
            //Set timescale to 1
            Time.timeScale = 1;
            
            //Update the flags
            playerIsDead = false;
            playerClass.CanCrouch = true;                                                      // Enable crouching
            
            //Show death text
            if (!deathTextActive)
            {
                StartCoroutine(ShowDeathText());
            }
        }
        
        /// <summary>
        /// Enables the death screen UI
        /// </summary>
        public void EnableDeathScreen()
        {
            playerDeathUI.SetActive(true);
            SetCursorState(CursorLockMode.None, true);
            inDeathScreenUI = true;
        }

        /// <summary>
        /// Shows the death text for a set amount of time
        /// </summary>
        /// <returns></returns>
        private IEnumerator ShowDeathText()
        {
            deathTextActive = true;
            deathText.gameObject.SetActive(true);
            yield return new WaitForSeconds(3f);
            deathTextActive = false;
            deathText.gameObject.SetActive(false);
        }
    
        #endregion
    
        /// <summary>
        /// Exits play mode in the editor
        /// </summary>
        public void ExitPlayMode()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
            Debug.Log("Editor play mode was stopped due to errors that need fixing!");
#endif
        }

        /// <summary>
        /// An overlay image that is displayed on the screen
        /// </summary>
        public bool overlayedImage;
        
        /// <summary>
        /// The source transform for the overlay image
        /// </summary>
        public Transform sourceTransform;
        
        /// <summary>
        /// Adds an overlay image to the screen for a set amount of time
        /// </summary>
        /// <param name="image">the image</param>
        public void overlayImageFX(Sprite image)
        {
            overlayedImage = true;
            overlayImage.sprite = image;
            overlayImage.color = Color.white;
        }
        
        /// <summary>
        /// Clears the overlay image from the screen
        /// </summary>
        public void overlayClearImageFX() {
            overlayedImage = false;
            overlayImage.sprite = null;
            overlayImage.color = new Color(overlayImage.color.r, overlayImage.color.g, overlayImage.color.b, 0);
        }
    
    
    
    
    
        /// <summary>
        /// Toggles the pause state of the game
        /// </summary>
        public void ToggleGamePauseState() {
            gameIsPaused = !gameIsPaused;//Toggle the game state
            
            
            if (gameIsPaused )//&& !inSleepMenu) 
            {
                Time.timeScale = 0; //Set the time scale to 0
                SetCursorState(CursorLockMode.None, true); //Set the cursor state to none
                pauseCanvas.SetActive(true); //Set the pause canvas to active
                
                //Clear the overlay image if it is set
                if (overlayedImage)
                {
                    overlayClearImageFX();
                }
            }
            else 
            {
                Time.timeScale = 1; //Set the time scale to 1
                pauseCanvas.SetActive(false); //Set the pause canvas to inactive
                if(inInventoryWheel || inWatchUi)return; // Return if the inventory wheel or watch UI is open
                SetCursorState(CursorLockMode.Locked, false); //Set the cursor state to locked
            
            }
        }

        /// <summary>
        /// Sets the state of the cursor
        /// </summary>
        /// <param name="lockMode">Whether the cursor is locked or not</param>
        /// <param name="visible">Whether the cursor is visible or not</param>
        public void SetCursorState(CursorLockMode lockMode, bool visible) 
        {
            Cursor.lockState = lockMode;
            Cursor.visible = visible;
        }



        /// <summary>
        /// Loads the game scene
        /// </summary>
        public void Play(string filename){
            if(!string.IsNullOrEmpty(filename)){
                FileManager.Instance._saveFileName = filename;
                StartCoroutine(PlayWithDelay());
            }
        }

        /// <summary>
        /// Loads the latest game save
        /// </summary>
        public void LoadLatestGame() {
            FileManager.Instance.LoadLatestGame();
        }

        /// <summary>
        /// The build index of the game scene
        /// </summary>
        public static int buildIndexFromSave = 1;
        
        
        /// <summary>
        /// Plays the game with a delay
        /// </summary>
        /// <returns></returns>
        private static IEnumerator PlayWithDelay()
        {
            // Change to appropriate scene when ready
            SceneManager.LoadSceneAsync(buildIndexFromSave);
            //  SceneManager.LoadScene("Main");
            Debug.Log("Loading the game via 'Play'");
            
            yield return new WaitForSeconds(1f);
        }
    
        /// <summary>
        /// Saves the game
        /// </summary>
        public void Save()
        {
            //AnywhereSaveClicked?.Invoke();
            FileManager.Instance.SaveGame();
            //StartCoroutine(ReShowCursor());
        }

        /// <summary>
        /// Shows the cursor after a delay
        /// </summary>
        /// <returns></returns>
        public IEnumerator ReShowCursor()
        {
            yield return new WaitForSeconds(2f);
            SetCursorState(CursorLockMode.None, true);
        }
    
        /// <summary>
        /// Loads a game save
        /// </summary>
        public void LoadSave()
        {
            // Load Save Logic
            Debug.Log("Loading the game from save");
        }

        /// <summary>
        /// Loads the main menu scene
        /// </summary>
        public void MainMenu()
        {
            SaveManager.Instance.overridePlayerPosition = false;
            SaveManager.Instance.jsonData = "";
            //FileManager.Instance.PauseCanvasWasActive = false;
            PersistentObject.loadingMain?.Invoke();
            SaveManagerHandler.loadingGameEndForSceneManager?.Invoke(); // Ensure the SaveManager is reset
            SceneManager.LoadScene("Main Menu");
            Debug.Log("Loading the main menu");
        }

        /// <summary>
        /// Manages game end
        /// </summary>
        /// <param name="buildIndex"></param>
        public void GameEnd(int buildIndex)
        {
            PersistentObject.loadingGameEnd?.Invoke();
            SaveManagerHandler.loadingGameEndForSceneManager?.Invoke();
            SceneManager.LoadScene(buildIndex);
        }

        /// <summary>
        /// Opens the settings menu on the canvas
        /// </summary>
        public void OpenSettings()
        {
            Debug.Log("OUI");
            if (SceneManager.GetActiveScene().name == "Main Menu")
            {
                mainMenuCanvas.SetActive(false);
            }
            else
            {
                pauseCanvas.SetActive(false);
                inSettings = true;
                Debug.Log("Settings opened" + inSettings);
            }
            settingsCanvas.SetActive(true);
        }

        /// <summary>
        /// Closes the settings menu on the canvas
        /// </summary>
        public void CloseSettings()
        {
            if (SceneManager.GetActiveScene().name == "Main Menu")
            {
                mainMenuCanvas.SetActive(true);
            }
            else
            {
                pauseCanvas.SetActive(true);
                inSettings = false;
                Debug.Log("Settings closed" + inSettings);
            }
        
            settingsCanvas.SetActive(false);
        }

        #region AreYouSure Logic

        private int _areYouSureValue;
    
        /// <summary>
        /// Enables the are you sure canvas and disables the pause canvas
        /// </summary>
        /// <param name="value">Determines what method is ran on "Confirm". 1 is MainMenu. 2 is Quit</param>
        public void AreYouSure(int value)
        {
            _areYouSureValue = value;
            inConfirmationBox = true;
        
#if UNITY_EDITOR
        
            // Do not allow the default value of 0 to be used. Ensuring setup is done correctly.
            if (_areYouSureValue == 0)
            {
                EditorUtility.DisplayDialog("Error", "AreYouSure int value is set to 0, please change to the correct value on the button!", "OK");
                Debug.LogError("AreYouSure int value is set to 0, please change to the correct value on the button!");
                ExitPlayMode();
            }
        
#endif
        
            areYouSureCanvas.SetActive(true);
            pauseCanvas.SetActive(false);
        }
        
        /// <summary>
        /// Closes the are you sure canvas and re-enables the pause canvas
        /// </summary>
        public void CloseAreYouSure()
        {
            areYouSureCanvas.SetActive(false);
            pauseCanvas.SetActive(true);
        
            inConfirmationBox = false;
        }

        /// <summary>
        /// On "Confirm" button press, this method is called to determine what method to run depending on the value set in AreYouSure
        /// </summary>
        public void TheyAreSure()
        {
            if (_areYouSureValue == 1)
            {
                areYouSureCanvas.SetActive(false);
                inConfirmationBox = false;
                if (gameIsPaused)
                {
                    ToggleGamePauseState();
                    SetCursorState(CursorLockMode.Locked, false);
                }
                MainMenu();
            }
        
            if (_areYouSureValue == 2)
            {
                areYouSureCanvas.SetActive(false);
                inConfirmationBox = false;
                if (gameIsPaused)
                {
                    ToggleGamePauseState();
                    SetCursorState(CursorLockMode.Locked, false);
                }
                Quit();
            }
        }
    
        #endregion
    
        /// <summary>
        /// Quits the application in build and exits play mode in the editor
        /// </summary>
        public void Quit()
        {
            Application.Quit();
        
            ExitPlayMode();

            Debug.Log("Quitting the application");
        
            // if scene is the main game perform a backup save on this call
        }
        
        /// <summary>
        /// Opens the decoder
        /// </summary>
        public void OpenDecoder()
        {
            decoderObj.SetActive(true);
            inDecoderUI = true;
        }

        #region Settings Menu Stuff
    
        /// <summary>
        /// Changes the camera sensitivity
        /// </summary>
        public void ChangeSensitivity()
        {
            // Logic
        }
    
        /// <summary>
        /// Changes the game volume
        /// </summary>
        public void ChangeVolume()
        {
            // Logic
        }
    
        /// <summary>
        /// Changes the field of view
        /// </summary>
        public void ChangeFieldOfView()
        {
            // Logic
        }

        #endregion

        #region Notifications

    
        //Notification Queue
        private readonly Queue<(string title, string message, Sprite icon)> _notificationQueue = new();
    
        //Notification Playing
        private bool _isNotificationPlaying;
        private string _filepath;
        private string _saveDirectory;
        
        /// <summary>
        /// Public variable to check if the crafting UI is open
        /// </summary>
        public bool inCraftingUI;

        /// <summary>
        /// Display a notification to the player
        /// </summary>
        /// <param name="title"></param>
        /// <param name="message"></param>
        /// <param name="icon"></param>
        public void DisplayNotification(string title, string message, Sprite icon) {
            //Enqueue the notification
            _notificationQueue.Enqueue((title, message, icon));

            //Play the notification
            if (!_isNotificationPlaying) {
                StartCoroutine(PlayNextNotification());
            }
        }
    
        /// <summary>
        /// On disable, this method is called to stop all coroutines and unsubscribe from events
        /// </summary>
        private void OnDisable() {
            //Stops all coroutines when the game object is disabled
            StopAllCoroutines();
            SceneManager.sceneLoaded -= OnSceneLoaded;
            EnemyDamageBehaviour.onEnemyDamage -= OnEnemyDamage;
            EnemyDeathBehaviour.onEnemyDeath -= OnEnemyDeath;
        }
        
        /// <summary>
        /// On destroy, this method is called to stop all coroutines and unsubscribe from events
        /// </summary>
        private void OnDestroy() {
            //Stops all coroutines when the game object is destroyed
            StopAllCoroutines();
            SceneManager.sceneLoaded -= OnSceneLoaded;
            EnemyDamageBehaviour.onEnemyDamage -= OnEnemyDamage;
            EnemyDeathBehaviour.onEnemyDeath -= OnEnemyDeath;
        }
        
        /// <summary>
        /// Public void for when the crafting UI is opened
        /// </summary>
        public void CraftingOpened()
        {
            SetCursorState(CursorLockMode.None, true);

            Time.timeScale = 0;
            inCraftingUI = true;
        }

        /// <summary>
        /// Public void for when the crafting UI is closed
        /// </summary>
        public void CraftingClosed()
        {
            SetCursorState(CursorLockMode.Locked, false);

            Time.timeScale = 1;
            inCraftingUI = false;
        }
    
        /// <summary>
        /// Play the next notification in the queue
        /// </summary>
        /// <returns></returns>
        private IEnumerator PlayNextNotification() {
            while (_notificationQueue.Count > 0) {
                _isNotificationPlaying = true;

                // Dequeue the next notification
                var (title, message, icon) = _notificationQueue.Dequeue();

                // Ensure Notification UI and prefab exist
                if (NotifcationUIPrefab == null || NotifcationUI == null) {
                    Debug.Log("Notification prefab or UI is null. Aborting notification display.");
                    yield break;
                }

                // Instantiate the notification
                var notification = Instantiate(NotifcationUIPrefab, NotifcationUI.transform);
                if (notification == null) {
                    Debug.Log("Failed to instantiate notification.");
                    continue;
                }

                // Set up notification UI text and icon
                var textComponents = notification.GetComponentsInChildren<TMP_Text>();
                var spriteComponents = notification.GetComponentsInChildren<Image>();
                if (textComponents.Length >= 2) {
                    textComponents[0].text = title;
                    textComponents[1].text = message;
                }
                if (spriteComponents.Length > 0) {
                    spriteComponents[1].sprite = icon;
                }

                // Play notification sound
                //AudioManager.Instance.Play(AudioManager.Instance.sounds[16]);
                AudioManager.Instance.PlaySoundByName("Notification", 1, null);

                // Wait for the notification to play
                yield return new WaitForSeconds(5f);

                // Check if UI still exists
                if (NotifcationUI == null) {
                    Debug.LogWarning("Notification UI destroyed. Stopping further notifications.");
                    yield break;
                }
            }
            _isNotificationPlaying = false;
        }


        #endregion

        #region Radials

        /// <summary>
        /// Updates the radial UI
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        public void RadialUpdate(int type, float value) 
        {
            switch (type) {
                case 0:
                    UpdateRadial(radialHealth, value);
                    break;
            }
        }

        /// <summary>
        /// Updates the radial UI visibility and fill amount
        /// </summary>
        /// <param name="radial"></param>
        /// <param name="value"></param>
        [Preserve]
        private void UpdateRadial(GameObject radial, float value) {
            radial.GetComponent<Slider>().value = value;
            
            return;
            if (value >= 1) {
                //radial.transform.SetParent(null);
                radial.SetActive(false);
            }
            else {
                //radial.transform.SetParent(radialParent.transform);
                radial.SetActive(true);
            }
        }
        
        #endregion
        
        #region Enemies
        
        /// <summary>
        /// When the enemy takes damage, the crosshair is changed to white
        /// </summary>
        private void OnEnemyDamage()
        {
            crosshairImage.color = Color.white;
            StartCoroutine(SwitchCrosshairRoutine());
        }

        /// <summary>
        /// When the enemy dies, the crosshair is changed to red
        /// </summary>
        private void OnEnemyDeath()
        {
            crosshairImage.color = Color.red;
            StartCoroutine(SwitchCrosshairRoutine());
        }
        
        #endregion

        /// <summary>
        /// Changes the crosshair to the interact crosshair after a set amount of time
        /// </summary>
        /// <returns></returns>
        private IEnumerator SwitchCrosshairRoutine()
        {
            crosshairImage.enabled = true;
            crosshairImage.rectTransform.sizeDelta = new Vector2(25, 25);
            crosshairImage.sprite = crosshairSprite;
            
            yield return new WaitForSeconds(0.2f);

            crosshairImage.rectTransform.sizeDelta = new Vector2(5, 5);
            crosshairImage.sprite = null;
            crosshairImage.color = Color.white;
        }
    }
}