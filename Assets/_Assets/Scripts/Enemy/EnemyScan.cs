using UnityEngine;
using System.Collections.Generic;
using UnityEditor;
using System;
using FishNet.Object;
using System.Collections;

public class EnemyScan : MonoBehaviour
{
    private EnemyInformation enemyInformation;
    private bool isScan = true;
    private void Awake()
    {
        this.enemyInformation = GetComponent<EnemyInformation>();
    }
    public void Scan()
    {
        if (Vector3.Distance(enemyInformation.enemySpawnedData.posSpawner, transform.position) > enemyInformation.enemyData.distanceOutSpawner && isScan)
            StartCoroutine(NotScan());

        if (!isScan) return;
        Vector3 pos = new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z);
        Collider[] scan = Physics.OverlapSphere(pos, this.enemyInformation.enemyData.distanceScan, this.enemyInformation.playerLayer);
        if (scan == null) return;
        for (int i = 0; i < scan.Length; i++)
        {
            float distance = Vector3.Distance(scan[i].transform.position, transform.position);

            if (this.enemyInformation.targetPlayer == null)
            {
                this.enemyInformation.targetPlayer = scan[i].transform;
            }
            else
            {
                if(distance < Vector3.Distance(transform.position, enemyInformation.targetPlayer.position))
                {
                    this.enemyInformation.targetPlayer = scan[i].transform;
                }
            }
        }
    }
    public void NotTarget()
    {
        float distance = Vector3.Distance(transform.position, enemyInformation.targetPlayer.position);
        if (distance > this.enemyInformation.enemyData.distanceOutTarget) enemyInformation.targetPlayer = null;
    }
    private IEnumerator NotScan()
    {
        this.isScan = false;
        yield return new WaitForSeconds(2);
        this.isScan = true;
    }
    private void OnDrawGizmosSelected()
    {
        if (this.enemyInformation == null) return;

        Vector3 pos = new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(pos, this.enemyInformation.enemyData.distanceScan);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(pos, this.enemyInformation.enemyData.distanceOutTarget);
    }
}