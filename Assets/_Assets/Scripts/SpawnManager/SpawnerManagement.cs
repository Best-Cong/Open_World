using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;

public class SpawnerManagement : NetworkBehaviour
{
    public List<SpawnerData> spawnerDatas = new List<SpawnerData>();
    public override void OnStartServer()
    {
        base.OnStartServer();
        Initialize();
    }
    public void OnEnemyDie(EnemySpawnedData enemySpawnedData)
    {
        spawnerDatas[enemySpawnedData.numberSpawner].enemySpawneds[enemySpawnedData.numberEnemy].isDie = false;
        StartCoroutine(spawnEnemy(spawnerDatas[enemySpawnedData.numberSpawner].timeSpawn, 
            spawnerDatas[enemySpawnedData.numberSpawner].enemyPrefab,
            spawnerDatas[enemySpawnedData.numberSpawner].enemySpawneds[enemySpawnedData.numberEnemy],
            enemySpawnedData.numberSpawner,
            enemySpawnedData.numberEnemy));
    }
    public void Initialize()
    {
        for (int i = 0; i < spawnerDatas.Count; i++)
        {
            for (int j = 0; j < spawnerDatas[i].enemySpawneds.Count; j++)
            {
                if (!spawnerDatas[i].enemySpawneds[j].isDie)
                {
                    spawnerDatas[i].enemySpawneds[j].isDie = false;
                    StartCoroutine(spawnEnemy(spawnerDatas[i].timeSpawn, spawnerDatas[i].enemyPrefab, spawnerDatas[i].enemySpawneds[j], i, j));
                }
            }
        }
    }
    private IEnumerator spawnEnemy(float timeSpawn, NetworkObject enemyPrefab, EnemySpawnedData enemySpawnedData,
        int numberSpawner, int numberEnemy)
    {
        yield return new WaitForSeconds(timeSpawn);
        NetworkObject enemySpawned = Instantiate(enemyPrefab, enemySpawnedData.posSpawner, Quaternion.identity);
        EnemyInformation enemyInformation = enemySpawned.GetComponent<EnemyInformation>();
        enemyInformation.enemySpawnedData = enemySpawnedData;
        enemyInformation.enemySpawnedData.numberSpawner = numberSpawner;
        enemyInformation.enemySpawnedData.numberEnemy = numberEnemy;
        enemyInformation.enemySpawnedData.spawner = this;
        Spawn(enemySpawned);
    }
}
