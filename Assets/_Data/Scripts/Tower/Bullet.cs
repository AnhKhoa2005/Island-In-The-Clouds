using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : LoadComponents, IPoolable
{
    [SerializeField] float speed = 10f;
    [SerializeField] Transform target; //Lấy vị trí của enemy để di chuyển tới
    [SerializeField] TowerBase towerBase; //truyền stat vào enemy
    [SerializeField] EnemyBase currentEnemyBase; //lấy biến isdead
    [SerializeField] Rigidbody rb;

    CalculateDamage calculateDamage = new CalculateDamage();

    public PoolType PoolType => PoolType.Bullet;

    public void Init(TowerBase towerBase)
    {
        this.towerBase = towerBase;
        this.target = towerBase.CurrentTarget;
        this.currentEnemyBase = towerBase.CurrentEnemyBase;
    }

    protected override void LoadComponent()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    private void FixedUpdate()
    {
        MoveTowardsTarget();
    }

    private void MoveTowardsTarget()
    {
        if (target == null || currentEnemyBase == null)
            return;

        if (currentEnemyBase.IsDead)
        {
            ObjectPoolManager.Instance.ReturnToPool(PoolType, gameObject);
            return;
        }

        Vector3 direction = target.position - transform.position;
        direction.Normalize();
        rb.velocity = direction * speed;

        rb.transform.LookAt(target);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (currentEnemyBase.gameObject == other.gameObject)
                Hit(currentEnemyBase);
        }
    }

    private void Hit(EnemyBase enemyBase = null)
    {
        if (enemyBase == null || enemyBase.EnemyData == null || towerBase == null || towerBase.RuntimeSkill == null)
            return;

        Stats stats = new Stats
        {
            damage = towerBase.TowerData.towerStats.damageStat.damage,
            armorPiercing = towerBase.TowerData.towerStats.armorPiercingStat.armorPiercing,
            criticalChance = towerBase.TowerData.towerStats.criticalChanceStat.criticalChance,
            criticalDamage = towerBase.TowerData.towerStats.criticalDamageStat.criticalDamage
        };
        int damage = calculateDamage.Calculate(stats, enemyBase, out DamageType damageType); //Tính damage cơ bản từ towerstats

        FinalDamageInfo finalDamageInfo = new FinalDamageInfo()
        {
            damage = damage,
            damageType = damageType,
            coinReward = enemyBase.EnemyData.coinReward
        };

        finalDamageInfo = towerBase.RuntimeSkill.ModifyDamage(towerBase, enemyBase, finalDamageInfo); //tính lại damage từ towerskill

        bool isDead = enemyBase.TakeDamage(finalDamageInfo);

        towerBase.RuntimeSkill?.OnHit(towerBase, enemyBase);

        if (isDead)
            towerBase.RuntimeSkill?.OnKill(towerBase, enemyBase);

        ObjectPoolManager.Instance.ReturnToPool(PoolType, gameObject);
    }

    public void OnSpawnFromPool()
    {

    }

    public void OnReturnToPool()
    {

    }
}

public class FinalDamageInfo
{
    public int damage;

    public int coinReward;
    public DamageType damageType;
}