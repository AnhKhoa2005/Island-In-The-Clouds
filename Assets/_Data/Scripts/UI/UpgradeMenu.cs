using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class UpgradeMenu : MenuBase
{
    public override MenuType menuType => MenuType.UpgradeMenu;
    [SerializeField] TowerData towerData;
    [SerializeField] Button closeButton;
    [SerializeField] TextMeshProUGUI coinText;
    [SerializeField] DOTweenAnimation coinTextAnimation;

    [Header("Tower UI Components")]
    [SerializeField] TextMeshProUGUI towerNameText;
    [SerializeField] Image towerIconImage;

    [Header("Upgrade Components==========")]
    [Header("Damage Upgrade==========")]
    [SerializeField] Slider damageLevelBar;
    [SerializeField] TextMeshProUGUI damageLevelText;
    [SerializeField] TextMeshProUGUI damagePriceText;
    [SerializeField] Button damageUpgradeButton;

    [Header("Fire Rate Upgrade==========")]
    [SerializeField] Slider fireRateLevelBar;
    [SerializeField] TextMeshProUGUI fireRateLevelText;
    [SerializeField] TextMeshProUGUI fireRatePriceText;
    [SerializeField] Button fireRateUpgradeButton;

    [Header("Range Upgrade==========")]
    [SerializeField] Slider rangeLevelBar;
    [SerializeField] TextMeshProUGUI rangeLevelText;
    [SerializeField] TextMeshProUGUI rangePriceText;
    [SerializeField] Button rangeUpgradeButton;

    [Header("Critical Chance Upgrade==========")]
    [SerializeField] Slider criticalChanceLevelBar;
    [SerializeField] TextMeshProUGUI criticalChanceLevelText;
    [SerializeField] TextMeshProUGUI criticalChancePriceText;
    [SerializeField] Button criticalChanceUpgradeButton;

    [Header("Critical Damage Upgrade==========")]
    [SerializeField] Slider criticalDamageLevelBar;
    [SerializeField] TextMeshProUGUI criticalDamageLevelText;
    [SerializeField] TextMeshProUGUI criticalDamagePriceText;
    [SerializeField] Button criticalDamageUpgradeButton;

    [Header("Armor Piercing Upgrade==========")]
    [SerializeField] Slider armorPiercingLevelBar;
    [SerializeField] TextMeshProUGUI armorPiercingLevelText;
    [SerializeField] TextMeshProUGUI armorPiercingPriceText;
    [SerializeField] Button armorPiercingUpgradeButton;

    protected override void Awake()
    {
        base.Awake();
        closeButton.onClick.AddListener(CloseMenu);
        EventManager.Instance.Subscribe(GameEvent.OnOpenUpgradeMenu, InitData);
        EventManager.Instance.Subscribe(GameEvent.OnUpdateCoin, _ => UpdateCoin());
        //Upgrade Listeners
        damageUpgradeButton.onClick.AddListener(OnUpgradeDamage);
        fireRateUpgradeButton.onClick.AddListener(OnUpgradeFireRate);
        rangeUpgradeButton.onClick.AddListener(OnUpgradeRange);
        criticalChanceUpgradeButton.onClick.AddListener(OnUpgradeCriticalChance);
        criticalDamageUpgradeButton.onClick.AddListener(OnUpgradeCriticalDamage);
        armorPiercingUpgradeButton.onClick.AddListener(OnUpgradeArmorPiercing);

        //Update Level Listeners
        EventManager.Instance.Subscribe(GameEvent.OnUpdateDamageLevel, _ => UpdateDamageLevel());
        EventManager.Instance.Subscribe(GameEvent.OnUpdateFireRateLevel, _ => UpdateFireRateLevel());
        EventManager.Instance.Subscribe(GameEvent.OnUpdateRangeLevel, _ => UpdateRangeLevel());
        EventManager.Instance.Subscribe(GameEvent.OnUpdateCriticalChanceLevel, _ => UpdateCriticalChanceLevel());
        EventManager.Instance.Subscribe(GameEvent.OnUpdateCriticalDamageLevel, _ => UpdateCriticalDamageLevel());
        EventManager.Instance.Subscribe(GameEvent.OnUpdateArmorPiercingLevel, _ => UpdateArmorPiercingLevel());
    }

    void OnDestroy()
    {
        closeButton.onClick.RemoveAllListeners();
        EventManager.Instance.Unsubscribe(GameEvent.OnOpenUpgradeMenu, InitData);
        EventManager.Instance.Unsubscribe(GameEvent.OnUpdateCoin, _ => UpdateCoin());

        //Upgrade Listeners
        damageUpgradeButton.onClick.RemoveAllListeners();
        fireRateUpgradeButton.onClick.RemoveAllListeners();
        rangeUpgradeButton.onClick.RemoveAllListeners();
        criticalChanceUpgradeButton.onClick.RemoveAllListeners();
        criticalDamageUpgradeButton.onClick.RemoveAllListeners();
        armorPiercingUpgradeButton.onClick.RemoveAllListeners();

        //Update Level Listeners
        EventManager.Instance.Unsubscribe(GameEvent.OnUpdateFireRateLevel, _ => UpdateFireRateLevel());
        EventManager.Instance.Unsubscribe(GameEvent.OnUpdateRangeLevel, _ => UpdateRangeLevel());
        EventManager.Instance.Unsubscribe(GameEvent.OnUpdateCriticalChanceLevel, _ => UpdateCriticalChanceLevel());
        EventManager.Instance.Unsubscribe(GameEvent.OnUpdateCriticalDamageLevel, _ => UpdateCriticalDamageLevel());
        EventManager.Instance.Unsubscribe(GameEvent.OnUpdateArmorPiercingLevel, _ => UpdateArmorPiercingLevel());
    }

    protected override void LoadComponent()
    {
        if (closeButton == null)
            closeButton = transform.Find("CloseButton").GetComponent<Button>();

        if (coinText == null)
            coinText = transform.Find("CoinPanel/CoinText").GetComponent<TextMeshProUGUI>();

        if (coinTextAnimation == null)
            coinTextAnimation = transform.Find("CoinPanel/CoinText").GetComponent<DOTweenAnimation>();

        //Tower UI Components
        if (towerNameText == null)
            towerNameText = transform.Find("TowerOverviewPanel/TowerNameText").GetComponent<TextMeshProUGUI>();

        if (towerIconImage == null)
            towerIconImage = transform.Find("TowerOverviewPanel/TowerIconPanel/TowerIconImage").GetComponent<Image>();

        //Damage Upgrade Components
        if (damageLevelBar == null)
            damageLevelBar = transform.Find("UpgradePanel/Container/Viewport/Content/DamageUpgradeItem/Level/LevelBar").GetComponent<Slider>();

        if (damageLevelText == null)
            damageLevelText = transform.Find("UpgradePanel/Container/Viewport/Content/DamageUpgradeItem/Level/LevelText").GetComponent<TextMeshProUGUI>();

        if (damagePriceText == null)
            damagePriceText = transform.Find("UpgradePanel/Container/Viewport/Content/DamageUpgradeItem/Price/PriceText").GetComponent<TextMeshProUGUI>();

        if (damageUpgradeButton == null)
            damageUpgradeButton = transform.Find("UpgradePanel/Container/Viewport/Content/DamageUpgradeItem/UpgradeButton").GetComponent<Button>();

        //Fire Rate Upgrade Components
        if (fireRateLevelBar == null)
            fireRateLevelBar = transform.Find("UpgradePanel/Container/Viewport/Content/FireRateUpgradeItem/Level/LevelBar").GetComponent<Slider>();

        if (fireRateLevelText == null)
            fireRateLevelText = transform.Find("UpgradePanel/Container/Viewport/Content/FireRateUpgradeItem/Level/LevelText").GetComponent<TextMeshProUGUI>();

        if (fireRatePriceText == null)
            fireRatePriceText = transform.Find("UpgradePanel/Container/Viewport/Content/FireRateUpgradeItem/Price/PriceText").GetComponent<TextMeshProUGUI>();

        if (fireRateUpgradeButton == null)
            fireRateUpgradeButton = transform.Find("UpgradePanel/Container/Viewport/Content/FireRateUpgradeItem/UpgradeButton").GetComponent<Button>();

        //Range Upgrade Components
        if (rangeLevelBar == null)
            rangeLevelBar = transform.Find("UpgradePanel/Container/Viewport/Content/RangeUpgradeItem/Level/LevelBar").GetComponent<Slider>();

        if (rangeLevelText == null)
            rangeLevelText = transform.Find("UpgradePanel/Container/Viewport/Content/RangeUpgradeItem/Level/LevelText").GetComponent<TextMeshProUGUI>();

        if (rangePriceText == null)
            rangePriceText = transform.Find("UpgradePanel/Container/Viewport/Content/RangeUpgradeItem/Price/PriceText").GetComponent<TextMeshProUGUI>();

        if (rangeUpgradeButton == null)
            rangeUpgradeButton = transform.Find("UpgradePanel/Container/Viewport/Content/RangeUpgradeItem/UpgradeButton").GetComponent<Button>();

        //Critical Chance Upgrade Components
        if (criticalChanceLevelBar == null)
            criticalChanceLevelBar = transform.Find("UpgradePanel/Container/Viewport/Content/CriticalChanceUpgradeItem/Level/LevelBar").GetComponent<Slider>();

        if (criticalChanceLevelText == null)
            criticalChanceLevelText = transform.Find("UpgradePanel/Container/Viewport/Content/CriticalChanceUpgradeItem/Level/LevelText").GetComponent<TextMeshProUGUI>();

        if (criticalChancePriceText == null)
            criticalChancePriceText = transform.Find("UpgradePanel/Container/Viewport/Content/CriticalChanceUpgradeItem/Price/PriceText").GetComponent<TextMeshProUGUI>();

        if (criticalChanceUpgradeButton == null)
            criticalChanceUpgradeButton = transform.Find("UpgradePanel/Container/Viewport/Content/CriticalChanceUpgradeItem/UpgradeButton").GetComponent<Button>();

        //Critical Damage Upgrade Components
        if (criticalDamageLevelBar == null)
            criticalDamageLevelBar = transform.Find("UpgradePanel/Container/Viewport/Content/CriticalDamageUpgradeItem/Level/LevelBar").GetComponent<Slider>();

        if (criticalDamageLevelText == null)
            criticalDamageLevelText = transform.Find("UpgradePanel/Container/Viewport/Content/CriticalDamageUpgradeItem/Level/LevelText").GetComponent<TextMeshProUGUI>();

        if (criticalDamagePriceText == null)
            criticalDamagePriceText = transform.Find("UpgradePanel/Container/Viewport/Content/CriticalDamageUpgradeItem/Price/PriceText").GetComponent<TextMeshProUGUI>();

        if (criticalDamageUpgradeButton == null)
            criticalDamageUpgradeButton = transform.Find("UpgradePanel/Container/Viewport/Content/CriticalDamageUpgradeItem/UpgradeButton").GetComponent<Button>();

        //Armor Piercing Upgrade Components
        if (armorPiercingLevelBar == null)
            armorPiercingLevelBar = transform.Find("UpgradePanel/Container/Viewport/Content/ArmorPiercingUpgradeItem/Level/LevelBar").GetComponent<Slider>();

        if (armorPiercingLevelText == null)
            armorPiercingLevelText = transform.Find("UpgradePanel/Container/Viewport/Content/ArmorPiercingUpgradeItem/Level/LevelText").GetComponent<TextMeshProUGUI>();

        if (armorPiercingPriceText == null)
            armorPiercingPriceText = transform.Find("UpgradePanel/Container/Viewport/Content/ArmorPiercingUpgradeItem/Price/PriceText").GetComponent<TextMeshProUGUI>();

        if (armorPiercingUpgradeButton == null)
            armorPiercingUpgradeButton = transform.Find("UpgradePanel/Container/Viewport/Content/ArmorPiercingUpgradeItem/UpgradeButton").GetComponent<Button>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    private void InitData(object data)
    {
        TowerData towerData = data as TowerData;
        if (towerData == null)
            return;

        SetDataTower(towerData);

        coinText.text = ShopManager.Instance.Coin.ToString();
        //Tower Overview
        towerNameText.text = towerData.towerName;
        towerIconImage.sprite = towerData.icon;

        //Damage Upgrade
        damageLevelBar.maxValue = towerData.towerStats.damageStat.maxLevel;
        damageLevelBar.value = towerData.towerStats.damageStat.level;
        damageLevelText.text = "Cấp " + towerData.towerStats.damageStat.level.ToString() + "/" + towerData.towerStats.damageStat.maxLevel.ToString();
        damagePriceText.text = towerData.towerStats.damageStat.priceUpgrade.ToString();

        //Fire Rate Upgrade
        fireRateLevelBar.maxValue = towerData.towerStats.fireRateStat.maxLevel;
        fireRateLevelBar.value = towerData.towerStats.fireRateStat.level;
        fireRateLevelText.text = "Cấp " + towerData.towerStats.fireRateStat.level.ToString() + "/" + towerData.towerStats.fireRateStat.maxLevel.ToString();
        fireRatePriceText.text = towerData.towerStats.fireRateStat.priceUpgrade.ToString();

        //Range Upgrade
        rangeLevelBar.maxValue = towerData.towerStats.rangeStat.maxLevel;
        rangeLevelBar.value = towerData.towerStats.rangeStat.level;
        rangeLevelText.text = "Cấp " + towerData.towerStats.rangeStat.level.ToString() + "/" + towerData.towerStats.rangeStat.maxLevel.ToString();
        rangePriceText.text = towerData.towerStats.rangeStat.priceUpgrade.ToString();

        //Critical Chance Upgrade
        criticalChanceLevelBar.maxValue = towerData.towerStats.criticalChanceStat.maxLevel;
        criticalChanceLevelBar.value = towerData.towerStats.criticalChanceStat.level;
        criticalChanceLevelText.text = "Cấp " + towerData.towerStats.criticalChanceStat.level.ToString() + "/" + towerData.towerStats.criticalChanceStat.maxLevel.ToString();
        criticalChancePriceText.text = towerData.towerStats.criticalChanceStat.priceUpgrade.ToString();

        //Critical Damage Upgrade
        criticalDamageLevelBar.maxValue = towerData.towerStats.criticalDamageStat.maxLevel;
        criticalDamageLevelBar.value = towerData.towerStats.criticalDamageStat.level;
        criticalDamageLevelText.text = "Cấp " + towerData.towerStats.criticalDamageStat.level.ToString() + "/" + towerData.towerStats.criticalDamageStat.maxLevel.ToString();
        criticalDamagePriceText.text = towerData.towerStats.criticalDamageStat.priceUpgrade.ToString();

        //Armor Piercing Upgrade
        armorPiercingLevelBar.maxValue = towerData.towerStats.armorPiercingStat.maxLevel;
        armorPiercingLevelBar.value = towerData.towerStats.armorPiercingStat.level;
        armorPiercingLevelText.text = "Cấp " + towerData.towerStats.armorPiercingStat.level.ToString() + "/" + towerData.towerStats.armorPiercingStat.maxLevel.ToString();
        armorPiercingPriceText.text = towerData.towerStats.armorPiercingStat.priceUpgrade.ToString();
    }

    private void SetDataTower(TowerData towerData)
    {
        this.towerData = towerData;
    }
    private void UpdateCoin()
    {
        coinText.text = ShopManager.Instance.Coin.ToString();
        coinTextAnimation.DORestart();
    }

    private void CloseMenu()
    {
        UIManager.Instance.ChangeMenu(MenuType.HUDMenu);
        EventManager.Instance.Notify(GameEvent.OnCloseUpgradeMenu);
    }

    #region Upgrade Methods
    private void OnUpgradeDamage()
    {
        EventManager.Instance.Notify(GameEvent.OnUpgradeDamage, towerData);
    }

    private void OnUpgradeFireRate()
    {
        EventManager.Instance.Notify(GameEvent.OnUpgradeFireRate, towerData);
    }

    private void OnUpgradeRange()
    {
        EventManager.Instance.Notify(GameEvent.OnUpgradeRange, towerData);
    }

    private void OnUpgradeCriticalChance()
    {
        EventManager.Instance.Notify(GameEvent.OnUpgradeCriticalChance, towerData);
    }

    private void OnUpgradeCriticalDamage()
    {
        EventManager.Instance.Notify(GameEvent.OnUpgradeCriticalDamage, towerData);
    }

    private void OnUpgradeArmorPiercing()
    {
        EventManager.Instance.Notify(GameEvent.OnUpgradeArmorPiercing, towerData);
    }

    #endregion

    #region Update Level

    private void UpdateDamageLevel()
    {
        damageLevelBar.value = towerData.towerStats.damageStat.level;
        damageLevelText.text = "Cấp " + towerData.towerStats.damageStat.level.ToString() + "/" + towerData.towerStats.damageStat.maxLevel.ToString();
    }

    private void UpdateFireRateLevel()
    {
        fireRateLevelBar.value = towerData.towerStats.fireRateStat.level;
        fireRateLevelText.text = "Cấp " + towerData.towerStats.fireRateStat.level.ToString() + "/" + towerData.towerStats.fireRateStat.maxLevel.ToString();
    }

    private void UpdateRangeLevel()
    {
        rangeLevelBar.value = towerData.towerStats.rangeStat.level;
        rangeLevelText.text = "Cấp " + towerData.towerStats.rangeStat.level.ToString() + "/" + towerData.towerStats.rangeStat.maxLevel.ToString();
    }

    private void UpdateCriticalChanceLevel()
    {
        criticalChanceLevelBar.value = towerData.towerStats.criticalChanceStat.level;
        criticalChanceLevelText.text = "Cấp " + towerData.towerStats.criticalChanceStat.level.ToString() + "/" + towerData.towerStats.criticalChanceStat.maxLevel.ToString();
    }

    private void UpdateCriticalDamageLevel()
    {
        criticalDamageLevelBar.value = towerData.towerStats.criticalDamageStat.level;
        criticalDamageLevelText.text = "Cấp " + towerData.towerStats.criticalDamageStat.level.ToString() + "/" + towerData.towerStats.criticalDamageStat.maxLevel.ToString();
    }

    private void UpdateArmorPiercingLevel()
    {
        armorPiercingLevelBar.value = towerData.towerStats.armorPiercingStat.level;
        armorPiercingLevelText.text = "Cấp " + towerData.towerStats.armorPiercingStat.level.ToString() + "/" + towerData.towerStats.armorPiercingStat.maxLevel.ToString();
    }
    #endregion
}
