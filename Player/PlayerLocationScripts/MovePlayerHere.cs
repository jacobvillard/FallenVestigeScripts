using System.Collections;
using SaveSystem.NewSaveScripts;
using UnityEngine;

/// <summary>
/// Moves the player to a specific location when the scene loads [Obsolete]
/// </summary>
public class MovePlayerHere : MonoBehaviour
{
    private bool _firstTimeLoad = true;

    /// <summary>
    /// Is if the first time load?
    /// </summary>
    public bool FirstTimeLoad
    {
        get => _firstTimeLoad;
        set => _firstTimeLoad = value;
    }

    [SerializeField] private GameObject spawnPositionOnFirstTimeLoad;
    private CharacterController _characterController;
    [SerializeField] private MovePlayerHereSO movePlayerHereScriptable;
    
    /// <summary>
    /// Grabs the character controller from the scene and starts the teleportation process
    /// </summary>
    private void Start()
    {
        _characterController = FindObjectOfType<CharacterController>();
        StartCoroutine(RunWithDelay());
    }

    /// <summary>
    /// Teleport the player to the spawn position if the player is being teleported on load
    /// </summary>
    /// <returns>Enumerator waits until the end of the frame before continuing</returns>
    private IEnumerator RunWithDelay()
    {
        yield return new WaitForEndOfFrame();
        if (_firstTimeLoad || movePlayerHereScriptable.fromAnotherScene)
        {
            // Teleports the player
            _characterController.enabled = false;
            //playerController.enabled = false;
            yield return new WaitForEndOfFrame();
            _characterController.gameObject.transform.position = spawnPositionOnFirstTimeLoad.transform.position;
            _characterController.enabled = true;
            _firstTimeLoad = false;
        }
    }
}
