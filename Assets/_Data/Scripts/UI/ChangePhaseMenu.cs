using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChangePhaseMenu : MenuBase
{
    public override MenuType menuType => MenuType.ChangePhaseMenu;
    [SerializeField] TextMeshProUGUI phaseText;


    protected override void LoadComponent()
    {
        if (phaseText == null)
            phaseText = transform.Find("PhasePanel/PhaseText").GetComponent<TextMeshProUGUI>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    public override void Open(object data = null)
    {
        base.Open(data);
        SetPhaseText();
    }

    private void SetPhaseText()
    {
        string phaseStr = EnemySpawner.Instance.CurrentPhase.phaseNumber.ToString();
        phaseText.text = $"Chuẩn bị cho đợt tấn công thứ {phaseStr}!!!";
    }
}
