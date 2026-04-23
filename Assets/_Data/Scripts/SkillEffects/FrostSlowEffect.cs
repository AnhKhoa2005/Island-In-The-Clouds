using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrostSlowEffect : MonoBehaviour, IPoolable
{
    [SerializeField] Transform target;

    public PoolType PoolType => PoolType.FrostSlowEffect;

    public void Init(Transform target)
    {
        this.target = target;
    }

    public void OnReturnToPool()
    {
        target = null;
    }

    public void OnSpawnFromPool()
    {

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
