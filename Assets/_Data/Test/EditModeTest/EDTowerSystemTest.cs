using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class EDTowerSystemTest
{
    private DateTime testStartTime;
    private readonly System.Collections.Generic.List<string> executionDetails = new System.Collections.Generic.List<string>();

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][TOWER][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][TOWER][{testName}] Kiểm tra công thức nâng cấp chỉ số tháp trong EditMode.");
    }

    [TearDown]
    public void TearDown()
    {
        TimeSpan duration = DateTime.UtcNow - testStartTime;
        var result = TestContext.CurrentContext.Result;
        bool isPass = result.Outcome.Status == TestStatus.Passed;
        string status = isPass ? "PASS" : "FAIL";
        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][TOWER][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][TOWER][{TestContext.CurrentContext.Test.Name}] {status} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][TOWER][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][TOWER][{TestContext.CurrentContext.Test.Name}] {message}");
    }

    private static string GetVietnameseMeaning(string testName)
    {
        switch (testName)
        {
            case "TOWER_ED_01_UpgradeDamage_IncreasesValueAndLevel": return "Nâng cấp sát thương phải tăng giá trị và level.";
            case "TOWER_ED_02_UpgradeFireRate_IncreasesValueAndLevel": return "Nâng cấp tốc độ bắn phải tăng giá trị và level.";
            case "TOWER_ED_03_UpgradeRange_IncreasesValueAndLevel": return "Nâng cấp tầm bắn phải tăng giá trị và level.";
            case "TOWER_ED_04_UpgradeCriticalChance_IncreasesValueAndLevel": return "Nâng cấp tỷ lệ chí mạng phải tăng giá trị và level.";
            case "TOWER_ED_05_UpgradeCriticalDamage_IncreasesValueAndLevel": return "Nâng cấp sát thương chí mạng phải tăng giá trị và level.";
            case "TOWER_ED_06_UpgradeArmorPiercing_IncreasesValueAndLevel": return "Nâng cấp xuyên giáp phải tăng giá trị và level.";
            case "TOWER_ED_07_UpgradeDamage_MultipleTimes_AccumulatesCorrectly": return "Nâng cấp nhiều lần phải cộng dồn chính xác.";
            case "TOWER_ED_08_UpgradeFireRate_MultipleTimes_AccumulatesCorrectly": return "Nâng cấp tốc độ bắn nhiều lần phải cộng dồn đúng.";
            case "TOWER_ED_09_UpgradeDamage_DoesNotMutateOtherStats": return "Nâng cấp damage không được làm thay đổi stat khác.";
            case "TOWER_ED_10_DefaultLevels_StartAtOne": return "Level mặc định của các stat phải khởi đầu ở 1.";
            default: return "Thực thi test EditMode cho TowerStats.";
        }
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

    [Test]
    public void TOWER_ED_01_UpgradeDamage_IncreasesValueAndLevel()
    {
        object stats = CreateTowerStats();
        int beforeDamage = GetStatInt(stats, "damageStat", "damage");
        int beforeLevel = GetStatInt(stats, "damageStat", "level");

        InvokeNoArg(stats, "UpgradeDamage");

        Assert.AreEqual(beforeDamage + GetStatInt(stats, "damageStat", "damagePerLevel"), GetStatInt(stats, "damageStat", "damage"));
        Assert.AreEqual(beforeLevel + 1, GetStatInt(stats, "damageStat", "level"));
        LogExecution($"Damage: {beforeDamage} -> {GetStatInt(stats, "damageStat", "damage")}, Level: {beforeLevel} -> {GetStatInt(stats, "damageStat", "level")}");
    }

    [Test]
    public void TOWER_ED_02_UpgradeFireRate_IncreasesValueAndLevel()
    {
        object stats = CreateTowerStats();
        float beforeValue = GetStatFloat(stats, "fireRateStat", "fireRate");
        int beforeLevel = GetStatInt(stats, "fireRateStat", "level");

        InvokeNoArg(stats, "UpgradeFireRate");

        Assert.AreEqual(beforeValue + GetStatFloat(stats, "fireRateStat", "fireRatePerLevel"), GetStatFloat(stats, "fireRateStat", "fireRate"), 0.0001f);
        Assert.AreEqual(beforeLevel + 1, GetStatInt(stats, "fireRateStat", "level"));
        LogExecution($"FireRate: {beforeValue:F2} -> {GetStatFloat(stats, "fireRateStat", "fireRate"):F2}, Level: {beforeLevel} -> {GetStatInt(stats, "fireRateStat", "level")}");
    }

    [Test]
    public void TOWER_ED_03_UpgradeRange_IncreasesValueAndLevel()
    {
        object stats = CreateTowerStats();
        float beforeValue = GetStatFloat(stats, "rangeStat", "range");
        int beforeLevel = GetStatInt(stats, "rangeStat", "level");

        InvokeNoArg(stats, "UpgradeRange");

        Assert.AreEqual(beforeValue + GetStatFloat(stats, "rangeStat", "rangePerLevel"), GetStatFloat(stats, "rangeStat", "range"), 0.0001f);
        Assert.AreEqual(beforeLevel + 1, GetStatInt(stats, "rangeStat", "level"));
        LogExecution($"Range: {beforeValue:F2} -> {GetStatFloat(stats, "rangeStat", "range"):F2}, Level: {beforeLevel} -> {GetStatInt(stats, "rangeStat", "level")}");
    }

    [Test]
    public void TOWER_ED_04_UpgradeCriticalChance_IncreasesValueAndLevel()
    {
        object stats = CreateTowerStats();
        float beforeValue = GetStatFloat(stats, "criticalChanceStat", "criticalChance");
        int beforeLevel = GetStatInt(stats, "criticalChanceStat", "level");

        InvokeNoArg(stats, "UpgradeCriticalChance");

        Assert.AreEqual(beforeValue + GetStatFloat(stats, "criticalChanceStat", "criticalChancePerLevel"), GetStatFloat(stats, "criticalChanceStat", "criticalChance"), 0.0001f);
        Assert.AreEqual(beforeLevel + 1, GetStatInt(stats, "criticalChanceStat", "level"));
        LogExecution($"CritChance: {beforeValue:F2} -> {GetStatFloat(stats, "criticalChanceStat", "criticalChance"):F2}, Level: {beforeLevel} -> {GetStatInt(stats, "criticalChanceStat", "level")}");
    }

    [Test]
    public void TOWER_ED_05_UpgradeCriticalDamage_IncreasesValueAndLevel()
    {
        object stats = CreateTowerStats();
        float beforeValue = GetStatFloat(stats, "criticalDamageStat", "criticalDamage");
        int beforeLevel = GetStatInt(stats, "criticalDamageStat", "level");

        InvokeNoArg(stats, "UpgradeCriticalDamage");

        Assert.AreEqual(beforeValue + GetStatFloat(stats, "criticalDamageStat", "criticalDamagePerLevel"), GetStatFloat(stats, "criticalDamageStat", "criticalDamage"), 0.0001f);
        Assert.AreEqual(beforeLevel + 1, GetStatInt(stats, "criticalDamageStat", "level"));
        LogExecution($"CritDamage: {beforeValue:F2} -> {GetStatFloat(stats, "criticalDamageStat", "criticalDamage"):F2}, Level: {beforeLevel} -> {GetStatInt(stats, "criticalDamageStat", "level")}");
    }

    [Test]
    public void TOWER_ED_06_UpgradeArmorPiercing_IncreasesValueAndLevel()
    {
        object stats = CreateTowerStats();
        float beforeValue = GetStatFloat(stats, "armorPiercingStat", "armorPiercing");
        int beforeLevel = GetStatInt(stats, "armorPiercingStat", "level");

        InvokeNoArg(stats, "UpgradeArmorPiercing");

        Assert.AreEqual(beforeValue + GetStatFloat(stats, "armorPiercingStat", "armorPiercingPerLevel"), GetStatFloat(stats, "armorPiercingStat", "armorPiercing"), 0.0001f);
        Assert.AreEqual(beforeLevel + 1, GetStatInt(stats, "armorPiercingStat", "level"));
        LogExecution($"ArmorPiercing: {beforeValue:F2} -> {GetStatFloat(stats, "armorPiercingStat", "armorPiercing"):F2}, Level: {beforeLevel} -> {GetStatInt(stats, "armorPiercingStat", "level")}");
    }

    [Test]
    public void TOWER_ED_07_UpgradeDamage_MultipleTimes_AccumulatesCorrectly()
    {
        object stats = CreateTowerStats();
        int beforeDamage = GetStatInt(stats, "damageStat", "damage");

        InvokeNoArg(stats, "UpgradeDamage");
        InvokeNoArg(stats, "UpgradeDamage");
        InvokeNoArg(stats, "UpgradeDamage");

        Assert.AreEqual(beforeDamage + GetStatInt(stats, "damageStat", "damagePerLevel") * 3, GetStatInt(stats, "damageStat", "damage"));
        Assert.AreEqual(4, GetStatInt(stats, "damageStat", "level"));
        LogExecution($"Nâng 3 lần Damage: {beforeDamage} -> {GetStatInt(stats, "damageStat", "damage")}, Level cuối: {GetStatInt(stats, "damageStat", "level")}");
    }

    [Test]
    public void TOWER_ED_08_UpgradeFireRate_MultipleTimes_AccumulatesCorrectly()
    {
        object stats = CreateTowerStats();
        float beforeValue = GetStatFloat(stats, "fireRateStat", "fireRate");

        InvokeNoArg(stats, "UpgradeFireRate");
        InvokeNoArg(stats, "UpgradeFireRate");

        Assert.AreEqual(beforeValue + GetStatFloat(stats, "fireRateStat", "fireRatePerLevel") * 2, GetStatFloat(stats, "fireRateStat", "fireRate"), 0.0001f);
        Assert.AreEqual(3, GetStatInt(stats, "fireRateStat", "level"));
        LogExecution($"Nâng 2 lần FireRate: {beforeValue:F2} -> {GetStatFloat(stats, "fireRateStat", "fireRate"):F2}, Level cuối: {GetStatInt(stats, "fireRateStat", "level")}");
    }

    [Test]
    public void TOWER_ED_09_UpgradeDamage_DoesNotMutateOtherStats()
    {
        object stats = CreateTowerStats();

        float fireRateBefore = GetStatFloat(stats, "fireRateStat", "fireRate");
        float rangeBefore = GetStatFloat(stats, "rangeStat", "range");
        float critChanceBefore = GetStatFloat(stats, "criticalChanceStat", "criticalChance");

        InvokeNoArg(stats, "UpgradeDamage");

        Assert.AreEqual(fireRateBefore, GetStatFloat(stats, "fireRateStat", "fireRate"), 0.0001f);
        Assert.AreEqual(rangeBefore, GetStatFloat(stats, "rangeStat", "range"), 0.0001f);
        Assert.AreEqual(critChanceBefore, GetStatFloat(stats, "criticalChanceStat", "criticalChance"), 0.0001f);
        LogExecution($"FireRate giữ nguyên {fireRateBefore:F2}, Range giữ nguyên {rangeBefore:F2}, CritChance giữ nguyên {critChanceBefore:F2}.");
    }

    [Test]
    public void TOWER_ED_10_DefaultLevels_StartAtOne()
    {
        object stats = CreateTowerStats();

        Assert.AreEqual(1, GetStatInt(stats, "damageStat", "level"));
        Assert.AreEqual(1, GetStatInt(stats, "fireRateStat", "level"));
        Assert.AreEqual(1, GetStatInt(stats, "rangeStat", "level"));
        Assert.AreEqual(1, GetStatInt(stats, "criticalChanceStat", "level"));
        Assert.AreEqual(1, GetStatInt(stats, "criticalDamageStat", "level"));
        Assert.AreEqual(1, GetStatInt(stats, "armorPiercingStat", "level"));
        LogExecution("Các level mặc định đều bằng 1 cho toàn bộ nhóm chỉ số.");
    }

    private static object CreateTowerStats()
    {
        object towerStats = Activator.CreateInstance(FindType("TowerStats"));
        SetField(towerStats, "damageStat", Activator.CreateInstance(FindType("DamageStat")));
        SetField(towerStats, "fireRateStat", Activator.CreateInstance(FindType("FireRateStat")));
        SetField(towerStats, "rangeStat", Activator.CreateInstance(FindType("RangeStat")));
        SetField(towerStats, "criticalChanceStat", Activator.CreateInstance(FindType("CriticalChanceStat")));
        SetField(towerStats, "criticalDamageStat", Activator.CreateInstance(FindType("CriticalDamageStat")));
        SetField(towerStats, "armorPiercingStat", Activator.CreateInstance(FindType("ArmorPiercingStat")));
        return towerStats;
    }

    private static Type FindType(string typeName)
    {
        Type type = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName);
        Assert.NotNull(type, $"Không tìm thấy type '{typeName}' trong AppDomain.");
        return type;
    }

    private static void InvokeNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(method, $"Không tìm thấy method '{methodName}' trên type {instance.GetType().Name}.");
        method.Invoke(instance, null);
    }

    private static void SetField(object instance, string fieldName, object value)
    {
        FieldInfo field = instance.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(field, $"Không tìm thấy field '{fieldName}' trên type {instance.GetType().Name}.");
        field.SetValue(instance, value);
    }

    private static object GetFieldValue(object instance, string fieldName)
    {
        FieldInfo field = instance.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(field, $"Không tìm thấy field '{fieldName}' trên type {instance.GetType().Name}.");
        return field.GetValue(instance);
    }

    private static int GetStatInt(object towerStats, string statFieldName, string fieldName)
    {
        object statObj = GetFieldValue(towerStats, statFieldName);
        object value = GetFieldValue(statObj, fieldName);
        return Convert.ToInt32(value);
    }

    private static float GetStatFloat(object towerStats, string statFieldName, string fieldName)
    {
        object statObj = GetFieldValue(towerStats, statFieldName);
        object value = GetFieldValue(statObj, fieldName);
        return Convert.ToSingle(value);
    }

}
