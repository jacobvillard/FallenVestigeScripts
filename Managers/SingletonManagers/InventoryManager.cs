using System.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Audio;
using Inventory.Button;
using Inventory.Commands;
using Inventory.Deprecated;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using SkillTree;
using Object = UnityEngine.Object;

// Inventory namespace
namespace Inventory {
    /// <summary>
    /// Manages player inventory
    /// </summary>
    public class InventoryManager : Singleton<InventoryManager>, IRefreshKeybindings {

        #region Properties
        
        /// <summary>
        /// A list of item currently inventory
        /// </summary>
        public List<InventoryBtn> itemInventoryBtns;
        /// <summary>
        /// The inventory slots
        /// </summary>
        public InventorySlot[] inventorySlots = new InventorySlot[8];
        
        /// <summary>
        /// Reference to the inventory weapon wheel game object
        /// </summary>
        [SerializeField] private GameObject inventoryWeaponWheel;
        
        /// <summary>
        /// The spawn position of items when picked up
        /// </summary>
        [SerializeField] private Transform itemSpawnPosition;
        
        /// <summary>
        /// Reference to the crosshair
        /// </summary>
        [SerializeField] private GameObject crosshair;
        
        [FormerlySerializedAs("backPackObj")] [SerializeField] private GameObject backPackGameObject;
        
        
        /// <summary>
        /// Reference to the sprite that follows the mouse
        /// </summary>
        [SerializeField] private Image crosshairSprite;
        
        /// <summary>
        /// Tool tip text
        /// </summary>
        [SerializeField] private TextMeshProUGUI toolTipText;
        
        
        /// <summary>
        /// The inventory full text
        /// </summary>
        [FormerlySerializedAs("InventoryFullTxt")] public TextMeshProUGUI inventoryFullTxt;
        
        /// <summary>
        /// Reference to the sfx component
        /// </summary>
        public SfxComponent sfxComponent;
        
       
        
        // Inventory Key binds
        
        /// <summary>
        /// The input scriptable object
        /// </summary>
        [FormerlySerializedAs("_inputSo")]
        [Header("Inventory Key binds")]
        [SerializeField]
        public InputSO inputSo;
        
        /// <summary>
        /// Keybinds for the inventory
        /// </summary>
        [SerializeField] private KeyCode inventory = KeyCode.Tab;
        [SerializeField] private KeyCode useItem = KeyCode.Mouse0;
        [SerializeField] private KeyCode ads = KeyCode.Mouse1;
        [SerializeField] private KeyCode reload = KeyCode.R; 


        /// <summary>
        /// Struct for inventory slots
        /// </summary>
        [Serializable]
        public struct InventorySlot
        {
            /// <summary>
            /// The item
            /// </summary>
            public Item item;

            /// <summary>
            /// The stack size
            /// </summary>
            public int stackSize;
        }

        /// <summary>
        /// Bool to check if the crosshair should be reenabled
        /// </summary>
        private bool _shouldReenableCrosshair;
        
        //The item pool

        /// <summary>
        /// If we are over the background button
        /// </summary>
        [Header("Flags for Weapon Wheel Drag and Drop")]
        private bool _isOverBgButton;      
        
        /// <summary>
        /// If we are dragging an item
        /// </summary>
        private bool _isDraggingItem;           
        
        /// <summary>
        /// The index we started dragging from
        /// </summary>
        [Header("Indexes Weapon Wheel Drag and Drop")]
        private int _startedDragFromIndex = -1; 
        
        /// <summary>
        ///  The index we are over
        /// </summary>
        private int _isOverIndex;               
        
        private float _timeToThreshold = 0.1f;
        private float _currentTime = 0;
        
        
        // Command invoker
        private readonly CommandInvoker _commandInvoker = new ();

        #endregion
        
        //todo: Pull out    
        /// <summary>
        /// Reference to the skill tree game object
        /// </summary>
        [SerializeField] public GameObject skillTreeGameObject;
        
        /// <summary>
        /// Flag to check if the laser rifle is overheated
        /// </summary>
        public bool isLaserRifleOverheated;
        
        /// <summary>
        /// Float to track the laser rifle heat
        /// </summary>
        public float laserRifleHeat;
        
        /// <summary>
        /// Float to track the laser rifle cool down rate
        /// </summary>
        public float laserRifleCoolDownRate = 5f;


