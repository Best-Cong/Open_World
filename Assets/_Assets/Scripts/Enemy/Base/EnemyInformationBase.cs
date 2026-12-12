using FishNet.Object;
using FishNet.Object.Synchronizing;
using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyInformationBase : NetworkBehaviour
{
    public LayerMask playerLayer;
    public EnemyData enemyData;
    public EnemySpawnedData enemySpawnedData;
    public Transform targetPlayer;

    public readonly SyncVar<float> health = new SyncVar<float>();
    public bool isDie => health.Value <= 0;

    private float _timeScan = 0.5f, _timeScanNext;

    public NavMeshAgent navMeshAgent;
    public Animator animator;
    public EnemyScan enemyScan;
    public EnemyCombatBase enemyCombat;

    private void Awake()
    {
        this.playerLayer = LayerMask.GetMask("Player");
    }
    private void Update()
    {
        if (Time.time > _timeScanNext)
        {
            _timeScanNext = Time.time + _timeScan;
            if (this.targetPlayer == null) enemyScan.Scan();
            else enemyScan.NotTarget();
        }
    }
    public override void OnStartServer()
    {
        base.OnStartServer();
        health.Value = 100f;
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        this.health.OnChange += OnChangeCurrentHP;
    }
    public override void OnStopClient()
    {
        base.OnStopClient();
        this.health.OnChange -= OnChangeCurrentHP;
    }
    private void OnChangeCurrentHP(float back, float next, bool isServer)
    {
        Die();
    }
    public void TakeDamage(float damage)
    {

    }
    private void Die()
    {
        if (!isDie) return;
        enemySpawnedData.spawner.OnEnemyDie(enemySpawnedData);
        Despawn(gameObject);
    }
}
