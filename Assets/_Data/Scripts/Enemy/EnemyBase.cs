using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Sirenix.OdinInspector;
using System;
using Cysharp.Threading.Tasks;

public class EnemyBase : StateMachine, ITakeDamage, IPoolable
{
    public string UDID { get; private set; }
    [SerializeField] protected EnemyData enemyData;
    public EnemyData EnemyData => enemyData;
    [SerializeField] protected HitFeedback hitFeedback;
    [SerializeField] protected string pathAnimator = "Model";
    [SerializeField] protected float destroyDelay = 2f;
    [Header("Effect Point==========")]
    [SerializeField] protected Transform headPoint;
    public Transform HeadPoint => headPoint;
    [SerializeField] protected Transform midPoint;
    public Transform MidPoint => midPoint;
    [SerializeField] protected Transform footPoint;
    public Transform FootPoint => footPoint;
    public NavMeshAgent Agent { get; set; }
    public Transform Target { get; set; }
    public Animator Anim { get; set; }
    private float moveSpeed;
    public float MoveSpeed
    {
        get { return moveSpeed; }
        set
        {
            moveSpeed = value;
            if (Anim != null)
                Anim.SetFloat("SpeedMultiplier", value);
        }
    }
    public bool IsDead { get; private set; }

    public virtual PoolType PoolType => PoolType.None;

    protected int currentHealth;
    protected CalculateDamage calculateDamage = new CalculateDamage();
    protected IEnumerator burningShotCoroutine;
    protected IEnumerator frostSlowCoroutine;

    protected override void LoadComponent()
    {
        if (hitFeedback == null)
            hitFeedback = GetComponent<HitFeedback>();
        if (headPoint == null)
            headPoint = transform.Find("HeadPoint").transform;
        if (midPoint == null)
            midPoint = transform.Find("MidPoint").transform;
        if (footPoint == null)
            footPoint = transform.Find("FootPoint").transform;
        GetNavMeshAgent();
    }

    protected override void LoadComponentRuntime()
    {
        if (Anim == null)
            Anim = transform.Find(pathAnimator).GetComponent<Animator>();

        GetNavMeshAgent();
    }

    protected void GetNavMeshAgent()
    {
        if (Agent == null)
            Agent = GetComponent<NavMeshAgent>();
        Agent.updatePosition = false;
        Agent.updateRotation = false;
    }

    public void Init(string UDID, EnemyData enemyData, Transform target)
    {
        this.UDID = UDID;
        this.enemyData = enemyData;
        this.Target = target;
        this.MoveSpeed = enemyData.enemyStats.baseMoveSpeed;
        this.currentHealth = enemyData.enemyStats.maxHealth;

        Agent.enabled = true;
        IsDead = false;
        gameObject.tag = "Enemy";
        ChangeState(new EnemyMoveState(this));
    }
    public virtual bool TakeDamage(object arg = null)
    {
        FinalDamageInfo finalDamageInfo = arg as FinalDamageInfo;

        int health = currentHealth - finalDamageInfo.damage;
        currentHealth = Mathf.Clamp(health, 0, enemyData.enemyStats.maxHealth);

        OnTakeDamage(finalDamageInfo);

        if (currentHealth <= 0)
        {
            IsDead = true;
            OnAddCoin(finalDamageInfo);
            ChangeState(new EnemyDieState(this));
            return true;
        }
        return false;
    }

    protected virtual void OnAddCoin(FinalDamageInfo finalDamageInfo)
    {
        ShopManager.Instance.Coin += finalDamageInfo.coinReward;
        UIManager.Instance.ShowCoinPopup(finalDamageInfo.coinReward, transform.position);
    }

    protected virtual void OnTakeDamage(FinalDamageInfo finalDamageInfo)
    {
        hitFeedback.PlayHitFeedback();
        DamagePopup(finalDamageInfo);
    }

    protected virtual void DamagePopup(FinalDamageInfo finalDamageInfo)
    {
        string damageText = finalDamageInfo.damage.ToString();
        switch (finalDamageInfo.damageType)
        {
            case DamageType.Normal:
                UIManager.Instance.ShowPopup(damageText, Color.white, 65, transform.position);
                break;
            case DamageType.Critical:
                damageText += " Chí Mạng!";
                UIManager.Instance.ShowPopup(damageText, Color.red, 75, transform.position);
                break;
            case DamageType.Heavy:
                damageText += " Bùng!!!";
                UIManager.Instance.ShowPopup(damageText, new Color(1f, 0.5f, 0), 85, transform.position);
                break;
            case DamageType.Burn:
                damageText += " Đốt!";
                UIManager.Instance.ShowPopup(damageText, new Color(1f, 0.5f, 0), 50, transform.position);
                break;
        }
    }