        #region Encapsulation Properties

        /// <summary>
        /// Reference to the inventory weapon wheel game object
        /// </summary>
        public GameObject InventoryWeaponWheel {
            get => inventoryWeaponWheel;
            set => inventoryWeaponWheel = value;
        }

        /// <summary>
        /// The spawn position of items when picked up
        /// </summary>
        public Transform ItemSpawnPosition {
            get => itemSpawnPosition;
            set => itemSpawnPosition = value;
        }

        /// <summary>
        /// Reference to the crosshair
        /// </summary>
        public GameObject Crosshair {
            get => crosshair;
            set => crosshair = value;
        }

        /// <summary>
        /// Keybind for using an item
        /// </summary>
        public KeyCode UseItem {
            get => useItem;
            set => useItem = value;
        }

        /// <summary>
        /// Keybind for ads
        /// </summary>
        public KeyCode Ads {
            get => ads;
            set => ads = value;
        }

        /// <summary>
        /// Keybind for reloading
        /// </summary>
        public KeyCode Reload {
            get => reload;
            set => reload = value;
        }

      

        /// <summary>
        /// A game object reference to the current equipped item
        /// </summary>
        public GameObject CurrentEquippedItem { get; set; }

        /// <summary>
        /// This bool is used by the interaction to check if there is a holstered weapon
        /// </summary>
        public bool HolsterEnabled { get; set; }

        /// <summary>
        /// Bool to check if the crosshair should be reenabled
        /// </summary>
        public bool ShouldReenableCrosshair {
            get => _shouldReenableCrosshair;
            set => _shouldReenableCrosshair = value;
        }

        /// <summary>
        /// Public list for itempool
        /// </summary>
        public List<GameObject> ItemPool { get; set; } = new ();

        /// <summary>
        /// If we are over the background button
        /// </summary>
        public bool IsOverBgButton {
            get => _isOverBgButton;
            set => _isOverBgButton = value;
        }

        /// <summary>
        /// If we are dragging an item
        /// </summary>
        public bool IsDraggingItem {
            get => _isDraggingItem;
            set => _isDraggingItem = value;
        }

        /// <summary>
        /// The index we started dragging from
        /// </summary>
        public int StartedDragFromIndex {
            get => _startedDragFromIndex;
            set => _startedDragFromIndex = value;
        }

        /// <summary>
        ///  The index we are over
        /// </summary>
        public int IsOverIndex {
            get => _isOverIndex;
            set => _isOverIndex = value;
        }

        /// <summary>
        /// Tool tip text
        /// </summary>
        public TextMeshProUGUI ToolTipText {
            get => toolTipText;
            set => toolTipText = value;
        }

        /// <summary>
        /// The current xp of the player
        /// </summary>
        public int CurrentXp
        {
            get => currentXp;
            set => currentXp = value;
        }

        /// <summary>
        /// Next skill point threshold
        /// </summary>
        public int NextSkillPointThreshold
        {
            get => nextSkillPointThreshold;
            set => nextSkillPointThreshold = value;
        }

        /// <summary>
        /// xp increment per skill point
        /// </summary>
        public int XpIncrementPerSkillPoint
        {
            get => xpIncrementPerSkillPoint;
            set => xpIncrementPerSkillPoint = value;
        }

        #endregion

        /// <summary>
        /// Currently selected item index
        /// </summary>
        public int currentItemIndex;


        /// <summary>
        /// Add an item to the inventory
        /// </summary>
        /// <param name="item">The item</param>
        /// <param name="quantity">The amount</param>
        /// <param name="index">The index to add it</param>
        /// <returns>If function was successful</returns>
        public bool AddItem(Item item, int quantity, int index)
        {
            var command = new AddItemCommand(this, item, quantity, index);
            return _commandInvoker.ExecuteCommand(command);
        }

        /// <summary>
        /// Remove an item from the inventory
        /// </summary>
        /// <param name="item">The item</param>
        /// <param name="quantity">The amount</param>
        /// <param name="index">Specify an index to remove from a specific slot or a negative number to look for first instance</param>
        /// <returns>If function was successful</returns>
        public bool RemoveItem(Item item, int quantity, int index)
        {
            var command = new RemoveItemCommand(this, item, quantity, index);
            return _commandInvoker.ExecuteCommand(command);
        }
        
