    using Managers;
    using Managers.SingletonManagers;
    using UnityEngine;
    using Interfaces_ICommand = Managers.Interfaces.ICommand;

    namespace Inventory.Commands {
        public class ToggleInventoryMenuCmd : Interfaces_ICommand {

            private InventoryManager _inventoryManager; //Reference to the inventory manager
            private bool _openingAnotherMenu; //Bool to track if we are opening another menu

            /// <summary>
            /// Constructor for the RemoveItemCommand
            /// </summary>
            /// <param name="inventoryManager">Reference to the inventory manage</param>
            /// <param name="openingAnotherMenu">Bool to track if we are opening another menu</param>
            public ToggleInventoryMenuCmd(InventoryManager inventoryManager, bool openingAnotherMenu) {
                _inventoryManager = inventoryManager;
                _openingAnotherMenu = openingAnotherMenu;
            }

            /// <summary>
            /// Execute the command
            /// </summary>
            /// <returns></returns>
            public bool Execute() {
                OpenCloseInventory(_openingAnotherMenu);
                return true;
            }


            /// <summary>
            /// Handles the opening and closing of the inventory
            /// </summary>
            /// <param name="openingAnotherMenu">If opening another menu</param>
            private void OpenCloseInventory(bool openingAnotherMenu) {

                //Changes the open/close state of the weapon wheel
                if (_inventoryManager.InventoryWeaponWheel.activeSelf) {
                    if (!openingAnotherMenu) {
                        GameManager.Instance.SetCursorState(CursorLockMode.Locked, false); //Update the cursor state
                        GameManager.Instance.inInventoryWheel = false; //Update the inventory wheel state
                    }

                    if (_inventoryManager.ShouldReenableCrosshair) _inventoryManager.Crosshair.SetActive(true); // Reenable the crosshair
                    _inventoryManager.ShouldReenableCrosshair = false; // Reset the reenable crosshair flag
                    _inventoryManager.InventoryWeaponWheel.SetActive(false); //Disable the inventory wheel


                }
                else {
                    //If the inventory is not open, open it
                    _inventoryManager.InventoryWeaponWheel.SetActive(true);
                    
                    // Inventory Variables
                    InventoryManager.Instance.UpdateTooltip(""); // Clear the tooltip
                    InventoryManager.Instance.StartedDragFromIndex = -1;// Reset the drag index
                    InventoryManager.Instance.IsDraggingItem = false; // Reset the dragging flag
                    
                    // Game Variables
                    GameManager.Instance.SetCursorState(CursorLockMode.None, true);
                    GameManager.Instance.inInventoryWheel = true;

                    // Crosshair
                    if (_inventoryManager.Crosshair.activeSelf) {
                        _inventoryManager.ShouldReenableCrosshair = true;
                        _inventoryManager.Crosshair.SetActive(false);
                    }
                }
            }
        }

    }
