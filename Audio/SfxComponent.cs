using Managers;
using UnityEngine;
using UnityEngine.Serialization;

namespace Audio {
    /// <summary>
    /// A component that plays sound effects. This script is intended to be an addon>
    /// </summary>
    public class SfxComponent : MonoBehaviour
    {
        
        //The sound assets that can be played
        public SoundAssets SoundAssets;

        /// <summary>
        /// Play a sound effect
        /// </summary>
        /// <param name="sound">The sound to play</param>
        public void PlaySound(Sound sound)
        {
            //Play the sound via the audio manager
            AudioManager.Instance.PlayOneShot(sound, this.gameObject);
        }


        /// <summary>
        /// Play a sound effect at a specified location
        /// </summary>
        /// <param name="sound">The sound to play</param>
        /// <param name="location">The location to play the sound</param>
        protected void PlaySoundAtLocation(Sound sound, Vector3 location)
        {
            //Play the sound via the audio manager
            AudioManager.Instance.PlayClipAtPoint(sound, location);
        }
    }
}
