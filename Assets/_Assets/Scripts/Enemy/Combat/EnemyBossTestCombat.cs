using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBossTestCombat : EnemyCombatBase
{
    [SerializeField] private float distane = 1f;
    private Vector3 posTarget;
    private bool isFollow = true;
    private void Update()
    {
        if (!IsServerInitialized) return;

        if (enemyInformation.targetPlayer != null && isFollow)
        {
            if (!this.isAttack)
            {
                if (Vector3.Distance(transform.position, enemyInformation.targetPlayer.position) < distane)
                {
                    this.enemyInformation.navMeshAgent.isStopped = true;
                    this.isAttack = true;
                    OnAttack();
                }
                else
                {
                    this.enemyInformation.navMeshAgent.isStopped = false;
                    posTarget = enemyInformation.targetPlayer.position;
                    this.enemyInformation.navMeshAgent.SetDestination(posTarget);
                }
            }
        }
        else if (posTarget != enemyInformation.enemySpawnedData.posSpawner)
        {
            StartCoroutine(NotFollow());
            this.posTarget = enemyInformation.enemySpawnedData.posSpawner;
            this.enemyInformation.navMeshAgent.isStopped = false;
            this.enemyInformation.navMeshAgent.SetDestination(enemyInformation.enemySpawnedData.posSpawner);
        }
    }
    [ServerRpc(RequireOwnership = false)]
    private void OnAttack()
    {
        ActiveAnimation("Attack");
        StartCoroutine(Attack());
    }
    private IEnumerator Attack()
    {
        yield return new WaitForSeconds(1.3f);

        yield return new WaitForSeconds(1.76f);

        yield return new WaitForSeconds(2.2f);
        this.isAttack = false;
    }
    private IEnumerator NotFollow()
    {
        isFollow = false;
        yield return new WaitForSeconds(2f);
        isFollow = true;
    }
    private void ApplyAttack()
    {

    }
}
