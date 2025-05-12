using System.Collections.Generic;
using UnityEngine;

//Namespace for the audio system
namespace Audio {
    /// <summary>
    /// Scriptable object to store global sound assets
    /// </summary>
    [CreateAssetMenu(fileName = "SoundAssets", menuName = "ScriptableObjects/SoundAssets", order = 1)]
    public class SoundAssets : ScriptableObject
    {
        /// <summary>
        /// // List of all sound entries
        /// </summary>
        public List<Sound> audioClips; 
    
        /// <summary>
        /// Returns the audio clip by name
        /// </summary>
        /// <param name="name">The name of the audio you clip you want to play</param>
        /// <returns></returns>
        public Sound GetAudioClipByName(string name) {
            return audioClips.Find(clip => clip.nameOfSound == name);
        }
        
        /// <summary>
        /// A method to get a random sound from the list
        /// </summary>
        /// <returns></returns>
        public Sound GetRandomSound() {
            return audioClips[Random.Range(0, audioClips.Count)];
        }

        /// <summary>
        /// Returns a random sound from a range
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public Sound GetRandomSoundWithRange(int from, int to) {
            if (to > audioClips.Count) to = audioClips.Count;
            return audioClips[Random.Range(from, to)];
        }
    }
    
}