        /// <summary>
        /// Check if we have an item in the inventory
        /// </summary>
        /// <param name="item">The item we are looking for</param>
        /// <returns>true or false</returns>
        public bool CheckForItem(Item item)
        {
            var command = new CheckForItemCommand(this, item);
            return _commandInvoker.ExecuteCommand(command);
        }
        
        /// <summary>
        /// Check if we have an item in the inventory
        /// </summary>
        /// <param name="item">The item we are looking for</param>
        /// <returns>true or false</returns>
        public bool CheckForItemDupe(Item item)
        {
            var command = new CheckForItemCommandDupe(this, item);
            return _commandInvoker.ExecuteCommand(command);
        }
        
        /// <summary>
        /// Select an item
        /// </summary>
        /// <param name="index">The index we want to select</param>
        /// <param name="toggleInventoryUI">If we want to close the inv wheel</param>
        /// <returns>If function was successful</returns>
        public bool SelectItem( int index, bool toggleInventoryUI)
        {
            var command = new SelectItemCommand( this, index, toggleInventoryUI);
            return _commandInvoker.ExecuteCommand(command);
        }
        
        /// <summary>
        /// Holster an item
        /// </summary>
        /// <param name="nullifyCurrentEquipped">Nulls current equiped item</param>
        /// <returns>If function was successfu</returns>
        public bool HolsterItem(bool nullifyCurrentEquipped)
        {
            var command = new HolsterItemCmd(this, nullifyCurrentEquipped);
            return _commandInvoker.ExecuteCommand(command);
        }
        
        /// <summary>
        /// Drop an item
        /// </summary>
        public void DropItem(int index) 
        {
            var command = new DropItemCmd(this, index);
            _commandInvoker.ExecuteCommand(command);
        }
        
        /// <summary>
        /// Move an item
        /// </summary>
        /// <param name="oldIndex">Original Index</param>
        /// <param name="newIndex">Index we move to</param>
        public void MoveItem(int oldIndex, int newIndex) 
        {
            var command = new MoveItemCmd(this, oldIndex, newIndex);
            _commandInvoker.ExecuteCommand(command);
        }

        /// <summary>
        /// Toggle the inventory UI
        /// </summary>
        /// <param name="openingAnotherMenu">If we are opening another menu</param>
        public void ToggleInventoryUI(bool openingAnotherMenu) 
        {
            var command = new ToggleInventoryMenuCmd(this, openingAnotherMenu);
            _commandInvoker.ExecuteCommand(command);
            
        }

        /// <summary>
        /// Instantiate item
        /// </summary>
        /// <param name="prefab">The prefab</param>
        /// <param name="spawnPosition">The spawn pos</param>
        /// <returns></returns>
        public GameObject InstantiateItem(GameObject prefab, Transform spawnPosition) 
        {
            var item = Instantiate(prefab, spawnPosition);
            return item;
        }
        
        /// <summary>
        /// Retrieve item from pool
        /// </summary>
        /// <param name="item">The item we are looking for</param>
        /// <returns>Return an item if found</returns>
        public GameObject GetPooledItem(Object item) {
            return (from pooledItem in ItemPool where !pooledItem.activeInHierarchy let itemComponent = pooledItem.GetComponent<ItemComponent>() where itemComponent != null && itemComponent.ItemData == item select pooledItem).FirstOrDefault();
        }
        
        /// <summary>
        /// Update the tooltip
        /// </summary>
        /// <param name="string">The input of text</param>
        public void UpdateTooltip(string @string) {
            ToolTipText.text = @string;
        }
        
        

 
        
        private void Start() {

            //Warning if variables are not set
            if (inventoryWeaponWheel == null) {
                Debug.LogWarning("inventoryWeaponWheel is not set");
            }
            if (itemSpawnPosition == null) {
                Debug.LogWarning("itemSpawnPosition is not set");
            }
            
            //Turn off the crosshair
            crosshair.SetActive(false);
            
            //Set the xp text
            UpdateSkillPointsText();

            //Update the keybindings
            RefreshKeybindings();
            
            //Get the sfx component
            sfxComponent = GetComponent<SfxComponent>();

        }
        
        /// <summary>
        /// Refresh the keybindings
        /// </summary>
        /// <param name="inputs"></param>
        public void RefreshKeybindings() {
            inventory = inputSo.GetKeyForAction("openCloseInventory", inventory);
            useItem = inputSo.GetKeyForAction("primaryUseItem", useItem);
            ads = inputSo.GetKeyForAction("secondaryUseItem", ads);
            reload = inputSo.GetKeyForAction("reload", reload);
        }
    
