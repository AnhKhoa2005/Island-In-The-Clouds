using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using InspectorGadgets.Attributes;
using System;

[CreateAssetMenu(fileName = "Bombardment", menuName = "ScriptableObjects/Tower Skills/Bombardment")]
public class Bombardment : TowerSkill
{
    [Range(1, 10)] public float damageMultiplier;
    public int shotNumber;
    public int count = 0;
    public override void OnHit(TowerBase tower, EnemyBase enemy)
    {
        if (!CanUseSkill())
            return;

        count++;

        if (count < shotNumber)
            return;

        MarkUsed();
        count = 0;
        GameObject gameObject = ObjectPoolManager.Instance.SpawnFromPool(PoolType.BombardmentEffect, enemy.FootPoint.position, Quaternion.identity);
        BombardmentEffect bombardmentEffect = gameObject.GetComponent<BombardmentEffect>();

        int damage = Mathf.RoundToInt(tower.TowerData.towerStats.damageStat.damage * damageMultiplier);

        FinalDamageInfo finalDamageInfo = new FinalDamageInfo()
        {
            damage = damage,
            damageType = DamageType.Heavy,
            coinReward = enemy.EnemyData.coinReward
        };
        bombardmentEffect?.Init(finalDamageInfo);

        CameraShake.Instance.Shake();
        AudioManager.Instance.PlaySFX(SoundType.Bombardment);
    }
}
