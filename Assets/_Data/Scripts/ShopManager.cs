using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Sirenix.OdinInspector;

public class ShopManager : SingleTon<ShopManager>
{
    [ReadOnly] int coin;
    public int Coin
    {
        get => coin;
        set
        {
            coin = value;
            EventManager.Instance.Notify(GameEvent.OnUpdateCoin);
        }
    }
    public UniTask Init(int coin)
    {
        this.coin = coin;
        return UniTask.CompletedTask;
    }

    private void Start()
    {
        SubscribeEvents();
    }
    private void SubscribeEvents()
    {
        UnsubscribeEvents();
        EventManager.Instance.Subscribe(GameEvent.OnBuyTower, BuyTower);
        EventManager.Instance.Subscribe(GameEvent.OnSellTower, SellTower);
        EventManager.Instance.Subscribe(GameEvent.OnUpgradeDamage, UpgradeDamage);
        EventManager.Instance.Subscribe(GameEvent.OnUpgradeFireRate, UpgradeFireRate);
        EventManager.Instance.Subscribe(GameEvent.OnUpgradeRange, UpgradeRange);
        EventManager.Instance.Subscribe(GameEvent.OnUpgradeCriticalChance, UpgradeCriticalChance);
        EventManager.Instance.Subscribe(GameEvent.OnUpgradeCriticalDamage, UpgradeCriticalDamage);
        EventManager.Instance.Subscribe(GameEvent.OnUpgradeArmorPiercing, UpgradeArmorPiercing);
    }

    private void UnsubscribeEvents()
    {
        EventManager.Instance.Unsubscribe(GameEvent.OnBuyTower, BuyTower);
        EventManager.Instance.Unsubscribe(GameEvent.OnSellTower, SellTower);
        EventManager.Instance.Unsubscribe(GameEvent.OnUpgradeDamage, UpgradeDamage);
        EventManager.Instance.Unsubscribe(GameEvent.OnUpgradeFireRate, UpgradeFireRate);
        EventManager.Instance.Unsubscribe(GameEvent.OnUpgradeRange, UpgradeRange);
        EventManager.Instance.Unsubscribe(GameEvent.OnUpgradeCriticalChance, UpgradeCriticalChance);
        EventManager.Instance.Unsubscribe(GameEvent.OnUpgradeCriticalDamage, UpgradeCriticalDamage);
        EventManager.Instance.Unsubscribe(GameEvent.OnUpgradeArmorPiercing, UpgradeArmorPiercing);
    }

