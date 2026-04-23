using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System;

public class FirstStrikeEffect : MonoBehaviour, IPoolable
{
    public PoolType PoolType => PoolType.FirstStrikeEffect;

    [SerializeField] float duration = 1f;
    [SerializeField] Transform target;

    public void Init(Transform target)
    {
        this.target = target;
    }

    public void OnReturnToPool()
    {

    }

    public void OnSpawnFromPool()
    {
        DisableEffect();
    }

    private async void DisableEffect()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(duration));
        ObjectPoolManager.Instance.ReturnToPool(PoolType, this.gameObject);
    }

    private void Update()
    {
        if (target == null)
        {
            ObjectPoolManager.Instance.ReturnToPool(PoolType, gameObject);
            return;
        }

        transform.position = target.position;
    }
}