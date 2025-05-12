using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Cooldown command for placing blocks [Obsolete]
/// </summary>
public class BlockCoolDown : Commander
{
    // TODO: [RenameVariables]
    private ICommand _decoratedCommand;
    private float _coolDownTime;
    private float _lastExecutedTime;

    /// <summary>
    /// Cooldown command for placing blocks
    /// </summary>
    /// <param name="command">The command being used</param>
    public BlockCoolDown(ICommand command) : base(command)
    {
        _decoratedCommand = command;
        _coolDownTime = 5f;
        _lastExecutedTime = Time.time;
    }

    /// <summary>
    /// After the cooldown time has passed, execute the command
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
            Debug.Log(" Block Cooldown in effect, can't execute yet.");
        }
    }
}