using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BurningShot", menuName = "ScriptableObjects/Tower Skills/Burning Shot")]
public class BurningShot : TowerSkill
{
    [Range(0, 1)] public float burnDamagePercent;
    public float burnDuration;
    public float burnInterval;

    public override void OnHit(TowerBase tower, EnemyBase enemy)
    {
        if (!CanUseSkill())
            return;

        MarkUsed();

        TowerData towerDataClone = Instantiate(tower.TowerData);
        TowerStats towerStats = towerDataClone.towerStats;

        towerStats.damageStat.damage = Mathf.RoundToInt(tower.TowerData.towerStats.damageStat.damage * burnDamagePercent);

        enemy.ApplyBurningShot(towerStats, burnDuration, burnInterval);
    }
}
