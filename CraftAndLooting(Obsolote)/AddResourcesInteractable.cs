using System.Collections;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Adds resources to the player
/// </summary>
public class AddResourcesInteractable : MonoBehaviour, IInteractable
{
    [SerializeField][Range(0,5)]private int maxStoneAmount = 20;
    [SerializeField][Range(0,5)]private int maxWoodAmount = 20;
    [SerializeField][Range(0,5)]private int maxBottleAmount = 20;
    [SerializeField][Range(0,5)]private int maxClothAmount = 20;
    [SerializeField][Range(0,5)]private int maxScrapMetalAmount = 20;
    [SerializeField][Range(0,5)]private int maxGunpowderAmount = 20;
    [SerializeField][Range(0,5)]private int maxCreamAmount = 20;
   
    [SerializeField][Range(0,5)]private int minStoneAmount;
    [SerializeField][Range(0,5)]private int minWoodAmount;
    [SerializeField][Range(0,5)]private int minBottleAmount;
    [SerializeField][Range(0,5)]private int minClothAmount;
    [SerializeField][Range(0,5)]private int minScrapMetalAmount;
    [SerializeField][Range(0,5)]private int minGunpowderAmount;
    [SerializeField][Range(0,5)]private int minCreamAmount;
    
    [SerializeField] private bool oneTimeUse;
    [SerializeField] private bool hasParent;
    
    private Collider[] _colliders;                                        
    private MeshRenderer[] _meshRenderers;
    private Collider[] _childrenColliders;
    [SerializeField] private float disableDuration = 80f; 
    
    /// <summary>
    /// If the object has a parent grab the colliders from the children, if not grab the collider from the object itself
    /// </summary>
    private void Start() 
    {
        // Get the components
        if (hasParent)
        {
            // Make sure that the collider for looting is the second child
            _childrenColliders = gameObject.transform.parent.GetComponentsInChildren<Collider>();
            _colliders = _childrenColliders[1].GetComponents<Collider>();

            _meshRenderers = null;
        }
        else
        {
            _colliders = GetComponents<Collider>();
            _meshRenderers = GetComponentsInChildren<MeshRenderer>(true);
        }
    }
    
    /// <summary>
    /// On interact add resources to the player
    /// </summary>
    public void Interact()
    {
        ResourceHolder.Instance.stoneAmount += UnityEngine.Random.Range(minStoneAmount, maxStoneAmount);
        if (ResourceHolder.Instance.stoneAmount > ResourceHolder.Instance.MaxstoneAmount) ResourceHolder.Instance.stoneAmount = ResourceHolder.Instance.MaxstoneAmount;
        ResourceHolder.Instance.woodAmount += UnityEngine.Random.Range(minWoodAmount, maxWoodAmount);
        if (ResourceHolder.Instance.woodAmount > ResourceHolder.Instance.MaxwoodAmount) ResourceHolder.Instance.woodAmount = ResourceHolder.Instance.MaxwoodAmount;
        ResourceHolder.Instance.bottleAmount += UnityEngine.Random.Range(minBottleAmount, maxBottleAmount);
        if (ResourceHolder.Instance.bottleAmount > ResourceHolder.Instance.MaxbottleAmount) ResourceHolder.Instance.bottleAmount = ResourceHolder.Instance.MaxbottleAmount;
        ResourceHolder.Instance.clothAmount += UnityEngine.Random.Range(minClothAmount, maxClothAmount);
        if (ResourceHolder.Instance.clothAmount > ResourceHolder.Instance.MaxclothAmount) ResourceHolder.Instance.clothAmount = ResourceHolder.Instance.MaxclothAmount;
        ResourceHolder.Instance.scrapMetalAmount += UnityEngine.Random.Range(minScrapMetalAmount, maxScrapMetalAmount);
        if (ResourceHolder.Instance.scrapMetalAmount > ResourceHolder.Instance.MaxscrapMetalAmount) ResourceHolder.Instance.scrapMetalAmount = ResourceHolder.Instance.MaxscrapMetalAmount;
        ResourceHolder.Instance.gunPowderAmount += UnityEngine.Random.Range(minGunpowderAmount, maxGunpowderAmount);
        if (ResourceHolder.Instance.gunPowderAmount > ResourceHolder.Instance.MaxgunPowderAmount) ResourceHolder.Instance.gunPowderAmount = ResourceHolder.Instance.MaxgunPowderAmount;
        ResourceHolder.Instance.creamAmount += UnityEngine.Random.Range(minCreamAmount, maxCreamAmount); 
        if (ResourceHolder.Instance.creamAmount > ResourceHolder.Instance.MaxcreamAmount) ResourceHolder.Instance.creamAmount = ResourceHolder.Instance.MaxcreamAmount;

        // Call the disable game object function
        StartCoroutine(DisableGameObject());
    }

    /// <summary>
    /// Disables the game object for a set amount of time before re-enabling it
    /// </summary>
    /// <returns>Enumerator that waits for the disableDuration before continuing</returns>
    private IEnumerator DisableGameObject()
    {
        // Disable the mesh renderers
        if (_meshRenderers != null)
        {
            foreach (var meshRenderer in _meshRenderers)
            {
                meshRenderer.enabled = false;
            }
        }

        // Disable the colliders
        if (_colliders != null)
        {
            foreach (var col in _colliders)
            {
                col.enabled = false;
            }
        }
        
        // If you have a parent and want to destroy it enable both bools here
        if (oneTimeUse)
        {
            yield break;
        }

        // Wait for the specified duration
        yield return new WaitForSeconds(disableDuration);

        if (_meshRenderers != null)
        {
            // Re-enable the mesh renderers
            foreach (var meshRenderer in _meshRenderers)
            {
                meshRenderer.enabled = true;
            }
        }

        if (_colliders != null)
        {
            // Re-enable the colliders
            foreach (var col in _colliders)
            {
                col.enabled = true;
            }
        }
    }
}
