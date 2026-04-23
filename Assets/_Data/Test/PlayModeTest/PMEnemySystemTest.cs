using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class PMEnemySystemTest
{
    private const string MapSceneName = "Map1";
    private readonly List<GameObject> createdObjects = new List<GameObject>();
    private readonly List<string> executionDetails = new List<string>();
    private DateTime testStartTime;

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][ENEMY][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][ENEMY][{testName}] Kiểm tra hành vi Enemy trong PlayMode theo test case tự động.");
    }

    [TearDown]
    public void TearDown()
    {
        for (int i = createdObjects.Count - 1; i >= 0; i--)
        {
            if (createdObjects[i] != null)
                UnityEngine.Object.DestroyImmediate(createdObjects[i]);
        }
        createdObjects.Clear();
        Time.timeScale = 1f;

        TimeSpan duration = DateTime.UtcNow - testStartTime;
        var result = TestContext.CurrentContext.Result;
        bool isPass = result.Outcome.Status == TestStatus.Passed;

        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][ENEMY][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][ENEMY][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][ENEMY][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    [UnityTest]
    public IEnumerator ENEMY_SYSTEM_01_SpawnSystem_MapHasEnemySpawner()
    {
        yield return EnsureMapLoaded();
        object spawner = FindSceneComponent("EnemySpawner");

        Assert.IsNotNull(spawner, "Không tìm thấy EnemySpawner trong scene.");

        object currentPhase = GetProperty(spawner, "CurrentPhase");
        LogExecution($"EnemySpawner có trong scene, CurrentPhase {(currentPhase != null ? "đã có" : "chưa có")}.");
    }

    [UnityTest]
    public IEnumerator ENEMY_SYSTEM_03_EnemyInit_EnablesAgentAndMarksAlive()
    {
        yield return EnsureMapLoaded();

        Component enemy = CreateEnemyForPoolTest();
        Transform dummyTarget = new GameObject("EnemyInitTarget").transform;
        createdObjects.Add(dummyTarget.gameObject);

        object enemyData = CreateEnemyData(maxHealth: 50, damage: 4, armor: 1, moveSpeed: 1.2f, coinReward: 6);
        InvokePublic(enemy, "Init", new object[] { Guid.NewGuid().ToString(), enemyData, dummyTarget });
        yield return null;

        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        bool isDead = (bool)GetProperty(enemy, "IsDead");

        Assert.IsTrue(agent.enabled, "Sau Init, NavMeshAgent phải được bật.");
        Assert.IsFalse(isDead, "Sau Init, enemy phải ở trạng thái sống.");
        Assert.AreEqual("Enemy", enemy.gameObject.tag, "Sau Init, tag enemy phải là Enemy.");

        LogExecution("Init enemy thành công: Agent đã bật, IsDead=false, tag=Enemy.");
    }

    [UnityTest]
    public IEnumerator ENEMY_SYSTEM_04_TakeDamage_NotLethal_DecreasesCurrentHealth()
    {
        yield return EnsureMapLoaded();

        Component enemy = CreateEnemyForPoolTest();
        Transform dummyTarget = new GameObject("EnemyDamageTarget").transform;
        createdObjects.Add(dummyTarget.gameObject);

        object enemyData = CreateEnemyData(maxHealth: 60, damage: 3, armor: 0, moveSpeed: 1f, coinReward: 5);
        InvokePublic(enemy, "Init", new object[] { Guid.NewGuid().ToString(), enemyData, dummyTarget });

        object damageInfo = CreateFinalDamageInfo(15, "Normal", 0);
        bool dead = (bool)InvokePublic(enemy, "TakeDamage", damageInfo);
        yield return null;

        int healthAfter = Convert.ToInt32(GetField(enemy, "currentHealth"));
        Assert.IsFalse(dead, "Hit không chí tử phải trả về false.");
        Assert.AreEqual(45, healthAfter, "Máu sau hit không chí tử phải giảm đúng giá trị.");

        LogExecution($"TakeDamage không chí tử: dead={dead}, currentHealth={healthAfter}.");
    }

    [UnityTest]
    public IEnumerator ENEMY_SYSTEM_05_TakeDamage_Lethal_SetsDeadAndReturnsTrue()
    {
        yield return EnsureMapLoaded();

        Component enemy = CreateEnemyForPoolTest();
        Transform dummyTarget = new GameObject("EnemyLethalTarget").transform;
        createdObjects.Add(dummyTarget.gameObject);

        object enemyData = CreateEnemyData(maxHealth: 30, damage: 3, armor: 0, moveSpeed: 1f, coinReward: 5);
        InvokePublic(enemy, "Init", new object[] { Guid.NewGuid().ToString(), enemyData, dummyTarget });

        object damageInfo = CreateFinalDamageInfo(50, "Normal", 5);
        bool dead = (bool)InvokePublic(enemy, "TakeDamage", damageInfo);
        yield return null;

        int healthAfter = Convert.ToInt32(GetField(enemy, "currentHealth"));
        bool isDead = (bool)GetProperty(enemy, "IsDead");

        Assert.IsTrue(dead, "Hit chí tử phải trả về true.");
        Assert.IsTrue(isDead, "Sau hit chí tử, IsDead phải là true.");
        Assert.AreEqual(0, healthAfter, "Máu sau hit chí tử phải về 0.");

        LogExecution($"TakeDamage chí tử: dead={dead}, isDead={isDead}, currentHealth={healthAfter}.");
    }

    [UnityTest]
    public IEnumerator ENEMY_SYSTEM_07_ApplyFrostSlow_ReducesThenRecoversSpeed()
    {
        yield return EnsureMapLoaded();

        Component enemy = CreateEnemyForPoolTest();
        Transform dummyTarget = new GameObject("EnemyFrostTarget").transform;
        createdObjects.Add(dummyTarget.gameObject);

        object enemyData = CreateEnemyData(maxHealth: 120, damage: 3, armor: 0, moveSpeed: 2f, coinReward: 5);
        InvokePublic(enemy, "Init", new object[] { Guid.NewGuid().ToString(), enemyData, dummyTarget });

        float speedBefore = Convert.ToSingle(GetProperty(enemy, "MoveSpeed"));
        InvokePublic(enemy, "ApplyFrostSlow", new object[] { 0.5f, 0.2f });
        yield return null;

        float slowedSpeed = Convert.ToSingle(GetProperty(enemy, "MoveSpeed"));
        yield return new WaitForSeconds(0.25f);
        float recoveredSpeed = Convert.ToSingle(GetProperty(enemy, "MoveSpeed"));

        Assert.AreEqual(speedBefore * 0.5f, slowedSpeed, 0.0001f, "ApplyFrostSlow phải giảm đúng tốc độ theo slowPercent.");
        Assert.AreEqual(speedBefore, recoveredSpeed, 0.0001f, "Hết thời gian slow, tốc độ phải hồi về baseMoveSpeed.");

        LogExecution($"FrostSlow: speed trước={speedBefore:F2}, khi bị slow={slowedSpeed:F2}, sau hồi phục={recoveredSpeed:F2}.");
    }

    [UnityTest]
    public IEnumerator ENEMY_SYSTEM_08_ApplyBurningShot_DealsPeriodicDamage()
    {
        yield return EnsureMapLoaded();

        Component enemy = CreateEnemyForPoolTest();
        Transform dummyTarget = new GameObject("EnemyBurnTarget").transform;
        createdObjects.Add(dummyTarget.gameObject);

        object enemyData = CreateEnemyData(maxHealth: 200, damage: 3, armor: 0, moveSpeed: 1.5f, coinReward: 5);
        InvokePublic(enemy, "Init", new object[] { Guid.NewGuid().ToString(), enemyData, dummyTarget });

        int healthBefore = Convert.ToInt32(GetField(enemy, "currentHealth"));
        object towerStats = CreateTowerStatsForBurnDamage(20);

        InvokePublic(enemy, "ApplyBurningShot", new object[] { towerStats, 0.35f, 0.1f });
        yield return new WaitForSeconds(0.15f);

        int healthAfterTick = Convert.ToInt32(GetField(enemy, "currentHealth"));
        yield return new WaitForSeconds(0.3f);
        object burningCoroutine = GetField(enemy, "burningShotCoroutine");

        Assert.Less(healthAfterTick, healthBefore, "ApplyBurningShot phải gây damage theo từng nhịp trong thời gian burn.");
        Assert.IsNull(burningCoroutine, "Kết thúc burnDuration, coroutine burn phải dừng và được reset.");

        LogExecution($"BurningShot: máu trước={healthBefore}, sau tick={healthAfterTick}, chênh lệch={healthBefore - healthAfterTick}.");
    }

    [UnityTest]
    public IEnumerator ENEMY_SYSTEM_10_DestroyEnemy_UnknownUDID_DoesNotChangeList()
    {
        yield return EnsureMapLoaded();
        object spawner = FindSceneComponent("EnemySpawner");
        Assert.IsNotNull(spawner, "Không tìm thấy EnemySpawner trong scene.");

        IList listBefore = GetField(spawner, "enemySpawnedList") as IList;
        Assert.IsNotNull(listBefore, "Không đọc được danh sách enemySpawnedList.");
        int beforeCount = listBefore.Count;

        InvokePublic(spawner, "DestroyEnemy", Guid.NewGuid().ToString());
        yield return null;

        IList listAfter = GetField(spawner, "enemySpawnedList") as IList;
        int afterCount = listAfter.Count;
        Assert.AreEqual(beforeCount, afterCount, "DestroyEnemy với UDID không tồn tại không được làm đổi danh sách.");

        LogExecution($"enemySpawnedList trước={beforeCount}, sau={afterCount} khi xóa UDID không tồn tại.");
    }

    [UnityTest]
    public IEnumerator ENEMY_SYSTEM_09_OnReturnToPool_ResetsEnemyRuntimeState()
    {
        yield return EnsureMapLoaded();

        Component enemy = CreateEnemyForPoolTest();
        Transform dummyTarget = new GameObject("EnemyTarget").transform;
        createdObjects.Add(dummyTarget.gameObject);

        object enemyData = CreateEnemyData(maxHealth: 20, damage: 3, armor: 0, moveSpeed: 1f, coinReward: 5);
        InvokePublic(enemy, "Init", new object[] { Guid.NewGuid().ToString(), enemyData, dummyTarget });

        InvokePublicNoArg(enemy, "OnReturnToPool");
        yield return null;

        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        bool isDead = (bool)GetProperty(enemy, "IsDead");
        object target = GetProperty(enemy, "Target");

        Assert.IsFalse(agent.enabled, "Agent phải bị disable khi trả enemy về pool.");
        Assert.IsTrue(isDead, "IsDead phải là true khi trả enemy về pool.");
        Assert.IsNull(target, "Target phải được reset về null khi trả pool.");
        Assert.AreEqual("Untagged", enemy.gameObject.tag, "Tag của enemy phải về Untagged khi trả pool.");

        LogExecution("OnReturnToPool đã reset trạng thái: Agent disabled, IsDead=true, Target=null, Tag=Untagged.");
    }

    private static IEnumerator EnsureMapLoaded()
    {
        if (SceneManager.GetActiveScene().name != MapSceneName)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(MapSceneName);
            while (!asyncLoad.isDone)
                yield return null;
        }

        yield return null;
    }

    private Component CreateEnemyForPoolTest()
    {
        GameObject go = new GameObject("EnemyPoolTest");
        createdObjects.Add(go);

        GameObject model = new GameObject("Model");
        model.transform.SetParent(go.transform);
        Animator animator = model.AddComponent<Animator>();

        GameObject head = new GameObject("HeadPoint");
        head.transform.SetParent(go.transform);
        GameObject mid = new GameObject("MidPoint");
        mid.transform.SetParent(go.transform);
        GameObject foot = new GameObject("FootPoint");
        foot.transform.SetParent(go.transform);

        GameObject dummy = new GameObject("Dummy");
        dummy.transform.SetParent(go.transform);

        NavMeshAgent agent = go.AddComponent<NavMeshAgent>();
        bool previousIgnore = LogAssert.ignoreFailingMessages;
        LogAssert.ignoreFailingMessages = true;
        Component hitFeedback;
        Component enemy;
        try
        {
            hitFeedback = go.AddComponent(FindType("HitFeedback"));
            enemy = go.AddComponent(FindType("EnemyBase"));
        }
        finally
        {
            LogAssert.ignoreFailingMessages = previousIgnore;
        }

        SetField(hitFeedback, "pathDotweenAnimation", "Dummy");
        SetField(enemy, "headPoint", head.transform);
        SetField(enemy, "midPoint", mid.transform);
        SetField(enemy, "footPoint", foot.transform);
        SetField(enemy, "hitFeedback", hitFeedback);
        SetProperty(enemy, "Anim", animator);
        SetProperty(enemy, "Agent", agent);

        return enemy;
    }

    private static object CreateEnemyData(int maxHealth, int damage, int armor, float moveSpeed, int coinReward)
    {
        ScriptableObject enemyData = ScriptableObject.CreateInstance(FindType("EnemyData"));
        object enemyStats = Activator.CreateInstance(FindType("EnemyStats"));

        SetField(enemyStats, "maxHealth", maxHealth);
        SetField(enemyStats, "damage", damage);
        SetField(enemyStats, "armor", armor);
        SetField(enemyStats, "baseMoveSpeed", moveSpeed);

        SetField(enemyData, "coinReward", coinReward);
        SetField(enemyData, "enemyStats", enemyStats);
        return enemyData;
    }

    private static object CreateFinalDamageInfo(int damage, string damageTypeName, int coinReward)
    {
        object finalDamageInfo = Activator.CreateInstance(FindType("FinalDamageInfo"));
        SetField(finalDamageInfo, "damage", damage);
        SetField(finalDamageInfo, "damageType", GetEnumValue("DamageType", damageTypeName));
        SetField(finalDamageInfo, "coinReward", coinReward);
        return finalDamageInfo;
    }

    private static object CreateTowerStatsForBurnDamage(int damage)
    {
        object towerStats = Activator.CreateInstance(FindType("TowerStats"));

        object damageStat = Activator.CreateInstance(FindType("DamageStat"));
        SetField(damageStat, "damage", damage);
        SetField(towerStats, "damageStat", damageStat);

        object armorPiercingStat = Activator.CreateInstance(FindType("ArmorPiercingStat"));
        SetField(armorPiercingStat, "armorPiercing", 0f);
        SetField(towerStats, "armorPiercingStat", armorPiercingStat);

        object criticalChanceStat = Activator.CreateInstance(FindType("CriticalChanceStat"));
        SetField(criticalChanceStat, "criticalChance", 0f);
        SetField(towerStats, "criticalChanceStat", criticalChanceStat);

        object criticalDamageStat = Activator.CreateInstance(FindType("CriticalDamageStat"));
        SetField(criticalDamageStat, "criticalDamage", 1f);
        SetField(towerStats, "criticalDamageStat", criticalDamageStat);

        return towerStats;
    }

    private static object FindSceneComponent(string typeName)
    {
        Type type = FindType(typeName);
        return type == null ? null : UnityEngine.Object.FindObjectOfType(type);
    }

    private static object GetEnumValue(string enumTypeName, string valueName)
    {
        Type enumType = FindType(enumTypeName);
        return Enum.Parse(enumType, valueName);
    }

    private static Type FindType(string typeName)
    {
        Type found = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);
        Assert.IsNotNull(found, $"Không tìm thấy type {typeName}.");
        return found;
    }

    private static void InvokePublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        method.Invoke(instance, null);
    }

    private static object InvokePublic(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, new[] { arg });
    }

    private static object InvokePublic(object instance, string methodName, object[] args)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, args);
    }

    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
    }

    private static object GetProperty(object target, string propertyName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        return property.GetValue(target);
    }

    private static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        field.SetValue(target, value);
    }

    private static void SetProperty(object target, string propertyName, object value)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        property.SetValue(target, value);
    }

    private static void EmitInfo(string message)
    {
        TestContext.Progress.WriteLine(message);
        Debug.Log(message);
    }

    private static void EmitError(string message)
    {
        TestContext.Progress.WriteLine(message);
        Debug.LogError(message);
    }

    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][ENEMY][{TestContext.CurrentContext.Test.Name}] {message}");
    }

    private static string GetVietnameseMeaning(string testName)
    {
        switch (testName)
        {
            case "ENEMY_SYSTEM_01_SpawnSystem_MapHasEnemySpawner":
                return "Map phải có EnemySpawner để điều phối spawn enemy.";
            case "ENEMY_SYSTEM_03_EnemyInit_EnablesAgentAndMarksAlive":
                return "Enemy sau Init phải bật agent và ở trạng thái sống.";
            case "ENEMY_SYSTEM_04_TakeDamage_NotLethal_DecreasesCurrentHealth":
                return "Hit không chí tử phải giảm máu đúng và không đánh dấu chết.";
            case "ENEMY_SYSTEM_05_TakeDamage_Lethal_SetsDeadAndReturnsTrue":
                return "Hit chí tử phải trả true, đánh dấu chết và đưa máu về 0.";
            case "ENEMY_SYSTEM_07_ApplyFrostSlow_ReducesThenRecoversSpeed":
                return "Hiệu ứng làm chậm phải giảm tốc tạm thời và tự hồi phục đúng thời gian.";
            case "ENEMY_SYSTEM_08_ApplyBurningShot_DealsPeriodicDamage":
                return "Hiệu ứng burn phải gây damage theo nhịp và tự dừng khi hết thời lượng.";
            case "ENEMY_SYSTEM_10_DestroyEnemy_UnknownUDID_DoesNotChangeList":
                return "Xóa enemy bằng UDID sai không được làm hỏng danh sách runtime.";
            case "ENEMY_SYSTEM_09_OnReturnToPool_ResetsEnemyRuntimeState":
                return "Enemy trả về pool phải reset đầy đủ trạng thái runtime.";
            default:
                return "Kiểm tra hành vi Enemy trong PlayMode.";
        }
    }
}
