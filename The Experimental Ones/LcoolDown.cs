using UnityEngine;
using Managers.Interfaces;

/// <summary>
/// Handles the cooldown logic for commands. [Obsolete]
/// </summary>
public class LCoolDown : Commander 
{
    private float _coolDownTime;
    private float _lastExecutedTime;

    /// <summary>
    /// Cooldown command
    /// </summary>
    /// <param name="command">The command that is being executed</param>
    public LCoolDown(ICommand command) : base(command)
    {
        _coolDownTime = 1f;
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
    }
}