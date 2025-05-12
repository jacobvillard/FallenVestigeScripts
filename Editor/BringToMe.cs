using System.Media;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    /// <summary>
    /// Editor tool that brings the player to the scene camera when pressing Shift + X in the editor scene GUI
    /// </summary>
    [InitializeOnLoad]
    public class BringToMe
    {
        //Reference to the player object
        private static Player.Player _player;
        
        //Path to the sound file
        private static string filePath = "Assets/Sound/uiiiiiiii.wav";
    
        /// <summary>
        /// Subscribes to relevant events when Editor is loaded or scripts are recompiled
        /// </summary>
        static BringToMe()
        {
            // Subscribe to the duringSceneGui event
            SceneView.duringSceneGui += OnSceneGUI;
        }

        /// <summary>
        /// When in the scene GUI, if Shift + X is pressed, bring the player to the scene camera
        /// </summary>
        /// <param name="sceneView">The scene view</param>
        private static void OnSceneGUI(SceneView sceneView)
        {
            //Debug.Log("Are we even here?");
            
            //Key Press event
            Event e = Event.current;
            
            // Handle the event when Shift + X is pressed
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.X && e.modifiers == EventModifiers.Shift)
            {
                // If player is null find the object with the player script and assign it
                if (_player == null)
                {
                    _player = Object.FindObjectOfType<Player.Player>();
                } 
            
                // If player is not null and SceneView is not null, set the player position to the scene camera position
                if (SceneView.lastActiveSceneView != null && _player != null)
                {
                    //Set the scene camera to the last active scene camera
                    Camera sceneCamera = SceneView.lastActiveSceneView.camera;
                    
                    //If the scene camera is not null
                    if (sceneCamera != null)
                    {
                        //Set the player position to the scene camera position
                        Vector3 cameraPosition = sceneCamera.transform.position;
                        _player.transform.position = cameraPosition;
                        
                        //If the file exists, play the sound
                        if (System.IO.File.Exists(filePath))
                        {
                            Debug.Log("Should play sound");
                            SoundPlayer player = new SoundPlayer(filePath);
                            player.Play();
                        }
                        //No sound file found
                        else
                        {
                            Debug.LogError("File does not exist");
                        }
                    }
                    //No scene camera found
                    else
                    {
                        Debug.LogError("No scene camera found");
                    }
                }
                //Either player or SceneView is null
                else
                {
                    Debug.Log($"Either player: {_player}, or SceneView: {SceneView.lastActiveSceneView} is null");
                }
            }
            // If Control + X is pressed, bring the player to the cabin
            else if (e.type == EventType.KeyDown && e.keyCode == KeyCode.X && e.modifiers == EventModifiers.Control)
            {
                // If player is null find the object with the player script and assign it
                if (_player == null)
                {
                    _player = Object.FindAnyObjectByType<Player.Player>();
                } 
            
                // If player is not null and SceneView is not null, set the player position to the cabin position
                _player.transform.position = new Vector3(1244.87683f, 19.8334732f, 633.471619f);
                        
                //If the file exists, play the sound
                if (System.IO.File.Exists(filePath))
                {
                    Debug.Log("Should play sound");
                    SoundPlayer player = new SoundPlayer(filePath);
                    player.Play();
                }
                //No sound file found
                else
                {
                    Debug.LogError("File does not exist");
                }
            }
            //Either player or SceneView is null
            else
            {
                Debug.Log($"Either player: {_player}, or SceneView: {SceneView.lastActiveSceneView} is null");
            }
        }
    }
}
