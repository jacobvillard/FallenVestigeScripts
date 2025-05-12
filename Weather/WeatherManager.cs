using System.Collections;
using Managers;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

/// <summary>
/// Manages the weather events in the game
/// </summary>
public class WeatherManager : Singleton<WeatherManager>
{
    [Header("Weather Event Settings")]
    [SerializeField] private bool canHaveMultipleWeatherEvents = true;
    [SerializeField] private float periodBetweenWeatherEvents = 300f; // 5 seconds for testing
    [SerializeField] private float weatherEventDuration = 300f; // 5 seconds for testing
    
    [SerializeField] private float timeSinceLastWeatherEvent;

    [Header("Particle Game Objects")]
    [SerializeField] private GameObject rain;
    [SerializeField] private GameObject snow;

    private ParticleSystem _rainParticleSystem;
    private ParticleSystem _snowParticleSystem;

    private ParticleSystem.EmissionModule _rainEmissionModule;
    private ParticleSystem.EmissionModule _snowEmissionModule;
    
    [Header("Sky and Fog Settings")]
    [SerializeField] private Volume skyFogGlobalVolume;
    private VolumetricClouds _volumetricClouds;
    [SerializeField] private float elapsedWeatherEventDuration = 0f;

    /// <summary>
    /// The weather type
    /// </summary>
    public enum WeatherType
    {
        Clear,
        Rain,
        Snow
    }

    [SerializeField] private WeatherType currentWeatherType = (WeatherType)0;

    [SerializeField] private bool weatherEventOccurring;
    private bool _inCoroutine;

    /// <summary>
    /// How long since the last weather event
    /// </summary>
    public float TimeSinceLastWeatherEvent
    {
        get => timeSinceLastWeatherEvent;
        set => timeSinceLastWeatherEvent = value;
    }

    /// <summary>
    /// Is a weather event currently occurring
    /// </summary>
    public bool WeatherEventOccurring
    {
        get => weatherEventOccurring;
        set => weatherEventOccurring = value;
    }

    /// <summary>
    /// The current weather type
    /// </summary>
    public WeatherType CurrentWeatherType
    {
        get => currentWeatherType;
        set => currentWeatherType = value;
    }

    /// <summary>
    /// How long the current weather event has been occurring
    /// </summary>
    public float ElapsedWeatherEventDuration
    {
        get => elapsedWeatherEventDuration;
        set => elapsedWeatherEventDuration = value;
    }

    private bool _hasInitialLoadOccurred;
    private bool _canWeatherEventOccur = true;
    
    /// <summary>
    /// Subscribes from the scene loaded event, call base, and grabs the particle system components
    /// </summary>
    private new void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        base.Awake();
        
        _rainParticleSystem = rain.GetComponent<ParticleSystem>();
        _snowParticleSystem = snow.GetComponent<ParticleSystem>();
        
