using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// The cooldown command for the cylinder. [Obsolete]
/// </summary>
public class CylinderCoolDown : Commander
{
    // TODO: [RenameVariables]
    private ICommand _decoratedCommand;
    private float _coolDownTime;
    private float _lastExecutedTime;

    /// <summary>
    /// The cooldown command for the cylinder
    /// </summary>
    /// <param name="command">The command that is being used</param>
    public CylinderCoolDown(ICommand command) : base(command)
    {
        _decoratedCommand = command;
        _coolDownTime = 10f;
        _lastExecutedTime = Time.time;
    }
    
    /// <summary>
    /// Execute the command if the cooldown time has passed
    /// </summary>
    public override void Execute()
    {
        // Only execute if enough time has passed since the last execution
        if (Time.time - _lastExecutedTime >= _coolDownTime)
        {
            _decoratedCommand.Execute();
            _lastExecutedTime = Time.time; // Update the last executed time
        }
        else
        {
            Debug.Log(" Cylinder Cooldown in effect, can't execute yet.");
        }
    }
}
