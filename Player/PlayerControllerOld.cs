//[Obsolete]

/*
using System.Collections;
using Cinemachine;
using Enemies;
using Inventory;
using Managers;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Players controls, stamina & health
/// </summary>
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
// Removed IDamageable reference, as it causes old logic to run and immediate death, peculiar.
public class PlayerController : MonoBehaviour {
    private CharacterController _characterController;
    
    //Values
    [Header("Movement Speeds")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 5.5f;
    public float crouchedSpeed = 2f;
    public float proneSpeed = 1f;
    public float swimSpeed = 3f;
    public float jumpPower = 4f;
    public float gravityValue = 9.81f;
    
    //Keybinds
    [Space(10)]
    [Header("Keybinds")]
    public KeyCode sprint = KeyCode.LeftShift;
    public KeyCode crouch = KeyCode.C;
    public KeyCode prone = KeyCode.Z;
    public KeyCode jump = KeyCode.Space;
    public KeyCode vault = KeyCode.Space;
    
    //Crouching
    [Space(10)]
    [Header("Crouching/Proning")]
    public float standingHeight = 1f;
    public float crouchedHeight = 0.5f;
    public float proneHeight = 0.2f;
    [Tooltip("How quickly to scale between crouch and standing up")]
    public float scaleTransitionSpeed = 10f;
    public bool canCrouch;
    
    //Swimming
    [Space(10)]
    [Header("Swimming")]
    [FormerlySerializedAs("_swimming")] public bool swimming;
    public float waterHeight;
    [Tooltip("The offset you want the player to swim at")]
    public float swimOffest = 0.16f;
    [Tooltip("How long it takes to lerp the y into the water")]
    public float swimLerpDuration = 0.5f;
    [Tooltip("How quickly you are pulled to the desired height")]
    public float waterPullForce = -5f;
    
    private GameObject _playerCamera;
    private float _playerSpeed;
    private Vector3 _playerVelocity;
    
    public Vector3 PlayerVelocity => _playerVelocity;
    
    public float yDir;
    private bool _groundedPlayer;
    public bool _crouched;
    private bool _prone;
    private bool _Climbing;
    private bool _Sprinting;
    private Vector3 _targetScale;

    //Climbing
    [Space(10)]
    [Header("Climbing")]
    private int _vaultLayer;
    private float _playerHeight = 2f;
    private float _playerRaduis = 0.5f;
    
    public float vaultableHeight = 0.6f;
    public float vaultableLerpDuration = 0.5f;
    
    private bool _climbingSurface;

    //Stamina
    [Space(10)]
    [Header("Stamina")]
    public float stamina = 100f;
    [FormerlySerializedAs("MaxStamina")] public float maxStamina = 100.0f;
    public bool sprintingStaminaDrain = true;
    public float sprintStaminaDrain = 5f;
    public bool jumpingStaminaDrain = true;
    public float jumpStaminaDrain = 5f;
    public bool climbingStaminaDrain = true;
    public float climbStaminaDrain = 5f;
    public bool swimmingStaminaDrain = true;
    public float swimStaminaDrain = 5f;
    public float staminaRegenSpeed = 4f;
    public float staminaTimeToRegen = 0.1f;
    private float StaminaRegenTimer;
    
    [SerializeField] private GameObject staminaUI; 
    private Image _staminaUIImage; 
    private const float MaxStaminaUIWidth = 1920f;
    [SerializeField] private float staminaBarLerpedFadeDuration = 1f; 
    private Coroutine _fadeCoroutine;
    private bool _isStaminaUIVisible;

    //Stamina
    [Space(10)]
    [Header("Stamina")]
    [SerializeField]private float staminaHealthDrain = 10f;
    [SerializeField]private float healthDamageTimer;
    [SerializeField]private float healthDamageInterval = 1f;
    
    //Health
    [Space(10)]
    [Header("Health")]
    private float _maxHealth = 100f;
    public float MaxHealth{
        get => _maxHealth; 
        set => _maxHealth = value; 
    }
    
    [SerializeField]private float healthRegen = 5f;
    [SerializeField]private float healthRegenTimer;
    [SerializeField]private float healthRegenInterval = 5f;
    public float HealthRegenInterval {
        get => healthRegenInterval; 
        set => healthRegenInterval = value; 
    }

    [Header("Cosmetics and sound fx")] 
    [SerializeField]private Sprite damagedFX;
    [SerializeField]private float damagedTimeOnScreen;
    [SerializeField]private float damagedFadeOutTime;

    [SerializeField] private float sprintSoundRange = 3f;
    public float SprintSoundRange {
        get => sprintSoundRange; 
        set => sprintSoundRange = value; 
    }
    
    [SerializeField] private Volume playerVolume;
    [SerializeField] private ColorAdjustments playerVolumeColorAdjustments;
    [SerializeField] private Vignette playerVolumeVignette;
    [SerializeField] private Bloom playerVolumeBloom;
    [SerializeField] private ChromaticAberration playerVolumeChromaticAberration;
    [SerializeField] private float playerVolumeVignetteMaxValue = 0.2f;

    private bool swimStaminaDrainBool = true;
    
    [Space(10)]
    [Header("iframes")] 
    [SerializeField] private float iframesDuration = 0.9f; 
    private bool _iframes;

    //Blood lust values
    public float staminaGainBL;
    public float healthGainBL;
    public float toughAsNailsModifier;


    /// <summary>
    /// Sets the appropriate values for the player
    /// </summary>
    private void Start() {
        playerVolume = GetComponentInChildren<Volume>();
        if (playerVolume) {
            if (playerVolume.profile.TryGet(out ColorAdjustments colorAdjustments)) {
                playerVolumeColorAdjustments = colorAdjustments;
            }
            if (playerVolume.profile.TryGet(out Vignette vignette)) {
                playerVolumeVignette = vignette;
            }
            if (playerVolume.profile.TryGet(out Bloom bloom)) {
                playerVolumeBloom = bloom;
            }
            if (playerVolume.profile.TryGet(out ChromaticAberration chromaticAberration)) {
                playerVolumeChromaticAberration = chromaticAberration;
            }
            
            SetDamagedPostProcessing(false);

        }
        else {
            Debug.LogWarning("COULD NOT GET PLAYER VOLUME");
        }
        
        _staminaUIImage = staminaUI.GetComponent<Image>();
        _characterController = GetComponent<CharacterController>();
        _playerCamera = GetComponentInChildren<Camera>().gameObject;
        _targetScale = transform.localScale;
        _vaultLayer = LayerMask.NameToLayer("Vault");
        _playerHeight = _characterController.height;
        _playerRaduis = _characterController.radius;
        Health = _maxHealth;
    }

    /// <summary>
    /// Calls upon the movement, camera controls, crouching, vaulting, swimming and stamina functions
    /// </summary>
    private void Update() {
        Movement();
        CameraControls();
        Crouch();
        Vault();
        Swim();
        Stamina();
        Healing();
    }

    #region Healing

    /// <summary>
    /// Heals the player over time
    /// </summary>
    private void Healing() {
        //Health regen
        if (Health < _maxHealth && !(Health >= _maxHealth) ) {
            if (healthRegenTimer >= healthRegenInterval) {
                Health += healthRegen;
                Saturation();
                healthRegenTimer = 0f; 
            }
            else {
                healthRegenTimer += Time.deltaTime; 
            }
            UpdateHealthBar();
        }
        else {
            healthRegenTimer = 0f;
        }
    }

    /// <summary>
    /// Changes saturation
    /// </summary>
    private void Saturation() {
        if (!playerVolumeColorAdjustments) return;
        if (Health <= 0) {
            // If health is 0 or less, player is dead and saturation is -100 (max reduction)
            playerVolumeColorAdjustments.saturation.Override(-100f);
        } 
        else if (Health >= _maxHealth) {
            // If health is at max, player is full health and saturation is 0 (default)
            playerVolumeColorAdjustments.saturation.Override(0f);
        } 
        else {
            // Default case: Calculate saturation based on current health
            var healthSat = (_maxHealth - Health) * -1f;
            playerVolumeColorAdjustments.saturation.Override(healthSat);
        }
    }
    
    /// <summary>
    /// Update the health UI
    /// </summary>
    private void UpdateHealthBar() {
        var healthPercentage = Health / _maxHealth;
        GameManager.Instance.RadialUpdate(0, healthPercentage);
    }

  

    #endregion

    #region Stamina

    private bool isSprintSoundPlaying;

    /// <summary>
    /// Controls the stamina drain, regen and health damage
    /// </summary>
    /// <param name="swimStaminaDrainBool"></param>
    private void Stamina() {
        //Main Stamina drain checks
        if (_Sprinting && sprintingStaminaDrain && !swimming) {
            stamina = Mathf.Clamp(stamina - sprintStaminaDrain * Time.deltaTime, 0.0f, maxStamina);
            StaminaRegenTimer = 0.0f;
            
            //Audio
            if (!isSprintSoundPlaying)
            {
                AudioManager.Instance.Play(AudioManager.Instance.sounds[3]);
                isSprintSoundPlaying = true;
            }
        }
        else if (_Climbing && climbingStaminaDrain) {
            stamina = Mathf.Clamp(stamina - climbStaminaDrain * Time.deltaTime, 0.0f, maxStamina);
            StaminaRegenTimer = 0.0f;
        }
        else if (swimming && swimmingStaminaDrain && swimStaminaDrainBool) {
            stamina = Mathf.Clamp(stamina - swimStaminaDrain * Time.deltaTime, 0.0f, maxStamina);
            StaminaRegenTimer = 0.0f;
        }
        else if(stamina < maxStamina) {//regen
            if (StaminaRegenTimer >= staminaTimeToRegen) {
                stamina = Mathf.Clamp(stamina + staminaRegenSpeed * Time.deltaTime, 0.0f, maxStamina);
            }
            else {
                StaminaRegenTimer += Time.deltaTime;
            }
        }

        //Stop the stamina sound if not sprinting
        if (!_Sprinting && isSprintSoundPlaying)
        {
            AudioManager.Instance.StopPlay("Stamina");
            isSprintSoundPlaying = false;
        }
        
        SetVignette();
        WaterHealthDmg();
        StaminaShowBar();
    }


    
    
    /// <summary>
    /// Show the stamina bar and fade it in and out
    /// </summary>
    private void StaminaShowBar() {
        // Update the stamina UI
        var staminaPercentage = stamina / maxStamina;
        var newWidth = staminaPercentage * MaxStaminaUIWidth;
        _staminaUIImage.rectTransform.sizeDelta = new Vector2(newWidth, _staminaUIImage.rectTransform.sizeDelta.y);

        switch (staminaPercentage) {
            // Fade the stamina UI in and out
            case < 0.5f when !staminaUI.activeSelf: {
                if(_fadeCoroutine != null && _isStaminaUIVisible) StopCoroutine(_fadeCoroutine);
                _fadeCoroutine = StartCoroutine(FadeUI(true));
                _isStaminaUIVisible = true;
                break;
            }
            case >= 0.5f when staminaUI.activeSelf: {
                _isStaminaUIVisible = false; 
                if(_fadeCoroutine != null && !_isStaminaUIVisible ) StopCoroutine(_fadeCoroutine);
                _fadeCoroutine = StartCoroutine(FadeUI(false));
                break;
            }
        }
    }
    
    
    /// <summary>
    /// Fade the stamina UI in and out
    /// </summary>
    /// <param name="fadeIn"></param>
    /// <returns></returns>
    private IEnumerator FadeUI(bool fadeIn) {
        var targetAlpha = fadeIn ? 1f : 0f;
        var elapsedTime = 0f;

        //Activate stamina UI for fade-in
        if (fadeIn) {
            staminaUI.SetActive(true);

            //Set the initial alpha to 0
            var color = _staminaUIImage.color;
            color.a = 0f;
            _staminaUIImage.color = color;
        }
        
        var startAlpha = _staminaUIImage.color.a;

        while (elapsedTime < staminaBarLerpedFadeDuration) {
            elapsedTime += Time.deltaTime;
            var color = _staminaUIImage.color;
            color.a = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / staminaBarLerpedFadeDuration);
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
    /// Check to do damage to health based on stamina
    /// </summary>
    private void WaterHealthDmg() {
        //Start taking off health
        if (stamina <= 0 && swimming) {
            if (healthDamageTimer >= healthDamageInterval) {
                Damage(staminaHealthDrain); 
                healthDamageTimer = 0f;
                stamina = 0.1f;
            }
            else {
                healthDamageTimer += Time.deltaTime; 
            }
        }
        else {
            healthDamageTimer = 0f;
        }
    }

    /// <summary>
    /// Set the vignette based on stamina
    /// </summary>
    private void SetVignette() {
        if (!playerVolumeVignette) return;
        if (stamina <= 0f) {
            // If stamina is 0, player is out of breath and vignette is max
            playerVolumeVignette.intensity.Override(playerVolumeVignetteMaxValue);
        } 
        else if (stamina >= maxStamina) {
            // If stamina is max, vignette is 0 (default)
            playerVolumeVignette.intensity.Override(0f);
        } 
        else {
            // Default case: Calculate vignette intensity based on current stamina
            var staminaIntensity = (maxStamina - stamina) / maxStamina * playerVolumeVignetteMaxValue;
            playerVolumeVignette.intensity.Override(staminaIntensity);
        }
    }
    
    /// <summary>
    /// Function for direct subtraction of stamina, for over-time loss of stamina see main function
    /// </summary>
    /// <param name="value"></param>
    private void StaminaDrain(float value) {
        stamina -= value;
    }

    #endregion
    
    #region Swimming
    
    //sets swim state and height as reference to where player should be 
    public void SetSwim(bool swimState, float waterLevel, bool swimDrainsStamina) {
        swimming = swimState;
        waterHeight = waterLevel;
        swimStaminaDrainBool = swimDrainsStamina;
    }
    
    /// <summary>
    /// Sets gravity value to prevent falling below surface
    /// </summary>
    private void Swim() {
        gravityValue = swimming ? 0 : -9.81f;
        if (swimming) {
            _playerVelocity.y = Mathf.Lerp(_playerVelocity.y, 0, Time.deltaTime * swimLerpDuration); // Lerp y
            
            if (transform.position.y > waterHeight + swimOffest) {
                _playerVelocity.y = waterPullForce;  // water pull
            }
        }
    }
    #endregion

    #region Camera
    
    [Space(10)]
    [Header("Camera")]
    public float camRotSpeed = 7f;
    public float camClamp = 90f;

    // For climbing
    private float _initialYRot;
    private bool _clampingEnabled, _grabbedRotation;
    [Space(10)]
    [Header("Climbing Clamp Bounds")]
    [Range(0,180)][SerializeField] private float leftBound = 100f;
    [Range(0,180)][SerializeField] private float rightBound = 100f;
    
    [SerializeField] private GameObject cinemachineCameraTarget;
    private float _cinemachineTargetPitch; // Vertical
    private float _cinemachineTargetYaw; // Horizontal
    
    /// <summary>
    /// Player Camera Controls
    /// </summary>
    private void CameraControls() 
    {
        if (GameManager.Instance.gameIsPaused || GameManager.Instance.inSettings || GameManager.Instance.inInventoryWheel || GameManager.Instance.inFullscreenWatchUi || GameManager.Instance.inDeathScreenUI || GameManager.Instance.inSleepMenu )
        {
            return;
        }

        // Capture rotation input
        _cinemachineTargetPitch += Input.GetAxis("Mouse Y") * camRotSpeed;
        _cinemachineTargetYaw += Input.GetAxis("Mouse X") * camRotSpeed;
        // Clamp the pitch
        _cinemachineTargetPitch = Mathf.Clamp(_cinemachineTargetPitch, -camClamp, camClamp);

        if (_clampingEnabled) 
        {
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                _grabbedRotation = false;
            }
            
            if (!_grabbedRotation && _climbingSurface)
            {
                _initialYRot = transform.eulerAngles.y;
                _grabbedRotation = true;

                //Debug.Log("The grabbed rot in clamping section is: " + _initialYRot);
            }

            if (_grabbedRotation)
            {
                // Calculate the delta between the current rotation and initial rotation
                float deltaRot = Mathf.DeltaAngle(_initialYRot, _cinemachineTargetYaw);

                // Clamp time
                deltaRot = Mathf.Clamp(deltaRot, -leftBound, rightBound);
                _cinemachineTargetYaw = _initialYRot + deltaRot;
            }
        }
        
        // Apply pitch rotation to the camera target
        cinemachineCameraTarget.transform.localRotation = Quaternion.Euler(-_cinemachineTargetPitch, 0.0f, 0.0f);
        // Rotate the player horizontally
        transform.rotation = Quaternion.Euler(0f, _cinemachineTargetYaw, 0f);
    }
    
    #endregion

    #region Crouch
    
    /// <summary>
    /// crouching controls
    /// </summary>
    private void Crouch() {
        transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, scaleTransitionSpeed * Time.deltaTime);
        if(swimming)return;

        if (Input.GetKeyDown(crouch) && canCrouch) {
            if (_prone) _prone = false;
            _crouched = !_crouched;
            if(_crouched) _targetScale = new Vector3(1f, crouchedHeight, 1f);
            else UnCrouch();
        }
        
        /* if (Input.GetKeyDown(prone)) {
            if (_crouched) _crouched = false;
            _prone = !_prone;
            if(_prone)_targetScale = new Vector3(proneHeight, proneHeight, proneHeight);
            else UnCrouch();
        } #1#
        
        
        
    }
    
    /// <summary>
    /// Uncrouches the player, checks nothing is in the way
    /// </summary>
    public void UnCrouch()
    {
        float raycastDistance = 0;
        Vector3 rayOrigin = default;
        if (!_crouched) {
            raycastDistance = 1f - crouchedHeight + 0.1f;
            rayOrigin = transform.position + Vector3.up * crouchedHeight;
            if (Physics.Raycast(rayOrigin, Vector3.up, raycastDistance))_crouched = true;
            else _targetScale = new Vector3(1f, standingHeight, 1f);
            if (_prone) _prone = false;
      
        }
        else if (!_prone) {
            raycastDistance = 1f - proneHeight + 0.1f;
            rayOrigin = transform.position + Vector3.up * proneHeight;
            if (Physics.Raycast(rayOrigin, Vector3.up, raycastDistance)) _prone = true; 
            else _targetScale = new Vector3(1f, standingHeight, 1f);
            if (_crouched) _crouched = false;
        }
    }



    #endregion

    #region Vaulting
    
    /// <summary>
    /// Allows player to vault on top of objects by raycasts
    /// </summary>
    private void Vault() {
        if (Input.GetKeyDown(vault))
        {
            if (Physics.Raycast(_playerCamera.transform.position, _playerCamera.transform.forward, out var firstHit, 1f,
                    1 << _vaultLayer))
            {
                if (Physics.Raycast(
                        firstHit.point + (_playerCamera.transform.forward * _playerRaduis) +
                        (Vector3.up * vaultableHeight * _playerHeight), Vector3.down, out var secondHit, _playerHeight))
                {
                    _Climbing = true;
                    StartCoroutine(LerpVault(secondHit.point, vaultableLerpDuration));
                }
            }
      
            Debug.DrawRay(_playerCamera.transform.position, _playerCamera.transform.forward, Color.green, 2, false);
        }
    }
    
    /// <summary>
    /// Lerp vault between start and target position 
    /// </summary>
    /// <param name="targetPosition"></param>
    /// <param name="duration"></param>
    /// <returns></returns>
    private IEnumerator LerpVault(Vector3 targetPosition, float duration) {
        targetPosition.y = targetPosition.y + _playerHeight / 2;
        var startPosition = transform.position;
        float time = 0;

        while (time < duration) {
            transform.position = Vector3.Lerp(startPosition, targetPosition, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPosition;
        _Climbing = false;
    }

    #endregion
    
    #region Movement

    /// <summary>
    /// This script controls the movement and speed for the player
    /// </summary>
    private void Movement() {
        //Where the speed is set
        _playerSpeed = swimming ? swimSpeed 
            : _prone ? proneSpeed
            : _crouched ? crouchedSpeed 
            : _Sprinting ? sprintSpeed : walkSpeed;
        
        _Sprinting = Input.GetKey(sprint) && (Mathf.Abs(Input.GetAxis("Horizontal")) > 0 || Mathf.Abs(Input.GetAxis("Vertical")) > 0) && !_crouched && !_prone && stamina > 0;

        //If sprinting emit the sound so enemies can detect us
        if (_Sprinting) {
            EmitSound(sprintSoundRange);
        }
        
        //Jump
        _groundedPlayer = _characterController.isGrounded;
        
        if (_groundedPlayer && _playerVelocity.y < 0)_playerVelocity.y = 0f;
        if (Input.GetKey(jump) && _groundedPlayer && !_crouched && !_prone && !swimming && !_climbingSurface)
        {
            _playerVelocity.y = Mathf.Sqrt(jumpPower * -2f * gravityValue);
            if(jumpingStaminaDrain)StaminaDrain(jumpStaminaDrain);
        }
        else if (Input.GetKey(jump) && _crouched )UnCrouch();
        else if (Input.GetKey(jump) && _prone)UnCrouch();


        _playerVelocity.y += gravityValue * Time.deltaTime;

        //Move
        var move = transform.right * Input.GetAxis("Horizontal") + transform.forward * Input.GetAxis("Vertical");
        move.Normalize();
        move *= _playerSpeed;
        move.y = _playerVelocity.y;
        _characterController.Move(move * Time.deltaTime);
    }

    #endregion

    #region Climbing
    
    /// <summary>
    /// Set the climbing state for the player
    /// </summary>
    /// <param name="climbing">Whether or not the player is currently climbing</param>
    /// <param name="climbingSpeed">The speed at which the player is climbing if so</param>
    public void SetClimbState(bool climbing, float climbingSpeed)
    {
        if (climbing)
        {
            _clampingEnabled = true;
            SetClimbingSpeed(climbingSpeed);
        }
        else
        {
            _clampingEnabled = false;
            _grabbedRotation = false;
            SetClimbingSpeed(climbingSpeed);
        }
    }
    
    /// <summary>
    /// Apply the force to necessitate climbing
    /// </summary>
    /// <param name="climbingSpeed">The speed at which the player is climbing if so</param>
    private void SetClimbingSpeed(float climbingSpeed)
    {
        // Prevents FYG-51 Ladder bug: Shifting catching ladder doesnt allow clamping
        if (climbingSpeed > 0.19f)
        {
            _climbingSurface = true;
        }
        else
        {
            _climbingSurface = false;
        }
        
        _playerVelocity.y = climbingSpeed;
    }
    
    #endregion

    /// <summary>
    /// <summary>
    /// health interface implementation
    /// </summary>
    public float Health { get; set; }

    public void Damage(float amount) {
        //IFRAMES
        if(_iframes)return;
        StartCoroutine(IFrames());
        
        amount -= amount * toughAsNailsModifier;
        
        Health -= amount;
        //GameManager.Instance.overlayImageFX(damagedFX, damagedTimeOnScreen, damagedFadeOutTime);
        StartCoroutine(DamagedFX(damagedTimeOnScreen));
        AudioManager.Instance.PlayOneShot(AudioManager.Instance.sounds[4], gameObject);
        Saturation();

        // Temp death handler
        if (Health <= 0) {
            Die();
        }
    }
    
    /// <summary>
    /// Invincibility frames
    /// </summary>
    /// <returns></returns>
    private IEnumerator IFrames() {
        SetDamagedPostProcessing(true);
        yield return new WaitForSeconds(damagedTimeOnScreen);
        SetDamagedPostProcessing(false);
    }
    
    /// <summary>
    /// Handles the player death
    /// </summary>
    private void Die()
    {
        Time.timeScale = 0;
        
        Health = 100;
        swimming = false;
        
        //Player death implementation
        if (playerVolumeColorAdjustments != null)
        {
            // Remove the saturation thing
            playerVolumeColorAdjustments.saturation.Override(0f);
        }
        
        GameManager.Instance.EnableDeathScreen();
        
        InventoryManager.Instance.ResetBattery();
        CompletionManager.Instance.ResetBattery();
    }

    /// <summary>
    /// Handles the damage effect
    /// </summary>
    /// <param name="damagedTimeOnScreen"></param>
    /// <returns></returns>
    private IEnumerator DamagedFX(float damagedTimeOnScreen) {
        _iframes = true;
        yield return new WaitForSeconds(iframesDuration);
        _iframes = false;
    }
    
    /// <summary>
    /// Set the damage post processing for when the player is damaged
    /// </summary>
    /// <param name="active"></param>
    private void SetDamagedPostProcessing(bool active) {
        playerVolumeChromaticAberration.active = active;
        playerVolumeBloom.active = active;
    }

    /// <summary>
    /// Used for enemy detection
    /// </summary>
    /// <param name="soundRange"></param>
    public void EmitSound(float soundRange)
    {
        //Retrieve a list of colliders within the sound range of player
        var hitColliders = Physics.OverlapSphere(transform.position, soundRange);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.gameObject.layer == 7)
            {
                var enemy = hitCollider.GetComponent<EnemyStateMachine>();
                if(!enemy)return;
                enemy.HearSound();
            }
        }
    }

    /// <summary>
    /// Gain health and stamina, called when player kills an enemy with a critical hit
    /// </summary>
    public void BloodLust() {
        stamina += staminaGainBL;
        if(stamina > maxStamina) stamina = maxStamina;
        Health += healthGainBL;
        if(Health > _maxHealth) Health = _maxHealth;
    }
}
*/
