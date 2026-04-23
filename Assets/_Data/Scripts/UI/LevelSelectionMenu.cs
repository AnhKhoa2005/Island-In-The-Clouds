using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectionMenu : MenuBase
{
    public override MenuType menuType => MenuType.LevelSelectionMenu;
    [SerializeField] Button closeButton;

    protected override void LoadComponent()
    {
        if (closeButton == null)
            closeButton = transform.Find("CloseButton").GetComponent<Button>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    protected override void Awake()
    {
        closeButton.onClick.AddListener(OnCloseMenu);
    }

    private void OnCloseMenu()
    {
        UIManager.Instance.ChangeMenu(UIManager.Instance.PreviousMenuType);
    }
}

