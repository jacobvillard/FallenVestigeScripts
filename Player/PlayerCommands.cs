using Enemies;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;

namespace Player
{
    /// <summary>
    /// Command that handles the movement for the player
    /// </summary>
    public class MovementCommandPlayer : ICommandPlayer
    {
        private CharacterController _characterController;
        
        public MovementCommandPlayer(CharacterController characterController)
        {
            _characterController = characterController;
        }
        
        /// <summary>
        /// Handles the player movement
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {
            player.IsGrounded = _characterController.isGrounded;
        
            var playerVelocity = player.PlayerVelocity;
            
            if (player.IsGrounded && playerVelocity.y < 0)
            {
                playerVelocity.y = 0f;
            }
        
            playerVelocity.y += player.Gravity * Time.deltaTime;
            player.PlayerVelocity = playerVelocity;
            
            var move = player.transform.right * Input.GetAxisRaw("Horizontal") + player.transform.forward * Input.GetAxisRaw("Vertical");
            move.Normalize();
            move *= player.PlayerSpeed;
            move.y = player.PlayerVelocity.y;
            if (_characterController.enabled) {
                _characterController.Move(move * Time.deltaTime);
            }
            else {
                Debug.LogWarning("Attempted to move character controller when it was disabled");
            }
                
        
        
        
            // Add emit sound here
        }

       
    }

    /// <summary>
    /// Command that handles the jumping for the player
    /// </summary>
    public class JumpCommandPlayer : ICommandPlayer
    {
        private readonly float _jumpHeight = 0.5f; 
        CharacterController _characterController;
            
        /// <summary>
        /// Handles the player jumping
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {
            _characterController ??= player.GetComponent<CharacterController>();
            var playerVelocity = player.PlayerVelocity;
            if (player.IsGrounded && Input.GetKey(KeyCode.Space))
            {
                if(IsOnSteepSlope(player))return;
                playerVelocity.y = Mathf.Sqrt(_jumpHeight * -2f * player.Gravity);
            }
            player.PlayerVelocity = playerVelocity;
        }
        
        
        /// <summary>
        /// Checks if the player is on a steep slope and prevents jumping if true.
        /// </summary>
        /// <param name="player">The player script</param>
        /// <returns>True if the player is on a steep slope, false otherwise</returns>
        /// https://stackoverflow.com/questions/73145116/how-to-fix-character-controller-jumping-up-steep-slopes
        private bool IsOnSteepSlope(Player player)
        {
            if (Physics.Raycast(player.transform.position, Vector3.down, out RaycastHit hit, 1.2f)) 
            {
                var slopeAngle = Vector3.Angle(hit.normal, Vector3.up);
                //Debug.Log(slopeAngle + " / " + characterController.slopeLimit);
                return slopeAngle > _characterController.slopeLimit;
            }
            //Raycast didnt hit anything
            return true;
        }
    }

    /// <summary>
    /// Command that handles the sprinting for the player
    /// </summary>
    public class SprintCommandPlayer : ICommandPlayer
    {
        
        private bool _canSprint = true;
        
        /// <summary>
        /// Handles the player sprinting
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {

            // Here if we want to prevent instant sprinting after complete stamina loss to prevent stamina bar flickering
            if (!_canSprint && player.Stamina >= 5f)
            {
                _canSprint = true;
            }
        
            if (!_canSprint)
            {
                return;
            }
        
            if (player.Stamina == 0f)
            {
                _canSprint = false;
            }

            // Determine if the player is sprinting
            player.IsSprinting =
                Input.GetKey(KeyCode.LeftShift) && (Mathf.Abs(Input.GetAxis("Horizontal")) > 0 ||
                                                    Mathf.Abs(Input.GetAxis("Vertical")) > 0)
                                                && player.Stamina > 0
                                                && _canSprint
                                                && !player.IsCrouched
                                                && !player.IsSlowed;
        
            // Assign the speed of the player based on the current state
            player.PlayerSpeed = player.IsSlowed ? player.SlowedSpeed : 
                player.IsSprinting ? player.SprintSpeed :
                player.IsCrouched ? player.CrouchSpeed :
                player.WalkSpeed;
        
            var animator = GameManager.Instance.armsAnimator;
            if (player.IsSprinting)
            {
                animator.SetBool("Sprinting", true);
                EmitSound(player.SprintSoundRange, player);
            }
            else 
            {
                animator.SetBool("Sprinting", false);
            }
        }
    
