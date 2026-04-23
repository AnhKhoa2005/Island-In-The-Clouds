using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class ResultMenu : MenuBase
{
    public override MenuType menuType => MenuType.ResultMenu;
    [SerializeField] TextMeshProUGUI resultText;
    [SerializeField] Button homeButton;
    [SerializeField] Button nextLevelButton;
    [SerializeField] Button replayButton;

    protected override void LoadComponent()
    {
        if (resultText == null)
            resultText = transform.Find("ResultPanel/ResultText").GetComponent<TextMeshProUGUI>();

        if (homeButton == null)
            homeButton = transform.Find("ButtonPanel/HomeButton").GetComponent<Button>();

        if (nextLevelButton == null)
            nextLevelButton = transform.Find("ButtonPanel/NextLevelButton").GetComponent<Button>();

        if (replayButton == null)
            replayButton = transform.Find("ButtonPanel/ReplayButton").GetComponent<Button>();

    }

    protected override void LoadComponentRuntime()
    {

    }

    public override void Open(object data = null)
    {
        base.Open(data);

        InitData(data);
    }

    private void InitData(object data = null)
    {
        ResultData resultData = data as ResultData;
        if (resultData == null)
            return;

        resultText.text = resultData.isWin ? "CHIẾN THẮNG!" : "THẤT BẠI!";

        nextLevelButton.gameObject.SetActive(resultData.hasNextLevel);
    }

    protected override void Awake()
    {
        homeButton.onClick.AddListener(OnGoToMainMenu);
        nextLevelButton.onClick.AddListener(OnGoToNextLevel);
        replayButton.onClick.AddListener(OnReplay);
    }

    private void OnReplay()
    {
        GameManager.Instance.ReplayLevel();
    }

    private void OnGoToNextLevel()
    {
        GameManager.Instance.NextLevel();
    }

    private void OnGoToMainMenu()
    {
        GameManager.Instance.GoToMainMenu();
    }
}

public class ResultData
{
    public bool isWin;

    public bool hasNextLevel;
}

