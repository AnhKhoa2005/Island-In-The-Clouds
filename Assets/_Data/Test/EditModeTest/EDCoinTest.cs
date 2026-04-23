using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.TestTools;

public class EDCoinTest
{
    private readonly List<GameObject> createdObjects = new List<GameObject>();
    private readonly List<string> executionDetails = new List<string>();
    private object shopManager;
    private object eventManager;
    private DateTime testStartTime;
    private int? initialCoinValue;
    private int setCoinCalls;

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        initialCoinValue = null;
        setCoinCalls = 0;
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][COIN][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][COIN][{testName}] Kiểm tra nghiệp vụ mua/bán/nâng cấp liên quan coin trong EditMode.");
        ClearSingletons();
        BuildRuntimeHarness();
    }

    [TearDown]
    public void TearDown()
    {
        if (shopManager != null && initialCoinValue.HasValue)
        {
            int finalCoin = GetCoin();
            int delta = finalCoin - initialCoinValue.Value;
            string verb = delta > 0 ? "cộng" : delta < 0 ? "trừ" : "không đổi";
            LogExecution($"Coin đầu vào: {initialCoinValue.Value}, coin cuối: {finalCoin}, chênh lệch: {delta} ({verb}).");
        }

        for (int i = createdObjects.Count - 1; i >= 0; i--)
        {
            if (createdObjects[i] != null)
                UnityEngine.Object.DestroyImmediate(createdObjects[i]);
        }
        createdObjects.Clear();
        ClearSingletons();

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
            case "COIN_02_BuyTower_WithEnoughCoin_DecreasesCoin": return "Mua trụ đủ tiền phải bị trừ coin đúng giá.";
            case "COIN_03_BuyTower_WithInsufficientCoin_DoesNotChangeCoin": return "Mua trụ thiếu tiền thì coin không đổi.";
            case "COIN_04_BuyTower_WithExactCoin_ReachesZero": return "Mua trụ vừa đủ tiền thì coin về 0.";
            case "COIN_05_BuyTower_WithNullPayload_DoesNotChangeCoin": return "Mua trụ với dữ liệu null thì không làm đổi coin.";
            case "COIN_06_SellTower_ReturnsHalfPriceFloor": return "Bán trụ phải hoàn coin bằng nửa giá (làm tròn xuống).";
            case "COIN_07_SellTower_WithNullPayload_DoesNotChangeCoin": return "Bán trụ với dữ liệu null thì coin không đổi.";
            case "COIN_08_UpgradeDamage_WithEnoughCoin_ConsumesCoinAndIncreaseLevel": return "Nâng damage đủ tiền phải trừ coin và tăng cấp.";
            case "COIN_09_UpgradeDamage_WithInsufficientCoin_DoesNothing": return "Nâng damage thiếu tiền thì không đổi coin và stat.";
            case "COIN_10_UpgradeDamage_AtMaxLevel_DoesNothing": return "Nâng damage khi max level thì không đổi coin và stat.";
            case "COIN_11_UpgradeFireRate_WithEnoughCoin_ConsumesCoinAndIncreaseLevel": return "Nâng fire rate đủ tiền phải trừ coin và tăng cấp.";
            case "COIN_12_UpgradeRange_WithEnoughCoin_ConsumesCoinAndIncreaseLevel": return "Nâng range đủ tiền phải trừ coin và tăng cấp.";
            case "COIN_13_UpgradeCriticalChance_WithEnoughCoin_ConsumesCoinAndIncreaseLevel": return "Nâng tỉ lệ chí mạng đủ tiền phải trừ coin và tăng cấp.";
            case "COIN_14_UpgradeCriticalDamage_WithEnoughCoin_ConsumesCoinAndIncreaseLevel": return "Nâng sát thương chí mạng đủ tiền phải trừ coin và tăng cấp.";
            case "COIN_15_UpgradeArmorPiercing_WithEnoughCoin_ConsumesCoinAndIncreaseLevel": return "Nâng xuyên giáp đủ tiền phải trừ coin và tăng cấp.";
            case "COIN_19_UpgradeFireRate_AtMaxLevel_DoesNothing": return "Nâng fire rate ở max level thì không đổi coin/stat.";
            case "COIN_20_UpgradeRange_AtMaxLevel_DoesNothing": return "Nâng range ở max level thì không đổi coin/stat.";
            case "COIN_21_UpgradeCriticalChance_AtMaxLevel_DoesNothing": return "Nâng crit chance ở max level thì không đổi coin/stat.";
            case "COIN_22_UpgradeCriticalDamage_AtMaxLevel_DoesNothing": return "Nâng crit damage ở max level thì không đổi coin/stat.";
            case "COIN_23_UpgradeArmorPiercing_AtMaxLevel_DoesNothing": return "Nâng xuyên giáp ở max level thì không đổi coin/stat.";
            case "COIN_24_UpgradeFireRate_WithInsufficientCoin_DoesNothing": return "Nâng fire rate thiếu tiền thì không đổi coin/stat.";
            case "COIN_25_UpgradeRange_WithInsufficientCoin_DoesNothing": return "Nâng range thiếu tiền thì không đổi coin/stat.";
            case "COIN_26_CoinSetter_RaisesOnUpdateCoinEvent": return "Set coin trực tiếp phải bắn event cập nhật coin.";
            default: return "Thực thi test nghiệp vụ coin ở EditMode.";
        }
    }

    [Test]
    public void COIN_02_BuyTower_WithEnoughCoin_DecreasesCoin()
    {
        SetCoin(200);
        object towerData = CreateTowerData(price: 150);

        InvokePrivate(shopManager, "BuyTower", towerData);

        Assert.AreEqual(50, GetCoin());
    }

    [Test]
    public void COIN_03_BuyTower_WithInsufficientCoin_DoesNotChangeCoin()
    {
        SetCoin(100);
        object towerData = CreateTowerData(price: 150);

        InvokePrivate(shopManager, "BuyTower", towerData);

        Assert.AreEqual(100, GetCoin());
    }

    [Test]
    public void COIN_04_BuyTower_WithExactCoin_ReachesZero()
    {
        SetCoin(150);
        object towerData = CreateTowerData(price: 150);

        InvokePrivate(shopManager, "BuyTower", towerData);

        Assert.AreEqual(0, GetCoin());
    }

    [Test]
    public void COIN_05_BuyTower_WithNullPayload_DoesNotChangeCoin()
    {
        SetCoin(100);

        InvokePrivate(shopManager, "BuyTower", null);

        Assert.AreEqual(100, GetCoin());
    }

    [Test]
    public void COIN_06_SellTower_ReturnsHalfPriceFloor()
    {
        SetCoin(100);
        object towerData = CreateTowerData(price: 101);
        object towerBase = CreateTowerBase(towerData);

        InvokePrivate(shopManager, "SellTower", towerBase);

        Assert.AreEqual(150, GetCoin());
    }

    [Test]
    public void COIN_07_SellTower_WithNullPayload_DoesNotChangeCoin()
    {
        SetCoin(130);

        InvokePrivate(shopManager, "SellTower", null);

        Assert.AreEqual(130, GetCoin());
    }

    [Test]
    public void COIN_08_UpgradeDamage_WithEnoughCoin_ConsumesCoinAndIncreaseLevel()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "damageStat", 50, 1, 3);
        int beforeDamage = GetStatInt(towerData, "damageStat", "damage");

        SetCoin(100);
        int raised = 0;
        SubscribeGameEvent("OnUpdateDamageLevel", _ => raised++);

        InvokePrivate(shopManager, "UpgradeDamage", towerData);

        Assert.AreEqual(50, GetCoin());
        Assert.AreEqual(2, GetStatInt(towerData, "damageStat", "level"));
        Assert.Greater(GetStatInt(towerData, "damageStat", "damage"), beforeDamage);
        Assert.AreEqual(1, raised);
    }

    [Test]
    public void COIN_09_UpgradeDamage_WithInsufficientCoin_DoesNothing()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "damageStat", 80, 1, 3);
        int beforeDamage = GetStatInt(towerData, "damageStat", "damage");

        SetCoin(20);

        InvokePrivate(shopManager, "UpgradeDamage", towerData);

        Assert.AreEqual(20, GetCoin());
        Assert.AreEqual(1, GetStatInt(towerData, "damageStat", "level"));
        Assert.AreEqual(beforeDamage, GetStatInt(towerData, "damageStat", "damage"));
    }

    [Test]
    public void COIN_10_UpgradeDamage_AtMaxLevel_DoesNothing()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "damageStat", 40, 3, 3);
        int beforeDamage = GetStatInt(towerData, "damageStat", "damage");

        SetCoin(200);

        InvokePrivate(shopManager, "UpgradeDamage", towerData);

        Assert.AreEqual(200, GetCoin());
        Assert.AreEqual(3, GetStatInt(towerData, "damageStat", "level"));
        Assert.AreEqual(beforeDamage, GetStatInt(towerData, "damageStat", "damage"));
    }

    [Test]
    public void COIN_11_UpgradeFireRate_WithEnoughCoin_ConsumesCoinAndIncreaseLevel()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "fireRateStat", 40, 1, 4);

        SetCoin(90);

        InvokePrivate(shopManager, "UpgradeFireRate", towerData);

        Assert.AreEqual(50, GetCoin());
        Assert.AreEqual(2, GetStatInt(towerData, "fireRateStat", "level"));
    }

    [Test]
    public void COIN_12_UpgradeRange_WithEnoughCoin_ConsumesCoinAndIncreaseLevel()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "rangeStat", 35, 1, 4);

        SetCoin(80);

        InvokePrivate(shopManager, "UpgradeRange", towerData);

        Assert.AreEqual(45, GetCoin());
        Assert.AreEqual(2, GetStatInt(towerData, "rangeStat", "level"));
    }

    [Test]
    public void COIN_13_UpgradeCriticalChance_WithEnoughCoin_ConsumesCoinAndIncreaseLevel()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "criticalChanceStat", 60, 1, 4);

        SetCoin(100);

        InvokePrivate(shopManager, "UpgradeCriticalChance", towerData);

        Assert.AreEqual(40, GetCoin());
        Assert.AreEqual(2, GetStatInt(towerData, "criticalChanceStat", "level"));
    }

    [Test]
    public void COIN_14_UpgradeCriticalDamage_WithEnoughCoin_ConsumesCoinAndIncreaseLevel()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "criticalDamageStat", 70, 1, 4);

        SetCoin(120);

        InvokePrivate(shopManager, "UpgradeCriticalDamage", towerData);

        Assert.AreEqual(50, GetCoin());
        Assert.AreEqual(2, GetStatInt(towerData, "criticalDamageStat", "level"));
    }

    [Test]
    public void COIN_15_UpgradeArmorPiercing_WithEnoughCoin_ConsumesCoinAndIncreaseLevel()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "armorPiercingStat", 55, 1, 4);

        SetCoin(80);

        InvokePrivate(shopManager, "UpgradeArmorPiercing", towerData);

        Assert.AreEqual(25, GetCoin());
        Assert.AreEqual(2, GetStatInt(towerData, "armorPiercingStat", "level"));
    }

    [Test]
    public void COIN_19_UpgradeFireRate_AtMaxLevel_DoesNothing()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "fireRateStat", 40, 4, 4);
        float beforeFireRate = GetStatFloat(towerData, "fireRateStat", "fireRate");

        SetCoin(100);
        InvokePrivate(shopManager, "UpgradeFireRate", towerData);

        Assert.AreEqual(100, GetCoin());
        Assert.AreEqual(4, GetStatInt(towerData, "fireRateStat", "level"));
        Assert.AreEqual(beforeFireRate, GetStatFloat(towerData, "fireRateStat", "fireRate"));
    }

    [Test]
    public void COIN_20_UpgradeRange_AtMaxLevel_DoesNothing()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "rangeStat", 35, 4, 4);
        float beforeRange = GetStatFloat(towerData, "rangeStat", "range");

        SetCoin(100);
        InvokePrivate(shopManager, "UpgradeRange", towerData);

        Assert.AreEqual(100, GetCoin());
        Assert.AreEqual(4, GetStatInt(towerData, "rangeStat", "level"));
        Assert.AreEqual(beforeRange, GetStatFloat(towerData, "rangeStat", "range"));
    }

    [Test]
    public void COIN_21_UpgradeCriticalChance_AtMaxLevel_DoesNothing()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "criticalChanceStat", 60, 4, 4);
        float beforeValue = GetStatFloat(towerData, "criticalChanceStat", "criticalChance");

        SetCoin(200);
        InvokePrivate(shopManager, "UpgradeCriticalChance", towerData);

        Assert.AreEqual(200, GetCoin());
        Assert.AreEqual(4, GetStatInt(towerData, "criticalChanceStat", "level"));
        Assert.AreEqual(beforeValue, GetStatFloat(towerData, "criticalChanceStat", "criticalChance"));
    }

    [Test]
    public void COIN_22_UpgradeCriticalDamage_AtMaxLevel_DoesNothing()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "criticalDamageStat", 70, 4, 4);
        float beforeValue = GetStatFloat(towerData, "criticalDamageStat", "criticalDamage");

        SetCoin(200);
        InvokePrivate(shopManager, "UpgradeCriticalDamage", towerData);

        Assert.AreEqual(200, GetCoin());
        Assert.AreEqual(4, GetStatInt(towerData, "criticalDamageStat", "level"));
        Assert.AreEqual(beforeValue, GetStatFloat(towerData, "criticalDamageStat", "criticalDamage"));
    }

    [Test]
    public void COIN_23_UpgradeArmorPiercing_AtMaxLevel_DoesNothing()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "armorPiercingStat", 55, 4, 4);
        float beforeValue = GetStatFloat(towerData, "armorPiercingStat", "armorPiercing");

        SetCoin(200);
        InvokePrivate(shopManager, "UpgradeArmorPiercing", towerData);

        Assert.AreEqual(200, GetCoin());
        Assert.AreEqual(4, GetStatInt(towerData, "armorPiercingStat", "level"));
        Assert.AreEqual(beforeValue, GetStatFloat(towerData, "armorPiercingStat", "armorPiercing"));
    }

    [Test]
    public void COIN_24_UpgradeFireRate_WithInsufficientCoin_DoesNothing()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "fireRateStat", 80, 1, 4);
        float beforeValue = GetStatFloat(towerData, "fireRateStat", "fireRate");

        SetCoin(20);
        InvokePrivate(shopManager, "UpgradeFireRate", towerData);

        Assert.AreEqual(20, GetCoin());
        Assert.AreEqual(1, GetStatInt(towerData, "fireRateStat", "level"));
        Assert.AreEqual(beforeValue, GetStatFloat(towerData, "fireRateStat", "fireRate"));
    }

    [Test]
    public void COIN_25_UpgradeRange_WithInsufficientCoin_DoesNothing()
    {
        object towerData = CreateTowerData(price: 0);
        SetStatValues(towerData, "rangeStat", 80, 1, 4);
        float beforeValue = GetStatFloat(towerData, "rangeStat", "range");

        SetCoin(20);
        InvokePrivate(shopManager, "UpgradeRange", towerData);

        Assert.AreEqual(20, GetCoin());
        Assert.AreEqual(1, GetStatInt(towerData, "rangeStat", "level"));
        Assert.AreEqual(beforeValue, GetStatFloat(towerData, "rangeStat", "range"));
    }

    [Test]
    public void COIN_26_CoinSetter_RaisesOnUpdateCoinEvent()
    {
        int raised = 0;
        SubscribeGameEvent("OnUpdateCoin", _ => raised++);

        SetCoin(999);

        Assert.AreEqual(999, GetCoin());
        Assert.AreEqual(1, raised);
    }

    private void BuildRuntimeHarness()
    {
        eventManager = CreateManager("EventManager");
        shopManager = CreateManager("ShopManager");
        CreateManager("UIManager");
        CreateManager("AudioManager");

        object poolManager = CreateManager("ObjectPoolManager");
        object poolTypeNotify = GetEnumValue("PoolType", "NotifyUI");
        object poolTypePopup = GetEnumValue("PoolType", "Popup");

        object notifyPool = CreatePool(poolTypeNotify, CreateNotifyPrefab(), 1, 4);
        object popupPool = CreatePool(poolTypePopup, CreatePopupPrefab(), 1, 4);

        AddPool(poolManager, notifyPool);
        AddPool(poolManager, popupPool);
        InvokePrivateNoArgs(poolManager, "InitializePools");
    }

    private object CreateManager(string typeName)
    {
        Type type = FindType(typeName);
        GameObject go = new GameObject(typeName);
        if (typeName == "AudioManager")
            CreateAudioManagerChildren(go);
        go.SetActive(false);
        createdObjects.Add(go);

        Component component = go.AddComponent(type);
        SetSingletonInstance(type, component);
        return component;
    }

    private void CreateAudioManagerChildren(GameObject root)
    {
        GameObject music = new GameObject("Music");
        music.transform.SetParent(root.transform);
        music.AddComponent<AudioSource>();

        GameObject sfx = new GameObject("SFX");
        sfx.transform.SetParent(root.transform);
        sfx.AddComponent<AudioSource>();
    }

    private object CreateNotifyPrefab()
    {
        GameObject root = new GameObject("NotifyPrefab");
        GameObject child = new GameObject("NotifyText");
        child.transform.SetParent(root.transform);

        Type tmpType = FindType("TMPro.TextMeshProUGUI");
        Component text = child.AddComponent(tmpType);

        Component notifyUI = root.AddComponent(FindType("NotifyUI"));
        SetField(notifyUI, "notifyText", text);

        createdObjects.Add(root);
        return root;
    }

    private object CreatePopupPrefab()
    {
        GameObject root = new GameObject("PopupPrefab");
        GameObject child = new GameObject("PopupText");
        child.transform.SetParent(root.transform);

        Type tmpType = FindType("TMPro.TextMeshProUGUI");
        Component text = child.AddComponent(tmpType);

        Component popupUI = root.AddComponent(FindType("PopupUI"));
        SetField(popupUI, "damageText", text);

        createdObjects.Add(root);
        return root;
    }

    private object CreatePool(object poolType, object prefab, int initialSize, int maxSize)
    {
        Type poolClass = FindType("ObjectPoolManager+Pool");
        object pool = Activator.CreateInstance(poolClass);
        SetField(pool, "poolType", poolType);
        SetField(pool, "prefab", prefab);
        SetField(pool, "initialSize", initialSize);
        SetField(pool, "maxSize", maxSize);
        return pool;
    }

    private void AddPool(object poolManager, object pool)
    {
        object pools = GetField(poolManager, "pools");
        MethodInfo addMethod = pools.GetType().GetMethod("Add");
        addMethod.Invoke(pools, new[] { pool });
    }

    private object CreateTowerBase(object towerData)
    {
        GameObject go = new GameObject("TowerBase");
        createdObjects.Add(go);

        GameObject body = new GameObject("Body");
        body.transform.SetParent(go.transform);
        GameObject head = new GameObject("Head");
        head.transform.SetParent(body.transform);
        Type dotweenType = FindType("PlayDotween");
        if (dotweenType != null)
            head.AddComponent(dotweenType);
        GameObject firePoint = new GameObject("FirePoint");
        firePoint.transform.SetParent(head.transform);

        bool previousIgnore = LogAssert.ignoreFailingMessages;
        LogAssert.ignoreFailingMessages = true;
        Type towerType = FindType("GoldHuntingTower");
        Component tower = go.AddComponent(towerType);
        LogAssert.ignoreFailingMessages = previousIgnore;

        SetField(tower, "towerData", towerData);
        return tower;
    }

    private object CreateTowerData(int price)
    {
        Type towerDataType = FindType("TowerData");
        ScriptableObject towerData = ScriptableObject.CreateInstance(towerDataType);
        SetField(towerData, "price", price);

        object towerStats = Activator.CreateInstance(FindType("TowerStats"));
        SetField(towerData, "towerStats", towerStats);

        SetField(towerStats, "damageStat", Activator.CreateInstance(FindType("DamageStat")));
        SetField(towerStats, "fireRateStat", Activator.CreateInstance(FindType("FireRateStat")));
        SetField(towerStats, "rangeStat", Activator.CreateInstance(FindType("RangeStat")));
        SetField(towerStats, "criticalChanceStat", Activator.CreateInstance(FindType("CriticalChanceStat")));
        SetField(towerStats, "criticalDamageStat", Activator.CreateInstance(FindType("CriticalDamageStat")));
        SetField(towerStats, "armorPiercingStat", Activator.CreateInstance(FindType("ArmorPiercingStat")));

        return towerData;
    }

    private void SetStatValues(object towerData, string statField, int priceUpgrade, int level, int maxLevel)
    {
        object towerStats = GetField(towerData, "towerStats");
        object stat = GetField(towerStats, statField);
        SetField(stat, "priceUpgrade", priceUpgrade);
        SetField(stat, "level", level);
        SetField(stat, "maxLevel", maxLevel);
    }

    private int GetStatInt(object towerData, string statField, string valueField)
    {
        object towerStats = GetField(towerData, "towerStats");
        object stat = GetField(towerStats, statField);
        return (int)GetField(stat, valueField);
    }

    private float GetStatFloat(object towerData, string statField, string valueField)
    {
        object towerStats = GetField(towerData, "towerStats");
        object stat = GetField(towerStats, statField);
        return (float)GetField(stat, valueField);
    }

    private void SubscribeGameEvent(string eventName, Action<object> handler)
    {
        Type gameEventType = FindType("GameEvent");
        object eventValue = Enum.Parse(gameEventType, eventName);
        MethodInfo method = eventManager.GetType().GetMethod("Subscribe", BindingFlags.Instance | BindingFlags.Public);
        method.Invoke(eventManager, new object[] { eventValue, handler });
    }

    private void SetCoin(int value)
    {
        if (setCoinCalls == 0)
            initialCoinValue = value;

        setCoinCalls++;
        PropertyInfo property = shopManager.GetType().GetProperty("Coin", BindingFlags.Instance | BindingFlags.Public);
        property.SetValue(shopManager, value);
    }

    private int GetCoin()
    {
        PropertyInfo property = shopManager.GetType().GetProperty("Coin", BindingFlags.Instance | BindingFlags.Public);
        return (int)property.GetValue(shopManager);
    }

    private static void InvokePrivate(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, $"Không tìm thấy method: {methodName}");
        method.Invoke(instance, new[] { arg });
    }

    private static void InvokePrivateNoArgs(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, $"Không tìm thấy method: {methodName}");
        method.Invoke(instance, null);
    }

    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = FindField(target.GetType(), fieldName);
        return field.GetValue(target);
    }

    private static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = FindField(target.GetType(), fieldName);
        field.SetValue(target, value);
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

    private static void SetSingletonInstance(Type componentType, Component instance)
    {
        if (componentType == null)
            return;

        Type singletonType = FindSingletonClosedType(componentType);
        if (singletonType == null)
            return;

        FieldInfo field = singletonType.GetField("Instance", BindingFlags.Public | BindingFlags.Static);
        if (field != null)
            field.SetValue(null, instance);
    }

    private static void ClearSingletons()
    {
        ClearSingleton("ShopManager");
        ClearSingleton("EventManager");
        ClearSingleton("UIManager");
        ClearSingleton("AudioManager");
        ClearSingleton("ObjectPoolManager");
    }

    private static void ClearSingleton(string typeName)
    {
        Type componentType = FindType(typeName);
        if (componentType == null)
            return;

        Type singletonType = FindSingletonClosedType(componentType);
        if (singletonType == null)
            return;

        FieldInfo field = singletonType.GetField("Instance", BindingFlags.Public | BindingFlags.Static);
        if (field != null)
            field.SetValue(null, null);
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

    private static Type FindSingletonClosedType(Type componentType)
    {
        Type current = componentType;
        while (current != null)
        {
            Type baseType = current.BaseType;
            if (baseType == null)
                return null;

            if (baseType.IsGenericType && baseType.GetGenericTypeDefinition().Name == "SingleTon`1")
                return baseType;

            current = baseType;
        }
        return null;
    }

}
