using SaveSystem.NewSaveScripts;
using UnityEngine;

/// <summary>
/// Handles the management of enemies in Bunker One
/// </summary>
public class ManageEnemies : MonoBehaviour
{
    // TODO: [RenameVariables]
    private bool enemies = false;
    public Animation anim;
    private GenericSaveComponent _genericSaveComponent;
    
    /// <summary>
    /// Grabs the generic save component and enables the enemies
    /// </summary>
    public void Enable()
    {
        _genericSaveComponent = GetComponent<GenericSaveComponent>();
        Invoke(nameof(EnableEnemies), 5f);
    }

    /// <summary>
    /// Enables all the enemies
    /// </summary>
    public void EnableEnemies() {
        enemies = true;
    }

    /// <summary>
    /// If the enemies are enabled, check if there are any enemies left, if there are none trigger the door
    /// </summary>
    private void Update()
    {
        if(enemies && transform.childCount == 0)
        {
            _genericSaveComponent.tripped = true;
            TriggerEscapeDoor();
        }
    }

    /// <summary>
    /// Triggers door updating the save data, playing an animation, and completing an objective if needed, then
    /// destroys
    /// </summary>
    public void TriggerEscapeDoor()
    {
        anim.Play();
        Destroy(this);
    }
}
