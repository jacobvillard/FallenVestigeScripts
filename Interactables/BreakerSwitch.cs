using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Handles the interaction with a breaker switch
/// </summary>
public class BreakerSwitch : MonoBehaviour, IInteractable
{
    // TODO: [RenameVariables]
    /// <summary>
    /// The breaker script that this switch is connected to
    /// </summary>
    public BreakerScript breakerScript;
    
    /// <summary>
    /// The number of the button
    /// </summary>
    public int buttonNumber;
    
    /// <summary>
    /// Whether the button is pressed or not
    /// </summary>
    public bool isPressed;
    
    private MeshRenderer meshRenderer;
    
    /// <summary>
    /// The sound that plays when the button is pressed
    /// </summary>
    public AudioClip buttonPressSound;
    
    /// <summary>
    /// The sound that plays when the button is reset
    /// </summary>
    public AudioClip buttonResetSound;
    
    /// <summary>
    /// The audiosource to play the sounds from
    /// </summary>
    public AudioSource audioSource;
    
    /// <summary>
    /// The animation component
    /// </summary>
    public Animation anim;
    
    /// <summary>
    /// The animation clip to play when the button is pressed
    /// </summary>
    public AnimationClip on;
    
    /// <summary>
    /// The animation clip to play when the button is reset
    /// </summary>
    public AnimationClip off;
    
    /// <summary>
    /// Grabs the mesh renderer, breakerscript, and audio source components
    /// </summary>
    private void Start()
    {
        meshRenderer = gameObject.GetComponent<MeshRenderer>();
        isPressed = false;
        breakerScript = GetComponentInParent<BreakerScript>();
        breakerScript.btns.Add(this);
        audioSource = GetComponentInParent<AudioSource>();
    }

    /// <summary>
    /// On interact play the animation, play the sound, and call the breaker script
    /// </summary>
    public void Interact() {
        if (isPressed) return;
        audioSource.PlayOneShot(buttonPressSound);
        anim.Play(on.name);
        // Inform the breaker script of the button press
        breakerScript.ButtonPress(buttonNumber);
        isPressed = true;
    }
    
    /// <summary>
    /// Reset the breaker switch
    /// </summary>
    public void ResetSwitch() {
        if (isPressed) anim.Play(off.name);
        isPressed = false;
        audioSource.PlayOneShot(buttonResetSound);
    }
}
