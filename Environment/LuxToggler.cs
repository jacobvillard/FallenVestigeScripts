using System;
using System.Collections;
using Managers;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the lux value of the torch
/// </summary>
public class LuxToggler : MonoBehaviour
{
    private Light _light; // Grab the light data
    [SerializeField] private float defaultLuxValue = 15f; // Default lux value;
    [SerializeField] private float bunkerLuxValue = 7f; // Bunker lux value;

    private void Awake()
    {
        _light = gameObject.GetComponentInChildren<Light>(); // Grab the light data
        SceneManager.sceneLoaded += OnSceneLoaded; //Subscribe to the scene loaded event
    }

    /// <summary>
    /// On destroy, unsubscribe from the scene loaded event
    /// </summary>
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// On scene load, set the lux value of the light depending on the scene
    /// </summary>
    /// <param name="scene"></param>
    /// <param name="mode"></param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Check if the light is null
        if (_light == null)
        {
            Debug.LogWarning($"LuxToggler on {this}, does not have a light component: {_light}", gameObject);
            return;
        }

        // Check if the scene is the bunker
        if (scene.buildIndex == 6 || scene.buildIndex == 7)
        {
            //Set the lux value to the bunker lux value
            _light.intensity = bunkerLuxValue;
        }
        else
        {
            //Set the lux value to the default lux value
            _light.intensity = defaultLuxValue;
        }
    }
}