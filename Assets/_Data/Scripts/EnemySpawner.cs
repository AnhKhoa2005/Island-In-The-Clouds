using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : SingleTon<EnemySpawner>
{
    [Header("==========Map Data & Current Phase")]
    [SerializeField] MapData mapData;
    [SerializeField] Phase currentPhase;
    public Phase CurrentPhase => currentPhase;

    [Header("==========Gate Spawn Point")]
    [SerializeField] string gateSpawnsTag = "GateSpawns";
    [SerializeField] List<Transform> gateSpawn = new List<Transform>();

    [Header("==========Phase Info")]
    [SerializeField] int currentPhaseNumber = 1;
    [SerializeField] int totalPhase;
    [SerializeField] float phaseTimer = 0f;
    public float PhaseTimer => phaseTimer;

    [Header("==========List Enemy Spawned")]
    [SerializeField] List<EnemySpawned> enemySpawnedList = new List<EnemySpawned>();

    IEnumerator spawnCoroutine;
    IEnumerator changePhaseCoroutine;
    IEnumerator prepareFirstPhaseCoroutine;
    public bool IsStartedPhase { get; private set; } = false;

    [Serializable]
    public class EnemySpawned
    {
        public string UDID;
        public EnemyData enemyData;
        public GameObject enemyGameObject;
    }
    public UniTask Init(MapData mapData)
    {
        this.mapData = Instantiate(mapData);
        currentPhase = this.mapData.phases[0];

        currentPhaseNumber = currentPhase.phaseNumber;
        totalPhase = this.mapData.phases.Count;

        LoadData();
        return UniTask.CompletedTask;
    }

    private void LoadData()
    {
        GetGateSpawns();
    }

    private void GetGateSpawns()
    {
        GameObject gateSpawns = GameObject.FindGameObjectWithTag(gateSpawnsTag).gameObject;
        if (gateSpawns == null)
            return;

        foreach (Transform child in gateSpawns.transform)
        {
            Transform spawnPoint = child.Find("SpawnPoint").transform;
            this.gateSpawn.Add(spawnPoint);
        }
    }

    private void Update()
    {
        UpdateTimer();
    }
    private void StartSpawn()
    {
        if (spawnCoroutine != null)
            StopCoroutine(spawnCoroutine);

        spawnCoroutine = SpawnCoroutine();
        StartCoroutine(spawnCoroutine);
    }

    public void PrepareFirstPhase()
    {
        Debug.Log("Prepare First Phase");
        if (prepareFirstPhaseCoroutine != null)
            StopCoroutine(prepareFirstPhaseCoroutine);

        prepareFirstPhaseCoroutine = PrepareFirstPhaseCoroutine();
        StartCoroutine(prepareFirstPhaseCoroutine);
    }
    IEnumerator PrepareFirstPhaseCoroutine()
    {
        TowerBuildingSystem.Instance.SetNone();
        IsStartedPhase = false;

        UIManager.Instance.ChangeMenu(MenuType.ChangePhaseMenu);
        AudioManager.Instance.PlayMusic(SoundType.NotifyChangePhase, true);
        NotifyStartPhase(currentPhase);

        float timeDelayBetweenPhases = mapData.timeBetweenPhases;
        yield return new WaitForSeconds(timeDelayBetweenPhases);

        UIManager.Instance.ChangeMenu(MenuType.HUDMenu);
        StartSpawn();
    }
    IEnumerator ChangePhaseCoroutine()
    {
        TowerBuildingSystem.Instance.SetNone();

        currentPhaseNumber++;
        currentPhase = mapData.phases.Find(p => p.phaseNumber == currentPhaseNumber);
        IsStartedPhase = false;

        float timeDelay = 2f;
        yield return new WaitForSeconds(timeDelay); //Chờ 2 giây xem enemy chết cho nó tự nhiên

        UIManager.Instance.ChangeMenu(MenuType.ChangePhaseMenu);
        AudioManager.Instance.PlayMusic(SoundType.NotifyChangePhase, true);
        NotifyStartPhase(currentPhase);

        float timeDelayBetweenPhases = mapData.timeBetweenPhases - timeDelay;
        yield return new WaitForSeconds(timeDelayBetweenPhases);

        UIManager.Instance.ChangeMenu(MenuType.HUDMenu);
        StartSpawn();
    }

    private void ChangePhase()
    {
        if (changePhaseCoroutine != null)
            StopCoroutine(changePhaseCoroutine);

        changePhaseCoroutine = ChangePhaseCoroutine();
        StartCoroutine(changePhaseCoroutine);
    }

    private void NotifyStartPhase(Phase phase) // Dùng khi bắt đầu phase mới hoặc chuyển phase
    {
        //Gọi sự kiện update phase để HUD menu cập nhật UI
        PhaseInfo phaseInfo = new PhaseInfo()
        {
            phaseNumber = phase.phaseNumber,
            totalTime = phase.duration
        };
        EventManager.Instance.Notify(GameEvent.OnUpdatePhase, phaseInfo);
    }
    IEnumerator SpawnCoroutine()
    {
        TowerBuildingSystem.Instance.DisableBuildMode();
        AudioManager.Instance.PlayMusic(SoundType.MusicBG_1);
        //Bắt đầu spawn quái của phase hiện tại
        IsStartedPhase = true;
        phaseTimer = 0f;
        while (phaseTimer < currentPhase.duration)
        {
            SpawnEnemy();
            int spawnInterval = Random.Range((int)currentPhase.spawnInterval.x, (int)currentPhase.spawnInterval.y + 1);
            yield return new WaitForSeconds(spawnInterval);
        }

        //Kiểm tra enemy còn trong list không, nếu còn thì đợi cho đến khi bằng 0
        while (enemySpawnedList.Count > 0)
        {
            yield return null;
        }

        //Chuyển sang phase tiếp theo nếu có
        if (currentPhaseNumber < totalPhase)
        {
            ChangePhase();
        }
        else
        {
            //Nếu con enemy cuối cùng vào mainbase để destroy thì phải kiểm tra mainbase có bị phá huỷ hay không
            //Nếu mainbase vẫn còn thì mới thắng, nếu mainbase đã bị phá huỷ thì không cần kiểm tra nữa
            if (GameManager.Instance.CheckGameOver())
            {
                GameManager.Instance.Lose();
            }
            else
            {
                GameManager.Instance.Win();
            }
        }
    }

    private void UpdateTimer()
    {
        if (currentPhase == null || !IsStartedPhase)
            return;

        phaseTimer += Time.deltaTime;
    }


    public void DestroyEnemy(string UDID)
    {
        var enemy = enemySpawnedList.Find(e => e.UDID == UDID);
        if (enemy != null)
        {
            ObjectPoolManager.Instance.ReturnToPool(enemy.enemyData.poolType, enemy.enemyGameObject);
            enemySpawnedList.Remove(enemy);
        }
    }

    private void SpawnEnemy()
    {
        var enemy = GetRandomEnemyInCurrentPhase();

        if (enemy == null)
            return;

        var enemyModified = new Enemy()
        {
            enemyData = ModifyEnemyStats(enemy.enemyData)
        };

        var spawnPoint = GetRandomSpawnPoint();
        if (spawnPoint == null)
            return;

        var enemyGameObject = ObjectPoolManager.Instance.SpawnFromPool(enemyModified.enemyData.poolType, spawnPoint.position, Quaternion.identity);

        //Thêm enemy vào list enemy đã spawn để quản lý
        var enemySpawned = new EnemySpawned()
        {
            UDID = System.Guid.NewGuid().ToString(),
            enemyData = enemyModified.enemyData,
            enemyGameObject = enemyGameObject
        };
        enemySpawnedList.Add(enemySpawned);

        //Khởi tạo data cho enemy
        var enemyBase = enemyGameObject?.GetComponent<EnemyBase>();
        if (enemyBase == null)
            return;

        enemyBase.Init(enemySpawned.UDID, enemySpawned.enemyData, GameManager.Instance.MainBase.transform);
    }

    private EnemyData ModifyEnemyStats(EnemyData enemyData)
    {
        var clonedData = Instantiate(enemyData); // Clone để không ảnh hưởng gốc
        clonedData.enemyStats.maxHealth = Mathf.RoundToInt(clonedData.enemyStats.maxHealth * (1 + currentPhase.healthIncreasePercentage));
        clonedData.enemyStats.baseMoveSpeed = clonedData.enemyStats.baseMoveSpeed * (1 + currentPhase.moveSpeedIncreasePercentage);
        clonedData.enemyStats.damage = Mathf.RoundToInt(clonedData.enemyStats.damage * (1 + currentPhase.damageIncreasePercentage));
        clonedData.enemyStats.armor = Mathf.RoundToInt(clonedData.enemyStats.armor * (1 + currentPhase.armorIncreasePercentage));
        return clonedData;
    }

    private Transform GetRandomSpawnPoint()
    {
        if (gateSpawn.Count == 0)
            return null;

        int randomIndex = Random.Range(0, gateSpawn.Count);

        return gateSpawn[randomIndex];
    }
    private Enemy GetRandomEnemyInCurrentPhase()
    {
        if (currentPhase.enemies.Count == 0)
            return null;

        int totalWeight = 0;
        foreach (var enemy in currentPhase.enemies)
        {
            totalWeight += enemy.weight;
        }

        int randomValue = Random.Range(0, totalWeight);

        foreach (var enemy in currentPhase.enemies)
        {
            randomValue -= enemy.weight;
            if (randomValue < 0)
            {
                return enemy;
            }
        }

        return null; // Trường hợp không tìm thấy enemy nào (không nên xảy ra nếu có enemy trong danh sách)
    }
}