using System.Collections;
using System.Collections.Generic;
using Enemies;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.AI;

namespace Managers
{
    /// <summary>
    /// Controls the enemy manager, which manages the enemies in the game.
    /// </summary>
    public class EnemyManager : Singleton<EnemyManager>
    {
        //Public Properties
        private bool FriendsSpawned { get; set; }//Have the friends spawned?
        private bool IsStalkerAttackOngoing { get; set; }//Is there an ongoing stalker attack?
        public bool InCombat { get; set; }//Is the player in combat?
        public bool StalkerInAttack { get; set; }//Is the stalker attacking?
        public bool CombatStatusReset { get; private set; }//Is the combat status reset?
    
        //Timed Variables
        private float _timeSinceLastInCombat;//Time since last in combat
        private float _timeSinceLastStalkerAttack;//Time since last stalker attack
    
        //Adjustable Fields
        [SerializeField]private float timeTillNextStalkerAttack = 540f;//Time until the next stalker attack
        [SerializeField]private float timeOutOfCombatForStalkerAttack = 60f;//Time out of combat for stalkers to attack
        [SerializeField]private float timeAfterFriendsSpawnForStalkerAttack = 30f;//Time after friends spawn for stalker to attack
        [SerializeField]private float timeUntilOutOfCombat = 20f;//Time until out of combat
        [SerializeField]private float timeUntilFriendsSpawn = 30f;//Time until friends spawn
        [SerializeField]private float spawnDistance = 30f;//Distance to spawn the stalker
        [SerializeField]private float spawnRadius = 10f;//Radius to spawn the stalker
    
        //List of enemies
        public List<EnemyStateMachine> enemies = new ();

        //Stalker prefab
        [SerializeField] private GameObject stalkerPrefab;
    

    
        //Player reference
        private GameObject _player;
    
        //NavMeshHit
        private NavMeshHit _hit;

        private void Start() {
            //Get the player
            _player = GameManager.Instance.player;
        

        
        }


        /// <summary>
        /// Handles combat state and stalker attacks.
        /// </summary>
        private void Update() {
            UpdateCombatStatus();
            HandleAttackStartAndEnd();
            HandleStalkerAttack();
            HandleFriendSpawning();
        }

        /// <summary>
        /// Handles the start and end of an attack.
        /// </summary>
        private void HandleAttackStartAndEnd()
        {
            if (StalkerInAttack)
            {
                StalkerInAttack = false;
                foreach (EnemyStateMachine esm in enemies)
                {
                    esm.SetEnemyState(EnemyStateMachine.EnemyState.ChaseState);
                }
            }

            if (enemies.Count == 0 && IsStalkerAttackOngoing)
            {
                EndStalkerAttack();
            }
        }

        /// <summary>
        /// Handles the spawning of friends.
        /// </summary>
        private void HandleFriendSpawning()
        {
            //If the stalker attack is ongoing and the friends have not spawned
            if (IsStalkerAttackOngoing && !FriendsSpawned)
            {
                //Decrement time until friends spawn
                timeUntilFriendsSpawn -= Time.deltaTime;

                //If time until friends spawn is less than or equal to 0
                if (timeUntilFriendsSpawn <= 0)
                {
                    //Set friends spawned to true
                    FriendsSpawned = true;
                
                    //Reset time until friends spawn
                    _timeSinceLastStalkerAttack = 0f;

                    //Reset time until friends spawn
                    timeUntilFriendsSpawn = 10f;
                
                    //Spawn in friends
                    var randomInt = Random.Range(1, 3);
                    for (var i = 0; i < randomInt; i++) {
                        SpawnStalker();
                    }
                
                    //Start the coroutine for the stalker to attack the player
                    StartCoroutine(WaitAndEnableStalkerAttack());
                }
            }
        }

        /// <summary>
        /// Handles the stalker attack.
        /// </summary>
        private void HandleStalkerAttack() {
            //Increment time since last stalker attack
            _timeSinceLastStalkerAttack += Time.deltaTime;

            //If player has spent enough time out of combat and the stalker attack is not ongoing or the upper time limit for stalker attacks is met and stalkers are not attacking
            if (((_timeSinceLastStalkerAttack >= timeTillNextStalkerAttack && !InCombat) || _timeSinceLastInCombat >= timeOutOfCombatForStalkerAttack) && !IsStalkerAttackOngoing) {
                //Debug.Log("Starting Attack");
            
            
                //Start the stalker attack
                StartStalkerAttack();
            }
        }