    protected void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MainBase"))
        {
            Attack(other.gameObject);
        }
    }

    protected void Attack(GameObject mainBaseGameObject)
    {
        ITakeDamage mainBase = mainBaseGameObject.GetComponent<ITakeDamage>();
        if (mainBase != null)
        {
            mainBase.TakeDamage(enemyData.enemyStats.damage);
        }
        EnemySpawner.Instance.DestroyEnemy(UDID);
    }

    public void DestroyEnemy()
    {
        Invoke(nameof(WaitForDestroy), destroyDelay);
    }

    protected void WaitForDestroy()
    {
        EnemySpawner.Instance.DestroyEnemy(UDID);
    }

    #region Skill Effect 

    public virtual void ApplyBurningShot(TowerStats towerStats, float burnDuration, float burnInterval)
    {
        if (burningShotCoroutine != null)
            return;

        burningShotCoroutine = BurningShotCoroutine(towerStats, burnDuration, burnInterval);
        StartCoroutine(burningShotCoroutine);
    }

    IEnumerator BurningShotCoroutine(TowerStats towerStats, float burnDuration, float burnInterval)
    {
        GameObject burningShotEffect = ObjectPoolManager.Instance.SpawnFromPool(PoolType.BurningShotEffect, MidPoint.position, Quaternion.identity);
        burningShotEffect.GetComponent<BurningShotEffect>().Init(MidPoint);

        float elapsed = 0f;
        while (elapsed < burnDuration && !IsDead)
        {
            Stats stats = new Stats
            {
                damage = towerStats.damageStat.damage,
                armorPiercing = towerStats.armorPiercingStat.armorPiercing,
                criticalChance = towerStats.criticalChanceStat.criticalChance,
                criticalDamage = towerStats.criticalDamageStat.criticalDamage
            };

            FinalDamageInfo finalDamageInfo = new FinalDamageInfo
            {
                damage = calculateDamage.Calculate(stats, this, out DamageType damageType),
                damageType = DamageType.Burn,
                coinReward = EnemyData.coinReward
            };

            TakeDamage(finalDamageInfo);

            if (IsDead)
            {
                if (burningShotEffect != null)
                    ObjectPoolManager.Instance.ReturnToPool(PoolType.BurningShotEffect, burningShotEffect);

                burningShotCoroutine = null;

                yield break;
            }


            yield return new WaitForSeconds(burnInterval);
            elapsed += burnInterval;
        }
        if (burningShotEffect != null)
            ObjectPoolManager.Instance.ReturnToPool(PoolType.BurningShotEffect, burningShotEffect);
        burningShotCoroutine = null;
    }

    public virtual void ApplyFrostSlow(float slowPercent, float slowDuration)
    {
        if (frostSlowCoroutine != null)
            return;

        frostSlowCoroutine = FrostSlowCoroutine(slowPercent, slowDuration);
        StartCoroutine(frostSlowCoroutine);
    }

    IEnumerator FrostSlowCoroutine(float slowPercent, float slowDuration)
    {

        MoveSpeed = EnemyData.enemyStats.baseMoveSpeed * (1f - slowPercent);
        GameObject frostEffect = ObjectPoolManager.Instance.SpawnFromPool(PoolType.FrostSlowEffect, FootPoint.position, Quaternion.identity);
        frostEffect.GetComponent<FrostSlowEffect>().Init(FootPoint);

        if (IsDead)
        {
            if (frostEffect != null)
                ObjectPoolManager.Instance.ReturnToPool(PoolType.FrostSlowEffect, frostEffect);

            frostSlowCoroutine = null;
            yield break;
        }
        yield return new WaitForSeconds(slowDuration);

        MoveSpeed = EnemyData.enemyStats.baseMoveSpeed;
        ObjectPoolManager.Instance.ReturnToPool(PoolType.FrostSlowEffect, frostEffect);

        frostSlowCoroutine = null;
    }


    #endregion

    public void OnSpawnFromPool()
    {

    }

    public void OnReturnToPool()
    {
        Agent.enabled = false;
        Target = null;
        IsDead = true;
        gameObject.tag = "Untagged";
    }
}