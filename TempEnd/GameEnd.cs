using System.Collections;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using SaveSystem.NewSaveScripts;
using Sirenix.OdinInspector;
using UI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handle the interact for the game end
/// </summary>
public class GameEnd : ObjectiveTriggerBase, IInteractable
{
    private bool _canInteract = true;

    [Header("Objective Handling")]
    [SerializeField] private bool isHandlingObjectives;
    [SerializeField] private bool isMiniObjective;
    [SerializeField] private int objectiveIdentifier;
    
    
    /// <summary>
    /// Handle player interaction
    /// </summary>
    [Button]
    public void Interact()
    {
        if (!_canInteract)
        {
            return;
        }
        _canInteract = false;

        if (isHandlingObjectives)
        {
            base.CompleteObjective(objectiveIdentifier, isMiniObjective);
        }
        
        WatchSystem.Instance.TemporaryObjectiveMarkerToggle();
        WatchSystem.Instance.CloseWatch();
        GameManager.Instance.GameEndUI.SetActive(true);
        GameManager.Instance.inGameEndUI = true;
        GameManager.Instance.SetCursorState(CursorLockMode.None, true);
    }
}
