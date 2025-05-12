using System.Collections;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

//Namespace for the enemy system
namespace Enemies {
    /// <summary>
    /// Handles the enemy AI [Obsolete]
    /// </summary>
    public class BasicEnemy : MonoBehaviour {
        //Reference to components
        private Transform _playerTransform;
        private NavMeshAgent _enemyAgent;
        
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

        //The angles that the enemy can turn to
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
        [FormerlySerializedAs("searchTime")] [Header("Search State Settings")] [SerializeField]
        private float searchTimes = 3f; // The amount of time the enemy will search for the player before returning to a previous state

        [SerializeField] private float searchRadius = 15f; // The radius that the enemy will attempt to find the player within
        [SerializeField] private bool searchingForPlayer; // Boolean to track the search state

        /// <summary>
        /// Attack settings for enemy ai
        /// </summary>
        [Header("Attack Settings")] [SerializeField]
        private float attackRange = 1.5f; // The attack range;

        /// <summary>
        /// Chase settings for enemy ai
        /// </summary>
        [Header("Chase Settings")] [SerializeField]
        private bool chasingPlayer; // The attack range;

        [SerializeField] private GameObject visionCollider; // The attack range;
        private Quaternion _visionColliderOriginalRotation; //The original rotation of the vision collider


        private Health _testHealth; // The health of the enemy variable
        [SerializeField] private float healthDivisionForPercentage = 5f; // The division of health for the percentage of health - Example: 5 = 20% HP
        [SerializeField] [Range(10f, 30f)] private float escapeDistance = 15f; // The distance the enemy will escape from the player
        [SerializeField] [Range(10f, 30f)] private float enemyTriggerDistance = 15f; // The distance the enemy will trigger the escape state

        // Different types of enemies
        private enum EnemyType {
            Crawler,
            Stalker,
            Humza
        }

        // SerializeField to set the enemy type in the inspector
        [SerializeField] private EnemyType enemyType = EnemyType.Humza;
        
        // Attack settings
        [Header("Attack Settings")]
        [SerializeField] [Range(1f, 20f)] private float attackDamage = 15f; //Attack damage of the enemy
        [SerializeField] private GameObject bulletPrefab; // The bullet prefab that will be instantiated
        [SerializeField] private Transform bulletSpawnPoint; // The spawn point of the bullet
        [SerializeField] [Range(1f, 1000f)] private float bulletForce = 100f; // The force that will be applied to the bullet
        [SerializeField] [Range(0.0001f, 0.01f)] private float bulletAngleInaccuracy = 0.01f; // The inaccuracy of the bullet
        [SerializeField] [Range(0.2f, 10f)] private float shootCooldown = 1f; // The cooldown of the bullet
        private bool _isAttacking, _isShooting; // Booleans to track the attack state
        private float _attackCooldown = 2f; // The cooldown of the attack
        
        /// <summary>
        /// Stores the enemy's NavMeshAgent and the player's transform
        /// </summary>
        private void Start()
        {
            _enemyAgent = GetComponent<NavMeshAgent>(); //Get the NavMeshAgent component
            _playerTransform = GameManager.Instance.player.transform; //Get the player transform
            _originalPosition = transform.position; //Get the original position of the enemy
            _visionColliderOriginalRotation = visionCollider.transform.localRotation; //Get the original rotation of the vision collider
            _testHealth = GetComponent<Health>(); //Get the health component of the enemy
            
            // Ensures that the Humza can immediately shoot if player is nearby
            if (enemyType == EnemyType.Humza)
            {
                // Set the attack range to a larger value for the Humza
                attackRange = 20f;
            }
        }

