using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TowerItem : LoadComponents
{
    [SerializeField] TowerData towerData;
    [SerializeField] Image icon;
    [SerializeField] TextMeshProUGUI priceText;
    [SerializeField] Button buildButton;
    [SerializeField] Button detailButton;

    public PoolType PoolType => PoolType.TowerItem;

    public void Init(TowerData towerData)
    {
        this.towerData = towerData;
        icon.sprite = towerData.icon;
        priceText.text = towerData.price.ToString();

        buildButton?.onClick.AddListener(() => EnableBuildMode());
        detailButton?.onClick.AddListener(() => OpenDetailMenu(towerData));
    }

    void OnDestroy()
    {
        buildButton?.onClick.RemoveAllListeners();
        detailButton?.onClick.RemoveAllListeners();
    }

    protected override void LoadComponent()
    {
        if (icon == null)
            icon = transform.Find("Icon").GetComponent<Image>();

        if (buildButton == null)
            buildButton = transform.Find("BuildButton").GetComponent<Button>();

        if (priceText == null && buildButton != null)
            priceText = transform.Find("BuildButton/PriceText").GetComponent<TextMeshProUGUI>();

        if (detailButton == null)
            detailButton = transform.Find("DetailButton").GetComponent<Button>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    private void OpenDetailMenu(TowerData towerData)
    {
        UIManager.Instance.ChangeMenu(MenuType.DetailMenu);
        EventManager.Instance.Notify(GameEvent.OnOpenDetailMenu, towerData);
    }

    private void EnableBuildMode()
    {
        TowerBuildingSystem.Instance.EnableBuildMode(towerData);
    }
}
