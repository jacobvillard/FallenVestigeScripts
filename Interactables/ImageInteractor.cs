using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;

/// <summary>
/// Handles the interaction with an image
/// </summary>
public class ImageInteractor : MonoBehaviour, IInteractable
{
    [SerializeField] private Sprite image;
    
    /// <summary>
    /// On interaction, check if the image is already displayed. If so, clear it. If not, display it.
    /// </summary>
    public void Interact()
    {
        var gm = GameManager.Instance;
        if (gm.overlayedImage == image) {
            Debug.Log("Clearing image");
            gm.overlayClearImageFX();
        }
        else {
            Debug.Log("Setting image");
            gm.sourceTransform = transform;
            gm.overlayImageFX(image);
        }
    }
}
