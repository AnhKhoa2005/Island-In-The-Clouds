using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "New Tower Skill", menuName = "ScriptableObjects/Tower Skill")]
public class TowerSkill : ScriptableObject
{
    public string skillName;
    //=====================================
    [TextArea(2, 5)]
    public string skillDescription;
    //=====================================
    public bool hasCooldown;

    [ShowIf("hasCooldown")]
    public float cooldown;
    protected float lastUseTime = -999;

    protected bool CanUseSkill()
    {
        return Time.time >= lastUseTime + cooldown;
    }

    protected void MarkUsed()
    {
        lastUseTime = Time.time;
    }

    public virtual FinalDamageInfo ModifyDamage(TowerBase tower, EnemyBase enemy, FinalDamageInfo finalDamageInfo)
    {
        // Implement damage modification logic based on the skill
        return finalDamageInfo;
    }
    public virtual void OnFire(TowerBase tower, EnemyBase enemy)
    {
        // Implement skill effect when the tower fires
    }
    public virtual void OnHit(TowerBase tower, EnemyBase enemy)
    {
        // Implement skill effect when hit an enemy
        if (!CanUseSkill())
            return;

        MarkUsed();
    }

    public virtual void OnKill(TowerBase tower, EnemyBase enemy)
    {
        // Implement skill effect when kill an enemy
    }
}
