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
    #region Khai báo biến và hằng số
    private const string MapSceneName = "Map1";
    private readonly List<GameObject> createdObjects = new List<GameObject>();
    private readonly List<string> executionDetails = new List<string>();
    private DateTime testStartTime;
    #endregion

    #region Thiết lập và dọn dẹp test

    /// <summary>
    /// [SetUp] - Hàm khởi tạo trước mỗi test case.
    /// Mô tả: Reset lại các biến, log thông tin bắt đầu test, ghi nhận thời gian bắt đầu.
    /// Cách hoạt động: Ghi nhận thời gian bắt đầu bằng DateTime.UtcNow, xóa danh sách executionDetails, lấy tên test hiện tại từ TestContext, gọi EmitInfo để log thông tin bắt đầu và mục tiêu của test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][ENEMY][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][ENEMY][{testName}] Kiểm tra hành vi Enemy trong PlayMode theo test case tự động.");
    }

    /// <summary>
    /// [TearDown] - Hàm dọn dẹp sau mỗi test case.
    /// Mô tả: Hủy các object tạo tạm, reset timeScale, log kết quả, log lỗi nếu có, ghi nhận thời gian thực thi.
    /// Cách hoạt động: Duyệt ngược danh sách createdObjects và gọi DestroyImmediate từng object, xóa danh sách. Reset Time.timeScale về 1f. Tính thời gian thực thi bằng hiệu DateTime.UtcNow - testStartTime. Đọc kết quả test từ TestContext, log PASS/FAIL cùng thời gian. Nếu FAIL thì log thêm chi tiết lỗi qua EmitError.
    /// </summary>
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

    #endregion


    #region Các hàm test case chính

    /// <summary>
    /// Test case: ENEMY_SYSTEM_01_SpawnSystem_MapHasEnemySpawner
    /// Mô tả: Map phải có EnemySpawner để điều phối spawn enemy.
    /// Cách hoạt động: Load scene map, tìm EnemySpawner trong scene, Assert kiểm tra không null, đọc CurrentPhase và log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator ENEMY_SYSTEM_01_SpawnSystem_MapHasEnemySpawner()
    {
        yield return EnsureMapLoaded();
        object spawner = FindSceneComponent("EnemySpawner");

        Assert.IsNotNull(spawner, "Không tìm thấy EnemySpawner trong scene.");

        object currentPhase = GetProperty(spawner, "CurrentPhase");
        LogExecution($"EnemySpawner có trong scene, CurrentPhase {(currentPhase != null ? "đã có" : "chưa có")}.");
    }

    /// <summary>
    /// Test case: ENEMY_SYSTEM_03_EnemyInit_EnablesAgentAndMarksAlive
    /// Mô tả: Enemy sau Init phải bật agent và ở trạng thái sống.
    /// Cách hoạt động: Load scene map, tạo enemy giả lập qua CreateEnemyForPoolTest, tạo target dummy, tạo EnemyData với các chỉ số, gọi Init qua reflection. Kiểm tra NavMeshAgent enabled, IsDead là false, tag là "Enemy", log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: ENEMY_SYSTEM_04_TakeDamage_NotLethal_DecreasesCurrentHealth
    /// Mô tả: Hit không chí tử phải giảm máu đúng và không đánh dấu chết.
    /// Cách hoạt động: Load scene map, tạo enemy giả lập và Init với 60 HP. Tạo FinalDamageInfo với 15 damage, gọi TakeDamage. Kiểm tra trả về false (không chết), máu còn 45, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: ENEMY_SYSTEM_05_TakeDamage_Lethal_SetsDeadAndReturnsTrue
    /// Mô tả: Hit chí tử phải trả true, đánh dấu chết và đưa máu về 0.
    /// Cách hoạt động: Load scene map, tạo enemy giả lập và Init với 30 HP. Tạo FinalDamageInfo với 50 damage (vượt HP), gọi TakeDamage. Kiểm tra trả về true, IsDead là true, máu về 0, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: ENEMY_SYSTEM_07_ApplyFrostSlow_ReducesThenRecoversSpeed
    /// Mô tả: Hiệu ứng làm chậm phải giảm tốc tạm thời và tự hồi phục đúng thời gian.
    /// Cách hoạt động: Load scene map, tạo enemy Init với moveSpeed=2. Ghi nhận speed trước, gọi ApplyFrostSlow(0.5f, 0.2f). Đọc speed ngay sau khi slow, chờ 0.25s rồi đọc speed sau hồi phục. So sánh speedBefore*0.5 với slowedSpeed, và speedBefore với recoveredSpeed, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: ENEMY_SYSTEM_08_ApplyBurningShot_DealsPeriodicDamage
    /// Mô tả: Hiệu ứng burn phải gây damage theo nhịp và tự dừng khi hết thời lượng.
    /// Cách hoạt động: Load scene map, tạo enemy Init với 200 HP, tạo TowerStats cho burn damage. Gọi ApplyBurningShot(towerStats, 0.35f, 0.1f). Chờ 0.15s đọc HP sau tick, chờ thêm 0.3s kiểm tra coroutine burn đã dừng (null). Assert HP giảm và coroutine reset, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: ENEMY_SYSTEM_10_DestroyEnemy_UnknownUDID_DoesNotChangeList
    /// Mô tả: Xóa enemy bằng UDID sai không được làm hỏng danh sách runtime.
    /// Cách hoạt động: Load scene map, tìm EnemySpawner, đọc enemySpawnedList đếm số lượng trước. Gọi DestroyEnemy với UDID random mới. Đọc lại enemySpawnedList đếm sau, Assert số lượng không đổi, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: ENEMY_SYSTEM_09_OnReturnToPool_ResetsEnemyRuntimeState
    /// Mô tả: Enemy trả về pool phải reset đầy đủ trạng thái runtime.
    /// Cách hoạt động: Load scene map, tạo enemy giả lập và Init. Gọi OnReturnToPool. Kiểm tra NavMeshAgent disabled, IsDead là true, Target là null, tag là "Untagged", log kết quả.
    /// </summary>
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

    #endregion


    #region Các hàm hỗ trợ gameplay cho test

    /// <summary>
    /// Đảm bảo scene map đã được load, nếu chưa thì load.
    /// Cách hoạt động: Kiểm tra tên scene hiện tại qua SceneManager.GetActiveScene(). Nếu chưa đúng MapSceneName thì gọi SceneManager.LoadSceneAsync để load scene bất đồng bộ và chờ cho đến khi asyncLoad.isDone. Yield thêm 1 frame để đợi scene ổn định.
    /// </summary>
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

    /// <summary>
    /// Tạo enemy giả lập cho test pool với đầy đủ component cần thiết.
    /// Cách hoạt động: Tạo GameObject "EnemyPoolTest" cùng các child (Model với Animator, HeadPoint, MidPoint, FootPoint, Dummy). Thêm NavMeshAgent. Tắt LogAssert rồi AddComponent HitFeedback và EnemyBase. Gán các field/property (pathDotweenAnimation, headPoint, midPoint, footPoint, hitFeedback, Anim, Agent) qua reflection. Trả về Component enemy.
    /// </summary>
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

    /// <summary>
    /// Tạo dữ liệu enemy (EnemyData + EnemyStats) với các chỉ số tùy chỉnh.
    /// Cách hoạt động: Tạo ScriptableObject EnemyData, tạo instance EnemyStats. Dùng SetField gán maxHealth, damage, armor, baseMoveSpeed cho EnemyStats. Gán coinReward và enemyStats cho EnemyData. Trả về object EnemyData.
    /// </summary>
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

    /// <summary>
    /// Tạo thông tin sát thương cuối cùng cho enemy (dùng cho test damage/coin).
    /// Cách hoạt động: Tạo instance FinalDamageInfo qua Activator.CreateInstance, dùng SetField gán damage, damageType (parse từ enum DamageType) và coinReward vào object. Trả về object FinalDamageInfo.
    /// </summary>
    private static object CreateFinalDamageInfo(int damage, string damageTypeName, int coinReward)
    {
        object finalDamageInfo = Activator.CreateInstance(FindType("FinalDamageInfo"));
        SetField(finalDamageInfo, "damage", damage);
        SetField(finalDamageInfo, "damageType", GetEnumValue("DamageType", damageTypeName));
        SetField(finalDamageInfo, "coinReward", coinReward);
        return finalDamageInfo;
    }

    /// <summary>
    /// Tạo TowerStats chứa thông tin damage cho test burn damage.
    /// Cách hoạt động: Tạo instance TowerStats, DamageStat, ArmorPiercingStat, CriticalChanceStat, CriticalDamageStat. Gán damage cho DamageStat, các stat khác về giá trị mặc định (0 hoặc 1). Gán tất cả stat vào TowerStats qua SetField. Trả về object TowerStats.
    /// </summary>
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

    /// <summary>
    /// Tìm component trong scene theo tên type.
    /// Cách hoạt động: Gọi FindType để tìm Type theo tên, nếu null thì trả về null. Nếu tìm được type thì gọi FindObjectOfType để tìm instance đầu tiên của type đó trong scene hiện tại.
    /// </summary>
    private static object FindSceneComponent(string typeName)
    {
        Type type = FindType(typeName);
        return type == null ? null : UnityEngine.Object.FindObjectOfType(type);
    }

    /// <summary>
    /// Lấy giá trị enum theo tên (dùng reflection).
    /// Cách hoạt động: Gọi FindType để tìm Type của enum theo tên, sau đó dùng Enum.Parse để chuyển chuỗi valueName thành giá trị enum tương ứng và trả về.
    /// </summary>
    private static object GetEnumValue(string enumTypeName, string valueName)
    {
        Type enumType = FindType(enumTypeName);
        return Enum.Parse(enumType, valueName);
    }

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly.
    /// Cách hoạt động: Lấy tất cả assembly từ AppDomain.CurrentDomain, duyệt SelectMany lấy tất cả types, tìm type đầu tiên khớp Name hoặc FullName. Assert kiểm tra type không null trước khi trả về.
    /// </summary>
    private static Type FindType(string typeName)
    {
        Type found = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);
        Assert.IsNotNull(found, $"Không tìm thấy type {typeName}.");
        return found;
    }

    /// <summary>
    /// Gọi method public không tham số cho object (dùng reflection).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance để tìm method theo tên. Assert kiểm tra method không null. Gọi method.Invoke với args là null (không tham số).
    /// </summary>
    private static void InvokePublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        method.Invoke(instance, null);
    }

    /// <summary>
    /// Gọi method public có một tham số cho object (dùng reflection).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance để tìm method theo tên. Assert kiểm tra method không null. Gọi method.Invoke với tham số truyền vào dưới dạng mảng object và trả về kết quả.
    /// </summary>
    private static object InvokePublic(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, new[] { arg });
    }

    /// <summary>
    /// Gọi method public có nhiều tham số cho object (dùng reflection).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance để tìm method theo tên. Assert kiểm tra method không null. Gọi method.Invoke với mảng args truyền vào và trả về kết quả.
    /// </summary>
    private static object InvokePublic(object instance, string methodName, object[] args)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, args);
    }

    /// <summary>
    /// Đọc giá trị field của object (dùng reflection).
    /// Cách hoạt động: Dùng GetField với BindingFlags NonPublic | Public | Instance để tìm FieldInfo theo tên. Assert kiểm tra field không null. Gọi field.GetValue để đọc giá trị và trả về.
    /// </summary>
    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
    }

    /// <summary>
    /// Đọc giá trị property của object (dùng reflection).
    /// Cách hoạt động: Dùng GetProperty với BindingFlags NonPublic | Public | Instance để tìm PropertyInfo theo tên. Assert kiểm tra property không null. Gọi property.GetValue để đọc giá trị và trả về.
    /// </summary>
    private static object GetProperty(object target, string propertyName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        return property.GetValue(target);
    }

    /// <summary>
    /// Set giá trị cho field của object (dùng reflection).
    /// Cách hoạt động: Dùng GetField với BindingFlags NonPublic | Public | Instance để tìm FieldInfo theo tên. Assert kiểm tra field không null. Gọi field.SetValue để gán giá trị mới.
    /// </summary>
    private static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        field.SetValue(target, value);
    }

    /// <summary>
    /// Set giá trị cho property của object (dùng reflection).
    /// Cách hoạt động: Dùng GetProperty với BindingFlags NonPublic | Public | Instance để tìm PropertyInfo theo tên. Assert kiểm tra property không null. Gọi property.SetValue để gán giá trị mới.
    /// </summary>
    private static void SetProperty(object target, string propertyName, object value)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        property.SetValue(target, value);
    }

    #endregion


    #region Hàm hỗ trợ logging

    /// <summary>
    /// Ghi log thông tin ra TestContext và Debug.Log (dùng cho log thường).
    /// Cách hoạt động: Gọi TestContext.Progress.WriteLine để ghi log vào output của NUnit, đồng thời gọi Debug.Log để ghi vào console Unity.
    /// </summary>
    private static void EmitInfo(string message)
    {
        TestContext.Progress.WriteLine(message);
        Debug.Log(message);
    }

    /// <summary>
    /// Ghi log lỗi ra TestContext và Debug.LogError.
    /// Cách hoạt động: Gọi TestContext.Progress.WriteLine để ghi log lỗi vào output NUnit, đồng thời gọi Debug.LogError để ghi lỗi vào console Unity với mức độ Error.
    /// </summary>
    private static void EmitError(string message)
    {
        TestContext.Progress.WriteLine(message);
        Debug.LogError(message);
    }

    /// <summary>
    /// Ghi log kết quả thực thi từng bước trong test.
    /// Cách hoạt động: Thêm message vào danh sách executionDetails để theo dõi tiến trình, sau đó gọi EmitInfo với prefix [Kết quả chạy][ENEMY] kèm tên test hiện tại và nội dung message.
    /// </summary>
    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][ENEMY][{TestContext.CurrentContext.Test.Name}] {message}");
    }

    #endregion


    #region Hàm mapping ý nghĩa test

    /// <summary>
    /// Trả về ý nghĩa tiếng Việt của từng test case.
    /// Cách hoạt động: Dùng switch-case so khớp tên test (testName) với từng case cố định, trả về chuỗi mô tả tiếng Việt tương ứng. Nếu không khớp case nào thì trả về mô tả mặc định.
    /// </summary>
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

    #endregion
}