        /// <summary>
        /// Emits a sound whilst sprinting
        /// </summary>
        /// <param name="soundRange">The range that the player can be heard from whilst sprinting</param>
        /// <param name="player">The player script</param>
        private void EmitSound(float soundRange, Player player)
        {
            ICommandPlayer emitSoundCommandPlayer = new EmitSoundCommandPlayer(soundRange);
            emitSoundCommandPlayer.Execute(player);
        }
    }

    /// <summary>
    /// Command that handles the Camera Look Around for the player
    /// </summary>
    public class LookAroundCommandPlayer : ICommandPlayer
    {
        private float _cinemachineTargetPitch;
        private float _cinemachineTargetYaw;
        private readonly float _camClamp;

        
        
        /// <summary>
        /// Constructor for the LookAroundCommandPlayer
        /// </summary>
        /// <param name="camClamp">The amount that the camera is clamped by</param>
        public LookAroundCommandPlayer(float camClamp)
        {
            _camClamp = camClamp;
        }

        /// <summary>
        /// Cinemachine target pitch
        /// </summary>
        public float CinemachineTargetPitch
        {
            get => _cinemachineTargetPitch;
            set => _cinemachineTargetPitch = value;
        }

        /// <summary>
        /// Cinemachine target yaw
        /// </summary>
        public float CinemachineTargetYaw
        {
            get => _cinemachineTargetYaw;
            set => _cinemachineTargetYaw = value;
        }

        /// <summary>
        /// Handles the player looking around
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {
            if (GameManager.Instance == null)
            {
                return;
            }

            // Prevent the player from looking around when in UIs or the game is paused
            if (GameManager.Instance.gameIsPaused || GameManager.Instance.inSettings || GameManager.Instance.inInventoryWheel || GameManager.Instance.inFullscreenWatchUi 
                || GameManager.Instance.inDeathScreenUI || GameManager.Instance.inSleepMenu || GameManager.Instance.inGameEndUI || GameManager.Instance.playerIsDead 
                || GameManager.Instance.inDecoderUI)
            {
                return;
            }
        
            _cinemachineTargetPitch += Input.GetAxis("Mouse Y") * player.CameraRotationSpeed;
            _cinemachineTargetYaw += Input.GetAxis("Mouse X") * player.CameraRotationSpeed;
        
            _cinemachineTargetPitch = Mathf.Clamp(_cinemachineTargetPitch, -_camClamp, _camClamp);
            
            
            player.CameraTransform.localRotation = Quaternion.Euler(-_cinemachineTargetPitch, 0.0f, 0.0f);
        
            player.transform.rotation = Quaternion.Euler(0f, _cinemachineTargetYaw, 0f);
            //Debug.Log(player.cameraRotationSpeed);
        }
    }

    /// <summary>
    /// Command that handles the crouching for the player
    /// </summary>
    public class CrouchCommandPlayer : ICommandPlayer
    {
        private Vector3 _targetScale;
        private readonly float _scaleTransitionSpeed;
        private readonly float _crouchedHeight;
        private readonly float _standingHeight;

        /// <summary>
        /// Constructor for the CrouchCommandPlayer
        /// </summary>
        /// <param name="targetScale">The scale we make the player when crouched</param>
        /// <param name="scaleTransitionSpeed">The speed of the Lerp</param>
        /// <param name="crouchedHeight">The height of the player when crouched</param>
        /// <param name="standingHeight">The height of the player when standing</param>
        public CrouchCommandPlayer(Vector3 targetScale, float scaleTransitionSpeed, float crouchedHeight, float standingHeight)
        {
            _targetScale = targetScale;
            _scaleTransitionSpeed = scaleTransitionSpeed;
            _crouchedHeight = crouchedHeight;
            _standingHeight = standingHeight;
        }

