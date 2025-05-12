using Behaviours;
using UnityEngine;

/// <summary>
/// Handles the breakabole object logic, including the health, damage, and death behaviours. [Obsolete] 
/// </summary>
public class BreakableObject : MonoBehaviour
{
    /// <summary>
    /// Intialises the health behaviours for the breakable object.
    /// </summary>
    private void Awake()
    {
        var health = GetComponent<Health>();
        
        health.SetDamageBehaviour(new DefaultDamageBehaviour());
        health.SetDeathBehaviour(new BreakableObjectDeathBehaviour());
        health.SetRegenerationBehaviour(new DefaultRegenerationBehaviour());
        health.SetHealBehaviour(new DefaultHealBehaviour());
        health.SetImmunityFrameBehaviour(new DefaultImmunityFrameBehaviour());
        
        var rb = GetComponent<Rigidbody>(); //Get the rigidbody of the breakable object
        rb.useGravity = false;              //Set the gravity to false
        rb.isKinematic = true;              //Set the kinematic to true
    }
}
