using UnityEngine;

/// <summary>
/// Handles the deadlock door
/// </summary>
public class DeadlockDoor : Door
{
    //The amount of deadlocks needed to open the door
    [SerializeField] private int deadlocksNeeded = 2;
    
    /// <summary>
    /// The amount of deadlocks needed to open the door
    /// </summary>
    public int CurrentDeadlocks
    {
        get { return _currentDeadlocks; }
        set { _currentDeadlocks = value; }
    }
    
    
    //Current amount of deadlocks
    private int _currentDeadlocks = 0;
    
    /// <summary>
    /// Calls the base start
    /// </summary>

    /// <summary>
    /// Checks if the deadlock amount is enough to open the door
    /// </summary>
    public void CheckDeadlockAmount()
    {
        //Check if the deadlock amount is enough to open the door
        if (_currentDeadlocks < deadlocksNeeded)
        {
            return;
        }
        
        //Enable the door
        base.EnableDoorPower();
    }
}
