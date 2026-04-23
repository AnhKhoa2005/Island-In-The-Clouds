using System;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
public class TowerStats
{
    public DamageStat damageStat;
    public FireRateStat fireRateStat;
    public RangeStat rangeStat;
    public CriticalChanceStat criticalChanceStat;
    public CriticalDamageStat criticalDamageStat;
    public ArmorPiercingStat armorPiercingStat;

    public void UpgradeDamage()
    {
        damageStat.damage += damageStat.damagePerLevel;
        damageStat.level++;
    }

    public void UpgradeFireRate()
    {
        fireRateStat.fireRate += fireRateStat.fireRatePerLevel;
        fireRateStat.level++;
    }

    public void UpgradeRange()
    {
        rangeStat.range += rangeStat.rangePerLevel;
        rangeStat.level++;
    }

    public void UpgradeCriticalChance()
    {
        criticalChanceStat.criticalChance += criticalChanceStat.criticalChancePerLevel;
        criticalChanceStat.level++;
    }

    public void UpgradeCriticalDamage()
    {
        criticalDamageStat.criticalDamage += criticalDamageStat.criticalDamagePerLevel;
        criticalDamageStat.level++;
    }

    public void UpgradeArmorPiercing()
    {
        armorPiercingStat.armorPiercing += armorPiercingStat.armorPiercingPerLevel;
        armorPiercingStat.level++;
    }
}

[Serializable]
public class DamageStat
{
    [Range(1, 40)] public int damage = 15;
    [Range(50, 80)] public int priceUpgrade = 50;
    [Range(1, 15)] public int damagePerLevel = 8;
    public int level = 1;
    [Range(5, 7)] public int maxLevel = 7;

    [Title("Calculator")]
    [OnValueChanged("UpdateCalculatedDamage")]
    [Range(1, 7)]
    public int levelInput = 1;

    [ShowInInspector, ReadOnly]
    public int calculateDamageBasedOnLevel { get; private set; }

    private void UpdateCalculatedDamage()
    {
        calculateDamageBasedOnLevel = damage + (int)(damagePerLevel * (levelInput - 1));
    }
}

[Serializable]
public class FireRateStat
{
    [Range(0.4f, 1f)] public float fireRate = 0.4f;
    [Range(70, 120)] public int priceUpgrade = 70;
    [Range(0.15f, 0.3f)] public float fireRatePerLevel = 0.3f;
    public int level = 1;
    [Range(5, 7)] public int maxLevel = 6;

    [Title("Calculator")]
    [OnValueChanged("UpdateCalculatedFireRate")]
    [Range(1, 6)]
    public int levelInput = 1;

    [ShowInInspector, ReadOnly]
    public float calculateFireRateBasedOnLevel { get; private set; }

    private void UpdateCalculatedFireRate()
    {
        calculateFireRateBasedOnLevel = fireRate + fireRatePerLevel * (levelInput - 1);
    }
}

[Serializable]
public class RangeStat
{
    [Range(2f, 5f)] public float range = 4f;
    [Range(40, 60)] public int priceUpgrade = 40;
    [Range(0.1f, 1f)] public float rangePerLevel = 0.3f;
    public int level = 1;
    [Range(4, 5)] public int maxLevel = 5;

    [Title("Calculator")]
    [OnValueChanged("UpdateCalculatedRange")]
    [Range(1, 5)]
    public int levelInput = 1;

    [ShowInInspector, ReadOnly]
    public float calculateRangeBasedOnLevel { get; private set; }

    private void UpdateCalculatedRange()
    {
        calculateRangeBasedOnLevel = range + rangePerLevel * (levelInput - 1);
    }
}

[Serializable]
public class CriticalChanceStat
{
    [Range(0.03f, 0.05f)] public float criticalChance = 0.05f;
    [Range(100, 150)] public int priceUpgrade = 100;
    [Range(0.03f, 0.05f)] public float criticalChancePerLevel = 0.05f;
    public int level = 1;
    [Range(5, 10)] public int maxLevel = 10;

    [Title("Calculator")]
    [OnValueChanged("UpdateCalculatedCriticalChance")]
    [Range(1, 10)]
    public int levelInput = 1;

    [ShowInInspector, ReadOnly]
    public float calculateCriticalChanceBasedOnLevel { get; private set; }

    private void UpdateCalculatedCriticalChance()
    {
        calculateCriticalChanceBasedOnLevel = criticalChance + criticalChancePerLevel * (levelInput - 1);
    }
}

[Serializable]
public class CriticalDamageStat
{
    [Range(1.2f, 1.5f)] public float criticalDamage = 1.5f;
    [Range(120, 180)] public int priceUpgrade = 120;
    [Range(0.2f, 0.3f)] public float criticalDamagePerLevel = 0.3f;
    public int level = 1;
    [Range(4, 6)] public int maxLevel = 6;

    [Title("Calculator")]
    [OnValueChanged("UpdateCalculatedCriticalDamage")]
    [Range(1, 6)]
    public int levelInput = 1;

    [ShowInInspector, ReadOnly]
    public float calculateCriticalDamageBasedOnLevel { get; private set; }

    private void UpdateCalculatedCriticalDamage()
    {
        calculateCriticalDamageBasedOnLevel = criticalDamage + criticalDamagePerLevel * (levelInput - 1);
    }
}

[Serializable]
public class ArmorPiercingStat
{
    [Range(0f, 1f)] public float armorPiercing = 0f;
    [Range(90, 140)] public int priceUpgrade = 90;
    [Range(0.05f, 0.1f)] public float armorPiercingPerLevel = 0.1f;
    public int level = 1;
    [Range(6, 7)] public int maxLevel = 6;

    [Title("Calculator")]
    [OnValueChanged("UpdateCalculatedArmorPiercing")]
    [Range(1, 6)]
    public int levelInput = 1;

    [ShowInInspector, ReadOnly]
    public float calculateArmorPiercingBasedOnLevel { get; private set; }

    private void UpdateCalculatedArmorPiercing()
    {
        calculateArmorPiercingBasedOnLevel = armorPiercing + armorPiercingPerLevel * (levelInput - 1);
    }
}
