using FishNet.Object;
using UnityEditor;
using UnityEngine;
public class EnemyCombatBase : NetworkBehaviour
{
    public EnemyInformation enemyInformation;
    public bool isAttack;
    public virtual void Awake()
    {
        this.enemyInformation = GetComponent<EnemyInformation>();
    }
    [ObserversRpc]
    public void ActiveAnimation(string anim)
    {
        enemyInformation.animator.SetTrigger(anim);
    }
}