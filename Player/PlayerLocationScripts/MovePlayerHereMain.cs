using System.Collections;
using SaveSystem.NewSaveScripts;
using UnityEngine;

/// <summary>
/// Handles the teleportation of the player to a specific location in main [Obsolete]
/// </summary>
public class MovePlayerHereMain : MonoBehaviour
{
    [SerializeField] private MovePlayerHereMainSO movePlayerHereMainScriptable;
    [SerializeField] private GameObject failSafeSpawnPosition;
    private CharacterController _characterController;
    private bool _teleporting;

    /// <summary>
    /// If the player is being teleported on load, grab the character controller
    /// </summary>
    private void Start()
    {
        if (movePlayerHereMainScriptable.teleportThePlayerOnLoad)
        {
            GrabCharacterController();
        }
    }

    /// <summary>
    /// Grabs the character controller from the scene and starts the teleportation process
    /// </summary>
    private void GrabCharacterController()
    {
        _characterController = FindObjectOfType<CharacterController>();
        StartCoroutine(RunWithDelay());
    }
    
    /// <summary>
    /// Runs the teleportation process with a delay
    /// </summary>
    /// <returns>Enumerator waits until the end of a frame</returns>
    private IEnumerator RunWithDelay()
    {
        yield return new WaitForEndOfFrame();
        if (movePlayerHereMainScriptable.teleportThePlayerOnLoad)
        {
            if (_characterController != null && !_teleporting)
            {
                // Teleport the player
                _teleporting = true;
                _characterController.enabled = false;
                yield return new WaitForEndOfFrame();
                _characterController.gameObject.transform.position = movePlayerHereMainScriptable.positionToTeleportTo;
                _characterController.enabled = true;
                movePlayerHereMainScriptable.teleportThePlayerOnLoad = false;
                
                movePlayerHereMainScriptable.positionToTeleportTo = failSafeSpawnPosition.transform.position;
            }
            else
            {
                Invoke(nameof(GrabCharacterController), .1f);
            }
        }
    }
}
