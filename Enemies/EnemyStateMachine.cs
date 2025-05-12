using System;
using System.Collections;
using System.Collections.Generic;
using Behaviours;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = UnityEngine.Random;

//Namespace for the enemies
namespace Enemies {

    /// <summary>
    /// The enemy state machine that handles the enemy logic
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class EnemyStateMachine : MonoBehaviour {
        //Reference to components
        private Transform _playerTransform;
        private NavMeshAgent _enemyAgent;
        private EnemyAnimator _enemyAnimator;

        /// <summary>
        /// Layer mask to ignore when raycasting
        /// </summary>
        public LayerMask layerToIgnore;

        //Booleans that track the current state of the enemy
        private bool _isScanningEnvironment;
        private bool _isPatrolling;


        /// <summary>
        /// This boolean tell us if the player is within the detection collider of the enemy
        /// </summary>
        [Header("State Controller")] public bool playerInColliderVision;

        //This boolean tell us if the player is within the vision of the enemy
        [SerializeField] private bool playerInEnemyVision;

        /// <summary>
        /// The biome multiplies are multipliers applied to the base damage of the enemy based on the region location.
        /// </summary>
        [Header("Biome Multipliers")] [SerializeField] [Range(0.5f, 3)]
        private float snowBiomeMultiplier = 0.8f;

        //The biome multipliers are multipliers applied to the base damage of the enemy based on the region location.
        [SerializeField] [Range(0.5f, 3)] private float forestBiomeMultiplier = 1f;
        [SerializeField] [Range(0.5f, 3)] private float volcanoBiomeMultiplier = 1.3f;
        [SerializeField] [Range(0.5f, 3)] private float ruinsBiomeMultiplier = 1f;
        [SerializeField] [Range(0.5f, 3)] private float townBiomeMultiplier = 1.2f;
        [SerializeField] [Range(0.5f, 3)] private float craterBiomeMultiplier = 1.1f;
        [SerializeField] [Range(0.5f, 3)] private float beachBiomeMultiplier = 1f;
        [SerializeField] [Range(0.5f, 3)] private float spaceshipBiomeMultiplier = 1.6f;

        /// <summary>
        /// These values control the turn angles and rotation speed during the scanning of the environment within the idle state
        /// </summary>
        [Header("Enemy AI Turning Settings")] [SerializeField] [Range(10, 30)]
        private float rotationSpeed = 20f;

        //The turn angles for the enemy
        [SerializeField] [Range(10, 100)] private float leftTurnAngle = 45f;
        [SerializeField] [Range(10, 100)] private float rightTurnAngle = -45f;

        //The original position that the enemy is spawned at
        private Vector3 _originalPosition;

        //Counter for amount of time environment has been scanned
        private int _timesEnvironmentScanned;

        /// <summary>
        /// Search settings for enemy ai
        /// </summary>
        /// <returns></returns>
        [Header("Search State Settings")] [SerializeField]
        private float
            searchTimes =
                3f; // The amount of time the enemy will search for the player before returning to a previous state

        [SerializeField]
        private float searchRadius = 15f; // The radius that the enemy will attempt to find the player within

        [SerializeField] private bool searchingForPlayer; // Boolean to track the search state


        /// <summary>
        /// The patrol points for an enemy
        /// </summary>
        [SerializeField] public List<Transform> patrolPoints = new();

        private int _currentPatrolPoint = 0;


        [SerializeField]
        private GameObject
            visionCollider; //Assigning the gameobject directly will not work, assign a parent game object that has default rot

        private Quaternion
            _visionColliderOriginalRotation; //The original rot of the collider, we reset this after we stop following the player on the up and down


        private Health _testHealth; //Reference to the test health script

        [SerializeField]
        private float
            healthDivisionForPercentage =
                5f; // The division of health for the percentage of health - Example: 5 = 20% HP

        [SerializeField] [Range(10f, 30f)]
        private float escapeDistance = 15f; // The distance the enemy will escape from the player

        [SerializeField] [Range(10f, 30f)]
        private float enemyTriggerDistance = 15f; // The distance the enemy will trigger the escape state

        // Different types of enemies
        public enum EnemyType {
            Crawler,
            Stalker,
            Humza
        }

        /// <summary>
        /// The type of enemy
        /// </summary>
        public EnemyType enemyType = EnemyType.Humza;

        // Attack settings
        [Header("Attack Settings")] private float attackRange = 1.5f; // The attack range
        [SerializeField] private float humzaAttackRange = 100f; // The attack range for humza
        [SerializeField] [Range(1f, 20f)] private float attackDamage = 15f; // The attack damage
        [SerializeField] private GameObject bulletPrefab; // The bullet prefab
        [SerializeField] private Transform bulletSpawnPoint; // The bullet spawn point
        [SerializeField] [Range(1f, 1000f)] private float bulletForce = 100f; // The bullet force

        [SerializeField] [Range(0.0001f, 0.01f)]
        private float bulletAngleInaccuracy = 0.01f; // The bullet angle inaccuracy

        [SerializeField] [Range(0.2f, 10f)] private float shootCooldown = 1f; // The shoot cooldown
        private bool _isAttacking, _isShooting; // Booleans to track the attack and shoot states
        private float _attackCooldown = 2f; // The attack cooldown  

        /// <summary>
        /// The different states the enemy can be in
        /// </summary>
        public enum EnemyState {
            SearchState,
            IdleState,
            PatrolState,
            EscapingState,
            ScanningState,
            ChaseState,
            AttackState,
            LingeringState
        }

        /// <summary>
        /// The state the enemy is in
        /// </summary>
        private EnemyState _currentState;

        //The visual prefab for the blood VFX
        [SerializeField] private GameObject visualPrefab;
        
        /// <summary>
        /// The visual prefab for the blood VFX
        /// </summary>
        public GameObject VisualPrefab {
            get => visualPrefab;
            set => visualPrefab = value;
        }

        /// <summary>
        /// Is the enemy dead
        /// </summary>
        public bool IsDead {
            get => isDead;
            set => isDead = value;
        }

        /// <summary>
        /// Hurt sounds for the enemy
        /// </summary>
        public List<string> HurtSounds
        {
            get => hurtSounds;
            set => hurtSounds = value;
        }


        [Header("Sound Settings")] [SerializeField]
        private bool isDead; // Flag to check if the enemy is dead

        [SerializeField] private int soundPriorty; // The sound priority for the enemy
        [SerializeField] private AudioSource audioSource; // The audio source for the enemy

        //list of sounds for the enemy
        [SerializeField] private List<string> meleeAttackSounds = new List<string> { "CrawlerAttack2", "CrawlerAttack4", "CrawlerAttack1", "CrawlerAttack3" };  //Attack sounds
        [SerializeField] private List<string> rangedAttackSounds = new();                                                                                       //Ranged attack sounds
        [SerializeField] private List<string> seenThePlayerSounds = new List<string> { "CrawlerAggro" };                                                        //Aggro sounds
        [SerializeField] private List<string> chaseSounds = new List<string> { "CrawlerChase2" };                                                               //Chase sounds
        [SerializeField] private List<string> idleSounds = new List<string> { "CrawlerIdle" };                                                                  //Idle sounds
        [SerializeField] private List<string> hurtSounds = new List<string> { "CrawlerIdle" };                                                                  //Hurt sounds
        [SerializeField] private List<string> spawnSounds = new();                                                                                              //Spawn sounds




        /// <summary>
        /// Sets the enemy state
        /// </summary>
        /// <param name="state">the state to set the ESM</param>
        public void SetEnemyState(EnemyState state) {
            _currentState = state;
        }

        private void Awake() {
            var health = GetComponent<Health>(); //Get the health component
            health.SetDamageBehaviour(new EnemyDamageBehaviour()); //Set the damage behaviour
            health.SetDeathBehaviour(new EnemyDeathBehaviour()); //Set the death behaviour
            health.SetRegenerationBehaviour(new DefaultRegenerationBehaviour()); //Set the regeneration behaviour
            health.SetHealBehaviour(new DefaultHealBehaviour()); //Set the heal behaviour
            health.SetImmunityFrameBehaviour(new DefaultImmunityFrameBehaviour()); //Set the immunity frame behaviour
            audioSource = GetComponent<AudioSource>(); //Get the audio source
        }

        private void Start() {

            //Get and set variables
            _enemyAgent = GetComponent<NavMeshAgent>(); //Get the enemy agent
            _playerTransform = GameManager.Instance.player.transform; //Get the player transform
            _originalPosition = transform.position; //Get the original position
            _visionColliderOriginalRotation = visionCollider.transform.localRotation; //Get the original rotation of the vision collider
            _testHealth = GetComponent<Health>(); //Get the health component
            _enemyAnimator = GetComponent<EnemyAnimator>(); //Get the enemy animator

            // Ensures that the Humza can immediately shoot if player is in their vision by setting the attack range to 100
            if (enemyType == EnemyType.Humza) {
                attackRange = humzaAttackRange;
            }

            //Set the current state to linger if the enemy is a stalker
            if (enemyType == EnemyType.Stalker) {
                _currentState = EnemyState.LingeringState;
                StartCoroutine(StalkerDoesItsJob());
            }
            //If not a stalker set the current state to idle
            else {
                //set current state to idle
                _currentState = EnemyState.IdleState;
            }
            
            //Play the spawn sound fx
            PlaySpawnSoundFx();
        }


        /// <summary>
        /// coroutine that will set the playerInEnemyVision to false after 3 seconds
        /// </summary>
        /// <returns></returns>
        private IEnumerator StalkerDoesItsJob() {
            yield return new WaitForSeconds(3);
            playerInEnemyVision = false;
        }


        private void Update() {

            //If the enemy type is crawler or humza
            if (enemyType != EnemyType.Stalker) {
                //Switch case for enemy states
                switch (_currentState) {
                    case EnemyState.IdleState: //Default state, just calls to scan environment
                        IdleState();
                        break;
                    case EnemyState.PatrolState
                        : //Go to nearby position of original spawn point OR to custom waypoints depending on set up
                        PatrolState();
                        break;
                    case EnemyState.ChaseState
                        : //Chase the player, called from most states when player is in vision. Also calls attack state here
                        ChaseState();
                        break;
                    case EnemyState.SearchState: //Called after lost sight of player of if enemy has heard the player
                        SearchState();
                        break;
                    case EnemyState.AttackState: //Attack the player
                        AttackState();
                        break;
                    case EnemyState.EscapingState: //Run away from the player
                        EscapingState();
                        break;
                    case EnemyState.ScanningState:
                        //Nothing happens currently during this state, required to avoid unwanted behaviour
                        break;
                    case EnemyState.LingeringState: //Lingering state for the stalker
                        LingeringState();
                        break;
                    default:
                        IdleState(); //Default idle state
                        break;
                }

                //Check if the player is in the vision of the enemy
                if (playerInColliderVision) {
                    //Check if the enemy has line of sight
                    CheckForPlayer();
                }
                else {
                    //If the player is not in the vision of the enemy, set the playerInEnemyVision to false
                    playerInEnemyVision = false;
                }
            }
            //If the enemy type is stalker
            else {
                //Switch case for enemy states for stalker
                switch (_currentState) {
                    case EnemyState.AttackState: //Attack the player
                        AttackState();
                        break;
                    case EnemyState.ChaseState: //Chase the player
                        ChaseState();
                        break;
                    default:
                        LingeringState(); //Lingering state
                        break;
                }
            }


            //Debug.Log(_currentState);
        }

        /// <summary>
        /// Checks if the player is in the enemy's vision
        /// </summary>
        private void CheckForPlayer() {
            //Ray cast in the direction of the player from current position
            var ray = new Ray(transform.position, (_playerTransform.position - transform.position).normalized);

            // Perform the raycast while ignoring the specified layer
            if (!Physics.Raycast(ray, out var hit, Mathf.Infinity, ~layerToIgnore)) {
                playerInEnemyVision = false;
                return;
            }

            //Visually show our ray
            Debug.DrawRay(gameObject.transform.position, _playerTransform.position - transform.position, Color.green);

            //If the collider returned is on player layer enter chase state
            if (hit.collider.gameObject.layer == 6) {
                //Ensure we are not searching for the player if we see them
                searchingForPlayer = false;
                if (!playerInEnemyVision && seenThePlayerSounds.Count > 0) {
                    //Debug.Log("I see the player");
                    //[Sound] for seeing the player
                    PlaySound(ReturnRandomisedSound(seenThePlayerSounds), 2);
                }

                //Set the playerInEnemyVision to true
                playerInEnemyVision = true;
                
                //Switch to chase state
                ChaseState();
            }
            //If the player is not in the vision of the enemy, set the playerInEnemyVision to false
            else {
                playerInEnemyVision = false;
                //Debug.Log("Not hitting player collider set playerInEnemyVision to false, I hit " + hit.collider.gameObject.name + " on layer " + hit.collider.gameObject.layer);

            }
        }

        /// <summary>
        /// Idle state for the enemy
        /// </summary>
        private void IdleState() {

            //If the player is in the vision of the enemy, change state to chase
            if (playerInEnemyVision) {
                _currentState = EnemyState.ChaseState;
            }

            //If the enemy is below a certain health percentage escape
            if (_testHealth.CurrentHealth < _testHealth.MaxHealth / healthDivisionForPercentage) {
                _currentState = EnemyState.EscapingState;
            }

            //If the enemy is not currently scanning the environment and has not scanned the environment 3 times
            if (!_isScanningEnvironment && _timesEnvironmentScanned < 3) {
                StartCoroutine(ScanEnvironment());
            }
            //If the enemy has scanned the environment 3 times move on to the patrol state
            else if (_timesEnvironmentScanned >= 3) {
                _currentState = EnemyState.PatrolState;
            }

            //[Sound] for idle state
            PlaySound(ReturnRandomisedSound(idleSounds), 0);
        }

        /// <summary>
        /// Coroutine that scans the environment for the player
        /// </summary>
        /// <returns></returns>
        private IEnumerator ScanEnvironment() {
            _currentState = EnemyState.ScanningState; //Set the current state to scanning
            _isScanningEnvironment = true; //Set the scanning environment to true
            _timesEnvironmentScanned++; //Increment the amount of times the environment has been scanned

            //If the player is in the vision of the enemy, change state to chase
            if (playerInEnemyVision) {
                _isScanningEnvironment = false;
                _currentState = EnemyState.ChaseState;
                yield break;
            }

            //Generate a random angle for the enemy to turn
            var randomAngle = Random.Range(leftTurnAngle, rightTurnAngle);
            var targetAngleY = transform.eulerAngles.y + randomAngle;

            //The target angle for the enemy to rotate to
            targetAngleY = Mathf.Repeat(targetAngleY, 360f);

            //Debug.Log(targetAngleY);

            //While the rotation is not equal to that angle rotate towards that angle
            while (Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.y, targetAngleY)) > 0.1f) {
                //Rotate towards the target angle
                var eulerAngles = transform.eulerAngles;
                var frameRotation = rotationSpeed * Time.deltaTime;
                var newAngleY = Mathf.MoveTowardsAngle(eulerAngles.y, targetAngleY, frameRotation);

                //Set the new angle
                eulerAngles = new Vector3(eulerAngles.x, newAngleY, eulerAngles.z);
                transform.eulerAngles = eulerAngles;

                //Debug.Log(eulerAngles.y);

                //Wait for the next frame
                yield return null;
            }

