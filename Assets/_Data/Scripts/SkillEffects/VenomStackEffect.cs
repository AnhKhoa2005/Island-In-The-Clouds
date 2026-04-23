using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VenomStackEffect : MonoBehaviour, IPoolable
{
    [SerializeField] Transform target;
    [SerializeField] TowerBase tower;

    public PoolType PoolType => PoolType.VenomStackEffect;

    public void Init(Transform target, TowerBase tower)
    {
        this.target = target;
        this.tower = tower;
    }

    public void OnReturnToPool()
    {
        target = null;
        tower = null;
    }

    public void OnSpawnFromPool()
    {

    }

    private void Update()
    {
        if (target == null || tower == null || tower.CurrentTarget == null)
        {
            ObjectPoolManager.Instance.ReturnToPool(PoolType, gameObject);
            return;
        }

        transform.position = target.position;
    }
}
