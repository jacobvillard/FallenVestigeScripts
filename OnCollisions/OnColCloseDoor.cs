using SaveSystem.NewSaveScripts;
using UnityEngine;

/// <summary>
/// Prevents the player from crouching when they enter the collider
/// </summary>
public class OnColCloseDoor : MonoBehaviour
{
    /// <summary>
    /// The animation
    /// </summary>
    public Animation anim;
    
    /// <summary>
    /// The collider 
    /// </summary>
    public Collider col;
    
    /// <summary>
    /// The manage enemies script
    /// </summary>
    public ManageEnemies manageEnemies;
    
    private GenericSaveComponent _genericSaveComponent;
    
    /// <summary>
    /// Grabs the animation component and runs save data if needed
    /// </summary>
    public void Start()
    {
        _genericSaveComponent = GetComponent<GenericSaveComponent>();
        if(_genericSaveComponent.tripped) Destroy(this);
        //manageEnemies = gameObject.GetComponent<ManageEnemies>();
        manageEnemies.enabled = false;
    }
    
    /// <summary>
    /// If colliding with the player, play the animation and handle manage enemies logic, then destroy
    /// </summary>
    /// <param name="other">The collider that is being collided with</param>
    private void OnTriggerEnter(Collider other)
    {
        // If the player enters the collider
        if (other.gameObject.layer == 6 )
        {   
            anim.Play();
            col.enabled = true;
            manageEnemies.enabled = true;
            manageEnemies.Enable();
            Destroy(this);
        }
    }
}