            // Check we've reached the target
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, targetAngleY, transform.eulerAngles.z);

            //Wait for x time
            yield return new WaitForSeconds(Random.Range(1, 1));
            
            //Reset the scanning environment
            _isScanningEnvironment = false;
            
            //Switch to idle state
            _currentState = EnemyState.IdleState;
        }

        /// <summary>
        /// Patrol state for the enemy
        /// </summary>
        private void PatrolState() {

            //If the player is in the vision of the enemy, change state to chase
            if (playerInEnemyVision && _isPatrolling) {
                _currentState = EnemyState.ChaseState;
                return;
            }

            //If the enemy has no patrol points
            if (patrolPoints.Count < 2) {
                //Set a new destination for the enemy within 10m of the orginal position
                var newDestination = _originalPosition + new Vector3(Random.Range(-10, 10), 0, Random.Range(-10, 10));

                //Ensure our new destination is not currently too close to our current position
                while (transform.position.x - newDestination.x > -5 && transform.position.x - newDestination.x < 5 &&
                       transform.position.z - newDestination.z > -5 &&
                       transform.position.z - newDestination.z < 5) {
                    newDestination = _originalPosition + new Vector3(Random.Range(-10, 10), 0, Random.Range(-10, 10));
                }

                //If the enemy is not currently patrolling
                if (!_isPatrolling) {
                    _enemyAgent.SetDestination(newDestination); //Set destination
                    _isPatrolling = true;
                }
            }
            //If the enemy has patrol points
            else {
                //If the enemy is not currently patrolling
                if (!_isPatrolling) {
                    _enemyAgent.SetDestination(patrolPoints[_currentPatrolPoint].position); //Set destination
                    _isPatrolling = true; //Set patrolling to true
                    _currentPatrolPoint++; //Increment the current patrol point

                    //If the current patrol point is greater than the amount of patrol points reset it
                    if (_currentPatrolPoint >= patrolPoints.Count - 1) {
                        _currentPatrolPoint = 0;
                    }
                }
            }

            //If the enemy is not currently patrolling
            if (!_enemyAgent.pathPending && _enemyAgent.remainingDistance <= _enemyAgent.stoppingDistance) {
                _isPatrolling = false; // Reset the patrol state
                _timesEnvironmentScanned = 0; // Reset the amount of times the environment has been scanned
                _currentState = EnemyState.IdleState; // Set the current state to idle
            }
        }

        /// <summary>
        /// Chase state for the enemy
        /// </summary>
        private void ChaseState() {

            //[Sound] for chase state
            PlaySound(ReturnRandomisedSound(chaseSounds), 1);


            //If the player is the right distance from a stalker and the attack bool has not being tripped, change state to escape
            if ((Vector3.Distance(_playerTransform.position, transform.position) >= 15 &&
                 enemyType == EnemyType.Stalker) && !stalkerAttackTripped) {
                _currentState = EnemyState.EscapingState;
                return;
            }

            //If the enemy is below a certain health percentage escape
            if (_testHealth.CurrentHealth < _testHealth.MaxHealth / healthDivisionForPercentage) {
                _currentState = EnemyState.EscapingState;
            }

            //If the player is not in the vision of the enemy and the enemy type is not a stalker, change state to search
            if (!playerInEnemyVision && enemyType != EnemyType.Stalker) {
                visionCollider.transform.localRotation = _visionColliderOriginalRotation;
                _currentState = EnemyState.SearchState;
                return;
            }


            //Look towards player
            var lookPos = new Vector3(_playerTransform.position.x, transform.position.y, _playerTransform.position.z);
            transform.LookAt(lookPos);
            visionCollider.transform.LookAt(_playerTransform);

            //If enemy is within attacking distance
            if (Vector3.Distance(_playerTransform.position, transform.position) < attackRange) {
                _currentState = EnemyState.AttackState;
                //Set destination to player
                _enemyAgent.SetDestination(transform.position);
            }
            // If enemy is not within attacking distance
            else {
                _enemyAgent.SetDestination(_playerTransform.position);
            }
        }

        /// <summary>
        /// Search for the player either from sound cue or from having recently lost sight of player
        /// </summary>
        private void SearchState() {
            //If the player is in the vision of the enemy, change state to chase
            if (playerInEnemyVision) {
                _currentState = EnemyState.ChaseState;
                return;
            }

            //If we are already searching for the player, return
            if (searchingForPlayer) return;

            //Change search state to true, prevent us from returning to the idle
            searchingForPlayer = true;

            //Go to last known position
            var lastKnownPosition = _playerTransform.position;

            //Set destination
            _enemyAgent.SetDestination(lastKnownPosition);

            //Start a coroutine that will run code after reaching the last know position
            StartCoroutine(WaitUntilReachedLastPosition(lastKnownPosition));

        }

        /// <summary>
        /// Coroutine that waits until enemy reaches the last know position and then runs a search function
        /// </summary>
        /// <param name="lastKnownPosition"></param>
        /// <returns></returns>
        private IEnumerator WaitUntilReachedLastPosition(Vector3 lastKnownPosition) {

            //If the player is in the vision of the enemy, change state to chase
            if (playerInEnemyVision) {
                _currentState = EnemyState.ChaseState;
                yield break;
            }

            //Return until we reach last known position
            while (_enemyAgent.pathPending || _enemyAgent.remainingDistance > _enemyAgent.stoppingDistance) {
                yield return null;
            }

            //Debug.Log("Reached LastKnownPosition");

            //Search for the player for search times
            for (int searchIncrement = 0; searchIncrement < searchTimes; searchIncrement++) {
                //Generate a random search point
                var randomSearchPoint = lastKnownPosition + new Vector3(Random.Range(-searchRadius, searchRadius), 0,
                    Random.Range(-searchRadius, searchRadius));

                //Ensure our new destination is not currently too close to our current position
                while (transform.position.x - randomSearchPoint.x > -5 &&
                       transform.position.x - randomSearchPoint.x < 5 &&
                       transform.position.z - randomSearchPoint.z > -5 &&
                       transform.position.z - randomSearchPoint.z < 5) {
                    randomSearchPoint = lastKnownPosition + new Vector3(Random.Range(-searchRadius, searchRadius), 0,
                        Random.Range(-searchRadius, searchRadius));
                }

                //Debug.Log("Going to search point");

                //Set destination to the given waypoint
                _enemyAgent.SetDestination(randomSearchPoint);

                //Wait until the enemy reaches the search point
                while (_enemyAgent.pathPending || _enemyAgent.remainingDistance > _enemyAgent.stoppingDistance) {
                    yield return null;
                }

                //Increment search
                searchIncrement++;
            }


            //We did not find the player so we halt the search
            searchingForPlayer = false; //Set searching for player to false
            _currentState = EnemyState.IdleState; //Set the current state to idle
            yield break;

            //Debug.Log("Searching for player false");

        }

        /// <summary>
        /// Escape from player, called when low health and enemy decides to take this course of action
        /// </summary>
        private void EscapingState() {
            //If the enemy is above a certain health percentage escape
            if (_testHealth.CurrentHealth >= _testHealth.MaxHealth / healthDivisionForPercentage &&
                enemyType != EnemyType.Stalker) {
                //Set the current state to idle
                _currentState = EnemyState.IdleState;
            }


            //If the player is within the trigger distance of the enemy
            if (Vector3.Distance(_playerTransform.position, transform.position) < enemyTriggerDistance) {
                // Get out of range
                MoveAwayFromPlayer(escapeDistance);
            }
            // Should only do a full runner if it's a Humza
            else if (enemyType == EnemyType.Humza) {
                // Should despawn enemy here
                // Complete runner
                _enemyAgent.SetDestination(GameManager.Instance.escapePoint);
            }

            //if health is greater than 20 we resume the idle state
        }

        /// <summary>
        /// The stalker attack tripped boolean
        /// </summary>
        [FormerlySerializedAs("_stalkerAttackTripped")]
        public bool stalkerAttackTripped; //Tracks if the stalker attack is tripped

        /// <summary>
        /// The Lingering state that handles the stalker's behavior
        /// </summary>
        private void LingeringState() { 
            //[Sound] for stalker linger state (idle)
            PlaySound(ReturnRandomisedSound(idleSounds), 0);
            
            //If the stalkers attack has been tripped, change state to chase
            if (EnemyManager.Instance.StalkerInAttack || stalkerAttackTripped) {
                stalkerAttackTripped = true;
                _currentState = EnemyState.ChaseState;
                return;
            }

            //Calculate the distance to the player
            var distanceToPlayer = Vector3.Distance(_playerTransform.position, transform.position);

            //Switch case for the distance to the player
            switch (distanceToPlayer) {
                // If the player is more than 15 meters away, move towards the player
                case > 16f:
                    _enemyAgent.SetDestination(_playerTransform.position);
                    //Debug.Log("Moving toward the player: " + distanceToPlayer);
                    break;
                case <= 16f and > 14f:
                    // Stop moving and optionally perform other behavior
                    _enemyAgent.SetDestination(transform.position);
                    //Debug.Log("Lingering: " + distanceToPlayer);
                    break;
                // If the player is within 15 meters, maintain that distance
                case <= 14f and >= 10f: {
                    // Look at the player
                    var lookPos = new Vector3(_playerTransform.position.x, transform.position.y,
                        _playerTransform.position.z);
                    transform.LookAt(lookPos);

                    // Move away from the player
                    MoveAwayFromPlayer(15);
                    break;
                }
                // If the player is within 10 meters, chase the player
                case < 10f:
                    _currentState = EnemyState.ChaseState;
                    break;
            }
        }

        /// <summary>
        /// A function that moves the enemy away from the player
        /// </summary>
        /// <param name="distanceToPlayer">The distance to keep from the player</param>
        private void MoveAwayFromPlayer(float distanceToPlayer) {
            // Get the direction away from the player
            var directionAwayFromPlayer = transform.position - _playerTransform.position;
            directionAwayFromPlayer.Normalize();

            // Get the escape destination
            var escapeDestination = transform.position + directionAwayFromPlayer * distanceToPlayer;

            // Set the destination
            _enemyAgent.SetDestination(escapeDestination);
        }

        /// <summary>
        /// This function is called for managing when the player is making sounds
        /// </summary>
        public void HearSound() {
            //Debug.Log("I heard the player");

            //If the enemy is a stalker return
            if (enemyType == EnemyType.Stalker) {
                return;
            }

            //We simply call the search state
            _currentState = EnemyState.SearchState;
        }

        //The melee range for the humza
        [SerializeField] private float meleeRange = 2f;

        /// <summary>
        /// Called when an attack against the player is initiated
        /// </summary>
        private void AttackState() {
            //If the distance to the player is greater than the attack range, change state to chase
            if (Vector3.Distance(_playerTransform.position, transform.position) > attackRange) {
                _currentState = EnemyState.ChaseState;
            }

            //If enemy manager is not null and the combat status reset is not null, stop the coroutine that resets the combat status
            if (EnemyManager.Instance) {
                if (EnemyManager.Instance.CombatStatusReset) {
                    StopCoroutine(EnemyManager.Instance.ResetCombatStatus());
                }

                //Set the combat status to true
                EnemyManager.Instance.InCombat = true;

            }

            //Look towards player
            var lookPos = new Vector3(_playerTransform.position.x, transform.position.y, _playerTransform.position.z);
            transform.LookAt(lookPos);
            visionCollider.transform.LookAt(_playerTransform);

            //If the enemy is a crawler call the bite state
            if (enemyType == EnemyType.Crawler) {
                _enemyAnimator.Attack(); //Call the attack animation

                BiteState();
            }
            //If the enemy is a stalker call the bite state and set the stalker in attack to true
            else if (enemyType == EnemyType.Stalker) {
                EnemyManager.Instance.StalkerInAttack = true;
                _enemyAnimator.Attack(); //Call the attack animation
                BiteState();
            }
            //If the enemy is a humza call the shoot state or bite state depending on the distance to the player
            else if (enemyType == EnemyType.Humza) {
                // Check if the player is within the melee range
                if (Vector3.Distance(_playerTransform.position, transform.position) < meleeRange) {
                    // Melee them if too close
                    _enemyAnimator.CustomTrigger("Melee"); //Call the melee animation
                    BiteState();
                }
                else {
                    _enemyAnimator.Attack(); //Call the attack animation
                    ShootState();
                }
            }
        }

        /// <summary>
        /// The bite state for the crawler / stalker
        /// </summary>
        private void BiteState() {
            //Play attack sound
            PlaySound(ReturnRandomisedSound(meleeAttackSounds), 3);

            //If the enemy is not currently attacking
            if (!_isAttacking) {
                //Start the attack cooldown
                StartCoroutine(AttackCooldown());
            }
        }

        /// <summary>
        /// The shoot state for the Humza
        /// </summary>
        private void ShootState() {
            //If the enemy is not currently shooting
            if (!_isShooting) {
                PlaySound(ReturnRandomisedSound(rangedAttackSounds), 3);
                //Start the shoot cooldown
                StartCoroutine(ShootCooldown());
            }
        }

        /// <summary>
        /// Handles the cooldown for the melee attacks
        /// </summary>
        /// <returns></returns>
        private IEnumerator AttackCooldown() {
            _isAttacking = true; //Set attacking to true
            //_playerTransform.GetComponent<IDamageable>().Damage(attackDamage); //Deal damage to the player

            //Get health component of the player and apply damage
            var health = _playerTransform.gameObject.GetComponent<Health>();
            health.Damage(attackDamage, Vector3.zero);

            yield return new WaitForSeconds(_attackCooldown); //Wait for the attack cooldown
            _isAttacking = false; //Set attacking to false
        }

        /// <summary>
        /// Handles the cooldown for the shoot attacks
        /// </summary>
        /// <returns>null</returns>
        private IEnumerator ShootCooldown() {
            _isShooting = true; //Set shooting to true

            //Direction bullet should travel
            var direction = _playerTransform.position - transform.position;
            direction = new Vector3(direction.x + Random.Range(-100, 100) * bulletAngleInaccuracy, direction.y,
                direction.z + Random.Range(-100, 100) * bulletAngleInaccuracy);

            //Instantiate Bullet
            var bullet = Instantiate(bulletPrefab, bulletSpawnPoint);
            bullet.transform.parent = null;

            //Apply forces
            bullet.transform.forward = direction.normalized;
            var rb = bullet.GetComponent<Rigidbody>();
            rb.AddForce(direction.normalized * bulletForce, ForceMode.Impulse);

            //Set the owner layer of the bullet
            var bulletComponent = bullet.GetComponent<Bullet>();
            bulletComponent.ownerLayer = transform.gameObject.layer;
            //.Log("Shot bullet");

            yield return new WaitForSeconds(shootCooldown); //Wait for the shoot cooldown
            _isShooting = false; //Set shooting to false
        }

        #region Sound Fx
        

        /// <summary>
        /// Returns a randomised sound from the list
        /// </summary>
        /// <param name="soundList"></param>
        /// <returns>Returns a string</returns>
        private string ReturnRandomisedSound(List<string> soundList) {
            //Return if the sound list is empty
            if(soundList.Count == 0) {
                Debug.LogError("Sound list is empty");
                return "";
            }
            
            //Return a random sound from the list
            return soundList[Random.Range(0, soundList.Count)];
        }

        /// <summary>
        /// Plays a sound
        /// </summary>
        /// <param name="soundName">The sound we want to play</param>
        /// <param name="priority">Priority is the sound priority, 0 is the lowest</param>
        private void PlaySound(string soundName, int priority) {
            //If the priority is greater than the current sound priority, stop the sound
            if (priority > soundPriorty) {
                audioSource.Stop();
                //Debug.LogError("Stopping sound for:" + soundName + " with priority: " + priority);
            }


            //If the audio source is playing return
            if (audioSource.isPlaying || GameManager.Instance.gameIsPaused) {
                return;
            }

            //Set the sound priority
            soundPriorty = priority;

            //Play the sound
            AudioManager.Instance.PlaySoundByName(soundName, 3, gameObject);
        }

        /// <summary>
        /// Plays a sound when the enemy is hit
        /// </summary>
        public void PlayDamagedSoundFx() {
            
            //If the hurt sound list is not empty
            if (hurtSounds.Count > 0) {
                //Play a hurt sound
                PlaySound(ReturnRandomisedSound(hurtSounds), 4);
            }
        }
        

        /// <summary>
        /// Plays a sound when the enemy is spawned
        /// </summary>
        private void PlaySpawnSoundFx() {
            //If the spawn sound list is not empty
            if (spawnSounds.Count > 0) {
                //Play the spawn sound
                PlaySound(ReturnRandomisedSound(spawnSounds), 2);
            }
        }
        
        #endregion
    }
    
}

// https://onewheelstudio.com/blog/2020/6/16/the-state-pattern
