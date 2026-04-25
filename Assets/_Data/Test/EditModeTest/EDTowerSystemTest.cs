using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class EDTowerSystemTest
{
    #region Khai báo biến
    private DateTime testStartTime;
    private readonly System.Collections.Generic.List<string> executionDetails = new System.Collections.Generic.List<string>();
    #endregion

    #region Thiết lập và dọn dẹp test

    /// <summary>
    /// [SetUp] - Hàm khởi tạo trước mỗi test case.
    /// Mô tả: Reset biến, log thông tin bắt đầu test.
    /// Cách hoạt động: Ghi nhận thời gian bằng DateTime.UtcNow, xóa executionDetails, lấy tên test từ TestContext, gọi EmitInfo log bắt đầu và mục tiêu.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][TOWER][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][TOWER][{testName}] Kiểm tra công thức nâng cấp chỉ số tháp trong EditMode.");
    }

    /// <summary>
    /// [TearDown] - Hàm dọn dẹp sau mỗi test case.
    /// Mô tả: Log kết quả, log lỗi nếu có, ghi nhận thời gian.
    /// Cách hoạt động: Tính duration, đọc kết quả test, log PASS/FAIL. Nếu FAIL log lỗi qua EmitError.
    /// </summary>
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

    #endregion

    #region Hàm hỗ trợ logging

    /// <summary>
    /// Ghi log kết quả thực thi từng bước.
    /// Cách hoạt động: Thêm message vào executionDetails, gọi EmitInfo với prefix [Kết quả chạy][TOWER].
    /// </summary>
    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][TOWER][{TestContext.CurrentContext.Test.Name}] {message}");
    }

    #endregion

    #region Hàm mapping ý nghĩa test

    /// <summary>
    /// Trả về ý nghĩa tiếng Việt của từng test case.
    /// Cách hoạt động: Dùng switch-case so khớp testName, trả về mô tả tiếng Việt.
    /// </summary>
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

    /// <summary>
    /// Ghi log thông tin ra TestContext và Debug.Log.
    /// Cách hoạt động: Gọi TestContext.Progress.WriteLine và Debug.Log.
    /// </summary>
    private static void EmitInfo(string message)
    {
        TestContext.Progress.WriteLine(message);
        Debug.Log(message);
    }

    /// <summary>
    /// Ghi log lỗi ra TestContext và Debug.LogError.
    /// Cách hoạt động: Gọi TestContext.Progress.WriteLine và Debug.LogError.
    /// </summary>
    private static void EmitError(string message)
    {
        TestContext.Progress.WriteLine(message);
        Debug.LogError(message);
    }

    #endregion

    #region Các hàm test case chính

    /// <summary>
    /// Test case: TOWER_ED_01_UpgradeDamage_IncreasesValueAndLevel
    /// Mô tả: Nâng cấp sát thương phải tăng giá trị và level.
    /// Cách hoạt động: Tạo TowerStats, đọc damage và level trước, gọi UpgradeDamage, Assert damage và level tăng đúng.
    /// </summary>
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

    /// <summary>
    /// Test case: TOWER_ED_02_UpgradeFireRate_IncreasesValueAndLevel
    /// Mô tả: Nâng cấp tốc độ bắn phải tăng giá trị và level.
    /// Cách hoạt động: Tạo TowerStats, đọc fireRate và level trước, gọi UpgradeFireRate, Assert giá trị và level tăng đúng.
    /// </summary>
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

    /// <summary>
    /// Test case: TOWER_ED_03_UpgradeRange_IncreasesValueAndLevel
    /// Mô tả: Nâng cấp tầm bắn phải tăng giá trị và level.
    /// Cách hoạt động: Tạo TowerStats, đọc range và level trước, gọi UpgradeRange, Assert giá trị và level tăng đúng.
    /// </summary>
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

    /// <summary>
    /// Test case: TOWER_ED_04_UpgradeCriticalChance_IncreasesValueAndLevel
    /// Mô tả: Nâng cấp tỷ lệ chí mạng phải tăng giá trị và level.
    /// Cách hoạt động: Tạo TowerStats, đọc criticalChance và level trước, gọi UpgradeCriticalChance, Assert tăng đúng.
    /// </summary>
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

    /// <summary>
    /// Test case: TOWER_ED_05_UpgradeCriticalDamage_IncreasesValueAndLevel
    /// Mô tả: Nâng cấp sát thương chí mạng phải tăng.
    /// Cách hoạt động: Tạo TowerStats, đọc criticalDamage và level trước, gọi UpgradeCriticalDamage, Assert tăng đúng.
    /// </summary>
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

    /// <summary>
    /// Test case: TOWER_ED_06_UpgradeArmorPiercing_IncreasesValueAndLevel
    /// Mô tả: Nâng cấp xuyên giáp phải tăng.
    /// Cách hoạt động: Tạo TowerStats, đọc armorPiercing và level trước, gọi UpgradeArmorPiercing, Assert tăng đúng.
    /// </summary>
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

    /// <summary>
    /// Test case: TOWER_ED_07_UpgradeDamage_MultipleTimes_AccumulatesCorrectly
    /// Mô tả: Nâng cấp nhiều lần phải cộng dồn chính xác.
    /// Cách hoạt động: Gọi UpgradeDamage 3 lần, Assert damage = before + perLevel*3, level = 4.
    /// </summary>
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

    /// <summary>
    /// Test case: TOWER_ED_08_UpgradeFireRate_MultipleTimes_AccumulatesCorrectly
    /// Mô tả: Nâng cấp tốc độ bắn nhiều lần phải cộng dồn đúng.
    /// Cách hoạt động: Gọi UpgradeFireRate 2 lần, Assert fireRate = before + perLevel*2, level = 3.
    /// </summary>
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

    /// <summary>
    /// Test case: TOWER_ED_09_UpgradeDamage_DoesNotMutateOtherStats
    /// Mô tả: Nâng cấp damage không được làm thay đổi stat khác.
    /// Cách hoạt động: Đọc fireRate, range, critChance trước. Gọi UpgradeDamage. Assert các giá trị kia không đổi.
    /// </summary>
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

    /// <summary>
    /// Test case: TOWER_ED_10_DefaultLevels_StartAtOne
    /// Mô tả: Level mặc định của các stat phải khởi đầu ở 1.
    /// Cách hoạt động: Tạo TowerStats, Assert tất cả level = 1, log kết quả.
    /// </summary>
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

    #endregion

    #region Các hàm hỗ trợ

    /// <summary>
    /// Tạo TowerStats với đầy đủ các stat group.
    /// Cách hoạt động: Tạo instance TowerStats, gán từng stat (DamageStat, FireRateStat, v.v.) bằng Activator.CreateInstance.
    /// </summary>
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

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly.
    /// Cách hoạt động: Lấy assembly từ AppDomain, duyệt types tìm khớp. Assert không null.
    /// </summary>
    private static Type FindType(string typeName)
    {
        Type type = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName);
        Assert.NotNull(type, $"Không tìm thấy type '{typeName}' trong AppDomain.");
        return type;
    }

    /// <summary>
    /// Gọi method không tham số bằng reflection.
    /// Cách hoạt động: Dùng GetMethod tìm method (Public/NonPublic), Assert không null, Invoke với null.
    /// </summary>
    private static void InvokeNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(method, $"Không tìm thấy method '{methodName}' trên type {instance.GetType().Name}.");
        method.Invoke(instance, null);
    }

    /// <summary>
    /// Set giá trị field của object.
    /// Cách hoạt động: Dùng GetField tìm FieldInfo, Assert không null, gọi SetValue.
    /// </summary>
    private static void SetField(object instance, string fieldName, object value)
    {
        FieldInfo field = instance.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(field, $"Không tìm thấy field '{fieldName}' trên type {instance.GetType().Name}.");
        field.SetValue(instance, value);
    }

    /// <summary>
    /// Đọc giá trị field của object.
    /// Cách hoạt động: Dùng GetField tìm FieldInfo, Assert không null, gọi GetValue.
    /// </summary>
    private static object GetFieldValue(object instance, string fieldName)
    {
        FieldInfo field = instance.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(field, $"Không tìm thấy field '{fieldName}' trên type {instance.GetType().Name}.");
        return field.GetValue(instance);
    }

    /// <summary>
    /// Đọc giá trị int từ nested stat field.
    /// Cách hoạt động: Lấy stat object từ towerStats, rồi đọc field con, convert sang int.
    /// </summary>
    private static int GetStatInt(object towerStats, string statFieldName, string fieldName)
    {
        object statObj = GetFieldValue(towerStats, statFieldName);
        object value = GetFieldValue(statObj, fieldName);
        return Convert.ToInt32(value);
    }

    /// <summary>
    /// Đọc giá trị float từ nested stat field.
    /// Cách hoạt động: Lấy stat object từ towerStats, rồi đọc field con, convert sang float.
    /// </summary>
    private static float GetStatFloat(object towerStats, string statFieldName, string fieldName)
    {
        object statObj = GetFieldValue(towerStats, statFieldName);
        object value = GetFieldValue(statObj, fieldName);
        return Convert.ToSingle(value);
    }

    #endregion
}
