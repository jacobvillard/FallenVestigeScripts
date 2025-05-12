using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Handles the interaction with a breaker switch
/// </summary>
public class BreakerInteractionScript : MonoBehaviour, IInteractable
{
    /// <summary>
    /// The animation component
    /// </summary>
    public Animation anim;

    /// <summary>
    /// On interact play the animation
    /// </summary>
    public void Interact() {
        anim.Play();
    }
}
