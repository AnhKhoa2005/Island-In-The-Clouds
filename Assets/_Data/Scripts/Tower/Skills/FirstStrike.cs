using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FirstStrike", menuName = "ScriptableObjects/Tower Skills/First Strike")]
public class FirstStrike : TowerSkill
{
    [Range(1, 10)] public float damageMultiplier;
    public EnemyBase targetEnemy;

    bool isFirstHit = true;
    public override FinalDamageInfo ModifyDamage(TowerBase tower, EnemyBase enemy, FinalDamageInfo finalDamageInfo)
    {
        if (enemy == targetEnemy)
        {
            isFirstHit = false;
            return finalDamageInfo;
        }

        targetEnemy = enemy;
        isFirstHit = true;

        finalDamageInfo.damage = Mathf.RoundToInt(finalDamageInfo.damage * damageMultiplier);
        finalDamageInfo.damageType = DamageType.Heavy;
        return finalDamageInfo;
    }

    public override void OnHit(TowerBase tower, EnemyBase enemy)
    {
        if (!isFirstHit)
            return;

        GameObject firstStrikeEffect = ObjectPoolManager.Instance.SpawnFromPool(PoolType.FirstStrikeEffect, enemy.MidPoint.position, Quaternion.identity);
        firstStrikeEffect.GetComponent<FirstStrikeEffect>().Init(enemy.MidPoint);

        CameraShake.Instance.Shake();
        AudioManager.Instance.PlaySFX(SoundType.Explosion);
    }
}
