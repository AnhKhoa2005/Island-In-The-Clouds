using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using Sirenix.OdinInspector;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

public class UIManager : SingleTon<UIManager>
{
    [SerializeField] GameObject canvas;
    [ShowInInspector] public MenuType CurrentMenuType { get; private set; }
    [ShowInInspector] public MenuType PreviousMenuType { get; private set; }
    [ShowInInspector] Dictionary<MenuType, MenuBase> menus = new Dictionary<MenuType, MenuBase>();

    public MenuBase CurrentMenu { get; private set; }


    public UniTask Init()
    {
        LoadMenus();
        return UniTask.CompletedTask;
    }
    private void LoadMenus()
    {
        if (canvas == null)
            canvas = GameObject.Find("Canvas");

        if (canvas == null)
            return;

        List<MenuBase> menuList = new List<MenuBase>(canvas.GetComponentsInChildren<MenuBase>(true));

        if (menuList == null || menuList.Count == 0)
            return;

        foreach (MenuBase menu in menuList)
        {
            menus.Add(menu.menuType, menu);
        }

        CloseAllMenus();

        CurrentMenu = menus[MenuType.LoadingMenu];
    }


    //Chuyển đổi menu
    public void ChangeMenu(MenuType menuType, bool hasTimeScale = false, object data = null)
    {
        if (!menus.ContainsKey(menuType)) return;

        PreviousMenuType = CurrentMenu.menuType;

        CurrentMenu?.Close();
        CurrentMenu = menus[menuType];
        CurrentMenu.Open(data);

        CurrentMenuType = CurrentMenu.menuType;
        Time.timeScale = hasTimeScale ? 0 : 1;
    }

    //Đóng tất cả menu
    public void CloseAllMenus()
    {
        foreach (var menu in menus)
        {
            menu.Value.Close();
        }
    }

    public void ShowNotify(string message, Color color)
    {
        ObjectPoolManager.Instance.SpawnFromPool(PoolType.NotifyUI, Vector3.zero, Quaternion.identity)
            .GetComponent<NotifyUI>()
            .InitNotify(message, color);
    }

    public void ShowPopup(string message, Color color, float fontSize, Vector3 position)
    {
        Vector3 randomOffset = UnityEngine.Random.insideUnitCircle * 1f;
        ObjectPoolManager.Instance.SpawnFromPool(PoolType.Popup, position + randomOffset, Quaternion.identity)
            .GetComponent<PopupUI>()
            .Init(message, color, fontSize);
    }

    public void ShowCoinPopup(int amount, Vector3 position)
    {
        string coinText = "+" + amount.ToString() + " Xu";
        ShowPopup(coinText, Color.yellow, 70, position);
        AudioManager.Instance.PlaySFX(SoundType.Coin);
    }
}
