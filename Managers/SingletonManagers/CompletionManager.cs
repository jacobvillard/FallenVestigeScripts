using System.Collections.Generic;

namespace Managers
{
    /// <summary>
    /// Tracks the completion of objectives and the state of the game [Obsolete]
    /// </summary>
    public class CompletionManager : Singleton<CompletionManager>
    {
        public List<Door> doors;                    //List of spaceship doors
        public List<int> poweredDoorsIndicies;      //List of powered doors
        public List<Battery> batteries;             //List of batteries
        public List<Barrel> Barrels;                //List of barrels
        public List<int> usedBatteryIndices;        //List of used batteries
        public List<int> completedCamps;            //List of completed camps
        public List<int> OneTimeWeapons;            //List of one time weapons
        public List<int> ExplodedBarrels;           //List of exploded barrels
        public int HeldBattery = -1;                //Held battery index        
        public bool isBridgeDestroyed = false;      //Is the bridge destroyed
    
    
        /// <summary>
        /// Start is called before the first frame update
        /// </summary>
        private void Start()
        {
            doors = new List<Door>(FindObjectsOfType<Door>()); //Find all doors in the scene
            
            //Foreach door call event
            foreach (var door in doors)
            {
                door.DoorPowered += UpdateDoorList;
            }

            //Find all batteries in the scene
            batteries = new List<Battery>(FindObjectsOfType<Battery>());
            
            //Foreach battery call event
            foreach (var battery in batteries)
            {
                battery.updateBatteryState+= UpdateBatteryList;
            
            }
            Barrels = new List<Barrel>(FindObjectsOfType<Barrel>());
            foreach (var Barrel in Barrels)
            {
                Barrel.UpdateBarrelState += UpdateBarrelList;
            }
        }

        /// <summary>
        /// Updates the list of exploded barrels
        /// </summary>
        /// <param name="barrelIndex">The index of the barrel that is added</param>
        public void UpdateBarrelList(int barrelIndex)
        {
            ExplodedBarrels.Add(barrelIndex);
        
        }
        
        /// <summary>
        /// Updates the list of used batteries
        /// </summary>
        /// <param name="batteryIndex">The index of the battery that is held</param>
        private void UpdateBatteryList(int batteryIndex)
        {
            HeldBattery = batteryIndex;
        }

        /// <summary>
        /// Adds a door to the list of powered doors
        /// </summary>
        /// <param name="doorNumber">The door to add</param>
        private void UpdateDoorList(int doorNumber)
        {
            poweredDoorsIndicies.Add(doorNumber);
        }

        /// <summary>
        /// Changes the state of the bridge to destroyed
        /// </summary>
        public void PlayerBrokeBridge()
        {
            isBridgeDestroyed = true;
        }

        /// <summary>
        /// Adds onetime weapons to the list using the objective identifier
        /// </summary>
        /// <param name="objectiveIdentifier">the identifier for the object</param>
        public void OneTimeWeaponsList(int objectiveIdentifier)
        {
            OneTimeWeapons.Add(objectiveIdentifier);
        }

        /// <summary>
        /// Resets the battery to index -1
        /// </summary>
        public void ResetBattery()
        {
            HeldBattery = -1;
        
        }
        
        /// <summary>
        /// Adds held battery to the used battery list
        /// </summary>
        public void CheckCompletion()
        {
       
            usedBatteryIndices.Add(HeldBattery);

            HeldBattery = -1;
        }
    }
}
