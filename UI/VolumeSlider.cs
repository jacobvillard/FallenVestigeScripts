using Managers;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/// <summary>
/// Handles the volume sliders for the music and sfx
/// </summary>
public class VolumeSlider : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    
    /// <summary>
    /// The name of the MIXER_MUSIC in the audio mixer
    /// </summary>
    public const string MIXER_MUSIC = "MusicVolume";
    
    /// <summary>
    /// The name of the MIXER_SFX in the audio mixer
    /// </summary>
    public const string MIXER_SFX = "SFXVolume";
    
    /// <summary>
    /// Adds listeners to the sliders
    /// </summary>
    private void Awake()
    {
        musicSlider.onValueChanged.AddListener(SetMusicVolumeSetter);
        sfxSlider.onValueChanged.AddListener(SetSFXVolumeSetter);
    }

    /// <summary>
    /// Sets the sliders to the player prefs values
    /// </summary>
    private void Start()
    {
        musicSlider.value = PlayerPrefs.GetFloat(AudioManager.MUSIC_KEY, 1f);
        sfxSlider.value = PlayerPrefs.GetFloat(AudioManager.SFX_KEY, 1f);
        
        // Assign the value to the mixer as well. Without this slider visually will be at 0 but the sound will be at 1.
        SetMusicVolumeSetter(musicSlider.value);
        SetSFXVolumeSetter(sfxSlider.value);
    }

    /// <summary>
    /// Resets the sliders to the default values
    /// </summary>
    public void ResetSliders()
    {
        PlayerPrefs.SetFloat(AudioManager.MUSIC_KEY, musicSlider.value);
        PlayerPrefs.SetFloat(AudioManager.SFX_KEY, sfxSlider.value);
        
        musicSlider.value = PlayerPrefs.GetFloat(AudioManager.MUSIC_KEY, 1f);
        sfxSlider.value = PlayerPrefs.GetFloat(AudioManager.SFX_KEY, 1f);
        
        // Assign the value to the mixer as well. Without this slider visually will be at 0 but the sound will be at 1.
        SetMusicVolumeSetter(musicSlider.value);
        SetSFXVolumeSetter(sfxSlider.value);
    }

    /// <summary>
    /// Saves the volume values to player prefs
    /// </summary>
    private void OnDisable()
    {
        PlayerPrefs.SetFloat(AudioManager.MUSIC_KEY, musicSlider.value);
        PlayerPrefs.SetFloat(AudioManager.SFX_KEY, sfxSlider.value);
    }

    /// <summary>
    /// Sets the music volume in the mixer
    /// </summary>
    /// <param name="volumeValue">volume level</param>
    private void SetMusicVolumeSetter(float volumeValue)
    {
        mixer.SetFloat(MIXER_MUSIC, Mathf.Log10(volumeValue) * 20);
    }
    
    /// <summary>
    /// Sets the sfx volume in the mixer
    /// </summary>
    /// <param name="volumeValue">volume level</param>
    private void SetSFXVolumeSetter(float volumeValue)
    {
        mixer.SetFloat(MIXER_SFX, Mathf.Log10(volumeValue) * 20);
    }
}
