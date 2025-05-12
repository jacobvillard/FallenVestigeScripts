using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// The safe system which provides the code to the decoder and enables the decoder
/// </summary>
public class CodeSwitch : MonoBehaviour,IInteractable
{
    [FormerlySerializedAs("SafeAnimator")] [SerializeField] private Animation safeAnimator;
    [FormerlySerializedAs("Code")] public string code = "222222";

    /// <summary>
    /// On interact open the decoder / set the code / set the current safe object
    /// </summary>
    public void Interact()
    { 
        GameManager.Instance.OpenDecoder();
        Decoder.Instance.NewCode(code);
        Decoder.Instance.currentSafeObj = gameObject;
        
        // Pausing the game through the GM causes the mini watch to pull-up
        Time.timeScale = 0;
        GameManager.Instance.SetCursorState(CursorLockMode.None, true);
    }

    /// <summary>
    /// Play an animation and disable the box collider
    /// </summary>
    public void Disable()
    {
        safeAnimator.Play();
        var boxCollider = gameObject.GetComponent<BoxCollider>();
        boxCollider.enabled = false;
    }
}
