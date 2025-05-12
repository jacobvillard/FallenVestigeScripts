using UnityEngine;

/// <summary>
/// Adds resources to the player
/// </summary>
public class AddResources : MonoBehaviour
{
    // TODO: [RenameVariables]
    [SerializeField][Range(0,50)]private int MaxstoneAmount;
    [SerializeField][Range(0,50)]private int MaxwoodAmount;
    [SerializeField][Range(0,50)]private int MaxbottleAmount;
    [SerializeField][Range(0,50)]private int MaxclothAmount;
    [SerializeField][Range(0,50)]private int MaxscrapMetalAmount;
    [SerializeField][Range(0,50)]private int MaxgunPowderAmount;
    [SerializeField][Range(0,50)]private int MaxcreamAmount;
    
    [SerializeField][Range(0,50)]private int MinstoneAmount;
    [SerializeField][Range(0,50)]private int MinwoodAmount;
    [SerializeField][Range(0,50)]private int MinbottleAmount;
    [SerializeField][Range(0,50)]private int MinclothAmount;
    [SerializeField][Range(0,50)]private int MinscrapMetalAmount;
    [SerializeField][Range(0,50)]private int MingunPowderAmount;
    [SerializeField][Range(0,50)]private int MincreamAmount;

    /// <summary>
    /// Add resources to the player
    /// </summary>
    private void Start()
    {
        AddResourcesToPlayer();
    }

    /// <summary>
    /// Adds resources to the player
    /// </summary>
    private void AddResourcesToPlayer()
    {
        // Adds the resources to the resource holder
        ResourceHolder.Instance.stoneAmount += UnityEngine.Random.Range(MinstoneAmount, MaxstoneAmount);
        if (ResourceHolder.Instance.stoneAmount > ResourceHolder.Instance.MaxstoneAmount) ResourceHolder.Instance.stoneAmount = ResourceHolder.Instance.MaxstoneAmount;
        ResourceHolder.Instance.woodAmount += UnityEngine.Random.Range(MinwoodAmount, MaxwoodAmount);
        if (ResourceHolder.Instance.woodAmount > ResourceHolder.Instance.MaxwoodAmount) ResourceHolder.Instance.woodAmount = ResourceHolder.Instance.MaxwoodAmount;
        ResourceHolder.Instance.bottleAmount += UnityEngine.Random.Range(MinbottleAmount, MaxbottleAmount);
        if (ResourceHolder.Instance.bottleAmount > ResourceHolder.Instance.MaxbottleAmount) ResourceHolder.Instance.bottleAmount = ResourceHolder.Instance.MaxbottleAmount;
        ResourceHolder.Instance.clothAmount += UnityEngine.Random.Range(MinclothAmount, MaxclothAmount);
        if (ResourceHolder.Instance.clothAmount > ResourceHolder.Instance.MaxclothAmount) ResourceHolder.Instance.clothAmount = ResourceHolder.Instance.MaxclothAmount;
        ResourceHolder.Instance.scrapMetalAmount += UnityEngine.Random.Range(MinscrapMetalAmount, MaxscrapMetalAmount);
        if (ResourceHolder.Instance.scrapMetalAmount > ResourceHolder.Instance.MaxscrapMetalAmount) ResourceHolder.Instance.scrapMetalAmount = ResourceHolder.Instance.MaxscrapMetalAmount;
        ResourceHolder.Instance.gunPowderAmount += UnityEngine.Random.Range(MingunPowderAmount, MaxgunPowderAmount);
        if (ResourceHolder.Instance.gunPowderAmount > ResourceHolder.Instance.MaxgunPowderAmount) ResourceHolder.Instance.gunPowderAmount = ResourceHolder.Instance.MaxgunPowderAmount;
        ResourceHolder.Instance.creamAmount += UnityEngine.Random.Range(MincreamAmount, MaxcreamAmount); 
        if (ResourceHolder.Instance.creamAmount > ResourceHolder.Instance.MaxcreamAmount) ResourceHolder.Instance.creamAmount = ResourceHolder.Instance.MaxcreamAmount;
        
        // Destroys the object
        Destroy(gameObject);
    }
}