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

public class PMCoinTest
{
    private const string MapSceneName = "Map1";
    private readonly List<GameObject> createdObjects = new List<GameObject>();
    private readonly List<string> executionDetails = new List<string>();
    private object shopManager;
    private DateTime testStartTime;

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][COIN][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][COIN][{testName}] Kiểm tra dòng tiền khi chiến đấu trong PlayMode.");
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

        TimeSpan duration = DateTime.UtcNow - testStartTime;
        var result = TestContext.CurrentContext.Result;
        bool isPass = result.Outcome.Status == TestStatus.Passed;
        string status = isPass ? "PASS" : "FAIL";
        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][COIN][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][COIN][{TestContext.CurrentContext.Test.Name}] {status} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][COIN][{TestContext.CurrentContext.Test.Name}] {result.Message}");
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
        EmitInfo($"[Kết quả chạy][COIN][{TestContext.CurrentContext.Test.Name}] {message}");
    }

    private static string GetVietnameseMeaning(string testName)
    {
        switch (testName)
        {
            case "COIN_01_InitCoin_FromMapCoinStart": return "Khởi tạo coin từ dữ liệu map phải đúng giá trị đầu vào.";
            case "COIN_16_EnemyDie_AddsCoinReward": return "Địch chết phải cộng coin thưởng đúng số lượng.";
            case "COIN_17_EnemyNotDead_DoesNotAddCoin": return "Địch chưa chết thì coin không được cộng.";
            case "COIN_18_BountyHunter_AddsExtraCoinOnKill": return "BountyHunter phải cộng thêm coin khi kết liễu địch.";
            case "COIN_27_EnemyDie_RaisesOnUpdateCoinEvent": return "Khi địch chết phải bắn event cập nhật coin và coin tăng đúng.";
            default: return "Thực thi test PlayMode hệ thống coin.";
        }
    }

    [UnityTest]
    public IEnumerator COIN_01_InitCoin_FromMapCoinStart()
    {
        yield return EnsureMapLoaded();

        shopManager = FindSceneComponent("ShopManager");
        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");

        MethodInfo initMethod = shopManager.GetType().GetMethod("Init", BindingFlags.Instance | BindingFlags.Public);
        initMethod.Invoke(shopManager, new object[] { 250 });
        yield return null;

        Assert.AreEqual(250, GetCoin());
        LogExecution("Coin khởi tạo thành công: 250.");
    }

    [UnityTest]
    public IEnumerator COIN_16_EnemyDie_AddsCoinReward()
    {
        yield return EnsureMapLoaded();
        shopManager = FindSceneComponent("ShopManager");
        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");

        SetCoin(0);
        int beforeCoin = GetCoin();
        object enemy = CreateEnemy(maxHealth: 30, coinReward: 25);

        object killDamage = CreateFinalDamageInfo(999, "Normal", 25);
        bool dead = (bool)InvokePublic(enemy, "TakeDamage", killDamage);
        yield return null;

        Assert.IsTrue(dead);
        int afterCoin = GetCoin();
        Assert.AreEqual(25, afterCoin);
        LogExecution($"Địch chết: coin {beforeCoin} -> {afterCoin}, cộng {afterCoin - beforeCoin}.");
    }

    [UnityTest]
    public IEnumerator COIN_17_EnemyNotDead_DoesNotAddCoin()
    {
        yield return EnsureMapLoaded();
        shopManager = FindSceneComponent("ShopManager");
        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");

        SetCoin(10);
        int beforeCoin = GetCoin();
        object enemy = CreateEnemy(maxHealth: 100, coinReward: 40);

        object hitDamage = CreateFinalDamageInfo(15, "Normal", 40);
        bool dead = (bool)InvokePublic(enemy, "TakeDamage", hitDamage);
        yield return null;

        Assert.IsFalse(dead);
        int afterCoin = GetCoin();
        Assert.AreEqual(10, afterCoin);
        LogExecution($"Địch chưa chết: coin giữ nguyên {beforeCoin} -> {afterCoin}.");
    }

    [UnityTest]
    public IEnumerator COIN_18_BountyHunter_AddsExtraCoinOnKill()
    {
        yield return EnsureMapLoaded();
        shopManager = FindSceneComponent("ShopManager");
        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");

        SetCoin(0);
        int beforeCoin = GetCoin();
        object enemy = CreateEnemy(maxHealth: 20, coinReward: 30);

        object killDamage = CreateFinalDamageInfo(999, "Critical", 30);
        bool dead = (bool)InvokePublic(enemy, "TakeDamage", killDamage);
        Assert.IsTrue(dead);

        object bountyHunter = ScriptableObject.CreateInstance(FindType("BountyHunter"));
        MethodInfo onKill = bountyHunter.GetType().GetMethod("OnKill", BindingFlags.Instance | BindingFlags.Public);
        onKill.Invoke(bountyHunter, new[] { null, enemy });
        yield return null;

        int afterCoin = GetCoin();
        Assert.AreEqual(60, afterCoin);
        LogExecution($"Kill thường + BountyHunter: coin {beforeCoin} -> {afterCoin}, cộng {afterCoin - beforeCoin}.");
    }

    [UnityTest]
    public IEnumerator COIN_27_EnemyDie_RaisesOnUpdateCoinEvent()
    {
        yield return EnsureMapLoaded();

        shopManager = FindSceneComponent("ShopManager");
        object eventManager = FindSceneComponent("EventManager");
        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");
        Assert.IsNotNull(eventManager, "Không tìm thấy EventManager trong scene.");

        int raised = 0;
        SubscribeGameEvent(eventManager, "OnUpdateCoin", _ => raised++);

        SetCoin(0);
        int beforeCoin = GetCoin();
        object enemy = CreateEnemy(maxHealth: 30, coinReward: 15);
        object killDamage = CreateFinalDamageInfo(999, "Normal", 15);

        bool dead = (bool)InvokePublic(enemy, "TakeDamage", killDamage);
        yield return null;

        Assert.IsTrue(dead);
        Assert.GreaterOrEqual(raised, 1);
        int afterCoin = GetCoin();
        Assert.AreEqual(15, afterCoin);
        LogExecution($"Địch chết bắn event OnUpdateCoin {raised} lần, coin {beforeCoin} -> {afterCoin}.");
    }

    private static IEnumerator EnsureMapLoaded()
    {
        if (SceneManager.GetActiveScene().name == MapSceneName)
            yield break;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(MapSceneName);
        while (!asyncLoad.isDone)
            yield return null;
    }

    private object FindSceneComponent(string typeName)
    {
        Type type = FindType(typeName);
        return type == null ? null : UnityEngine.Object.FindObjectOfType(type);
    }

    private object CreateEnemy(int maxHealth, int coinReward)
    {
        GameObject go = new GameObject("Enemy");
        createdObjects.Add(go);

        GameObject model = new GameObject("Model");
        model.transform.SetParent(go.transform);
        model.AddComponent<Animator>();

        GameObject headPoint = new GameObject("HeadPoint");
        headPoint.transform.SetParent(go.transform);
        GameObject midPoint = new GameObject("MidPoint");
        midPoint.transform.SetParent(go.transform);
        GameObject footPoint = new GameObject("FootPoint");
        footPoint.transform.SetParent(go.transform);

        GameObject dummyHit = new GameObject("Dummy");
        dummyHit.transform.SetParent(go.transform);

        bool previousIgnore = LogAssert.ignoreFailingMessages;
        LogAssert.ignoreFailingMessages = true;
        NavMeshAgent agent = go.AddComponent<NavMeshAgent>();
        Component hitFeedback = go.AddComponent(FindType("HitFeedback"));
        Component enemy = go.AddComponent(FindType("EnemyBase"));
        LogAssert.ignoreFailingMessages = previousIgnore;

        SetField(hitFeedback, "pathDotweenAnimation", "Dummy");
        SetField(enemy, "headPoint", headPoint.transform);
        SetField(enemy, "midPoint", midPoint.transform);
        SetField(enemy, "footPoint", footPoint.transform);
        SetField(enemy, "hitFeedback", hitFeedback);
        SetProperty(enemy, "Agent", agent);
        SetProperty(enemy, "Anim", model.GetComponent<Animator>());

        ScriptableObject enemyData = ScriptableObject.CreateInstance(FindType("EnemyData"));
        SetField(enemyData, "coinReward", coinReward);

        object enemyStats = Activator.CreateInstance(FindType("EnemyStats"));
        SetField(enemyStats, "maxHealth", maxHealth);
        SetField(enemyStats, "baseMoveSpeed", 1f);
        SetField(enemyStats, "damage", 1);
        SetField(enemyStats, "armor", 0);
        SetField(enemyData, "enemyStats", enemyStats);

        SetField(enemy, "enemyData", enemyData);
        SetField(enemy, "currentHealth", maxHealth);
        return enemy;
    }

    private object CreateFinalDamageInfo(int damage, string damageTypeName, int coinReward)
    {
        object info = Activator.CreateInstance(FindType("FinalDamageInfo"));
        SetField(info, "damage", damage);
        SetField(info, "damageType", GetEnumValue("DamageType", damageTypeName));
        SetField(info, "coinReward", coinReward);
        return info;
    }

    private void SetCoin(int value)
    {
        PropertyInfo property = shopManager.GetType().GetProperty("Coin", BindingFlags.Instance | BindingFlags.Public);
        property.SetValue(shopManager, value);
    }

    private int GetCoin()
    {
        PropertyInfo property = shopManager.GetType().GetProperty("Coin", BindingFlags.Instance | BindingFlags.Public);
        return (int)property.GetValue(shopManager);
    }

    private static object InvokePublic(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method: {methodName}");
        return method.Invoke(instance, new[] { arg });
    }

    private static void SubscribeGameEvent(object eventManager, string eventName, Action<object> handler)
    {
        Type gameEventType = FindType("GameEvent");
        object eventValue = Enum.Parse(gameEventType, eventName);
        MethodInfo method = eventManager.GetType().GetMethod("Subscribe", BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, "Không tìm thấy method EventManager.Subscribe");
        method.Invoke(eventManager, new object[] { eventValue, handler });
    }

    private static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = FindField(target.GetType(), fieldName);
        field.SetValue(target, value);
    }

    private static void SetProperty(object target, string propertyName, object value)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(property, $"Không tìm thấy property: {propertyName}");
        property.SetValue(target, value);
    }

    private static FieldInfo FindField(Type type, string fieldName)
    {
        FieldInfo field = null;
        Type currentType = type;
        while (currentType != null && field == null)
        {
            field = currentType.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            currentType = currentType.BaseType;
        }
        Assert.IsNotNull(field, $"Không tìm thấy field: {fieldName}");
        return field;
    }

    private static object GetEnumValue(string enumTypeName, string valueName)
    {
        Type enumType = FindType(enumTypeName);
        return Enum.Parse(enumType, valueName);
    }

    private static Type FindType(string typeName)
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();

        Type found = assemblies
            .Where(assembly => assembly.GetName().Name == "Assembly-CSharp")
            .SelectMany(assembly => assembly.GetTypes())
            .FirstOrDefault(type => type.FullName == typeName || type.Name == typeName);

        if (found != null)
            return found;

        return assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .FirstOrDefault(type => type.FullName == typeName || type.Name == typeName);
    }
}