        private void Update() {
            //open/close inventory
            if (Input.GetKeyDown(inventory) && !GameManager.Instance.inWatchUi && !GameManager.Instance.gameIsPaused &&
                !GameManager.Instance.inCraftingUI && !GameManager.Instance.inDeathScreenUI && !GameManager.Instance.inGameEndUI && !GameManager.Instance.playerIsDead &&
                !GameManager.Instance.inDecoderUI) 
            {
                ToggleInventoryUI(false);
            }

            //Check if we are dragging an item
            if (IsDraggingItem) {
                //Set the crosshair sprite to follow the mouse
                crosshairSprite.rectTransform.position = Input.mousePosition;
                
                //Set the crosshair sprite to the item sprite
                crosshairSprite.sprite = itemInventoryBtns[StartedDragFromIndex].SpriteImage.sprite;
                
                //Check if the item is null
                if (crosshairSprite.sprite == null ) {
                    crosshairSprite.color = Color.clear;
                    return;
                }
                
                //Return if we are not over the threshold
                if(_currentTime < _timeToThreshold) {
                    _currentTime += Time.deltaTime;
                    return;
                }
                
                //Check if we are over the background button
                if (IsOverIndex == -1) {
                    crosshairSprite.color = Color.red;
                }
                else {
                    crosshairSprite.color = Color.white;
                }
                
               
                
            }
            else {
                //Reset the crosshair sprite
                crosshairSprite.sprite = null;
                crosshairSprite.color = Color.clear;
                _currentTime = 0;
            }

            //Check if the laser rifle is overheated
            if (laserRifleHeat > 0) {
                CoolDownLaserRifle();
            }
            
            //if inv open no need to use keybind logic
            if(inventoryWeaponWheel.activeSelf || GameManager.Instance.inWatchUi )return;

            // Ensure that the binds cannot be used under certain conditions such as death
            if (GameManager.Instance.gameIsPaused || GameManager.Instance.inCraftingUI || GameManager.Instance.inDeathScreenUI || GameManager.Instance.inGameEndUI 
                || GameManager.Instance.playerIsDead || GameManager.Instance.inDecoderUI)
            {
                return;
            }
            
            //key bind logic
            for (var i = 0; i <= 9; i++) {
                //Assign keycodes
                var alphaKey = "Alpha" + i;
                var keyCode = (KeyCode)System.Enum.Parse(typeof(KeyCode), alphaKey);
                
                //On key press
                if (Input.GetKeyDown(keyCode)) {
                    currentSelectedIndex = i - 1;
                    //normal buttons
                    SelectItem(itemInventoryBtns[i-1].Index, false);
                }
            }
            
            // Mouse Wheel scrolling logic
            var scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0f) { // Scroll Up
                ScrollInventory(-1);
            }
            else if (scroll < 0f) { // Scroll Down
                ScrollInventory(1);
            }
            

        }
        
        //Current selected index
        private int currentSelectedIndex = 0;
        
        /// <summary>
        /// Handle the scrolling of the inventory
        /// </summary>
        /// <param name="direction">The direction of scroll</param>
        private void ScrollInventory(int direction) {
            currentSelectedIndex += direction;

            if (currentSelectedIndex >= itemInventoryBtns.Count) {
                currentSelectedIndex = 0;
            }
            else if (currentSelectedIndex < 0) {
                currentSelectedIndex = itemInventoryBtns.Count - 1;
            }

            //Select the item
            SelectItem(itemInventoryBtns[currentSelectedIndex].Index, false);
        }
        

        /// <summary>
        /// Cool down the laser rifle
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void CoolDownLaserRifle() {
            //Cool down the weapon
            laserRifleHeat -= laserRifleCoolDownRate * Time.deltaTime;
            
            //Reset overheat if heat is 0
            if (laserRifleHeat <= 0) {
                laserRifleHeat = 0;
                isLaserRifleOverheated = false;
            }
        }
        
        
        