        /// <summary>
        /// Handles the player crouching
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {
            player.transform.localScale = Vector3.Lerp(player.transform.localScale, _targetScale, _scaleTransitionSpeed * Time.deltaTime);

            if (Input.GetKeyDown(KeyCode.LeftControl) && player.CanCrouch)
            {
                player.IsCrouched = !player.IsCrouched;
                if (player.IsCrouched)
                {
                    _targetScale = new Vector3(1, _crouchedHeight, 1);
                }
                else
                {
                    float raycastDistance = 0;
                    Vector3 rayOrigin = default;

                    raycastDistance = 1f - _crouchedHeight + 0.1f;
                    rayOrigin = player.transform.position + Vector3.up * _crouchedHeight;

                    if (Physics.Raycast(rayOrigin, Vector3.up, raycastDistance))
                    {
                        player.IsCrouched = true;
                    }
                    else
                    {
                        _targetScale = new Vector3(1f, _standingHeight, 1f);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Command that handles the swimming for the player
    /// </summary>
    public class SwimCommandPlayer : ICommandPlayer
    {
        private float _swimOffset;
        private float _swimLerpDuration;
        private float _waterPullForce;
        
        /// <summary>
        /// Constructor for the SwimCommandPlayer
        /// </summary>
        /// <param name="swimOffset">The offset for swimming</param>
        /// <param name="swimLerpDuration">The lerp duration</param>
        /// <param name="waterPullForce">The pull force of the current</param>
        public SwimCommandPlayer(float swimOffset, float swimLerpDuration, float waterPullForce)
        {
            _swimOffset = swimOffset;
            _swimLerpDuration = swimLerpDuration;
            _waterPullForce = waterPullForce;
        }
       
        /// <summary>
        /// Handles the player swimming
        /// </summary>
        /// <param name="player">The player swimming</param>
        public void Execute(Player player)
        {
            player.Gravity = player.IsSwimming ? 0 : -9.81f;
            var playerVelocity = player.PlayerVelocity;
            
            if (player.IsSwimming) 
            {
                
                playerVelocity.y = Mathf.Lerp(player.PlayerVelocity.y, 0, Time.deltaTime * _swimLerpDuration); // Lerp y
            
                if (player.transform.position.y > player.WaterHeight + _swimOffset) 
                {
                    playerVelocity.y = _waterPullForce;  // water pull
                }
            }
            player.PlayerVelocity = playerVelocity;
        }
    }

    /// <summary>
    /// Command that handles the vaulting for the player
    /// </summary>
    public class VaultCommandPlayer : ICommandPlayer
    {
        private float _vaultableHeight;
        private float _vaultableLerpDuration;
        private float _playerRadius;

        private LayerMask _vaultLayer;
    
        /// <summary>
        /// Constructor for the VaultCommandPlayer
        /// </summary>
        /// <param name="vaultableHeight">The height that the player can vault to</param>
        /// <param name="vaultableLerpDuration">The duration of the Lerp</param>
        /// <param name="playerRadius">The radius of the player</param>
        public VaultCommandPlayer(float vaultableHeight, float vaultableLerpDuration, float playerRadius)
        {
            _vaultableHeight = vaultableHeight;
            _vaultableLerpDuration = vaultableLerpDuration;
            _playerRadius = playerRadius;
            _vaultLayer = LayerMask.NameToLayer("Vault");
        }
    
        /// <summary>
        /// Handles the vaulting for the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {
            if (Input.GetKeyDown(KeyCode.Space) && (Physics.Raycast(player.CameraTransform.position, player.CameraTransform.forward, 
                    out var firstHit, 1f, 1 << _vaultLayer)))
            {
                Debug.DrawRay(player.CameraTransform.position, player.CameraTransform.forward * firstHit.distance, Color.green, 2f); // Successful hit
                
                var secondRayOrigin = firstHit.point +
                                      (player.PlayerTransform.forward * _playerRadius) +
                                      Vector3.up * (_vaultableHeight * player.PlayerHeight);
                
                if (Physics.Raycast(
                        secondRayOrigin, Vector3.down, out var secondHit, player.PlayerHeight))
                {
                    Debug.DrawRay(secondRayOrigin, Vector3.down * secondHit.distance, Color.blue, 2f); // Successful hit

                    player.IsVaulting = true;
                    player.StartCoroutine(player.LerpVault(secondHit.point, _vaultableLerpDuration, player));
                    var animator = GameManager.Instance.armsAnimator;
                    animator.SetTrigger("Vault");
                }
                else {
                    Debug.DrawRay(secondRayOrigin, Vector3.down * player.PlayerHeight, Color.red, 2f); // Failed second raycast
                
                }
            }
        }
    }

    /// <summary>
    /// Command that handles the climbing for the player
    /// </summary>
    public class ClimbCommandPlayer : ICommandPlayer
    {
        private float _climbingSpeed;
    
        /// <summary>
        /// Constructor for the ClimbCommandPlayer
        /// </summary>
        /// <param name="climbingSpeed">The speed at which the player can climb</param>
        public ClimbCommandPlayer(float climbingSpeed)
        {
            _climbingSpeed = climbingSpeed;
        }

        /// <summary>
        /// Handles the player climbing
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {
            if (player.IsClimbing)
            {
                var playerVelocity = player.PlayerVelocity;
                
                if (Input.GetKey(KeyCode.W))
                {
                    playerVelocity.y = _climbingSpeed;
                }

                /*
                player.IsHanging = Input.GetKey(KeyCode.LeftShift);
                player.Gravity = player.IsHanging ? 0f : -9.81f;

                if (player.IsHanging)
                {
                    playerVelocity.y = 0f;
                }*/
                
                player.PlayerVelocity = playerVelocity;
            }
        }
    }

    /// <summary>
    /// Command that handles the emitting of sound for the player
    /// </summary>
    public class EmitSoundCommandPlayer : ICommandPlayer
    {
        private float _soundRange;
    
        /// <summary>
        /// Constructor for the EmitSoundCommandPlayer
        /// </summary>
        /// <param name="soundRange">The range at which the sound can be heard from</param>
        public EmitSoundCommandPlayer(float soundRange)
        {
            _soundRange = soundRange;
        }

        /// <summary>
        /// Handles the player emitting a sound
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {
            //Retrieve a list of colliders within the sound range of player
            var hitColliders = Physics.OverlapSphere(player.PlayerTransform.position, _soundRange);
        
            //Debug.Log($"Emitted a sound at range {_soundRange}");
        
            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.gameObject.layer == 7)
                {
                    var enemy = hitCollider.GetComponent<EnemyStateMachine>();
                    if (!enemy)
                    {
                        return;
                    }
                    enemy.HearSound();
                }
            }
        }
    }

    /// <summary>
    /// Command that handles the stamina for the player
    /// </summary>
    public class StaminaCommandPlayer : ICommandPlayer
    {
        private bool _sprintingDrainsStamina;   // True
        private bool _jumpingDrainsStamina;     // True
        private bool _climbingDrainsStamina;    // False
        private bool _swimmingDrainsStamina;    // True
        private bool _isSprintSoundPlaying;
    
        private float _staminaTimeToRegen;      // 0.1f
        private float _staminaRegenTimer;
    
        private const float MaxStaminaUIWidth = 1920f;
        private bool _isStaminaUIVisible;
        private Coroutine _fadeCoroutine;

        /// <summary>
        /// Constructor for the StaminaCommandPlayer
        /// </summary>
        /// <param name="sprintingDrainsStamina">Flag for if sprinting drains stamina</param>
        /// <param name="jumpingDrainsStamina">Flag for if jumping drains stamina</param>
        /// <param name="climbingDrainsStamina">Flag for if climbing drains stamina</param>
        /// <param name="swimmingDrainsStamina">Flag for if swimming drains stamina</param>
        /// <param name="staminaTimeToRegen">The interval it takes to regenerate stamina</param>
        public StaminaCommandPlayer(bool sprintingDrainsStamina, bool jumpingDrainsStamina, bool climbingDrainsStamina, 
            bool swimmingDrainsStamina, float staminaTimeToRegen)
        {
            _sprintingDrainsStamina = sprintingDrainsStamina;
            _jumpingDrainsStamina = jumpingDrainsStamina;
            _climbingDrainsStamina = climbingDrainsStamina;
            _swimmingDrainsStamina = swimmingDrainsStamina;
        
            _staminaTimeToRegen = staminaTimeToRegen;
        }
    
        /// <summary>
        /// Handles the player stamina
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {
            //Main Stamina drain checks
            if (player.IsSprinting && _sprintingDrainsStamina && !player.IsSwimming) 
            {
            
                player.Stamina = Mathf.Clamp(player.Stamina - player.SprintStaminaDrainValue * Time.deltaTime, 0.0f, player.MaxStamina);
                _staminaRegenTimer = 0.0f;
            
                //Audio
                if (!_isSprintSoundPlaying)
                {
                    //AudioManager.Instance.Play(AudioManager.Instance.sounds[3]);
                    AudioManager.Instance.PlaySoundByName("Running", 1, null);
                    _isSprintSoundPlaying = true;
                }
            }
            else if (player.IsClimbing && _climbingDrainsStamina) 
            {
                player.Stamina = Mathf.Clamp(player.Stamina - player.ClimbingStaminaDrainValue * Time.deltaTime, 0.0f, player.MaxStamina);
                _staminaRegenTimer = 0.0f;
            }
            // Not really sure what the third check in the if is for? Can it not just use the swimmingDrainsStamina bool?
            else if (player.IsSwimming && _swimmingDrainsStamina && player.SwimStaminaDrainBool) 
            {
                player.Stamina = Mathf.Clamp(player.Stamina - player.SwimmingStaminaDrainValue * Time.deltaTime, 0.0f, player.MaxStamina);
                _staminaRegenTimer = 0.0f;
            }
            else if (player.Stamina < player.MaxStamina && !player.IsSwimming)
            {
                //regen
                if (_staminaRegenTimer >= _staminaTimeToRegen) 
                {
                    player.Stamina = Mathf.Clamp(player.Stamina + player.StaminaRegenSpeed * Time.deltaTime, 0.0f, player.MaxStamina);
                }
                else 
                {
                    _staminaRegenTimer += Time.deltaTime;
                }
            }

            if (player.IsSwimming && player.Stamina <= 0f)
            {
                Health playerHealth = player.HealthScript;
                playerHealth.Damage(25f, Vector3.zero);
            }
            
            //Stop the stamina sound if not sprinting
            if (!player.IsSprinting && _isSprintSoundPlaying)
            {
                AudioManager.Instance.StopPlay("Running");
                //AudioManager.Instance.StopPlay("Stamina");
                _isSprintSoundPlaying = false;
            }  
        
            StaminaShowBar(player);
            //SetStaminaVignette(player);
        }

        /// <summary>
        /// Handles the stamina UI for the player
        /// </summary>
        /// <param name="player">The player script</param>
        private void StaminaShowBar(Player player)
        {
            // Update the stamina UI
            var staminaPercentage = player.Stamina / player.MaxStamina;
            var newWidth = staminaPercentage * MaxStaminaUIWidth;
            player.StaminaUIImage.rectTransform.sizeDelta = new Vector2(newWidth, player.StaminaUIImage.rectTransform.sizeDelta.y);

            switch (staminaPercentage)
            {
                // Fade the stamina UI in and out
                case < 0.5f when !player.StaminaUI.activeSelf:
                {
                    if (_fadeCoroutine != null && _isStaminaUIVisible) player.StopCoroutine(_fadeCoroutine);
                    _fadeCoroutine = player.StartCoroutine(player.FadeUI(true));
                    _isStaminaUIVisible = true;
                    break;
                }
                case >= 0.5f when player.StaminaUI.activeSelf:
                {
                    _isStaminaUIVisible = false;
                    if (_fadeCoroutine != null && !_isStaminaUIVisible) player.StopCoroutine(_fadeCoroutine);
                    _fadeCoroutine = player.StartCoroutine(player.FadeUI(false));
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Command that handles the vignette for the player
    /// </summary>
    public class VignetteCommandPlayer : ICommandPlayer
    {
        private readonly float _playerVolumeVignetteMaxValue = 0.2f;
        
        /// <summary>
        /// Handles the player vignette
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {
            if (!player.PlayerVolumeVignette)
            {
                return;
            }
            if (player.Stamina <= 0f) 
            {
                // If stamina is 0, player is out of breath and vignette is max
                player.PlayerVolumeVignette.intensity.Override(_playerVolumeVignetteMaxValue);
            } 
            else if (player.Stamina >= player.MaxStamina) 
            {
                // If stamina is max, vignette is 0 (default)
                player.PlayerVolumeVignette.intensity.Override(0f);
            } 
            else 
            {
                // Default case: Calculate vignette intensity based on current stamina
                var staminaIntensity = (player.MaxStamina - player.Stamina) / player.MaxStamina * _playerVolumeVignetteMaxValue;
                player.PlayerVolumeVignette.intensity.Override(staminaIntensity);
            }
        }
    }

    /// <summary>
    /// Handles the bloodlust command for the player
    /// </summary>
    public class BloodLustCommandPlayer : ICommandPlayer
    {
        /// <summary>
        /// Handles the player bloodlust
        /// </summary>
        /// <param name="player">The player script</param>
        public void Execute(Player player)
        {
            player.Stamina += player.StaminaGainForBloodLust;
            if (player.Stamina > player.MaxStamina)
            {
                player.Stamina = player.MaxStamina;
            }
        
            player.HealthScript.Heal(player.HealthGainForBloodLust);
        }
    }

    /// <summary>
    /// Base decorator class for the player commands
    /// </summary>
    public abstract class CommandPlayerDecorator : ICommandPlayer
    {
        private ICommandPlayer decoratedCommandPlayer;

        /// <summary>
        /// Base constructor for the CommandPlayerDecorator
        /// </summary>
        /// <param name="decoratedCommandPlayer">The decorated command</param>
        protected CommandPlayerDecorator(ICommandPlayer decoratedCommandPlayer)
        {
            this.decoratedCommandPlayer = decoratedCommandPlayer;
        }
    
        /// <summary>
        /// Handles the decorated player command
        /// </summary>
        /// <param name="player">The player script</param>
        public virtual void Execute(Player player)
        {
            decoratedCommandPlayer.Execute(player);
        }
    }
}