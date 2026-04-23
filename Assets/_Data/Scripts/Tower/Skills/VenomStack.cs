using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "VenomStack", menuName = "ScriptableObjects/Tower Skills/Venom Stack")]
public class VenomStack : TowerSkill
{
    [Range(0, 1)] public float damagePercentPerStack;
    public float maxStack;
    public EnemyBase targetEnemy;
    int stackCount = 0;

    GameObject venomStackEffect;
    bool isNewEnemy = false;
    public override FinalDamageInfo ModifyDamage(TowerBase tower, EnemyBase enemy, FinalDamageInfo finalDamageInfo)
    {
        if (enemy == targetEnemy) //Nếu là enemy cũ thì tăng damage
        {
            int damagePerStack = Mathf.RoundToInt(finalDamageInfo.damage * damagePercentPerStack);
            int damageIncrease = damagePerStack * stackCount;
            finalDamageInfo.damage += damageIncrease;
        }
        else //Nếu là enemy mới thì reset stack
        {
            targetEnemy = enemy;
            stackCount = 0;
            isNewEnemy = true;
        }

        if (stackCount < maxStack)
            stackCount++;

        return finalDamageInfo;
    }

    public override void OnHit(TowerBase tower, EnemyBase enemy)
    {
        if (!isNewEnemy)
            return;

        isNewEnemy = false;
        if (venomStackEffect != null)
            ObjectPoolManager.Instance.ReturnToPool(PoolType.VenomStackEffect, venomStackEffect);
        venomStackEffect = ObjectPoolManager.Instance.SpawnFromPool(PoolType.VenomStackEffect, enemy.FootPoint.position, Quaternion.identity);

        venomStackEffect.GetComponent<VenomStackEffect>().Init(enemy.FootPoint, tower);
    }
}