        /// <summary>
        /// Handles state calling
        /// </summary>
        private void Update()
        {
            //If enemy has lost sight of player
            if (!playerInEnemyVision && chasingPlayer)
            {

                //Set the enemy to search for the player
                SearchState();

                //Reset chasing player bool
                visionCollider.transform.localRotation = _visionColliderOriginalRotation;
                chasingPlayer = false;
            }

            //If not searching for player call idle state
            if (!searchingForPlayer && !chasingPlayer)
            {
                IdleState();
            }

            //After 3 environment scans the enemy does a patrol
            if (_timesEnvironmentScanned == 3)
            {
                
                PatrolState();
            }

            //If player is in vision range check for player
            if (playerInColliderVision)
            {
                CheckForPlayer();
            }
            // Reset the player in enemy vision if not in collider vision
            else
            {
                playerInEnemyVision = false;
            }

            //If the enemy is below a certain health percentage escape
            if (_testHealth.CurrentHealth < _testHealth.MaxHealth / healthDivisionForPercentage)
            {
                EscapingState();
            }
        }

        /// <summary>
        /// Checks if the player is in the enemy's vision
        /// </summary>
        private void CheckForPlayer()
        {
            //Ray cast in the direction of the player from current position
            var ray = new Ray(transform.position, (_playerTransform.position - transform.position).normalized);

            // Perform the raycast while ignoring the specified layer
            if (!Physics.Raycast(ray, out var hit, Mathf.Infinity, ~layerToIgnore))
            {
                playerInEnemyVision = false;
                return;
            }
            
            //Visually show our ray
            Debug.DrawRay(gameObject.transform.position, _playerTransform.position - transform.position, Color.green);

            //If the collider returned is on player layer enter chase state
            if (hit.collider.gameObject.layer == 6)
            {
                //Ensure we are not searching for the player if we see them
                searchingForPlayer = false;

                //Set the player in enemy vision to true
                playerInEnemyVision = true;
                
                //Set the enemy to chase the player
                ChaseState();
            }
            else
            {
                //Set the player in enemy vision to false
                playerInEnemyVision = false;
            }
        }

        /// <summary>
        /// Idle state for the enemy
        /// </summary>
        private void IdleState()
        {
            //If the player is in the enemy vision we do not want to scan the environment
            if (playerInEnemyVision)
            {
                return;
            }
            
            //Set the enemy to scan the environment
            if (!_isScanningEnvironment && _timesEnvironmentScanned < 3)
            {
                StartCoroutine(ScanEnvironment());
            }
        }

        /// <summary>
        /// Generates a random angle for the enemy to turn to
        /// </summary>
        /// <returns>null</returns>
        private IEnumerator ScanEnvironment()
        {
            _isScanningEnvironment = true; //Set the scanning environment to true
            _timesEnvironmentScanned++; //Increment the amount of times the environment has been scanned

            //If the player is in the enemy vision we do not want to scan the environment
            if (playerInEnemyVision)
            {
                yield break;
            }

            //Set the enemy to look at a random angle
            var randomAngle = Random.Range(leftTurnAngle, rightTurnAngle);
            var targetAngleY = transform.eulerAngles.y + randomAngle;


            //The target angle for the enemy to rotate to
            targetAngleY = Mathf.Repeat(targetAngleY, 360f);

            //While the rotation is not equal to that angle rotate towards that angle
            while (Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.y, targetAngleY)) > 0.1f)
            {
                var eulerAngles = transform.eulerAngles; //Get the current euler angles of the enemy
                var frameRotation = rotationSpeed * Time.deltaTime; //Get the frame rotation of the enemy
                var newAngleY = Mathf.MoveTowardsAngle(eulerAngles.y, targetAngleY, frameRotation); //Get the new angle of the enemy

                //Rotate the enemy towards the new angle
                eulerAngles = new Vector3(eulerAngles.x, newAngleY, eulerAngles.z);
                transform.eulerAngles = eulerAngles;

                //Debug.Log(eulerAngles.y);
                yield return null;
            }

