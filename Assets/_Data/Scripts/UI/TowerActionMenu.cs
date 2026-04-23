using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TowerActionMenu : MenuBase
{
    public override MenuType menuType => MenuType.TowerActionMenu;
    [SerializeField] Button upgradeButton;
    [SerializeField] Button currentStatsButton;
    [SerializeField] Button sellButton;
    [SerializeField] Button closeButton;

    protected override void Awake()
    {
        sellButton.onClick.AddListener(SellTower);
        closeButton.onClick.AddListener(CloseMenu);
        currentStatsButton.onClick.AddListener(() => OpenDetailMenu(TowerBuildingSystem.Instance.SelectedTowerBase.TowerData));
        upgradeButton.onClick.AddListener(() => OpenUpgradeMenu(TowerBuildingSystem.Instance.SelectedTowerBase.TowerData));
    }
    void OnDestroy()
    {
        sellButton.onClick.RemoveAllListeners();
        closeButton.onClick.RemoveAllListeners();
        currentStatsButton.onClick.RemoveAllListeners();
        upgradeButton.onClick.RemoveAllListeners();
    }
    protected override void LoadComponent()
    {
        if (upgradeButton == null)
            upgradeButton = transform.Find("TowerActionPanel/UpgradeButton").GetComponent<Button>();

        if (currentStatsButton == null)
            currentStatsButton = transform.Find("TowerActionPanel/CurrentStatsButton").GetComponent<Button>();

        if (sellButton == null)
            sellButton = transform.Find("TowerActionPanel/SellButton").GetComponent<Button>();

        if (closeButton == null)
            closeButton = transform.Find("TowerActionPanel/CloseButton").GetComponent<Button>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    private void OpenDetailMenu(TowerData towerData)
    {
        UIManager.Instance.ChangeMenu(MenuType.DetailMenu);
        EventManager.Instance.Notify(GameEvent.OnOpenDetailMenu, towerData);
    }

    private void OpenUpgradeMenu(TowerData towerData)
    {
        UIManager.Instance.ChangeMenu(MenuType.UpgradeMenu);
        EventManager.Instance.Notify(GameEvent.OnOpenUpgradeMenu, towerData);
    }

    private void SellTower()
    {
        EventManager.Instance.Notify(GameEvent.OnSellTower, TowerBuildingSystem.Instance.SelectedTowerBase);
        UIManager.Instance.ChangeMenu(MenuType.HUDMenu);
    }

    private void CloseMenu()
    {
        UIManager.Instance.ChangeMenu(MenuType.HUDMenu);
        EventManager.Instance.Notify(GameEvent.OnCloseTowerActionMenu);
    }
}
