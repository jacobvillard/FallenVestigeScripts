using SaveSystem.NewSaveScripts;
using UnityEngine;

/// <summary>
/// Manage the enemies for the spaceship fight sequence for the final objectives
/// </summary>
public class ManageEnemiesFinal : ObjectiveTriggerBase
{
    // TODO: [RenameVariables]
    private bool enemies = false;
    public Animation anim;
    private GenericSaveComponent _genericSaveComponent;
    
    [Header("Objective Handling")]
    [SerializeField] private bool isHandlingObjectives;
    [SerializeField] private bool isMiniObjective;
    [SerializeField] private int objectiveIdentifier;
    
    /// <summary>
    /// Grabs the generic save component
    /// </summary>
    public void Start()
    {
        _genericSaveComponent = GetComponent<GenericSaveComponent>();
    }

    /// <summary>
    /// Enables all the enemies
    /// </summary>
    private void EnableEnemies() {
        enemies = true;
    }

    /// <summary>
    /// If the enemies are enabled, check if there are any enemies left, if there are none trigger the door
    /// </summary>
    private void Update()
    {
        if (!enemies && transform.childCount > 0) {
            EnableEnemies();
        }
        
        if(enemies && transform.childCount == 0)
        {
            TriggerEscapeDoor();
        }
    }

    /// <summary>
    /// Triggers door updating the save data, playing an animation, and completing an objective if needed, then
    /// destroys
    /// </summary>
    public void TriggerEscapeDoor()
    {
        _genericSaveComponent.tripped = true;
        anim.Play();
        
        if (isHandlingObjectives)
        {
            base.CompleteObjective(objectiveIdentifier, isMiniObjective);
        }
        
        Destroy(this, 1f);
    }
}
