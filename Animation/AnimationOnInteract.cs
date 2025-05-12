using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// When the player interacts with this object, it plays an animation.
/// </summary>
public class AnimationOnInteract : MonoBehaviour, IInteractable
{
    private Animation _animation;
    private bool _hasBeenInteractedWith = false;

    /// <summary>
    /// Whether the object has been interacted with or not
    /// </summary>
    public bool HasBeenInteractedWith
    {
        get => _hasBeenInteractedWith;
        set => _hasBeenInteractedWith = value;
    }

    /// <summary>
    /// Grabs the animation component
    /// </summary>
    private void Start()
    {
        _animation = GetComponent<Animation>();
    }

    /// <summary>
    /// If the object has not been interacted with, play the animation
    /// </summary>
    public void Interact()
    {
        if (!_hasBeenInteractedWith)
        {
            _hasBeenInteractedWith = true;
            _animation.Play();
        }
    }
}