            // Check we've reached the target
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, targetAngleY, transform.eulerAngles.z);

            //Wait for x time
            yield return new WaitForSeconds(Random.Range(1, 1));
            _isScanningEnvironment = false;
        }

        /// <summary>
        /// Moves the enemy to a random position
        /// </summary>
        private void PatrolState()
        {
            //Debug.Log(playerInVision);
            //Debug.Log(_isPatrolling);

            if (playerInEnemyVision && _isPatrolling)
            {
                return;
            }

            //Set a new destination for the enemy within 10m of the orginal position
            var newDestination = _originalPosition + new Vector3(Random.Range(-10, 10), 0, Random.Range(-10, 10));

            //Ensure our new destination is not currently too close to our current position
            while (transform.position.x - newDestination.x > -5 && transform.position.x - newDestination.x < 5 && transform.position.z - newDestination.z > -5 &&
                   transform.position.z - newDestination.z < 5)
            {
                newDestination = _originalPosition + new Vector3(Random.Range(-10, 10), 0, Random.Range(-10, 10));
            }

            // If the enemy is not currently patrolling, set the destination to the new destination
            if (!_isPatrolling)
            {
                _enemyAgent.SetDestination(newDestination); //Set destination
                _isPatrolling = true;
            }
            
            //If the enemy is not currently patrolling and the player is not in the enemy vision
            if (!_enemyAgent.pathPending && _enemyAgent.remainingDistance <= _enemyAgent.stoppingDistance)
            {
                _isPatrolling = false; // Reset the patrol state
                _timesEnvironmentScanned = 0; // Reset the scan state
            }
        }

        /// <summary>
        /// Chases the player
        /// </summary>
        private void ChaseState()
        {
            //Set the chasing bool state to true
            chasingPlayer = true;

            //Look towards player
            var lookPos = new Vector3(_playerTransform.position.x, transform.position.y, _playerTransform.position.z);

            //Rotate the enemy towards the player
            transform.LookAt(lookPos);
            visionCollider.transform.LookAt(_playerTransform);
            
            //Set the enemy to chase the player
            _enemyAgent.SetDestination(_playerTransform.position);
            
            //If enemy is within attacking distance
            if (Vector3.Distance(_playerTransform.position, transform.position) < attackRange)
            {
                Attack();
                //Set destination to player
                _enemyAgent.SetDestination(transform.position);
            }
            // If enemy is not within attacking distance
            else
            {
                //Set destination to player
            }
        }
        
        /// <summary>
        /// Search for the player either from sound cue or from having recently lost sight of player
        /// </summary>
        private void SearchState()
        {
            //If the player is in the enemy vision we do not want to search for the player
            if (playerInEnemyVision)
            {
                return;
            }

            //Change search state to true, prevent us from returning to the idle
            searchingForPlayer = true;
            Debug.Log("Searching for player true");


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
        private IEnumerator WaitUntilReachedLastPosition(Vector3 lastKnownPosition)
        {
            // If the player is in the enemy vision we do not want to search for the player
            if (playerInEnemyVision)
            {
                yield break;
            }

            //Return until we reach last known position
            while (_enemyAgent.pathPending || _enemyAgent.remainingDistance > _enemyAgent.stoppingDistance)
            {
                yield return null;
            }
            

            //The elapsed time spent searching for the player
            //var searchIncrement = 0f;

            //Search for the player for search time seconds
            for (int searchIncrement = 0; searchIncrement < searchTimes; searchIncrement++)
            {
                //Generate a random search point
                var randomSearchPoint = lastKnownPosition + new Vector3(Random.Range(-searchRadius, searchRadius), 0, Random.Range(-searchRadius, searchRadius));

                //Ensure our new destination is not currently too close to our current position
                while (transform.position.x - randomSearchPoint.x > -5 && transform.position.x - randomSearchPoint.x < 5 && transform.position.z - randomSearchPoint.z > -5 &&
                       transform.position.z - randomSearchPoint.z < 5)
                {
                    randomSearchPoint = lastKnownPosition + new Vector3(Random.Range(-searchRadius, searchRadius), 0, Random.Range(-searchRadius, searchRadius));
                }

                Debug.Log("Going to search point");

                //Set destination to the given waypoint
                _enemyAgent.SetDestination(randomSearchPoint);

                //Wait until the enemy reaches the search point
                while (_enemyAgent.pathPending || _enemyAgent.remainingDistance > _enemyAgent.stoppingDistance)
                {
                    yield return null;
                }

                //Increment search
                searchIncrement++;
            }


            //We did not find the player so we halt the search
            searchingForPlayer = false;
            yield break;
            //Debug.Log("Searching for player false");

        }

        /// <summary>
        /// Escape from player, called when low health and enemy decides to take this course of action
        /// </summary>
        private void EscapingState()
        {
            //If the player is within the trigger distance of the enemy
            if (Vector3.Distance(_playerTransform.position, transform.position) < enemyTriggerDistance)
            {
                // Get out of range
                var directionAwayFromPlayer = transform.position - _playerTransform.position;
                directionAwayFromPlayer.Normalize();

                var escapeDestination = transform.position + directionAwayFromPlayer * escapeDistance;

                _enemyAgent.SetDestination(escapeDestination);
            }
            // Should only do a full runner if it's a Humza
            else if (enemyType == EnemyType.Humza)
            {
                // Should despawn enemy here
                // Complete runner
                _enemyAgent.SetDestination(GameManager.Instance.escapePoint);
            }
        }
        
        /// <summary>
        /// This function is called for managing when the player is making sounds
        /// </summary>
        public void HearSound()
        {
            //We simply call the search state
            SearchState();
        }
        
        /// <summary>
        /// Called when an attack against the player is initiated
        /// </summary>
        private void Attack()
        {
            //Switch between the different enemy types
            if (enemyType == EnemyType.Crawler)
            {
                BiteState();
            }
            else if (enemyType == EnemyType.Stalker)
            {
                BiteState();
            }
            else if (enemyType == EnemyType.Humza)
            {
                ShootState();
            }
        }
        
        /// <summary>
        /// This function is called when the enemy is a crawler or stalker and is attacking the player in close range
        /// </summary>
        private void BiteState()
        {
            // Play attack animation **chomp** then deal damage
            
            if (!_isAttacking)
            {
                StartCoroutine(AttackCooldown());
            }
        }
        
        /// <summary>
        /// This function is called when the enemy is a humza and is attacking the player from a distance
        /// </summary>
        private void ShootState()
        {
            if (!_isShooting)
            {
                StartCoroutine(ShootCooldown());
            }
        }

        /// <summary>
        ///This function is called when the enemy is attacking the player as a cooldown for attacks
        /// </summary>
        /// <returns></returns>
        private IEnumerator AttackCooldown()
        {
            _isAttacking = true;
            
            var health = _playerTransform.gameObject.GetComponent<Health>();
            //health.Damage(attackDamage);
            //_playerTransform.GetComponent<IDamageable>().Damage(attackDamage);
            
            yield return new WaitForSeconds(_attackCooldown);
            _isAttacking = false;
        }
        
        /// <summary>
        /// Similair to the attack cooldown but for shooting
        /// </summary>
        /// <returns></returns>
        private IEnumerator ShootCooldown()
        {
            _isShooting = true;
            //Direction bullet should travel
            var direction = _playerTransform.position - transform.position;


            direction = new Vector3(direction.x + Random.Range(-100, 100) * bulletAngleInaccuracy, direction.y, direction.z + Random.Range(-100, 100) * bulletAngleInaccuracy);
            
            //Instantiate Bullet
            var bullet = Instantiate(bulletPrefab, bulletSpawnPoint);
            bullet.transform.parent = null;
            
            //Apply forces
            bullet.transform.forward = direction.normalized;
            var rb = bullet.GetComponent<Rigidbody>();
            rb.AddForce(direction.normalized * bulletForce, ForceMode.Impulse);
            Debug.Log("Shot bullet");
            
            //Wait for the cooldown
            yield return new WaitForSeconds(shootCooldown);
            _isShooting = false;
        }
    }
}
