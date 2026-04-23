using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;
using System;
public class NotifyUI : LoadComponents, IPoolable
{
    [SerializeField] TextMeshProUGUI notifyText;

    public PoolType PoolType => PoolType.NotifyUI;

    public void InitNotify(string message, Color color)
    {
        notifyText.text = message;
        notifyText.color = color;
    }

    public void OnReturnToPool() { }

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
        if (notifyText == null)
            notifyText = transform.Find("NotifyText").GetComponent<TextMeshProUGUI>();
    }

    protected override void LoadComponentRuntime()
    {

    }
}
