using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Linq;
using System;
using DG.Tweening;

public class TowerBase : LoadComponents, IPoolable
{
    public virtual PoolType PoolType => PoolType.None;
    [SerializeField][ReadOnly] protected string udid;
    public string UDID => udid;
    [SerializeField] TowerData towerData;
    public TowerData TowerData => towerData;
    [SerializeField] TowerSkill runtimeSkill;
    public TowerSkill RuntimeSkill => runtimeSkill;

    [Header("Target Setting")]
    [SerializeField] protected Transform currentTarget;
    public Transform CurrentTarget => currentTarget;
    [SerializeField] protected EnemyBase currentEnemyBase;
    public EnemyBase CurrentEnemyBase => currentEnemyBase;
    [SerializeField] List<Transform> targetList = new List<Transform>();

    [Header("Tower Setting")]
    [SerializeField] protected GameObject firePoint;
    [SerializeField] protected GameObject headTower;
    [SerializeField] protected DOTweenAnimation fireAnimation;
    [SerializeField] protected float rotateSpeed = 20;
    [SerializeField] protected float warmupTime = 0.5f;
    [SerializeField] protected float prepareFireTime = 0.5f;

    protected IEnumerator fireCoroutine;
    protected IEnumerator prepareFireCoroutine;
    protected bool isWarmingUp = false;
    public Action OnStopFire { get; set; }
    public virtual void Init(TowerData towerData, string UDID)
    {
        this.towerData = Instantiate(towerData);
        this.runtimeSkill = Instantiate(this.towerData.towerSkill);
        this.udid = UDID;

        Invoke(nameof(Warmup), warmupTime);
    }

    protected override void LoadComponent()
    {
        if (headTower == null)
            headTower = transform.Find("Body/Head").gameObject;
        if (firePoint == null)
            firePoint = headTower.transform.Find("FirePoint").gameObject;
        if (fireAnimation == null)
            fireAnimation = headTower.GetComponent<DOTweenAnimation>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    protected virtual void Warmup()
    {
        isWarmingUp = true;
    }

    #region Update State
    protected virtual void Update()
    {
        DetectEnemy();
        RotateToTarget();
        CheckCurrentEnemyDead();
    }

    #endregion
    protected virtual void CheckCurrentEnemyDead()
    {
        if (currentEnemyBase != null && currentEnemyBase.IsDead)
        {
            StopFire();
        }
    }
    protected virtual void Fire(Transform target)
    {
        if (target == null)
            return;

        GameObject bulletGameobject = ObjectPoolManager.Instance.SpawnFromPool(PoolType.Bullet, firePoint.transform.position, Quaternion.identity);

        Bullet bullet = bulletGameobject?.GetComponent<Bullet>();
        bullet?.Init(this);
        RuntimeSkill?.OnFire(this, currentEnemyBase);
    }

    IEnumerator FireCoroutine(Transform target)
    {
        while (this.currentTarget != null)
        {
            Fire(target);
            fireAnimation?.DORestart();
            AudioManager.Instance.PlaySFX(SoundType.Fire);

            float delay = 1f / towerData.towerStats.fireRateStat.fireRate;
            yield return new WaitForSeconds(delay);
        }
    }

    protected virtual void StopFire()
    {
        targetList.Remove(currentTarget);
        currentTarget = null;
        if (fireCoroutine != null)
            StopCoroutine(fireCoroutine);
        if (prepareFireCoroutine != null)
            StopCoroutine(prepareFireCoroutine);
    }

    protected virtual void PrepareFire(Transform target, float prepareFireTime)
    {
        if (prepareFireCoroutine != null)
            StopCoroutine(prepareFireCoroutine);
        prepareFireCoroutine = PrepareFireCoroutine(target, prepareFireTime);
        StartCoroutine(prepareFireCoroutine);
    }

    IEnumerator PrepareFireCoroutine(Transform target, float prepareFireTime)
    {
        yield return new WaitForSeconds(prepareFireTime);
        if (fireCoroutine != null)
            StopCoroutine(fireCoroutine);

        fireCoroutine = FireCoroutine(target);
        StartCoroutine(fireCoroutine);
    }

    protected virtual void RotateToTarget()
    {
        if (!isWarmingUp || currentTarget == null)
            return;

        Vector3 direction = currentTarget.position - headTower.transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        headTower.transform.rotation = Quaternion.Slerp(headTower.transform.rotation, lookRotation, Time.deltaTime * rotateSpeed);

    }
    protected virtual void DetectEnemy()
    {
        if (towerData == null)
            return;

        if (!isWarmingUp)
            return;

        Collider[] colliders = Physics.OverlapSphere(transform.position, towerData.towerStats.rangeStat.range);

        if (colliders.Length <= 0)
            return;

        //Thêm target vào list, lọc ra những enemy target mới vào list để tránh thêm trùng
        AddTargetToList(colliders);
        //Clear những target đã ra khỏi range
        ClearTargetOutRange(colliders);
        //Bắn theo thứ tự trong list
        FireSequential(colliders);
    }

    protected virtual void FireSequential(Collider[] colliders)
    {
        //Kiểm tra target 
        if (currentTarget == null)
        {
            currentTarget = targetList.FirstOrDefault(target => colliders.Any(collider => collider.transform == target));
            if (currentTarget != null)
            {
                currentEnemyBase = currentTarget.GetComponent<EnemyBase>();
                PrepareFire(currentTarget, prepareFireTime);
            }
        }
        else
        {
            if (!CheckTargetExist(colliders))
            {
                StopFire();
            }
        }
    }


    protected virtual bool CheckTargetExist(Collider[] colliders)
    {
        bool targetStillInRange = colliders.Any(collider => collider.transform == currentTarget);
        if (targetStillInRange)
            return true;

        return false;
    }

    protected virtual void ClearTargetOutRange(Collider[] colliders)
    {
        targetList.RemoveAll(target => !colliders.Any(collider => collider.transform == target));
    }

    protected virtual void AddTargetToList(Collider[] colliders)
    {
        List<Transform> targetList = colliders.Where(collider => collider.CompareTag("Enemy") && !this.targetList.Contains(collider.transform))
                                                  .Select(collider => collider.transform)
                                                  .ToList();

        foreach (Transform target in targetList)
        {
            this.targetList.Add(target);
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (towerData == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, towerData.towerStats.rangeStat.range);
    }
#endif

    public void OnSpawnFromPool()
    {

    }

    public void OnReturnToPool()
    {
        isWarmingUp = false;
        currentTarget = null;
        currentEnemyBase = null;

        // Destroy skill instance cũ để tạo mới ở lần Init tiếp theo
        if (runtimeSkill != null)
        {
            Destroy(runtimeSkill);
            runtimeSkill = null;
        }

        // Dọn dẹp Invoke và Coroutine cũ khi spawn lại từ pool
        CancelInvoke();
        StopFire();
        OnStopFire?.Invoke();
    }

}
