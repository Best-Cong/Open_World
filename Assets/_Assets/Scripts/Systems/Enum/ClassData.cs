using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FishNet.Object;

[Serializable]
public class SettingConfig
{
    public ControlDevice controlDevice;
    public float sensitivity = 200f;
}
[Serializable]
public class HeightAndWidth
{
    public Scrollbar scroll;
    public Button congButton;
    public Button truButton;
    public Text show;
}
[Serializable]
public class DataCustomPlayer
{
    public float height;
    public float width;
    public string sex;
}
[Serializable]
public class ListCustomPlayer
{
    public List<DataCustomPlayer> customPlayers = new List<DataCustomPlayer>();
}

[Serializable]
public class SpawnerData
{
    public NetworkObject enemyPrefab;
    public float timeSpawn;
    public List<EnemySpawnedData> enemySpawneds;
}

[Serializable]
public class EnemySpawnedData
{
    public EnemyInformation enemyInformation;
    public bool isDie;
    public SpawnerManagement spawner;
    public Vector3 posSpawner;
    public int numberSpawner;
    public int numberEnemy;
}