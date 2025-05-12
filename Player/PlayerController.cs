using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;

namespace Player
{
    /// <summary>
    /// Handles the setup and calling of commands for the player
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        private ICommandPlayer _movementCommandPlayer;
        private ICommandPlayer _lookAroundCommandPlayer;
        private ICommandPlayer _crouchCommandPlayer;
        private ICommandPlayer _jumpCommandPlayer;
        private ICommandPlayer _sprintCommandPlayer;
        private ICommandPlayer _swimCommandPlayer;
        private ICommandPlayer _vaultCommandPlayer;
        private ICommandPlayer _climbCommandPlayer;
        private ICommandPlayer _staminaCommandPlayer;
        private ICommandPlayer _vignetteCommandPlayer;
        private ICommandPlayer _bloodLustCommandPlayer;
        
        private CharacterController _characterController;
        
        /// <summary>
        /// Looks around command player
        /// </summary>
        public ICommandPlayer LookAroundCommandPlayer
        {
            get => _lookAroundCommandPlayer;
            set => _lookAroundCommandPlayer = value;
        }
        
        /// <summary>
        /// Refers to the player component
        /// </summary>
        public Player player;
        
        /// <summary>
        /// Initialises the player and all commands
        /// </summary>
        private void Start()
        {
            //Get variables
            player = GetComponent<Player>();
            _characterController = GetComponent<CharacterController>();
        
            //Setup commands
            _movementCommandPlayer = new MovementCommandPlayer(_characterController);
            _lookAroundCommandPlayer = new LookAroundCommandPlayer(80f);
            _crouchCommandPlayer = new CrouchCommandPlayer(new Vector3(1,1,1), 10f, 0.5f, 1f);
            _jumpCommandPlayer = new JumpCommandPlayer();
            _sprintCommandPlayer = new SprintCommandPlayer();
            _swimCommandPlayer = new SwimCommandPlayer(0.16f, 0.5f, -5f);
            _vaultCommandPlayer = new VaultCommandPlayer(0.6f, 0.5f, 0.5f);
            _climbCommandPlayer = new ClimbCommandPlayer(5f);
            _staminaCommandPlayer = new StaminaCommandPlayer(true, true, false, true, 0.1f);
            _vignetteCommandPlayer = new VignetteCommandPlayer();
            _bloodLustCommandPlayer = new BloodLustCommandPlayer();
            // Decorators below
        }

        /// <summary>
        /// Calls all the relevant commands for the player
        /// </summary>
        private void Update()
        {
            _jumpCommandPlayer.Execute(player);
            _lookAroundCommandPlayer.Execute(player);
            _crouchCommandPlayer.Execute(player);
            _sprintCommandPlayer.Execute(player);
            _swimCommandPlayer.Execute(player);
            _vaultCommandPlayer.Execute(player);
            _climbCommandPlayer.Execute(player);
            _staminaCommandPlayer.Execute(player);
            _vignetteCommandPlayer.Execute(player);
            _movementCommandPlayer.Execute(player); // Should be at the end in terms of execution order
        }

        /// <summary>
        /// Calls the blood lust command
        /// </summary>
        public void CallBloodLustCommand()
        {
            _bloodLustCommandPlayer.Execute(player);
        }
    }
}