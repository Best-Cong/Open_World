using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum ControlDevice
{
    Computer,
    Mobile,
    GameController
}

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyId = "0001";
    public string enemyName = "Boss Test";
    public int maxHealth = 100;
    public int attackDamage = 15;
    public float moveSpeed = 3.5f;
}