using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DetailMenu : MenuBase
{
    public override MenuType menuType => MenuType.DetailMenu;

    [Header("Tower UI Components")]
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] Image towerImage;

    [Header("Stats UI Components")]
    [SerializeField] TextMeshProUGUI damageText;
    [SerializeField] TextMeshProUGUI fireRateText;
    [SerializeField] TextMeshProUGUI rangeText;
    [SerializeField] TextMeshProUGUI criticalChanceText;
    [SerializeField] TextMeshProUGUI criticalDamageText;
    [SerializeField] TextMeshProUGUI armorPiercingText;

    [Header("Skill UI Components")]
    [SerializeField] TextMeshProUGUI skillNameText;
    [SerializeField] TextMeshProUGUI skillDescriptionText;

    [Header("Buttons")]
    [SerializeField] Button closeButton;

    protected override void Awake()
    {
        base.Awake();
        EventManager.Instance.Subscribe(GameEvent.OnOpenDetailMenu, InitData);
        closeButton.onClick.AddListener(() => UIManager.Instance.ChangeMenu(UIManager.Instance.PreviousMenuType));
    }

    void OnDestroy()
    {
        EventManager.Instance.Unsubscribe(GameEvent.OnOpenDetailMenu, InitData);
        closeButton.onClick.RemoveAllListeners();
    }
    protected override void LoadComponent()
    {
        if (nameText == null)
            nameText = transform.Find("TowerOverviewPanel/NameText").GetComponent<TextMeshProUGUI>();

        if (towerImage == null)
            towerImage = transform.Find("TowerOverviewPanel/Container/TowerImage").GetComponent<Image>();

        if (damageText == null)
            damageText = transform.Find("TowerDetailPanel/StatsPanel/StatsContainer/DamageText").GetComponent<TextMeshProUGUI>();

        if (fireRateText == null)
            fireRateText = transform.Find("TowerDetailPanel/StatsPanel/StatsContainer/FireRateText").GetComponent<TextMeshProUGUI>();

        if (rangeText == null)
            rangeText = transform.Find("TowerDetailPanel/StatsPanel/StatsContainer/RangeText").GetComponent<TextMeshProUGUI>();

        if (criticalChanceText == null)
            criticalChanceText = transform.Find("TowerDetailPanel/StatsPanel/StatsContainer/CriticalChanceText").GetComponent<TextMeshProUGUI>();

        if (criticalDamageText == null)
            criticalDamageText = transform.Find("TowerDetailPanel/StatsPanel/StatsContainer/CriticalDamageText").GetComponent<TextMeshProUGUI>();

        if (armorPiercingText == null)
            armorPiercingText = transform.Find("TowerDetailPanel/StatsPanel/StatsContainer/ArmorPiercingText").GetComponent<TextMeshProUGUI>();

        if (closeButton == null)
            closeButton = transform.Find("CloseButton").GetComponent<Button>();

        if (skillNameText == null)
            skillNameText = transform.Find("TowerDetailPanel/SkillPanel/SkillNameText").GetComponent<TextMeshProUGUI>();

        if (skillDescriptionText == null)
            skillDescriptionText = transform.Find("TowerDetailPanel/SkillPanel/SkillDescriptionText").GetComponent<TextMeshProUGUI>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    private void InitData(object data)
    {
        TowerData towerData = data as TowerData;
        if (towerData == null)
            return;

        nameText.text = towerData.towerName;
        towerImage.sprite = towerData.icon;

        string damageStr = "Sát thương: +" + towerData.towerStats.damageStat.damage.ToString();
        damageText.text = damageStr;


        string fireRateStr = "Tốc độ bắn: +" + towerData.towerStats.fireRateStat.fireRate.ToString();
        fireRateText.text = fireRateStr;

        string rangeStr = "Tầm bắn: +" + towerData.towerStats.rangeStat.range.ToString();
        rangeText.text = rangeStr;

        float criticalPercentage = towerData.towerStats.criticalChanceStat.criticalChance * 100f;
        string criticalChanceStr = "Tỉ lệ chí mạng: " + criticalPercentage.ToString() + "%";
        criticalChanceText.text = criticalChanceStr;

        float criticalDamage = towerData.towerStats.criticalDamageStat.criticalDamage * towerData.towerStats.damageStat.damage;
        string criticalDamageStr = "Sát thương chí mạng: " + criticalDamage.ToString();
        criticalDamageText.text = criticalDamageStr;

        float armorPiercingPercentage = towerData.towerStats.armorPiercingStat.armorPiercing * 100f;
        string armorPiercingStr = "Xuyên giáp: " + armorPiercingPercentage.ToString() + "%";
        armorPiercingText.text = armorPiercingStr;
        string skillNameStr = "Kỹ năng - " + towerData.towerSkill.skillName;
        skillNameText.text = skillNameStr;
        skillDescriptionText.text = towerData.towerSkill.skillDescription;
    }
}