    private void BuyTower(object obj)
    {
        TowerData towerData = obj as TowerData;
        if (towerData == null)
            return;

        if (Coin < towerData.price)
        {
            UIManager.Instance.ShowNotify("Không đủ xu để xây tháp", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            EventManager.Instance.Notify(GameEvent.OnCloseBuildMenu);
            return;
        }

        Coin -= towerData.price;
        UIManager.Instance.ShowNotify("Xây tháp thành công", Color.green);
        EventManager.Instance.Notify(GameEvent.OnBuildTower);
    }

    private void SellTower(object obj)
    {
        TowerBase towerBase = obj as TowerBase;
        if (towerBase == null)
            return;

        TowerData towerData = towerBase.TowerData;

        int sellPrice = Mathf.FloorToInt(towerData.price * 0.5f);
        Coin += sellPrice;

        UIManager.Instance.ShowNotify($"Bán tháp thành công +{sellPrice} Coin", Color.yellow);

        EventManager.Instance.Notify(GameEvent.OnDestroyTower);
    }

    private void UpgradeDamage(object obj)
    {
        TowerData towerData = obj as TowerData;
        if (towerData == null)
            return;

        if (towerData.towerStats.damageStat.level >= towerData.towerStats.damageStat.maxLevel)
        {
            UIManager.Instance.ShowNotify("Đã đạt cấp tối đa", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        if (Coin < towerData.towerStats.damageStat.priceUpgrade)
        {
            UIManager.Instance.ShowNotify("Không đủ xu để nâng cấp", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        Coin -= towerData.towerStats.damageStat.priceUpgrade;
        towerData.towerStats.UpgradeDamage();
        UIManager.Instance.ShowNotify("Nâng cấp thành công", Color.green);
        AudioManager.Instance.PlaySFX(SoundType.Upgrade);
        EventManager.Instance.Notify(GameEvent.OnUpdateDamageLevel);
    }

    private void UpgradeFireRate(object obj)
    {
        TowerData towerData = obj as TowerData;
        if (towerData == null)
            return;

        if (towerData.towerStats.fireRateStat.level >= towerData.towerStats.fireRateStat.maxLevel)
        {
            UIManager.Instance.ShowNotify("Đã đạt cấp tối đa", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        if (Coin < towerData.towerStats.fireRateStat.priceUpgrade)
        {
            UIManager.Instance.ShowNotify("Không đủ xu để nâng cấp", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        Coin -= towerData.towerStats.fireRateStat.priceUpgrade;
        towerData.towerStats.UpgradeFireRate();
        UIManager.Instance.ShowNotify("Nâng cấp thành công", Color.green);
        AudioManager.Instance.PlaySFX(SoundType.Upgrade);
        EventManager.Instance.Notify(GameEvent.OnUpdateFireRateLevel);
    }

    private void UpgradeRange(object obj)
    {
        TowerData towerData = obj as TowerData;
        if (towerData == null)
            return;

        if (towerData.towerStats.rangeStat.level >= towerData.towerStats.rangeStat.maxLevel)
        {
            UIManager.Instance.ShowNotify("Đã đạt cấp tối đa", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        if (Coin < towerData.towerStats.rangeStat.priceUpgrade)
        {
            UIManager.Instance.ShowNotify("Không đủ xu để nâng cấp", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        Coin -= towerData.towerStats.rangeStat.priceUpgrade;
        towerData.towerStats.UpgradeRange();
        UIManager.Instance.ShowNotify("Nâng cấp thành công", Color.green);
        AudioManager.Instance.PlaySFX(SoundType.Upgrade);
        EventManager.Instance.Notify(GameEvent.OnUpdateRangeLevel);
    }

    private void UpgradeCriticalChance(object obj)
    {
        TowerData towerData = obj as TowerData;
        if (towerData == null)
            return;

        if (towerData.towerStats.criticalChanceStat.level >= towerData.towerStats.criticalChanceStat.maxLevel)
        {
            UIManager.Instance.ShowNotify("Đã đạt cấp tối đa", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        if (Coin < towerData.towerStats.criticalChanceStat.priceUpgrade)
        {
            UIManager.Instance.ShowNotify("Không đủ xu để nâng cấp", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        Coin -= towerData.towerStats.criticalChanceStat.priceUpgrade;
        towerData.towerStats.UpgradeCriticalChance();
        UIManager.Instance.ShowNotify("Nâng cấp thành công", Color.green);
        AudioManager.Instance.PlaySFX(SoundType.Upgrade);
        EventManager.Instance.Notify(GameEvent.OnUpdateCriticalChanceLevel);
    }

    private void UpgradeCriticalDamage(object obj)
    {
        TowerData towerData = obj as TowerData;
        if (towerData == null)
            return;

        if (towerData.towerStats.criticalDamageStat.level >= towerData.towerStats.criticalDamageStat.maxLevel)
        {
            UIManager.Instance.ShowNotify("Đã đạt cấp tối đa", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        if (Coin < towerData.towerStats.criticalDamageStat.priceUpgrade)
        {
            UIManager.Instance.ShowNotify("Không đủ xu để nâng cấp", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        Coin -= towerData.towerStats.criticalDamageStat.priceUpgrade;
        towerData.towerStats.UpgradeCriticalDamage();
        UIManager.Instance.ShowNotify("Nâng cấp thành công", Color.green);
        AudioManager.Instance.PlaySFX(SoundType.Upgrade);
        EventManager.Instance.Notify(GameEvent.OnUpdateCriticalDamageLevel);
    }

    private void UpgradeArmorPiercing(object obj)
    {
        TowerData towerData = obj as TowerData;
        if (towerData == null)
            return;

        if (towerData.towerStats.armorPiercingStat.level >= towerData.towerStats.armorPiercingStat.maxLevel)
        {
            UIManager.Instance.ShowNotify("Đã đạt cấp tối đa", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        if (Coin < towerData.towerStats.armorPiercingStat.priceUpgrade)
        {
            UIManager.Instance.ShowNotify("Không đủ xu để nâng cấp", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            return;
        }

        Coin -= towerData.towerStats.armorPiercingStat.priceUpgrade;
        towerData.towerStats.UpgradeArmorPiercing();
        UIManager.Instance.ShowNotify("Nâng cấp thành công", Color.green);
        AudioManager.Instance.PlaySFX(SoundType.Upgrade);
        EventManager.Instance.Notify(GameEvent.OnUpdateArmorPiercingLevel);
    }
}
