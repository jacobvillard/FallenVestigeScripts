using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Managers.SingletonManagers
{
    /// <summary>
    /// Objects that persist through scenes
    /// </summary>
    public class PersistentObject : MonoBehaviour
    {
        /// <summary>
        /// Make the object persist through scenes
        /// </summary>
        private void Start()
        {
            DontDestroyOnLoad(this);
        }
        
        /// <summary>
        /// Subscribe to events
        /// </summary>
        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            loadingMain += LoadingMainScene;
            loadingGameEnd += LoadingGameEndScene;
        }

        /// <summary>
        /// Unsubscribe from events
        /// </summary>
        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            loadingMain -= LoadingMainScene;
            loadingGameEnd -= LoadingGameEndScene;
        }

        /// <summary>
        /// Unsubscribe from events
        /// </summary>
        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            loadingMain -= LoadingMainScene;
            loadingGameEnd -= LoadingGameEndScene;
        }

        /// <summary>
        /// Event that fires when loading the main scene
        /// </summary>
        public static Action loadingMain;
        
        /// <summary>
        /// Event that fires when loading the game end scenes
        /// </summary>
        public static Action loadingGameEnd;
        
        /// <summary>
        /// When the scene loads, enable the object if its not the main menu otherwise destroy it 
        /// </summary>
        /// <param name="scene">The scene being loaded</param>
        /// <param name="mode">The load mode of the scene</param>
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.buildIndex != 0)
            {
                gameObject.SetActive(true);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// When loading the main scene, destroy the object
        /// </summary>
        private void LoadingMainScene()
        {
            Destroy(gameObject);   
        }
        
        /// <summary>
        /// When loading the game end scene, destroy the object
        /// </summary>
        private void LoadingGameEndScene()
        {
            Destroy(gameObject);
        }
    }
}