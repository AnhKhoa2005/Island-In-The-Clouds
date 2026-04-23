using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using System;

public class HUDMenu : MenuBase
{
    public override MenuType menuType => MenuType.HUDMenu;
    [SerializeField] GameObject towerItemContent;
    [SerializeField] TextMeshProUGUI coinText;
    [SerializeField] DOTweenAnimation coinTextAnimation;
    [SerializeField] Slider phaseBar;
    [SerializeField] TextMeshProUGUI phaseNumberText;
    [SerializeField] Button pauseButton;
    bool isCreatedTowerItems = false;

    public override void Open(object data = null)
    {
        base.Open(data);

        if (!isCreatedTowerItems)
        {
            CreateTowerItems();
            isCreatedTowerItems = true;
        }
        InitData();
    }

    protected override void Awake()
    {
        base.Awake();

        EventManager.Instance.Subscribe(GameEvent.OnUpdateCoin, _ => UpdateCoin());
        EventManager.Instance.Subscribe(GameEvent.OnUpdatePhase, UpdateNewPhase);
        pauseButton.onClick.AddListener(OpenPauseMenu);
    }

    protected virtual void Update()
    {
        UpdatePhaseBar();
    }

    protected void OnDestroy()
    {
        EventManager.Instance.Unsubscribe(GameEvent.OnUpdateCoin, _ => UpdateCoin());
        EventManager.Instance.Unsubscribe(GameEvent.OnUpdatePhase, UpdateNewPhase);
    }

    private void CreateTowerItems()
    {
        if (TowerBuildingSystem.Instance == null)
            return;

        var towerDataList = TowerBuildingSystem.Instance.TowerDataList;
        var towerItemPrefab = TowerBuildingSystem.Instance.TowerItemPrefab;

        RemoveTowerItems();
        foreach (var towerData in towerDataList)
        {
            var towerItemGameobject = Instantiate(towerItemPrefab, towerItemContent.transform);

            var towerItem = towerItemGameobject?.GetComponent<TowerItem>();
            towerItem?.Init(towerData);
        }
    }

    private void RemoveTowerItems()
    {
        // Xóa hết TowerItems khi đóng menu
        foreach (Transform child in towerItemContent.transform)
        {
            Destroy(child.gameObject);
        }
    }

    protected override void LoadComponent()
    {
        if (towerItemContent == null)
            towerItemContent = transform.Find("TowerPanel/Viewport/TowerItemContent").gameObject;

        if (coinText == null)
            coinText = transform.Find("CoinPanel/CoinText").GetComponent<TextMeshProUGUI>();
        if (coinTextAnimation == null)
            coinTextAnimation = transform.Find("CoinPanel/CoinText").GetComponent<DOTweenAnimation>();

        if (phaseBar == null)
            phaseBar = transform.Find("PhasePanel/PhaseBar").GetComponent<Slider>();

        if (phaseNumberText == null)
            phaseNumberText = transform.Find("PhasePanel/PhaseNumberText").GetComponent<TextMeshProUGUI>();

        if (pauseButton == null)
            pauseButton = transform.Find("PauseButton").GetComponent<Button>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    private void InitData()
    {
        if (ShopManager.Instance == null || EnemySpawner.Instance == null)
            return;

        coinText.text = ShopManager.Instance.Coin.ToString();

        phaseBar.maxValue = EnemySpawner.Instance.CurrentPhase.duration;
        phaseBar.value = 0f;
        phaseNumberText.text = "Đợt " + EnemySpawner.Instance.CurrentPhase.phaseNumber.ToString();
    }

    private void OpenPauseMenu()
    {
        UIManager.Instance.ChangeMenu(MenuType.PauseMenu, true);
    }
    private void UpdateCoin()
    {
        coinText.text = ShopManager.Instance.Coin.ToString();
        coinTextAnimation.DORestart();
    }

    private void UpdateNewPhase(object arg = null)
    {
        PhaseInfo phaseInfo = arg as PhaseInfo;
        if (phaseInfo == null)
            return;

        phaseBar.maxValue = phaseInfo.totalTime;
        phaseBar.value = 0f;

        phaseNumberText.text = "Đợt " + phaseInfo.phaseNumber.ToString();
    }

    private void UpdatePhaseBar()
    {
        if (EnemySpawner.Instance == null || !EnemySpawner.Instance.IsStartedPhase)
            return;

        phaseBar.value = EnemySpawner.Instance.PhaseTimer;
    }
}

public class PhaseInfo
{
    public float currentTime;
    public float totalTime;
    public int phaseNumber;
}
