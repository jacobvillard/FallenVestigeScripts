using UnityEngine;
using UnityEngine.Audio;

//Namespace for the audio system
namespace Audio
{
    /// <summary>
    /// Sound class that holds the sound information
    /// </summary>
    [System.Serializable]
    public class Sound 
    {
        /// <summary>
        /// The name of the sound
        /// </summary>
        public string nameOfSound;
    
        /// <summary>
        /// The sound clip
        /// </summary>
        public AudioClip sound;
    
        /// <summary>
        /// The audio mixer group
        /// </summary>
        public AudioMixerGroup group;

        /// <summary>
        /// The volume of the sound
        /// </summary>
        [Range(0.0001f, 1f)] 
        public float volumeOfSound = 1f;

        /// <summary>
        /// If the sound can loop
        /// </summary>
        public bool soundCanLoop;
    
        /// <summary>
        /// If the sound can play on awake
        /// </summary>
        public bool soundCanPlayOnAwake;
    
        /// <summary>
        /// The audio source
        /// </summary>
        [HideInInspector]
        public AudioSource source;
    }
}
