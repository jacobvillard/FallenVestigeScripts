using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Audio;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace Managers
{
    /// <summary>
    /// Controls the audio in the game
    /// </summary>
    public class AudioManager : Singleton<AudioManager>
    {
        /// <summary>
        /// Audio mixer group to assign the sounds to
        /// </summary>
        public AudioMixerGroup mixerGroup;
        
        /// <summary>
        /// Audio mixer to control the volume of the sounds
        /// </summary>
        public AudioMixer mixer;
        //public Sound[] sounds;

        /// <summary>
        /// Audio source to play one shot sounds
        /// </summary>
        AudioSource _oneShotAudioSource; 
        
        /// <summary>
        /// Reference to the sound assets
        /// </summary>
        public SoundAssets asset;
    
        /// <summary>
        /// Key for the music volume
        /// </summary>
        public const string MUSIC_KEY = "musicVolume";
        
        /// <summary>
        /// Key for the sfx volume
        /// </summary>
        public const string SFX_KEY = "sfxVolume";

        /// <summary>
        /// Music volume
        /// </summary>
        public static float musicVolume;
        
        /// <summary>
        /// SFX volume
        /// </summary>
        public static float sfxVolume;
    
        // Can add soundtrack logic etc as well
        // if x scene x plays etc
        // if x area x plays etc
        private string _soundToPlay;

        /// <summary>
        /// Delays the reset of the volume sliders
        /// </summary>
        /// <returns></returns>
        private IEnumerator Delay()
        {
            //Wait for the end of the frame to reset the sliders
            yield return new WaitForEndOfFrame();
            
            //Reset the sliders
            var volumeSlider = FindObjectOfType<VolumeSlider>();
            volumeSlider.ResetSliders();
        }
        
        /// <summary>
        /// Subscribes to the scene loaded event
        /// </summary>
        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        
        /// <summary>
        /// Unsubscribes from the scene loaded event
        /// </summary>
        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        /// <summary>
        /// Unsubscribes from the scene loaded event
        /// </summary>
        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
        
        private int _previousIndex = -1; // The previous scene index
        private int _tally; // The number of times the scene has been loaded
         
        // IT RUNS IN OTHER SCENES - NEEDS FIXING THOUGH
        
        /// <summary>
        /// On scene loaded
        /// </summary>
        /// <param name="scene"></param>
        /// <param name="mode"></param>
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // Start coroutine to reset the volume sliders
            StartCoroutine(Delay());

            // If the scene is not the main scene, reset the tally
            if (scene.buildIndex != 1)
            {
                _tally = 0;
            }
            
            //If the tally is greater than 1, return
            if (_tally >= 1)
            {
                return;
            }
            
            // If the scene is the main or the main menu scene and previous is not main
            if ((scene.buildIndex == 1 || scene.buildIndex == 0) && _previousIndex != 1)
            {
                _tally++; // Increment the tally
                StartCoroutine(ResetAudioSources()); // Reset the audio sources
            }
            
            //Set the previous index to the current scene index
            _previousIndex = scene.buildIndex;
            
            //Set the sound to play based on the scene index
            switch (scene.buildIndex)
            {
                case 1:
                    // main
                    _soundToPlay = "MainAmbience";
                    break;
                case 3:
                    // cave
                    _soundToPlay = "CaveAmbience";
                    break;
                case 4:
                    // bunker one
                    _soundToPlay = "BunkerAmbience";
                    break;
                case 5:
                    // spaceship
                    _soundToPlay = "SpaceshipAmbience";
                    break;
                case 6:
                    // bunker two
                    _soundToPlay = "BunkerAmbience";
                    break;
                case 7:
                    // bunker three
                    _soundToPlay = "BunkerAmbience";
                    break;
                default:
                    return;
            }

            //Start the ambience sound
            StartCoroutine(PlaySceneAmbience());
        }

        /// <summary>
        /// Calls base and loads the volume
        /// </summary>
        private new void Awake()
        {
            //Call the base awake
            base.Awake();
            
            //Load the volume
            LoadVolume();
        }

        /// <summary>
        /// Deletes all audio sources and reassigns them to the sounds in the list
        /// </summary>
        /// <returns></returns>
        private IEnumerator ResetAudioSources()
        {
            //Get all the audio sources in the scene
            var sources = GetComponents<AudioSource>();
            
            // Destroy all the audio sources
            foreach (var source in sources)
            {
                Destroy(source);
            }

            yield return null; // Wait for Destroy to complete

            //Clear the audio sources list
            audioSources.Clear();

            //For each sound in the list
            foreach (Sound sound in asset.audioClips)
            {
                //Apply variables of the sound to the audio source
                sound.source = gameObject.AddComponent<AudioSource>(); 
                sound.source.clip = sound.sound; //
                sound.source.loop = sound.soundCanLoop;
                sound.source.volume = sound.volumeOfSound;
                sound.source.playOnAwake = sound.soundCanPlayOnAwake;

                sound.source.outputAudioMixerGroup = mixerGroup;
                sound.source.outputAudioMixerGroup = sound.group;

                if (sound.soundCanPlayOnAwake)
                {
                    //sound.source.Play();
                }
            }

            //Add all the audio sources to the list
            audioSources.AddRange(GetComponents<AudioSource>());
            
            //Load the volume
            LoadVolume();
        }

        // Not the best code in the world but does the job, stamina and health sounds should not be
        // played through the PlayerController it is the AudioManagers job to play sounds
        public List<AudioSource> audioSources;
        
        /// <summary>
        /// Handles the audioSources chaching and plays the campfire sound if not in the main menu
        /// </summary>
        private void Start()
        {
            // Cache all AudioSource components once
            //audioSources.AddRange(GetComponents<AudioSource>());

            if (SceneManager.GetActiveScene().name == "Main Menu")
            {
                // Call the main menu soundtrack after a delay so the list has had time to initialise
                Invoke(nameof(DelayMenuSoundtrack), 2f);
            }
        
            //PlayClipAtPoint(sounds[7], new Vector3(513, 28, 1140));
        }

        /// <summary>
        /// Starts up the menu soundtrack after a set delay
        /// </summary>
        private void DelayMenuSoundtrack()
        {
            PlaySoundByName("MainMenuTrack", 1, null);
            // Campfire
            //PlayClipAtPoint(asset.GetAudioClipByName("Campfire01"), new Vector3(513, 28, 1140));
        }

        /// <summary>
        /// Grabs the volume + sfx from player prefs and assigns it to the mixer
        /// </summary>
        private void LoadVolume()
        {
            musicVolume = PlayerPrefs.GetFloat(MUSIC_KEY, 1);
            sfxVolume = PlayerPrefs.GetFloat(SFX_KEY, 1);

            mixer.SetFloat(VolumeSlider.MIXER_MUSIC, Mathf.Log10(musicVolume) * 20);
            mixer.SetFloat(VolumeSlider.MIXER_SFX, Mathf.Log10(sfxVolume) * 20);
        }

        /// <summary>
        /// Plays a sound
        /// </summary>
        /// <param name="sound">The sound to be played</param>
        private void Play(Sound sound)
        {
            sound.source.clip = sound.sound;
            if (!sound.source.isPlaying)
            {
                sound.source.Play();
            }
        }
    
        /// <summary>
        /// Plays a sound once that does not interrupt other sounds
        /// </summary>
        /// <param name="sound">The sound to be played</param>
        /// <param name="obj">The GameObject</param>
        public void PlayOneShot(Sound sound, GameObject obj)
        {
            //Set the audio source to the object
            AudioSource audioSource = obj.GetComponent<AudioSource>();

            if (audioSource == null)
            {
                audioSource = obj.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
            }

            //Debug.Log(sound.group);
            if (sound.group != null)
            {
                audioSource.outputAudioMixerGroup = sound.group;
            }
            else
            {
                audioSource.outputAudioMixerGroup = mixerGroup;
            }
        
            //Play the sound
            audioSource.volume = sound.volumeOfSound;
            audioSource.PlayOneShot(sound.sound);
        }

        /// <summary>
        /// Plays a sound with a local audio source
        /// </summary>
        /// <param name="sound">The sound</param>
        /// <param name="obj">the object to play it on</param>
        private void PlayWithLocalAudioSource(Sound sound, GameObject obj)
        {
            //Set the audio source to the object
            AudioSource audioSource = obj.GetComponent<AudioSource>();

            if (audioSource == null)
            {
                audioSource = obj.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
            }

            //Debug.Log(sound.group);
            if (sound.group != null)
            {
                audioSource.outputAudioMixerGroup = sound.group;
            }
            else
            {
                audioSource.outputAudioMixerGroup = mixerGroup;
            }
        
            //Play the sound
            audioSource.volume = sound.volumeOfSound;
            audioSource.clip = sound.sound;
            audioSource.spatialBlend = 1; // 3D sound

            if (audioSource.isPlaying)
            {
                return;
            }

            if (GameManager.Instance.playerIsDead)
            {
                return;
            }
            audioSource.Play();
            
        }
        
        
        /// <summary>
        /// Plays a sound at a specific point in the world
        /// </summary>
        /// <param name="sound">The sound to be played</param>
        /// <param name="position">The world position to play the sound at</param>
        public void PlayClipAtPoint(Sound sound, Vector3 position)
        {
            AudioSource.PlayClipAtPoint(sound.sound, position, sound.volumeOfSound);
        }

        /// <summary>
        /// Plays a sound by name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type">1 is Play -> 2 is PlayOneShot -> 3 is PlayWithLocalAudioSource</param>
        public void PlaySoundByName(string name, int type, GameObject gameObject) {
        
            var clip = asset.GetAudioClipByName(name);

            // Debug.LogError($"Playing sound: {name} with type: {type}");
            // Awesome and cool error checking
            if (clip == null || clip.sound == null)
            {
                Debug.LogError($"[AudioManager] No sound or clip found with name: {name}, called from PlaySoundByName with type: {type}");
                return;
            }
            
            //Switch statement to play the sound based on the type
            switch (type) {
                case 1:// Play normal
                    Play(clip);
                    break;
                case 2: //Play one shot
                    if(gameObject == null) {
                        gameObject = this.gameObject;
                    }
                    PlayOneShot(clip, gameObject);
                    break;
                case 3: //Play with local audio source
                    PlayWithLocalAudioSource(clip, gameObject);
                    break;
            }
        }
    
        /// <summary>
        /// Stops a sound from playing by name / if calling on a sound from the AudioAssets that has been converted into an AudioSource then
        /// all naming must match, the file name / AudioAssets asset sound name / Objective voicelineToPlay name etc (case sensitive)
        /// </summary>
        /// <param name="clipName">The name of the clip to stop playing</param>
        public void StopPlay(string clipName)
        {
            foreach (var audioSource in audioSources)
            {
                if (audioSource.clip != null && audioSource.clip.name == clipName)
                {
                    audioSource.Stop();
                    break;
                }
            }
        }

        //List of paused sounds
        private Dictionary<AudioSource, float> _pausedSounds = new ();

        /// <summary>
        /// Pauses all the sounds that are currently playing and stores them in a dictionary with their current time
        /// </summary>
        public void PauseAllSounds()
        {
            _pausedSounds.Clear(); //Clear the paused sounds list
            //var audioSources = GetComponents<AudioSource>();
            //var audioSources = FindObjectsByType(FindObjectsSortMode.None)Type<AudioSource>();
            
            //Get all the audio sources in the scene
            var sceneAudioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
            
            //Stop all the sounds that are currently playing
            foreach (var audioSource in sceneAudioSources)
            {
                if (audioSource.clip != null && audioSource.isPlaying)
                {
                    _pausedSounds[audioSource] = audioSource.time;
                    audioSource.Stop();
                }
            }
        }

        /// <summary>
        /// Plays all the sounds that were paused and sets their time to the time they were at when paused
        /// </summary>
        public void ResumeAllSounds()
        {
            //Debug.LogError("Called resume sounds");
            
            //Play all the sounds that were paused
            foreach (var pair in _pausedSounds)
            {
                var audioSource = pair.Key;
                audioSource.time = pair.Value;
                audioSource.Play();
            }
            _pausedSounds.Clear(); //Clear the paused sounds list
        }

        /// <summary>
        /// Delays a voiceline by a certain amount of time
        /// </summary>
        /// <param name="delay">The amount of time to delay</param>
        /// <param name="nameOfVoiceline">The voiceline that is being played</param>
        /// <param name="type">The type of play method</param>
        /// <param name="obj">Decides where to play a sound if not null</param>
        /// <returns></returns>
        public IEnumerator DelayVoiceline(float delay, string nameOfVoiceline, int type, GameObject obj)
        {
            yield return new WaitForSeconds(delay); //yield return the delay
            PlaySoundByName(nameOfVoiceline, type, obj); //Play the voiceline
        }
        
        /// <summary>
        /// Plays the ambience sound for the scene
        /// </summary>
        /// <returns></returns>
        private IEnumerator PlaySceneAmbience()
        {
            //Yield return new WaitForSeconds(2f)
            yield return new WaitForSeconds(2f);
        
            //Play the sound ambience
            PlaySoundByName(_soundToPlay, 1, null);
        }
    }
}
