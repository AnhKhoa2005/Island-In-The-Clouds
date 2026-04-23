using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculateDamage
{
    public int Calculate(Stats stats, EnemyBase enemyBase, out DamageType damageType)
    {
        damageType = DamageType.Normal;
        int damage = stats.damage;

        //Xuyên giáp
        int armor = enemyBase.EnemyData.enemyStats.armor;
        float armorPiercing = stats.armorPiercing;

        int effectiveArmor = Mathf.RoundToInt(armor * (1f - armorPiercing));

        //Tính sát thương sau khi giảm giáp
        damage = Mathf.Max(1, Mathf.RoundToInt(damage * (100f / (100f + effectiveArmor))));

        //Chí mạng
        float criticalChance = stats.criticalChance;
        float criticalDamage = stats.criticalDamage;
        if (Random.value <= criticalChance)
        {
            damage = Mathf.RoundToInt(damage * criticalDamage);
            damageType = DamageType.Critical;
        }

        return damage;
    }
}

public class Stats
{
    public int damage;
    public float armorPiercing;
    public float criticalChance;
    public float criticalDamage;
}
