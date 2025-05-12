using System;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;

//Namespace for the inventory items
namespace Inventory.Items {
    /// <summary>
    /// Manages torch logic
    /// </summary>
    public class Torch : ItemComponent,IRefreshKeybindings {
        
        
        /// <summary>
        /// The light component attached to the torch
        /// </summary>
        [Header("Torch Values")]
        public Light torchLight; 
        [SerializeField] private KeyCode useTorch = KeyCode.Mouse0; //The key to use the torch
        [SerializeField] private InputSO inputSo; //Reference to the input scriptable object
        [SerializeField] private string toggleSoundFx = "torchToggle"; //The sound to play when the torch is toggled
        
        private void Start() {
            //Get the torch light
            torchLight = GameManager.Instance.armsAnimator.transform.GetComponentInChildren<AnimRefs>().torchLight;
            
            //Set the light to off
            torchLight.enabled = false;
        }

        private void OnEnable()
        {
            // Ensure that when equipped the torch is using the correct keybind
            RefreshKeybindings();
        }

        private void Update() {
            // InventoryManager.Instance.UseItem  replace use torch call if i did this wrong
            //Key binds for torch
            if (Input.GetKeyDown(useTorch) && !GameManager.Instance.inFullscreenWatchUi && !GameManager.Instance.inInventoryWheel && !GameManager.Instance.gameIsPaused) 
            {
                Use();
            }
        }

        /// <summary>
        /// Event to call when the torch is used
        /// </summary>
        public static Action<bool> onUseTorchAction; 
        
        /// <summary>
        /// Local use function for torch
        /// </summary>
        public override void Use() {
            //Return if the player cant use the torch
            if (!CanUse()) { 
                return;
            }
        
            //Switch the state of the light
            torchLight.enabled = !torchLight.enabled;
            
            //Invoke the event
            onUseTorchAction?.Invoke(torchLight.enabled);
            
            //Play the sound effect
            AudioManager.Instance.PlaySoundByName(toggleSoundFx, 2, null);
        }

        /// <summary>
        /// Refreshes the keybindings for the torch
        /// </summary>
        public void RefreshKeybindings()
        {
            //Gets the keybinding for the torch
            useTorch = inputSo.GetKeyForAction("useTorch", useTorch);
        }
    }
}
