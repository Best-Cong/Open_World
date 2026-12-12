using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyId = "";
    public string enemyName = "";
    public int maxHealth;
    public int attackDamage;
    public float moveSpeed = 3f;
    public float distanceScan = 10f;
    public float distanceOutTarget = 15f;
    public float distanceOutSpawner = 15f;
    public float distanceAtacck = 1.5f;

    public float damage;
    public float magicDamage;

    public float armorPiercing;
    public float magicPenetration;

    public bool ignoreArmor;
}