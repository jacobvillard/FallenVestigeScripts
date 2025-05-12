using Managers.Interfaces;
using Player;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Handles the climbing state for the player
/// </summary>
public class Climbing : MonoBehaviour, IRefreshKeybindings
{
   
    private Player.Player _player;// The player component
    private bool _climbingSurface = false; // The climbing surface flag
    
    [Header("Climbing Speeds")]
    [SerializeField] private float climbingSpeed = 5f; 
    [SerializeField] private float hangingSpeed = 0.2f;
    [SerializeField] private KeyCode climbKey = KeyCode.LeftShift;
    [SerializeField] private InputSO inputSo;
    
    [Header("Climbing Layer")]
    [SerializeField] private LayerMask climbingObjectLayer;
    
    /// <summary>
    /// Checks if the climbing layer is set in the inspector if in editor and grabs the player controller
    /// </summary>
    private void Start()
    {
        #if UNITY_EDITOR
        
        if (climbingObjectLayer == 0)
        {
            EditorUtility.DisplayDialog("Error", "Climbing Layer is not set in the inspector on the PLAYER!", "OK");
            Debug.LogError("Climbing Layer is not set in the inspector on the PLAYER");
        }
            
        #endif
        
        _player = gameObject.GetComponent<Player.Player>();
    }
    
    /// <summary>
    /// Checks layer to see if it's climbable, if so, set the player to climbing state
    /// </summary>
    /// <param name="other">The collider the player hits</param>
    private void OnTriggerStay(Collider other)
    {
        if (climbingObjectLayer == 1 << other.gameObject.layer  && Input.GetKey(KeyCode.W))
        {
            _player.IsClimbing = true;
            //_playerController.SetClimbState(true, climbingSpeed);
        }
        
        if (climbingObjectLayer == 1 << other.gameObject.layer && Input.GetKey(climbKey))
        {
            _player.IsClimbing = true;
            //_playerController.SetClimbState(true, hangingSpeed);
        }
    }

    /// <summary>
    /// Let the player controller know we are no longer climbing
    /// </summary>
    /// <param name="other">The collider the player hits</param>
    private void OnTriggerExit(Collider other)
    {
        if (_climbingSurface)
        {
            _climbingSurface = false;
        }
        if (_player.IsClimbing)
        {
            _player.IsClimbing = false;
            _player.IsHanging = false;
            //_playerController.SetClimbState(false, 0);
        }
        
        //_playerController.isClimbing = false;
        //_playerController.SetClimbState(false, 0);
    }
    
    /// <summary>
    /// Refreshes the keybindings for the climbing state
    /// </summary>
    /// <returns></returns>
    public void RefreshKeybindings()
    {
        //Set the keybinding for climbing
        climbKey  = inputSo.GetKeyForAction("LadderClamp", climbKey);
    }
}
