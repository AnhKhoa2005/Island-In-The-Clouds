using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FrostSlow", menuName = "ScriptableObjects/Tower Skills/Frost Slow")]
public class FrostSlow : TowerSkill
{
    [Range(0f, 1f)] public float slowPercent;
    public float slowDuration;

    public override void OnHit(TowerBase tower, EnemyBase enemy)
    {
        if (!CanUseSkill())
            return;

        MarkUsed();
        enemy.ApplyFrostSlow(slowPercent, slowDuration);
    }
}
