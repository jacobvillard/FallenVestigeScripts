using Managers;
using UnityEngine;

/// <summary>
/// Completes the specified objective upon destruction - Useful for item pickup objectives
/// </summary>
public class OnDestroyObjectiveComplete : ObjectiveTriggerBase
{
    [SerializeField] private int objectiveIdentifier;
    [SerializeField] private bool isMiniObjective;
    
    /// <summary>
    /// Calls the base class to complete the objective upon destruction
    /// </summary>
    private void OnDestroy()
    {
        if (!CompletionManager.Instance || !Application.isPlaying)
        {
            // If this does not exist then the return does not do its job and causes issues (weird)
            Debug.Log("Useless Call Preventer");
            return;
        }

        Debug.Log("Made it past the Useless Call Preventer");
        CompletionManager.Instance.OneTimeWeaponsList(objectiveIdentifier);
        base.CompleteObjective(objectiveIdentifier, isMiniObjective);
    }
}
