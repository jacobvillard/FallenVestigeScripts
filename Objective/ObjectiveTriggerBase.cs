using Managers.SingletonManagers;
using UnityEngine;

/// <summary>
/// Base class for handling objective completion
/// </summary>
public class ObjectiveTriggerBase : MonoBehaviour
{
    /// <summary>
    /// Completes the specified objective
    /// </summary>
    /// <param name="objectiveIdentifier">The identifier of the objective to complete</param>
    protected virtual void CompleteObjective(int objectiveIdentifier, bool isMiniObjective)
    {
        if (ProgressionManager.Instance == null || !Application.isPlaying)
        {
            Debug.Log("ProgressionManager is null or not in play mode");
            return;
        }
        
        if (!isMiniObjective)
        {
            var objective = ProgressionManager.Instance.objectiveList
                .Find(objective => objective.objectiveIdentifier == objectiveIdentifier);

            if (objective != null && objective.objectiveStatus == Objective.ObjectiveStatus.Active)
            {
                ProgressionManager.Instance.ObjectiveCompleted(objective);
            }
        }
        else if (isMiniObjective)
        {
            ProgressionManager.Instance.CompleteMiniObjective(objectiveIdentifier);
        }
    }
}