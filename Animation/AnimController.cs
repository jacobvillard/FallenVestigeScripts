using Managers.SingletonManagers;
using UnityEngine;

/// <summary>
/// An animation controller for items
/// </summary>
public class AnimController : MonoBehaviour
{
    //Animation ref so we can play the animation
    private Animator _anim;
    
    //Variable strings for animation data
    [SerializeField] private string selected = "";
    [SerializeField] private string use = "";
    
    /// <summary>
    /// Whether to disable the meshes or not
    /// </summary>
    public bool mesh = false;

    /// <summary>
    /// Grab the animator from the game manager and disable the meshes if needed
    /// </summary>
    private void Awake() 
    {
        _anim = GameManager.Instance.armsAnimator;
        if (!mesh) {
            DisableMeshes();
        }
    }

    /// <summary>
    /// Enables the item
    /// </summary>
    private void OnEnable()
    {
        if(_anim == null) _anim = GameManager.Instance.armsAnimator;
        _anim.SetBool(selected, true);
    }

    /// <summary>
    /// Disables the item
    /// </summary>
    private void OnDisable()
    {
        _anim.SetBool(selected, false);
    }

    /// <summary>
    /// Calls the use animation
    /// </summary>
    public void UseAnimation() 
    {
        _anim.SetTrigger(use);
    }
    
    /// <summary>
    /// Allows for custom animations to be played
    /// </summary>
    /// <param name="animParam">The name of paramateter</param>
    /// <param name="type">Bool or Trigger</param>
    /// <param name="boolState">If bool, true or false</param>
    public void CustomAnimation(string animParam, bool type, bool boolState) 
    {
        if(type) _anim.SetTrigger(animParam);
        else _anim.SetBool(animParam, boolState);
    }
    
    /// <summary>
    /// Disables all meshes in the existing object
    /// </summary>
    private void DisableMeshes()
    {
        var meshRenderers = GetComponentsInChildren<MeshRenderer>();
        foreach (var meshRenderer in meshRenderers)
        {
            meshRenderer.enabled = false;
        }
    }
}