        _rainEmissionModule = _rainParticleSystem.emission;
        _snowEmissionModule = _snowParticleSystem.emission;
    }
 
    /// <summary>
    /// Unsubscribes from the scene loaded event
    /// </summary>
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    /// <summary>
    /// Handles the weather event logic after scene load
    /// </summary>
    /// <param name="scene">Scene to be loaded</param>
    /// <param name="mode">The loading method</param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!_hasInitialLoadOccurred)
        {
            return;
        }

        if (scene.buildIndex != 1)
        {
            _canWeatherEventOccur = false;
            ClearParticleEvent();
        }
        else
        {
            _canWeatherEventOccur = true;
            switch (currentWeatherType)
            {
                case WeatherType.Clear:
                    ChangeCloudPreset();
                    break;
                case WeatherType.Rain:
                    ChangeCloudPreset();
                    RainEvent();
                    break;
                case WeatherType.Snow:
                    ChangeCloudPreset();
                    SnowEvent();
                    break;
                default:
                    break;
            } 
        }
    }
    
    /// <summary>
    /// Grabs and sets the necessary components
    /// </summary>
    private void Start()
    {
        StartCoroutine(PreloadRainSound());
        Debug.Log($"Current weather type: {currentWeatherType}");

        Debug.Log($"RPS: {_rainParticleSystem} | SPS: {_snowParticleSystem}");

        // Grab the VolumetricClouds component from the volume
        if (skyFogGlobalVolume.profile.TryGet(out VolumetricClouds volumetricClouds))
        {
            _volumetricClouds = volumetricClouds;
            Debug.Log(_volumetricClouds);
        }
        
        StartCoroutine(FirstTimeLoadInitialise());
        StartCoroutine(WeatherEventTimer());
        
        _hasInitialLoadOccurred = true;
    }

    private IEnumerator FirstTimeLoadInitialise()
    {
        yield return new WaitForEndOfFrame();
        StartWeatherEvent();
    }
    
    /// <summary>
    /// Sets the starting weather event based on the current weather type (from a save most likely)
    /// </summary>
    private void StartWeatherEvent()
    {
        Debug.Log($"Weather event started: {currentWeatherType}");
        switch (currentWeatherType)
        {
            case WeatherType.Clear:
                ChangeCloudPreset();
                break;
            case WeatherType.Rain:
                ChangeCloudPreset();
                RainEvent();
                break;
            case WeatherType.Snow:
                ChangeCloudPreset();
                SnowEvent();
                break;
            default:
                break;
        }
    }
    
    /// <summary>
    /// Handles the preloading of the rain sound so that when it plays for the first time in game it does not lag
    /// </summary>
    /// <returns>Enumerator waits until 1f before continuing</returns>
    /// <remarks>This was in start originally but was moved into a coroutine as after merge in it did not want to work as it was</remarks>>
    private IEnumerator PreloadRainSound()
    {
        yield return new WaitForSeconds(1f);
        
        //var originalSoundVolume = AudioManager.Instance.sounds[24].source.volume;
        var originalSoundVolume = AudioManager.Instance.asset.GetAudioClipByName("Rain").source.volume;
        //AudioManager.Instance.sounds[24].source.volume = 0;
        AudioManager.Instance.asset.GetAudioClipByName("Rain").source.volume = 0;
        //AudioManager.Instance.Play(AudioManager.Instance.sounds[24]);
        AudioManager.Instance.PlaySoundByName("Rain", 1, null);
        yield return new WaitForEndOfFrame();
        AudioManager.Instance.StopPlay("Rain");
        //AudioManager.Instance.sounds[24].source.volume = originalSoundVolume;
        AudioManager.Instance.asset.GetAudioClipByName("Rain").source.volume = originalSoundVolume;
    }
    

    /// <summary>
    /// Handles the weather event logic
    /// </summary>
    private void Update()
    {
        if (!_canWeatherEventOccur)
        {
            return;
        }
        
        // Only update the weather change timer if no weather event is ongoing
        if (!weatherEventOccurring)
        {
            timeSinceLastWeatherEvent += Time.deltaTime;
        }
        
        // If it's time to trigger the weather event, start it
        if (timeSinceLastWeatherEvent >= periodBetweenWeatherEvents)
        {
            weatherEventOccurring = true;
            timeSinceLastWeatherEvent = 0;
        }

        // Start the weather event coroutine
        if (weatherEventOccurring && !_inCoroutine && elapsedWeatherEventDuration <= 0)
        {
            StartCoroutine(DecideWeatherEvent());
        }

        if (elapsedWeatherEventDuration > 0)
        {
            timeSinceLastWeatherEvent = 0;
        }
    }

    /// <summary>
    /// Handles the weather event coroutine
    /// </summary>
    /// <returns>Enumerator waits a single frame before continuing</returns>
    private IEnumerator DecideWeatherEvent()
    {
        _inCoroutine = true;

        if (canHaveMultipleWeatherEvents)
        {
            // Choose a random weather type from the enum

            // (0, 3) = 0, 1 or 2 
            var newWeatherType = Random.Range(0, 3);
            
            Debug.Log($"The {name} new weather type is: {newWeatherType}");
            currentWeatherType = (WeatherType)newWeatherType;
        }
        else
        {
            // We only do rain
            currentWeatherType = WeatherType.Rain;
        }
        
        Debug.Log("Weather event started");
        StartWeatherEvent();
        StartCoroutine(WeatherEventTimer());
        yield return null;
    }

    /// <summary>
    /// Updates the weather event timer
    /// </summary>
    /// <returns>Enumerator that waits for a single frame before continuing</returns>
    private IEnumerator WeatherEventTimer()
    {
        // Update the timer while the elapsed time is less than the weather event duration
        while (elapsedWeatherEventDuration < weatherEventDuration)
        {
            elapsedWeatherEventDuration += Time.deltaTime;
            yield return null;
        }
        
        elapsedWeatherEventDuration = 0f;
        ClearParticleEvent();

        yield return new WaitForSeconds(3f);  // Small delay

        // Reset states to allow the next weather event
        weatherEventOccurring = false;
        _inCoroutine = false;
    }

    #region WeatherEvents
    
    /// <summary>
    /// Handles the rain weather event
    /// </summary>
    private void RainEvent()
    {
        // Change the weather to rain
        rain.SetActive(true);
        //AdjustGlobalFog(50f, 200f, false);
        _rainEmissionModule.rateOverTime = 200;
        _rainParticleSystem.Play();
        
        //AudioManager.Instance.Play(AudioManager.Instance.sounds[24]);
        AudioManager.Instance.PlaySoundByName("Rain", 1, null);
    }
    
    /// <summary>
    /// Handles the snow weather event
    /// </summary>
    private void SnowEvent()
    {
        // Change the weather to snow
        snow.SetActive(true);
        _snowEmissionModule.rateOverTime = 100;
        _snowParticleSystem.Play();
    }
    
    #endregion
    
    /// <summary>
    /// Clears the current weather event
    /// </summary>
    private void ClearParticleEvent()
    {
        switch (currentWeatherType)
        {
            // Making the emission 0 is the workaround for Stop() not working due to the ParticleDestroyer
            case WeatherType.Clear:
                break;
            case WeatherType.Rain:
                _rainEmissionModule.rateOverTime = 0;
                _rainParticleSystem.Stop();
                AudioManager.Instance.StopPlay("Rain");
                break;
            case WeatherType.Snow:
                _snowEmissionModule.rateOverTime = 0;
                _snowParticleSystem.Stop();
                break;
            default:
                break;
        }
        
        // Change the weather to clear
        currentWeatherType = WeatherType.Clear;
        //AdjustGlobalFog(0,0, true);
        ChangeCloudPreset();
    }
    
    /// <summary>
    /// Changes the cloud preset based on the current weather type
    /// </summary>
    private void ChangeCloudPreset()
    {
        switch (currentWeatherType)
        {
            case WeatherType.Clear:
                if (_volumetricClouds != null)
                {
                    _volumetricClouds.cloudPreset = VolumetricClouds.CloudPresets.Sparse;
                }
                break;
            case WeatherType.Rain:
                if (_volumetricClouds != null)
                {
                    _volumetricClouds.cloudPreset = VolumetricClouds.CloudPresets.Overcast;
                }
                break;
            case WeatherType.Snow:
                SetUniqueCloudData(1f, 1000f, 0.75f);
                break;
            default:
                if (_volumetricClouds != null)
                {
                    _volumetricClouds.cloudPreset = VolumetricClouds.CloudPresets.Sparse;
                }
                break;
        }
    }
    
    /// <summary>
    /// Sets the unique cloud data for weather events
    /// </summary>
    /// <param name="bottomAltitude">Bottom Altitude of the Clouds</param>
    /// <param name="altitudeRange"> The Height of the Clouds</param>
    /// <param name="shapeFactor">Cloud Density</param>
    private void SetUniqueCloudData(float bottomAltitude, float altitudeRange, float shapeFactor)
    {
        // Eventually all weather events will use this once the appropriate values are found
        if (_volumetricClouds != null)
        {
            _volumetricClouds.cloudPreset = VolumetricClouds.CloudPresets.Custom;
            _volumetricClouds.bottomAltitude.value = bottomAltitude;
            _volumetricClouds.altitudeRange.value = altitudeRange;
            _volumetricClouds.shapeFactor.value = shapeFactor;
        }
    }
}