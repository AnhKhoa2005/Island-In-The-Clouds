using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MenuBase
{
    public override MenuType menuType => MenuType.PauseMenu;

    [SerializeField] Button resumeButton;
    [SerializeField] Button homeButton;
    [SerializeField] Button settingButton;

    protected override void LoadComponent()
    {
        if (resumeButton == null)
            resumeButton = transform.Find("PausePanel/ResumeButton").GetComponent<Button>();

        if (homeButton == null)
            homeButton = transform.Find("PausePanel/HomeButton").GetComponent<Button>();

        if (settingButton == null)
            settingButton = transform.Find("PausePanel/SettingButton").GetComponent<Button>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    protected override void Awake()
    {
        resumeButton.onClick.AddListener(OnResume);
        homeButton.onClick.AddListener(OnGoToMainMenu);
        settingButton.onClick.AddListener(OnOpenSettingMenu);
    }

    private void OnOpenSettingMenu()
    {
        UIManager.Instance.ChangeMenu(MenuType.SettingMenu, true);
    }

    private void OnGoToMainMenu()
    {
        GameManager.Instance.GoToMainMenu();
    }

    private void OnResume()
    {
        UIManager.Instance.ChangeMenu(MenuType.HUDMenu);
    }
}