        /// <summary>
        /// Handles the opening and closing of the inventory
        /// </summary>
        private void OpenCloseSkillTree(bool openingAnotherMenu) {
            if(inventoryWeaponWheel.activeSelf)ToggleInventoryUI(true);
            if(backPackGameObject.activeSelf)OpenBackpack(true);
            
            //Changes the open/close state of the weapon wheels
            if (skillTreeGameObject.activeSelf) {
                if (!openingAnotherMenu) {
                    skillTreeGameObject.gameObject.GetComponent<OnDisableNavBarLogic>().shouldDisableNavBar = true;
                    GameManager.Instance.SetCursorState(CursorLockMode.Locked, false);
                    GameManager.Instance.inInventoryWheel = false; 
                }
                else {
                    skillTreeGameObject.gameObject.GetComponent<OnDisableNavBarLogic>().shouldDisableNavBar = false;
                }
                skillTreeGameObject.SetActive(false);
            }
            else {
                skillTreeGameObject.SetActive(true);
                GameManager.Instance.SetCursorState(CursorLockMode.None, true);
                GameManager.Instance.inInventoryWheel = true; 
            }
            
            
        }

        
        
        /// <summary>
        /// Reequip item
        /// </summary>
        public void UnHolsterItem() {
            //Return if there is no equipped item or it is already active
            if (CurrentEquippedItem == null || CurrentEquippedItem.activeInHierarchy || GameManager.Instance.inWatchUi || GameManager.Instance.inInventoryWheel) return;
            
            //Set parameters
            CurrentEquippedItem.SetActive(true);
            CurrentEquippedItem.transform.SetParent(itemSpawnPosition); 
            CurrentEquippedItem.transform.localPosition = Vector3.zero;
            CurrentEquippedItem.transform.rotation = new Quaternion(0,0,0, 0);
            
            //Set our holstered state to false
            HolsterEnabled = false;
            crosshair.SetActive(true);
        }
    
        
        
        //Skill Point Variables
        [SerializeField] private int currentXp;
        [SerializeField] private int nextSkillPointThreshold = 100;
        [SerializeField] private int xpIncrementPerSkillPoint = 100; 
        //[SerializeField] private SkillTree.SkillTree SkillTree;
        [SerializeField] private TextMeshProUGUI skillPointText;
        

        /// <summary>
        /// Add XP to the player
        /// </summary>
        /// <param name="xpGained"></param>
        public void AddXP(int xpGained) {
            currentXp += xpGained;
            CheckSkillPointUnlock();
            UpdateSkillPointsText();
        }

        /// <summary>
        /// Check if the player has enough XP to unlock a skill point
        /// </summary>
        private void CheckSkillPointUnlock() {
            // Continue unlocking skill points while XP is sufficient
            while (currentXp >= nextSkillPointThreshold) {
                SkillTree.SkillTree.skillTreePoints++; //Unlock a skill point
                nextSkillPointThreshold += xpIncrementPerSkillPoint; //Increase the threshold for the next skill point
                xpIncrementPerSkillPoint += 100; // Increase the required XP for each new skill point
            }
            UpdateSkillPointsText();
        }

        /// <summary>
        /// Update the skill points text
        /// </summary>
        public void UpdateSkillPointsText() {
            Debug.Log(SkillTree.SkillTree.skillTreePoints);
            skillPointText.text = $"You currently have {SkillTree.SkillTree.skillTreePoints} skill points. \n{nextSkillPointThreshold - currentXp} XP to next Skill point.";
        }

        /// <summary>
        /// Function to open the backpack
        /// </summary>
        /// <param name="openingAnotherMenu"></param>
        private void OpenBackpack(bool openingAnotherMenu)
        {
            if(inventoryWeaponWheel.activeSelf)ToggleInventoryUI(true);
            if(skillTreeGameObject.activeSelf)OpenCloseSkillTree(true);
            
            if (backPackGameObject.activeSelf) {
                if (!openingAnotherMenu) {
                    GameManager.Instance.SetCursorState(CursorLockMode.Locked, false);
                    GameManager.Instance.inInventoryWheel = false; 
                }
                else {
                    backPackGameObject.gameObject.GetComponent<OnDisableNavBarLogic>().shouldDisableNavBar = false;
                }
                backPackGameObject .SetActive(false);
                
            }
            else {
                backPackGameObject.SetActive(true);
                GameManager.Instance.SetCursorState(CursorLockMode.None, true);
                GameManager.Instance.inInventoryWheel = true; 
                
            }
        }


    }
}
