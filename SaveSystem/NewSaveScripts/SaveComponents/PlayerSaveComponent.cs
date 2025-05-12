using System;
using System.Collections;
using Player;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaveSystem.NewSaveScripts {
    /// <summary>
    /// Save component for the player
    /// </summary>
    public class PlayerSaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private PlayerSaveData myData = new PlayerSaveData();
        
        private Player.Player _player;
        private PlayerController _playerController;
        private Health _health;
        private CharacterController _characterController;

        private void Start()
        {
            _player = GetComponent<Player.Player>();
            _playerController = GetComponent<PlayerController>();
            _health = GetComponent<Health>();
            _characterController = GetComponent<CharacterController>();
        }
        
        /// <summary>
        /// OnEnable is called when the object becomes enabled and active
        /// </summary>
        void OnEnable()
        {
            // Subscribe to the scene loaded event
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        
        /// <summary>
        /// OnDisable is called when the object becomes disabled
        /// </summary>
        void OnDisable()
        {
            // Unsubscribe from the scene loaded event
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    
        /// <summary>
        /// When the scene loads checks the scene and runs code depending on scene
        /// </summary>
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // If the scene is not the main menu
            if (scene.name != "Main Menu") {
                LoadSaveData();
               
            }
        }
        
    
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of sacve data</param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<PlayerSaveData>(String);
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Loads the save data from the save data container
        /// </summary>
        [Button]
        public  void LoadSaveData() {
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Yields a frame, then loads the data
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitToLoad()
        {
            yield return new WaitForEndOfFrame();
            //Get the save manager
            var saveManager = SaveManager.Instance;
            
            //If it's a first time load save the game
            if(saveManager.FirstTimeLoad) {
                    
                FileManager.Instance.SaveGame();
                saveManager.FirstTimeLoad = false;
            }
            //Else apply player data
            else {
                //If the player position should be overridden
                if(saveManager.overridePlayerPosition)
                {
                    if(_characterController == null) _characterController = GetComponent<CharacterController>();
                    _characterController.enabled = false;
                    yield return new WaitForEndOfFrame();
                    if (saveManager.playerPositionToSpawn != Vector3.zero) 
                    {
                        gameObject.transform.position = saveManager.playerPositionToSpawn;
                    }

                    _characterController.enabled = true;
                }
                //Normal load
                else {
                    // TODO: Redo the new player save model
                    if(_characterController == null) _characterController = GetComponent<CharacterController>();
                    _characterController.enabled = false;
                    //playerController.enabled = false;
                    yield return new WaitForEndOfFrame();

                    if (myData.playerPosition != Vector3.zero) 
                    {
                        gameObject.transform.position = myData.playerPosition;
                    }
                    
                    _characterController.enabled = true;
            
                    if (_playerController.LookAroundCommandPlayer is LookAroundCommandPlayer lookAroundCommand)
                    {
                        lookAroundCommand.CinemachineTargetPitch = myData.playerCinemachineTargetPitch;
                        lookAroundCommand.CinemachineTargetYaw = myData.playerCinemachineTargetYaw;
                    }
                }

            }
            
            
          
        }

        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself()
        {

            
            //Save the data
            if (_player != null)
            {
                //myData.crouchSpeed = _player.CrouchSpeed;
                //myData.sprintSpeed = _player.SprintSpeed;
                myData.playerSpeed = _player.PlayerSpeed;
                myData.playerVelocity = _player.PlayerVelocity;
                myData.waterHeight = _player.WaterHeight;
                myData.playerHeight = _player.PlayerHeight;
                myData.initialRotationY = _player.InitialRotationY;
                //myData.sprintSoundRange = _player.SprintSoundRange;
                myData.stamina = _player.Stamina;
                //myData.maxStamina = _player.MaxStamina;
                myData.isGrounded = _player.IsGrounded;
                myData.isCrouched = _player.IsCrouched;
                myData.isSwimming = _player.IsSwimming;
                myData.swimStaminaDrainBool = _player.SwimStaminaDrainBool;
                myData.isClimbing = _player.IsClimbing;
                myData.isVaulting = _player.IsVaulting;
                
                // Skill tree stuff
                //myData.sprintStaminaDrainValue = _player.SprintStaminaDrainValue;
                //myData.jumpingStaminaDrainValue = _player.JumpingStaminaDrainValue;
                //myData.climbingStaminaDrainValue = _player.ClimbingStaminaDrainValue;
                //myData.swimmingStaminaDrainValue = _player.SwimmingStaminaDrainValue;
                //myData.staminaRegenSpeed = _player.StaminaRegenSpeed;
                //myData.staminaGainForBloodLust = _player.StaminaGainForBloodLust;
                //myData.healthGainForBloodLust = _player.HealthGainForBloodLust;
                
                myData.playerPosition = gameObject.transform.position;
                myData.playerHealth = _health.CurrentHealth;
            }
            else
            {
                Debug.LogError("Player is null");
            }

            if (_playerController.LookAroundCommandPlayer is LookAroundCommandPlayer lookAroundCommand)
            {
                myData.playerCinemachineTargetPitch = lookAroundCommand.CinemachineTargetPitch;
                myData.playerCinemachineTargetYaw = lookAroundCommand.CinemachineTargetYaw;
            }
            
            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class PlayerSaveData
        {
            //public float crouchSpeed;
            //public float sprintSpeed;
            
            /// <summary>
            /// Player speed
            /// </summary>
            public float playerSpeed;
            
            /// <summary>
            /// Player velocity
            /// </summary>
            public Vector3 playerVelocity;
            
            /// <summary>
            /// Water height
            /// </summary>
            public float waterHeight;
            
            /// <summary>
            /// Player height
            /// </summary>
            public float playerHeight;
            
            /// <summary>
            /// Initial rotation Y
            /// </summary>
            public float initialRotationY;
            
            //public float sprintSoundRange;
            
            /// <summary>
            /// Stamina
            /// </summary>
            public float stamina;
            //public float maxStamina;
            
            /// <summary>
            /// Is the player grounded
            /// </summary>
            public bool isGrounded;
            
            /// <summary>
            /// Is the player crouched
            /// </summary>
            public bool isCrouched;
            
            /// <summary>
            /// Is the player swimming
            /// </summary>
            public bool isSwimming;
            
            /// <summary>
            /// Is the swim stamina drain enabled
            /// </summary>
            public bool swimStaminaDrainBool;
            
            /// <summary>
            /// is the player climbing
            /// </summary>
            public bool isClimbing;
            
            /// <summary>
            /// is the player vaulting
            /// </summary>
            public bool isVaulting;

            // Some skill tree stuff
            //public float sprintStaminaDrainValue;
            //public float jumpingStaminaDrainValue;
            //public float climbingStaminaDrainValue;
            //public float swimmingStaminaDrainValue;
            //public float staminaRegenSpeed;
            //public float staminaGainForBloodLust;
            //public float healthGainForBloodLust;
            
            /// <summary>
            /// Player health
            /// </summary>
            public float playerHealth;
            
            /// <summary>
            /// Player position
            /// </summary>
            public Vector3 playerPosition;
            
            /// <summary>
            /// Cinemachine target yaw
            /// </summary>
            public float playerCinemachineTargetYaw;
            
            /// <summary>
            /// Cinemachine target pitch
            /// </summary>
            public float playerCinemachineTargetPitch;
           
        }
        
        /// <summary>
        /// Returns the save data as a string
        /// </summary>
        /// <returns></returns>
        public override string GetSaveDataAsString()
        {
            SaveDataAboutMyself();
            Debug.Log("Returning data " + myData + " will be sent as " + JsonUtility.ToJson(myData));
            return JsonUtility.ToJson(myData);
        }
        
    }
}