        /// <summary>
        /// Updates the combat status.
        /// </summary>
        private void UpdateCombatStatus() {
        
            //Check if the player is in combat
            if (!InCombat) {
                //Add time since last in combat
                _timeSinceLastInCombat += Time.deltaTime;
            }
            //If the player is in combat
            else {
                //Reset time since last in combat
                _timeSinceLastInCombat = 0f;
            
                //If we are not resetting the combat status reset the combat status
                if (!CombatStatusReset) { 
                    StartCoroutine(ResetCombatStatus());
                }
            }
        }
    
        /// <summary>
        /// Gets the nearest nav mesh point and spawns the stalker
        /// </summary>
        private void SpawnStalker() {
        
            //Get the nearest nav mesh point
            var spawnPosition = GetNearestNavMeshPoint();
        
            //Spawn the stalker if the spawn position is not zero
            if (spawnPosition != Vector3.zero)
            {
                //Instantiate
                var stalker = Instantiate(stalkerPrefab, spawnPosition, Quaternion.identity);
                stalker.transform.SetParent(null);
        
                //Add the stalker to the list of enemies
                var esm = stalker.GetComponent<EnemyStateMachine>();
                enemies.Add(esm);
            }
        }

        /// <summary>
        /// Gets a point on the nav mesh to spawn the stalker
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private Vector3 GetNearestNavMeshPoint() {
            //Variables
            var playerPosition = _player.transform.position;
            var forward = _player.transform.forward;
            var right = _player.transform.right;
            var directions = new[] { -forward, forward, -right, right };

            //Check if a walkable point can be found in any of the directions
            foreach (var direction in directions) {
                if (NavMesh.SamplePosition(playerPosition + direction * spawnDistance, out _hit, spawnRadius, NavMesh.AllAreas)) {
                    //Debug.Log("Nearest NavMesh Point: " + _hit.position);
                    return _hit.position;
                }
            }

            //If no suitable spawn is found
            Debug.LogWarning("Stalker could not find a suitable region to spawn in.");
            return Vector3.zero;
        }


        /// <summary>
        /// Spawns in the stalker to attack the player.
        /// </summary>
        private void StartStalkerAttack() {
        
            //Reset friends spawned to false
            FriendsSpawned = false;
            
            //Set stalker attack ongoing to true
            IsStalkerAttackOngoing = true;

            //Spawn in the stalker
            SpawnStalker();
        }

        /// <summary>
        /// Ends the stalker attack.
        /// </summary>
        private void EndStalkerAttack() {
            //Set timeSinceLastInCombat to 0
            _timeSinceLastInCombat = 0f;
        
            //Set doingStalkerAttack to false
            IsStalkerAttackOngoing = false;
        
            //Set stalkerInAttack to false
            StalkerInAttack = false;
        
            //Stop the coroutine
            StopCoroutine(WaitAndEnableStalkerAttack());
        }
    
        /// <summary>
        /// Handles resetting the combat status.
        /// </summary>
        /// <returns>null</returns>
        public IEnumerator ResetCombatStatus() {
            //Set combat status reset to true
            CombatStatusReset = true;
            
            //Wait for timeUntilOutOfCombat seconds before setting inCombat to false
            yield return new WaitForSeconds(timeUntilOutOfCombat);
            InCombat = false;
            
            //Set combat status reset to false
            CombatStatusReset = false;

        }
    
    
        /// <summary>
        /// Wait for timeAfterFriendsSpawnForStalkerAttack seconds before enabling
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitAndEnableStalkerAttack() {
            //Wait for timeAfterFriendsSpawnForStalkerAttack seconds before enabling
            yield return new WaitForSeconds(timeAfterFriendsSpawnForStalkerAttack);

            //Enable Stalker Attack if not already enabled
            foreach (var esm in enemies) {
                esm.stalkerAttackTripped = true;
            }
        }
    
    
    }
}
