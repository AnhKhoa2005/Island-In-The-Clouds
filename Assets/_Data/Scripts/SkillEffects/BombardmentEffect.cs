using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System;

public class BombardmentEffect : LoadComponents, IPoolable
{
    public PoolType PoolType => PoolType.BombardmentEffect;
    [SerializeField] FinalDamageInfo finalDamageInfo;
    [SerializeField] float disableColliderDelay = 0.8f;
    [SerializeField] float totalDuration = 2f;
    [SerializeField] Collider effectCollider;

    float returnToPoolDelay;

    public void Init(FinalDamageInfo finalDamageInfo)
    {
        this.finalDamageInfo = finalDamageInfo;
    }

    public void OnReturnToPool()
    {

    }

    public void OnSpawnFromPool()
    {
        effectCollider.enabled = true;
        DisableEffect();
    }

    private async void DisableEffect()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(disableColliderDelay));
        effectCollider.enabled = false;
        await UniTask.Delay(TimeSpan.FromSeconds(totalDuration - disableColliderDelay));
        ObjectPoolManager.Instance.ReturnToPool(PoolType, this.gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Hit(other);
        }
    }

    private void Hit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyBase enemyBase = other.GetComponent<EnemyBase>();
            if (enemyBase != null)
            {
                enemyBase.TakeDamage(finalDamageInfo);
            }
        }
    }

    protected override void LoadComponent()
    {
        if (effectCollider == null)
            effectCollider = GetComponent<Collider>();
    }

    protected override void LoadComponentRuntime()
    {

    }
}
