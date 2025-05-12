using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using Player;
using SaveSystem.NewSaveScripts;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

/// <summary>
/// Move the player to a new scene alongside handling of objectives, player rotation and position, scene ambience, and game saving
/// </summary>
public class ReleaseMeThere : ObjectiveTriggerBase, IInteractable
{
    [SerializeField] private int sceneToLoad;
    [SerializeField] private Vector3 playerPositionToSpawn;

    [SerializeField] private float cinemachineTargetYawToRotate;
    [SerializeField] private float cinemachineTargetPitchToRotate;
    [Header("Objective Handling")]
    [FormerlySerializedAs("isHandlingObjectives")] [SerializeField] private bool isCompletingObjectives;
    [SerializeField] private bool isStartingObjectives;
    [SerializeField] private bool isMiniObjective;
    [SerializeField] private int objectiveIdentifier;
    
    // Hardcoded fail safe positions
    private Vector3 _mainFailSafePosition = new Vector3(1183, 22, 693);
    private Vector3 _cave01FailSafePosition = new Vector3(296.9f, 252, 981.5f);
    private Vector3 _bunker01FailSafePosition = new Vector3(-0.07f, 1.19f, -40.90f);
    private Vector3 _bunker02FailSafePosition = new Vector3(0.012f, 2.07f, -111.762f);
    private Vector3 _bunker03FailSafePosition = new Vector3(-0.012f, 0.182f, -4.23f);
    private Vector3 _spaceshipFailSafePosition = new Vector3(588.112f, 121.205f, 615.87f);

    /// <summary>
    /// When the object is interacted with, set the player position to spawn, stop scene ambience, rotate the player, handle objectives, save the game, and load the specified
    /// scene.
    /// </summary>
    [Button]
    public void Interact()
    {
        SaveManager.Instance.loadingScene = true;
        SaveManager.Instance.overridePlayerPosition = true;
        if (playerPositionToSpawn == Vector3.zero) {
            Debug.LogWarning("Player position to spawn is not set, using fail safe position");
            playerPositionToSpawn = sceneToLoad switch {
                1 => _mainFailSafePosition,
                3 => _cave01FailSafePosition,
                4 => _bunker01FailSafePosition,
                5 => _spaceshipFailSafePosition,
                6 => _bunker02FailSafePosition,
                7 => _bunker03FailSafePosition,
                _ => playerPositionToSpawn
            };
        }
        else {
            SaveManager.Instance.playerPositionToSpawn = playerPositionToSpawn;
        }

        // Stop all ambience sounds so they do not overlap when entering a new scene
        var ambienceToStop = "";
        var scene = SceneManager.GetActiveScene();
        switch (scene.buildIndex)
        {
            case 1:
                // main
                ambienceToStop = "MainAmbience";
                break;
            case 3:
                // cave
                ambienceToStop = "CaveAmbience";
                break;
            case 4:
                // bunker one
                ambienceToStop = "BunkerAmbience";
                break;
            case 5:
                // spaceship
                ambienceToStop = "SpaceshipAmbience";
                break;
            case 6:
                // bunker two
                ambienceToStop = "BunkerAmbience";
                break;
            case 7:
                // bunker three
                ambienceToStop = "BunkerAmbience";
                break;
            default:
                return;
        }
        
        AudioManager.Instance.StopPlay(ambienceToStop);

        // Rotate the player
        var playerController = FindFirstObjectByType<PlayerController>();
        if (playerController.LookAroundCommandPlayer is LookAroundCommandPlayer lookAroundCommand && cinemachineTargetPitchToRotate != 0 && cinemachineTargetYawToRotate != 0)
        {
            //Debug.LogError("Supposedly applied rotation");
            lookAroundCommand.CinemachineTargetPitch = cinemachineTargetPitchToRotate;
            lookAroundCommand.CinemachineTargetYaw = cinemachineTargetYawToRotate;
        }

        // Complete objectives
        if (isCompletingObjectives)
        {
            //Debug.LogError("shouldve called base");
            base.CompleteObjective(objectiveIdentifier, isMiniObjective);
        }
        
        // Start objectives
        if (isStartingObjectives)
        {
            var obj = ProgressionManager.Instance.objectiveList.Find(objective => objective.objectiveIdentifier == objectiveIdentifier);
            if (obj != null)
            {
                ProgressionManager.Instance.BeginObjective(objectiveIdentifier);
            }
            else
            {
                Debug.LogError($"Objective with ID {objectiveIdentifier} not found.");
            }
        }
        
        // Ensure the climbing bool is set to false
        var player = FindObjectOfType<Player.Player>();
        player.IsClimbing = false;
        
        // Save the game
        FileManager.Instance.SaveGame();
        
        // Load the new scene
        SceneManager.LoadScene(sceneToLoad);
    }
}
