using UnityEngine;

/// <summary>
/// Marks objectives as complete with colliders - Useful for area objectives
/// </summary>
public class OnTriggerObjectiveComplete : ObjectiveTriggerBase
{
    [SerializeField] private int objectiveIdentifier;
    [SerializeField] private bool isMiniObjective;

    /// <summary>
    /// Marks the specified objective as completed upon collision
    /// </summary>
    /// <param name="other">The object that is collided with</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 6)
        {
            base.CompleteObjective(objectiveIdentifier, isMiniObjective);
        }
    }
}
