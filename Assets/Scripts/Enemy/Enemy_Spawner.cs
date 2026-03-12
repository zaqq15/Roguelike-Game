using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Spawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public string waveName;
        public List<EnemyGroup> enemyGroups; // a list of groups of enemies to spawn in this wave
        public int waveQuota; // total number of enemies to spawn in this wave
        public float spawnInterval; // interval at which to spawn enemies
        public int spawnCount; // number of enemies spawned in this wave
    }

    [System.Serializable]
    public class EnemyGroup
    {
        public string enemyName;
        public int enemyCount; // the number of enemies to spawn in this wave
        public int spawnCount; // the number of enemies of this type already spawned in this wave
        public GameObject enemyPrefab;
    }

    public List<Wave> waves; // a list of all the waves in the game
    public int currentWaveCount; // the index of the current wave

    [Header("Spawner Attributes")]
    float spawnTimer; // timer used to determine when to spawn the next enemy
    public int enemiesAlive;
    public int maxEnemiesAllowed; // maximum amount of enemies allowed at once
    public bool maxEnemiesReached = false; // flag indicating if the max number of enemies has been reached
    public float waveInterval; // interval between each wave

    [Header("Spawn Positions")]
    public List<Transform> relativeSpawnPoints; // a list to store all the relative spawns of enemies

    Transform player;

    void Start()
    {
        player = FindObjectOfType<Player_Stats>().transform;
        CalculateWaveQuota();
        
    }

    void Update()
    {
        if(currentWaveCount < waves.Count && waves[currentWaveCount].spawnCount == 0) // check if the wave has ended and the next wave should start
        {
            StartCoroutine(BeginNextWave());
        }

        spawnTimer += Time.deltaTime;

        // check if it's time to spawn the next enemy
        if(spawnTimer >= waves[currentWaveCount].spawnInterval)
        {
            spawnTimer = 0f;
            SpawnEnemies();
        }
    }

    IEnumerator BeginNextWave()
    {
        // wait for "waveInterval" seconds before starting the next wave
        yield return new WaitForSeconds(waveInterval);

        // if there are more waves to start after the current one, move on to the next
        if(currentWaveCount < waves.Count - 1)
        {
            currentWaveCount++;
            CalculateWaveQuota();
        }
    }

    void CalculateWaveQuota()
    {
        int currentWaveQuota = 0;
        foreach (var enemyGroup in waves[currentWaveCount].enemyGroups)
        {
            currentWaveQuota += enemyGroup.enemyCount;
        }

        waves[currentWaveCount].waveQuota = currentWaveQuota;
        Debug.LogWarning(currentWaveQuota);
    }

    void SpawnEnemies()
    {
        // check if the minimum num of enemies in the wave have been spawned
        if (waves[currentWaveCount].spawnCount < waves[currentWaveCount].waveQuota && !maxEnemiesReached)
        {
            // spawn each type of enemy until quota is filled
            foreach(var enemyGroup in waves[currentWaveCount].enemyGroups)
            {
                // check if the minimum number of enemies of this type have been spawned
                if(enemyGroup.spawnCount < enemyGroup.enemyCount)
                {
                    //limit number of enemies that can be spawned at once
                    if(enemiesAlive >= maxEnemiesAllowed)
                    {
                        maxEnemiesReached = true;
                        return;
                    }

                    // spawn the enemy at a random position close to the player
                    Instantiate(enemyGroup.enemyPrefab, player.position + relativeSpawnPoints[Random.Range(0, relativeSpawnPoints.Count)].position, Quaternion.identity);


                    enemyGroup.spawnCount++;
                    waves[currentWaveCount].spawnCount++;
                    enemiesAlive++;
                }
            }
        }

        // reset the maxEnemiesReached flag if the number of enemies alive has dropped below the maximum amount
        if(enemiesAlive < maxEnemiesAllowed)
        {
            maxEnemiesReached = false;
        }
    }

    // call this function when an enemy is killed;
    public void OnEnemyKilled()
    {
        // decrement number of enemies alive
        enemiesAlive--;
    }
}
