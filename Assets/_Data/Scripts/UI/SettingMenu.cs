using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class SettingMenu : MenuBase
{
    public override MenuType menuType => MenuType.SettingMenu;

    [SerializeField] Button closeButton;
    [SerializeField] Slider musicVolumeSlider;
    [SerializeField] Slider sfxVolumeSlider;

    protected override void LoadComponent()
    {
        if (closeButton == null)
            closeButton = transform.Find("SettingPanel/CloseButton").GetComponent<Button>();

        if (musicVolumeSlider == null)
            musicVolumeSlider = transform.Find("SettingPanel/MusicBGBar/Slider").GetComponent<Slider>();

        if (sfxVolumeSlider == null)
            sfxVolumeSlider = transform.Find("SettingPanel/SFXBar/Slider").GetComponent<Slider>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    protected override void Awake()
    {
        closeButton.onClick.AddListener(CloseMenu);
        musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    public override void Open(object data = null)
    {
        base.Open(data);

        musicVolumeSlider.value = AudioManager.Instance.Music.volume;
        sfxVolumeSlider.value = AudioManager.Instance.SFX.volume;
    }
    private void OnSFXVolumeChanged(float value)
    {
        AudioManager.Instance.SetSFXVolume(value);
    }

    private void OnMusicVolumeChanged(float value)
    {
        AudioManager.Instance.SetMusicVolume(value);
    }

    private void CloseMenu()
    {
        if (UIManager.Instance.PreviousMenuType != MenuType.PauseMenu)
            UIManager.Instance.ChangeMenu(UIManager.Instance.PreviousMenuType);
        else
            UIManager.Instance.ChangeMenu(UIManager.Instance.PreviousMenuType, true);
    }
}
