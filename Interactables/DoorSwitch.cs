using System.Collections;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Handles the interaction with a door switch
/// </summary>
public class DoorSwitch : MonoBehaviour,IInteractable
{
    [SerializeField] private  GameObject door;
    [SerializeField] private  GameObject lever;
    [SerializeField] private  GameObject ladder;
    
    [SerializeField] private bool isOpen;
    
    // TODO: [RenameVariables]
    private float  lerpSpeed = 0.1f;
    private Vector3 targetPosition;
    private bool _canInteract = true;
    
    /// <summary>
    /// Is the door switch open?
    /// </summary>
    public bool IsOpen
    {
        get => isOpen;
        set => isOpen = value;
    }

    /// <summary>
    /// Check on a delay if the door switch is open
    /// </summary>
    private void Start()
    {
        StartCoroutine(CheckOnDelay());
    }

    /// <summary>
    /// After a delay of 0.1 seconds, check if the door switch is open, if it is play the door and lever animations
    /// </summary>
    /// <returns>Enumerator that waits 0.1f seconds before continuing</returns>
    private IEnumerator CheckOnDelay()
    {
        yield return new WaitForSeconds(0.1f);
        if (isOpen)
        {
            _canInteract = false;
            
            // Grabs the animation component of the door and the level
            Animation doorAnimator = door.GetComponent<Animation>();
            Animation leverAnimator = lever.GetComponent<Animation>();
        
            // Play the door animation
            if (doorAnimator != null)
            {
                doorAnimator.Play();
            }

            // Play the lever animation
            if (lever != null)
            {
                leverAnimator.Play();
            }
            
            if (ladder != null)
            {
                // Grabs the position of the ladder and sets the target position to be 2.9f below the ladder
                var ladderPosition = ladder.transform.position;
                targetPosition = new Vector3(ladderPosition.x, ladderPosition.y - 2.9f, ladderPosition.z);
                StartCoroutine(LadderDescent());
            }
        }
    }
    
    /// <summary>
    /// On interact with the door switch, play the door and lever animations, and move the ladder down
    /// </summary>
    public void Interact()
    {
        if (!_canInteract)
            return;
       
        isOpen = true;
        _canInteract = false;
        Animation doorAnimator = door.GetComponent<Animation>();
        Animation leverAnimator = lever.GetComponent<Animation>();
        
        // Play the door anim
        if (doorAnimator != null)
        {
            doorAnimator.Play();
        }
        
        // Play the lever anim
        if (lever != null && leverAnimator != null)
        {
            leverAnimator.Play();
        }
        
        // Move the ladder down
        targetPosition = new Vector3(ladder.transform.position.x, ladder.transform.position.y - 2.9f, ladder.transform.position.z);
        if (ladder != null)
        {
            StartCoroutine(LadderDescent());
        }
        
    }

    /// <summary>
    /// Handles the descent of the ladder
    /// </summary>
    /// <returns>Enumerator that waits a single frame before continuing</returns>
    private IEnumerator LadderDescent()
    {
        float elapsedTime = 0f;
        var initialPosition = ladder.transform.position;
        
        // Move the ladder over 1f
        while (elapsedTime < 1f)
        {
            elapsedTime += Time.deltaTime * lerpSpeed;
            ladder.transform.position = Vector3.Lerp(initialPosition, targetPosition, elapsedTime);
            yield return null; 
        }
 
        // Ensure the ladder has reached its target position
        ladder.transform.position = targetPosition;
    }
}
