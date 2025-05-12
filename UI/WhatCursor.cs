using System.Collections;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Locks the cursor [Obsolete]
/// </summary>
public class WhatCursor : MonoBehaviour
{
    /// <summary>
    /// If the scene is not the main menu then call the hide cursor coroutine
    /// </summary>
    private void Start()
    {
        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            StartCoroutine(HideCursor());
        }
    }

    /// <summary>
    /// Calls the hide cursor coroutine again
    /// </summary>
    private void RetryCursor()
    {
        StartCoroutine(HideCursor());
    }

    /// <summary>
    /// Hides the cursor if the game manager is not null, if it is it will retry to hide the cursor
    /// </summary>
    /// <returns></returns>
    private IEnumerator HideCursor()
    {
        yield return new WaitForEndOfFrame();
        if (GameManager.Instance != null)
        {
            //GameManager.Instance.SetCursorState(CursorLockMode.Locked, false);
        }
        else
        {
            Invoke(nameof(RetryCursor), 0.1f);
        }
    }
}
