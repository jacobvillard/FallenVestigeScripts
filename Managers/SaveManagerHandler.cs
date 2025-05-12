using System;
using UnityEngine;

/// <summary>
/// Handles duplicate save manager objects.
/// </summary>
public class SaveManagerHandler : MonoBehaviour
{
    //TODO: [RenameVariables]
    /// <summary>
    /// Event that fires when loading the game end
    /// </summary>
    public static Action loadingGameEndForSceneManager;
    
    /// <summary>
    /// Subscribes to the event
    /// </summary>
    private void Start()
    {
        loadingGameEndForSceneManager += OnGameEnd;
    }

    /// <summary>
    /// Unsubscribes from the event
    /// </summary>
    private void OnDestroy()
    {
        loadingGameEndForSceneManager -= OnGameEnd;
    }

    /// <summary>
    /// Unsubscribes from the event
    /// </summary>
    private void OnDisable()
    {
        loadingGameEndForSceneManager -= OnGameEnd;
    }

    /// <summary>
    /// Destroys the game object when called
    /// </summary>
    private void OnGameEnd()
    {
        Destroy(gameObject);
    }
}
