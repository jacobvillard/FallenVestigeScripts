using Managers.Interfaces;
using Managers.SingletonManagers;
using TMPro;
using UnityEngine;

/// <summary>
/// Allows the player to perform takedowns on enemies
/// </summary>
public class Takedown : MonoBehaviour, IRefreshKeybindings
{
    [SerializeField] private KeyCode takedownKey = KeyCode.E;
    [SerializeField] private InputSO inputSo;
    private Health _health;

    /// <summary>
    /// Grab the health component of the enemy
    /// </summary>
    private void Start()
    {
        RefreshKeybindings();
        _health = GetComponentInParent<Health>();
    }

    /// <summary>
    /// Handles the takedown of the enemy
    /// </summary>
    /// <param name="other">The object that is staying within the trigger</param>
    private void OnTriggerStay(Collider other)
    {
        // Show the takedown prompt if the player is within range
        if (other.gameObject.layer == 6)
        {
            if (!GameManager.Instance.TakedownPrompt.activeSelf)
            {
                GameManager.Instance.TakedownPrompt.SetActive(true);
                
                SetText();
            }
        }

        // Perform the takedown if the player presses the key
        if (other.gameObject.layer == 6 && Input.GetKeyDown(takedownKey) && other != null)
        {

            Debug.Log($"{transform.parent.name} was executed by the player at {Time.time} and position of {transform.position}");
           GameManager.Instance.armsAnimator.SetTrigger("Takedown");
           
           GameManager.Instance.TakedownPrompt.SetActive(false);
           _health.Damage(1000000000f, other.transform.position);
        }
    }

    /// <summary>
    /// If the player leaves disable the UI piece
    /// </summary>
    /// <param name="other">The object we are colliding with</param>
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 6)
        {
            GameManager.Instance.TakedownPrompt.SetActive(false);
        }
    }

    /// <summary>
    /// Set the text of the takedown prompt
    /// </summary>
    private void SetText()
    {
        var text = GameManager.Instance.TakedownPrompt.GetComponent<TextMeshProUGUI>();
        text.text = $"Press {takedownKey} to perform a Takedown";
    }

    /// <summary>
    /// On destroy, disable the takedown prompt
    /// </summary>
    private void OnDestroy()
    {
        GameManager.Instance.TakedownPrompt.SetActive(false);
    }

    /// <summary>
    /// Refresh the keybindings for the takedown
    /// </summary>
    public void RefreshKeybindings() {
        takedownKey = inputSo.GetKeyForAction("Takedown Key", takedownKey);

        if (GameManager.Instance.TakedownPrompt.activeSelf)
        {
            SetText();
        }
    }
}