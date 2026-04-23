using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System;

public class PopupUI : LoadComponents, IPoolable
{
    [SerializeField] TextMeshProUGUI damageText;

    public PoolType PoolType => PoolType.Popup;

    public void Init(string damageText, Color color, float fontSize = 50f)
    {
        this.damageText.text = damageText;
        this.damageText.color = color;
        this.damageText.fontSize = fontSize;
    }

    public void OnSpawnFromPool()
    {
        Invoke(nameof(DisableNotify), 2f);
    }

    private void DisableNotify()
    {
        if (ObjectPoolManager.Instance != null)
            ObjectPoolManager.Instance.ReturnToPool(PoolType, this.gameObject);
    }
    protected override void LoadComponent()
    {
        if (damageText == null)
            damageText = GetComponentInChildren<TextMeshProUGUI>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    public void OnReturnToPool()
    {

    }
}
