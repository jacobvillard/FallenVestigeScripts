using System.Collections;
using Behaviours;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Player
{
    // WELCOME TO THE PLAYER COMMANDER REDO
    
    // TODO: Make use of the Unity input manager for keybinds

    /// <summary>
    /// Sets player behaviours and handles coroutines and effects for the player
    /// </summary>
    public class Player : MonoBehaviour
    {
        #region Variables
        
        // All variables are named aptly and do what they say on the tin
        [SerializeField] private Transform playerTransform; 
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float crouchSpeed = 2f;
        
        private float _walkSpeed = 6f;
        [SerializeField] private float slowedSpeed = 3f;
        [SerializeField] private float sprintSpeed = 9f;
        [SerializeField] private float playerSpeed;
        [SerializeField] private Vector3 playerVelocity;
        private float _gravity = -9.81f;
        [SerializeField] private float waterHeight;
        [SerializeField] private float playerHeight = 2f;
        [SerializeField] private float initialRotationY;
        [SerializeField] private float sprintSoundRange = 3f;
        [SerializeField] private float stamina = 100f;
        [SerializeField] private float maxStamina = 100f;
        private float _cameraRotationSpeed = 4f;

        [SerializeField] private bool isGrounded;
        [SerializeField] private bool isCrouched;
        private bool _canCrouch = true;
        [SerializeField] private bool isSwimming;
        [SerializeField] private bool swimStaminaDrainBool = true;
        [SerializeField] private bool isClimbing;
        [SerializeField] private bool isVaulting;
        [SerializeField] private bool isSlowed;
        private bool _grabbedClimbRotation;
        private bool _isHanging;
        private bool _isSprinting;

        [SerializeField] private float sprintStaminaDrainValue = 5f;
        [SerializeField] private float jumpingStaminaDrainValue = 5f;
        [SerializeField] private float climbingStaminaDrainValue = 5f;
        [SerializeField] private float swimmingStaminaDrainValue = 20f;
        [SerializeField] private float staminaRegenSpeed = 4f;

        [SerializeField] private float staminaGainForBloodLust;
        [SerializeField] private float healthGainForBloodLust;

        [SerializeField] private GameObject staminaUI;
        private Image _staminaUIImage; 
        [SerializeField] private float staminaBarLerpFadeDuration = 1f;

        private ColorAdjustments _playerVolumeColorAdjustments;
        private Volume _playerVolume;
        private Bloom _playerVolumeBloom;
        private ChromaticAberration _playerVolumeChromaticAberration;
        private Vignette _playerVolumeVignette;
        private Health _healthScript;
        
        #endregion
        
        #region EncapsulatedFields
        
        /// <summary>
        /// The transform of the player
        /// </summary>
        public Transform PlayerTransform
        {
            get => playerTransform;
            set => playerTransform = value;
        }
        
        /// <summary>
        /// The transform of the camera
        /// </summary>
        public Transform CameraTransform
        {
            get => cameraTransform;
            set => cameraTransform = value;
        }

        /// <summary>
        /// Crouch speed of the player
        /// </summary>
        public float CrouchSpeed
        {
            get => crouchSpeed;
            set => crouchSpeed = value;
        }

        /// <summary>
        /// Walk speed of the player
        /// </summary>
        public float WalkSpeed
        {
            get => _walkSpeed;
            set => _walkSpeed = value;
        }

        /// <summary>
        /// Sprint speed of the player
        /// </summary>
        public float SprintSpeed
        {
            get => sprintSpeed;
            set => sprintSpeed = value;
        }

        /// <summary>
        /// Player speed of the player
        /// </summary>
        public float PlayerSpeed
        {
            get => playerSpeed;
            set => playerSpeed = value;
        }
        
        /// <summary>
        /// Speed of the player when slowed
        /// </summary>
        public float SlowedSpeed
        {
            get => slowedSpeed;
            set => slowedSpeed = value;
        }
        

        /// <summary>
        /// Current velocity of the player
        /// </summary>
        public Vector3 PlayerVelocity
        {
            get => playerVelocity;
            set => playerVelocity = value;
        }

        /// <summary>
        /// Gravity of the player
        /// </summary>
        public float Gravity
        {
            get => _gravity;
            set => _gravity = value;
        }

        /// <summary>
        /// Water height of the player
        /// </summary>
        public float WaterHeight
        {
            get => waterHeight;
            set => waterHeight = value;
        }

        /// <summary>
        /// Height of the player
        /// </summary>
        public float PlayerHeight
        {
            get => playerHeight;
            set => playerHeight = value;
        }

        /// <summary>
        /// Initial rotation of the player
        /// </summary>
        public float InitialRotationY
        {
            get => initialRotationY;
            set => initialRotationY = value;
        }

        /// <summary>
        /// Sprint sound range of the player
        /// </summary>
        public float SprintSoundRange
        {
            get => sprintSoundRange;
            set => sprintSoundRange = value;
        }

        /// <summary>
        /// Stamina of the player
        /// </summary>
        public float Stamina
        {
            get => stamina;
            set => stamina = value;
        }

        /// <summary>
        /// Max stamina of the player
        /// </summary>
        public float MaxStamina
        {
            get => maxStamina;
            set => maxStamina = value;
        }

        /// <summary>
        /// Camera rotation speed of the player
        /// </summary>
        public float CameraRotationSpeed
        {
            get => _cameraRotationSpeed;
            set => _cameraRotationSpeed = value;
        }

        /// <summary>
        /// Is the player grounded
        /// </summary>
        public bool IsGrounded
        {
            get => isGrounded;
            set => isGrounded = value;
        }

        /// <summary>
        /// Is the player crouched
        /// </summary>
        public bool IsCrouched
        {
            get => isCrouched;
            set => isCrouched = value;
        }

        /// <summary>
        /// Can the player crouch
        /// </summary>
        public bool CanCrouch
        {
            get => _canCrouch;
            set => _canCrouch = value;
        }

        /// <summary>
        /// Is the player swimming
        /// </summary>
        public bool IsSwimming
        {
            get => isSwimming;
            set => isSwimming = value;
        }

        /// <summary>
        /// Flag to determine if the player is swimming and if it drains stamina
        /// </summary>
        public bool SwimStaminaDrainBool
        {
            get => swimStaminaDrainBool;
            set => swimStaminaDrainBool = value;
        }

        /// <summary>
        /// Is the player climbing
        /// </summary>
        public bool IsClimbing
        {
            get => isClimbing;
            set => isClimbing = value;
        }

        /// <summary>
        /// Is the player vaulting
        /// </summary>
        public bool IsVaulting
        {
            get => isVaulting;
            set => isVaulting = value;
        }

        /// <summary>
        /// Is player clamped on ladder
        /// </summary>
        public bool GrabbedClimbRotation
        {
            get => _grabbedClimbRotation;
            set => _grabbedClimbRotation = value;
        }

        /// <summary>
        /// Is the player hanging
        /// </summary>
        public bool IsHanging
        {
            get => _isHanging;
            set => _isHanging = value;
        }

        /// <summary>
        /// Is the player sprinting
        /// </summary>
        public bool IsSprinting
        {
            get => _isSprinting;
            set => _isSprinting = value;
        }

        /// <summary>
        /// The stamina drain value for sprinting
        /// </summary>
        public float SprintStaminaDrainValue
        {
            get => sprintStaminaDrainValue;
            set => sprintStaminaDrainValue = value;
        }

        /// <summary>
        /// Jumping stamina drain value
        /// </summary>
        public float JumpingStaminaDrainValue
        {
            get => jumpingStaminaDrainValue;
            set => jumpingStaminaDrainValue = value;
        }

        /// <summary>
        /// Climbing stamina drain value
        /// </summary>
        public float ClimbingStaminaDrainValue
        {
            get => climbingStaminaDrainValue;
            set => climbingStaminaDrainValue = value;
        }

        /// <summary>
        /// Swimming stamina drain value
        /// </summary>
        public float SwimmingStaminaDrainValue
        {
            get => swimmingStaminaDrainValue;
            set => swimmingStaminaDrainValue = value;
        }

        /// <summary>
        /// Stamina regeneration speed
        /// </summary>
        public float StaminaRegenSpeed
        {
            get => staminaRegenSpeed;
            set => staminaRegenSpeed = value;
        }

        /// <summary>
        /// Stamina gain for blood lust
        /// </summary>
        public float StaminaGainForBloodLust
        {
            get => staminaGainForBloodLust;
            set => staminaGainForBloodLust = value;
        }

        /// <summary>
        /// Health gain for blood lust
        /// </summary>
        public float HealthGainForBloodLust
        {
            get => healthGainForBloodLust;
            set => healthGainForBloodLust = value;
        }

        /// <summary>
        /// Stamina UI gameobject for the player
        /// </summary>
        public GameObject StaminaUI
        {
            get => staminaUI;
            set => staminaUI = value;
        }

        /// <summary>
        /// Stamina UI image for the player
        /// </summary>
        public Image StaminaUIImage
        {
            get => _staminaUIImage;
            set => _staminaUIImage = value;
        }

        /// <summary>
        /// Color adjustments for the player volume
        /// </summary>
        public ColorAdjustments PlayerVolumeColorAdjustments
        {
            get => _playerVolumeColorAdjustments;
            set => _playerVolumeColorAdjustments = value;
        }

        /// <summary>
        /// Vignette for the player volume
        /// </summary>
        public Vignette PlayerVolumeVignette
        {
            get => _playerVolumeVignette;
            set => _playerVolumeVignette = value;
        }

        /// <summary>
        /// Reference to the player health script
        /// </summary>
        public Health HealthScript
        {
            get => _healthScript;
            set => _healthScript = value;
        }

        /// <summary>
        /// Is the player slowed
        /// </summary>
        public bool IsSlowed
        {
            get => isSlowed;
            set => isSlowed = value;
        }

        #endregion

        /// <summary>
        /// Initialises the player and sets the behaviours for the player
        /// </summary>
        private void Awake()
        {
            // Set the player health behaviours
            _healthScript = GetComponent<Health>();
            _healthScript.SetDamageBehaviour(new PlayerDamageBehaviour());
            _healthScript.SetDeathBehaviour(new PlayerDeathBehaviour());
            _healthScript.SetRegenerationBehaviour(new PlayerRegenerationBehaviour());
            _healthScript.SetHealBehaviour(new PlayerHealBehaviour());
            _healthScript.SetImmunityFrameBehaviour(new PlayerImmunityFrameBehaviour());

            //Set player variables
            playerTransform = transform;
            var tempCam = GameObject.Find("CineMachineCamRoot");
            cameraTransform = tempCam.transform;
            _staminaUIImage = staminaUI.GetComponent<Image>();
            _playerVolume = GetComponentInChildren<Volume>();
        
            //det the player volume to the player
            if (_playerVolume) 
            {
                if (_playerVolume.profile.TryGet(out ColorAdjustments colorAdjustments)) 
                {
                    _playerVolumeColorAdjustments = colorAdjustments;
                }
                if (_playerVolume.profile.TryGet(out Vignette vignette)) 
                {
                    _playerVolumeVignette = vignette;
                }
                if (_playerVolume.profile.TryGet(out Bloom bloom)) 
                {
                    _playerVolumeBloom = bloom;
                }
                if (_playerVolume.profile.TryGet(out ChromaticAberration chromaticAberration)) 
                {
                    _playerVolumeChromaticAberration = chromaticAberration;
                }
            
                SetDamagedPostProcessing(false);
            }
            else 
            {
                Debug.LogWarning("COULD NOT GET PLAYER VOLUME");
            }
        
        }

        // Place all coroutines etc here. Commands are not MonoBehaviours and as a result cannot call coroutines
    
        /// <summary>
        /// Used to the swim state of the player
        /// </summary>
        /// <param name="swimState">The swim state</param>
        /// <param name="waterLevel">The level of the water on the y</param>
        /// <param name="swimDrainsStamina">Flag to determine if swimming here drains stamina</param>
        public void SetSwimState(bool swimState, float waterLevel, bool swimDrainsStamina)
        {
            isSwimming = swimState;
            waterHeight = waterLevel;
            swimStaminaDrainBool = swimDrainsStamina;
        }
    
        /// <summary>
        /// Handles the vaulting of the player from one position to another
        /// </summary>
        /// <param name="targetPosition">Position B</param>
        /// <param name="duration">How long it takes to vault</param>
        /// <param name="player">The player script</param>
        /// <returns>Nothing</returns>
        public IEnumerator LerpVault(Vector3 targetPosition, float duration, Player player) 
        {
            targetPosition.y += player.playerHeight / 2;
            var startPosition = transform.position;
            float time = 0;

            while (time < duration) {
                transform.position = Vector3.Lerp(startPosition, targetPosition, time / duration);
                time += Time.deltaTime;
                yield return null;
            }
       
            transform.position = targetPosition;
            player.isVaulting = false;
        }
    
        /// <summary>
        /// Fades the stamina UI in and out
        /// </summary>
        /// <param name="fadeIn">Flag for if the stamina bar is to be faded in</param>
        /// <returns></returns>
        public IEnumerator FadeUI(bool fadeIn) 
        {
            var targetAlpha = fadeIn ? 1f : 0f;
            var elapsedTime = 0f;

            //Activate stamina UI for fade-in
            if (fadeIn) 
            {
                staminaUI.SetActive(true);

                //Set the initial alpha to 0
                var color = _staminaUIImage.color;
                color.a = 0f;
                _staminaUIImage.color = color;
            }
        
            var startAlpha = _staminaUIImage.color.a;

            while (elapsedTime < staminaBarLerpFadeDuration) 
            {
                elapsedTime += Time.deltaTime;
                var color = _staminaUIImage.color;
                color.a = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / staminaBarLerpFadeDuration);
                _staminaUIImage.color = color;
                yield return null;
            }
        
            // Ensure final alpha is set
            var finalColor = _staminaUIImage.color;
            finalColor.a = targetAlpha;
            _staminaUIImage.color = finalColor;

            // Deactivate stamina UI after fade-out
            if (!fadeIn) staminaUI.SetActive(false);
        }
    
        /// <summary>
        /// Activate Post Processing effects being Chromatic Aberration and Bloom
        /// </summary>
        /// <param name="active">Flag to set the post processing effects on or off</param>
        public void SetDamagedPostProcessing(bool active) 
        {
            _playerVolumeChromaticAberration.active = active;
            _playerVolumeBloom.active = active;
        }
    
        /// <summary>
        /// Applies saturation post processing to the player
        /// </summary>
        public void Saturation() 
        {
            if (!_playerVolumeColorAdjustments) return;
            if (_healthScript.CurrentHealth <= 0) {
                // If health is 0 or less, player is dead and saturation is -100 (max reduction)
                _playerVolumeColorAdjustments.saturation.Override(-100f);
            } 
            else if (_healthScript.CurrentHealth >= _healthScript.MaxHealth) {
                // If health is at max, player is full health and saturation is 0 (default)
                _playerVolumeColorAdjustments.saturation.Override(0f);
            } 
            else {
                // Default case: Calculate saturation based on current health
                var healthSat = (_healthScript.MaxHealth - _healthScript.CurrentHealth) * -1f;
                _playerVolumeColorAdjustments.saturation.Override(healthSat);
            }
        }
    }
}