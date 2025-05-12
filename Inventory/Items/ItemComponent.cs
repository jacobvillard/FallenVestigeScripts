using System;
using Managers;
using Managers.SingletonManagers;
using UnityEngine;

// namespace Inventory
namespace Inventory {
    
    /// <summary>
    /// Super class for item containing base functionality of usable game items
    /// </summary>
    public class ItemComponent : MonoBehaviour {
        
        /// <summary>
        /// A reference to the item data
        /// </summary>
        public Item ItemData;

        /// <summary>
        /// Initialize item data
        /// </summary>
        /// <param name="item"></param>
        public void Initialize(Item item) {
            ItemData = item;
        }
    
        /// <summary>
        /// A global function to check if item usage should be paused
        /// </summary>
        /// <returns></returns>
        protected bool CanUse() {
            return !(GameManager.Instance.gameIsPaused || GameManager.Instance.inSettings || GameManager.Instance.inInventoryWheel ||GameManager.Instance.inWatchUi 
                     || GameManager.Instance.inFullscreenWatchUi || GameManager.Instance.inConfirmationBox || GameManager.Instance.inGameEndUI 
                     || GameManager.Instance.playerIsDead || GameManager.Instance.inDecoderUI) && InventoryManager.Instance.CurrentEquippedItem == gameObject;
        }
        
        /// <summary>
        /// Base use function, overriden
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public virtual void Use() {
            throw new System.NotImplementedException();

        }
    }
}
