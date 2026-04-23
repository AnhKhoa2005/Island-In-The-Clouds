using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MenuBase
{
    public override MenuType menuType => MenuType.MainMenu;

    [SerializeField] Button playButton;
    [SerializeField] Button settingButton;
    [SerializeField] Button quitButton;

    protected override void LoadComponent()
    {
        if (playButton == null)
            playButton = transform.Find("ButtonPanel/PlayButton").GetComponent<Button>();

        if (settingButton == null)
            settingButton = transform.Find("ButtonPanel/SettingButton").GetComponent<Button>();

        if (quitButton == null)
            quitButton = transform.Find("ButtonPanel/QuitButton").GetComponent<Button>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    protected override void Awake()
    {
        playButton.onClick.AddListener(OnOpenLevelSelectionMenu);
        settingButton.onClick.AddListener(OnOpenSettingMenu);
        quitButton.onClick.AddListener(OnQuitGame);
    }

    protected void OnDestroy()
    {
        playButton.onClick.RemoveAllListeners();
        settingButton.onClick.RemoveAllListeners();
        quitButton.onClick.RemoveAllListeners();
    }

    private void OnOpenLevelSelectionMenu()
    {
        UIManager.Instance.ChangeMenu(MenuType.LevelSelectionMenu);
    }

    private void OnOpenSettingMenu()
    {
        UIManager.Instance.ChangeMenu(MenuType.SettingMenu);
    }

    private void OnQuitGame()
    {
        Application.Quit();
    }
}
