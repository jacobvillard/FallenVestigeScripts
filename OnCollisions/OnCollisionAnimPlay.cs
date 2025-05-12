using UnityEngine;

/// <summary>
/// Handles playing animations on collision
/// </summary>
public class OnCollisionAnimPlay : MonoBehaviour
{
    [SerializeField] private GameObject objectWithAnim;
    private Animation _animation;
    
    private bool _hasBeenActivated;

    /// <summary>
    /// Has the object been activated?
    /// </summary>
    public bool HasBeenActivated
    {
        get => _hasBeenActivated;
        set => _hasBeenActivated = value;
    }

    /// <summary>
    /// Grabs the animation component and runs save data if needed
    /// </summary>
    private void Start()
    {
        _animation = objectWithAnim.GetComponent<Animation>();

        if (_hasBeenActivated)
        {
            _animation.Play();
        }
    }

    /// <summary>
    /// Logic for when the player enters the trigger
    /// </summary>
    /// <param name="other">Collider that entered the trigger</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 6 && !_hasBeenActivated)
        {
            _hasBeenActivated = true;
            _animation.Play();
        }
    }
}
