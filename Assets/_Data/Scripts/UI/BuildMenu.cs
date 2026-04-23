using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuildMenu : MenuBase
{
    public override MenuType menuType => MenuType.BuildMenu;

    [SerializeField] Button buildButton;
    [SerializeField] Button cancelButton;

    protected override void Awake()
    {
        base.Awake();
        //Dùng lambda nên khi xoá event sẽ là lambda khác
        buildButton.onClick.AddListener(() => EventManager.Instance.Notify(GameEvent.OnBuyTower, TowerBuildingSystem.Instance.SelectedTowerDataToBuild));
        cancelButton.onClick.AddListener(() => EventManager.Instance.Notify(GameEvent.OnCloseBuildMenu));
    }
    void OnDestroy()
    {
        // Xóa hết listeners khi đóng menu
        buildButton.onClick.RemoveAllListeners();
        cancelButton.onClick.RemoveAllListeners();
    }

    protected override void LoadComponent()
    {
        if (buildButton == null)
            buildButton = transform.Find("BuildPanel/BuildButton").GetComponent<Button>();

        if (cancelButton == null)
            cancelButton = transform.Find("BuildPanel/CancelButton").GetComponent<Button>();
    }

    protected override void LoadComponentRuntime()
    {

    }
}
