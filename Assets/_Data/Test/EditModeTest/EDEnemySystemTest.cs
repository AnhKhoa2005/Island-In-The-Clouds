using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class EDEnemySystemTest
{
    #region Khai báo biến
    private DateTime testStartTime;
    private readonly List<string> executionDetails = new List<string>();
    #endregion

    #region Thiết lập và dọn dẹp test

    /// <summary>
    /// [SetUp] - Hàm khởi tạo trước mỗi test case.
    /// Mô tả: Reset biến, log thông tin bắt đầu test.
    /// Cách hoạt động: Ghi nhận thời gian bắt đầu bằng DateTime.UtcNow, xóa danh sách executionDetails, lấy tên test từ TestContext, gọi EmitInfo để log thông tin bắt đầu và mục tiêu test.
    /// </summary>

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][ENEMY][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][ENEMY][{testName}] Kiểm tra cấu trúc dữ liệu và API lõi của Enemy trong EditMode.");
    }

    /// <summary>
    /// [TearDown] - Hàm dọn dẹp sau mỗi test case.
    /// Mô tả: Log kết quả, log lỗi nếu có, ghi nhận thời gian thực thi.
    /// Cách hoạt động: Tính thời gian thực thi bằng hiệu DateTime.UtcNow - testStartTime. Đọc kết quả test từ TestContext, log PASS/FAIL cùng thời gian. Nếu FAIL thì log chi tiết lỗi qua EmitError.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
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
    /// Test case: ENEMY_SYSTEM_03_EnemyData_AssignStats_StoresCorrectValues
    /// Mô tả: Dữ liệu enemy phải lưu đúng các chỉ số cơ bản.
    /// Cách hoạt động: Tạo ScriptableObject EnemyData và EnemyStats. Gán maxHealth=180, baseMoveSpeed=1.75, damage=25, armor=8, coinReward=40. Đọc lại và Assert các giá trị, log kết quả.
    /// </summary>
    [Test]
    public void ENEMY_SYSTEM_03_EnemyData_AssignStats_StoresCorrectValues()
    {
        object enemyData = ScriptableObject.CreateInstance(FindType("EnemyData"));
        object enemyStats = Activator.CreateInstance(FindType("EnemyStats"));

        SetField(enemyStats, "maxHealth", 180);
        SetField(enemyStats, "baseMoveSpeed", 1.75f);
        SetField(enemyStats, "damage", 25);
        SetField(enemyStats, "armor", 8);

        SetField(enemyData, "coinReward", 40);
        SetField(enemyData, "enemyStats", enemyStats);

        Assert.AreEqual(40, Convert.ToInt32(GetField(enemyData, "coinReward")), "CoinReward không đúng sau khi gán.");
        Assert.AreEqual(180, Convert.ToInt32(GetField(enemyStats, "maxHealth")), "MaxHealth không đúng sau khi gán.");
        Assert.AreEqual(25, Convert.ToInt32(GetField(enemyStats, "damage")), "Damage không đúng sau khi gán.");

        LogExecution("Đã gán và đọc lại EnemyData/EnemyStats thành công: HP=180, Damage=25, CoinReward=40.");
    }

    /// <summary>
    /// Test case: ENEMY_SYSTEM_11_EnemySpawner_HasModifyEnemyStatsMethod
    /// Mô tả: EnemySpawner phải có hàm scale stats theo phase.
    /// Cách hoạt động: Tìm Type EnemySpawner, dùng GetMethod tìm ModifyEnemyStats (NonPublic). Assert không null và ReturnType là EnemyData, log kết quả.
    /// </summary>
    [Test]
    public void ENEMY_SYSTEM_11_EnemySpawner_HasModifyEnemyStatsMethod()
    {
        Type spawnerType = FindType("EnemySpawner");
        MethodInfo method = spawnerType.GetMethod("ModifyEnemyStats", BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Không tìm thấy method ModifyEnemyStats trong EnemySpawner.");
        Assert.AreEqual("EnemyData", method.ReturnType.Name, "Kiểu trả về của ModifyEnemyStats phải là EnemyData.");

        LogExecution("Đã xác nhận EnemySpawner có method ModifyEnemyStats với kiểu trả về EnemyData.");
    }

    /// <summary>
    /// Test case: ENEMY_SYSTEM_09_EnemyBase_HasPoolResetAPI
    /// Mô tả: EnemyBase phải có API reset trạng thái khi trả về pool.
    /// Cách hoạt động: Tìm Type EnemyBase, dùng GetMethod tìm OnReturnToPool và TakeDamage (Public). Tìm property IsDead. Assert tất cả không null, log kết quả.
    /// </summary>
    [Test]
    public void ENEMY_SYSTEM_09_EnemyBase_HasPoolResetAPI()
    {
        Type enemyBaseType = FindType("EnemyBase");
        MethodInfo returnToPool = enemyBaseType.GetMethod("OnReturnToPool", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo takeDamage = enemyBaseType.GetMethod("TakeDamage", BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(returnToPool, "Không tìm thấy method OnReturnToPool trong EnemyBase.");
        Assert.IsNotNull(takeDamage, "Không tìm thấy method TakeDamage trong EnemyBase.");

        PropertyInfo isDeadProperty = enemyBaseType.GetProperty("IsDead", BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(isDeadProperty, "Không tìm thấy property IsDead trong EnemyBase.");

        LogExecution("Đã xác nhận API lõi EnemyBase: TakeDamage, OnReturnToPool, IsDead.");
    }

    #endregion

    #region Các hàm hỗ trợ

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly.
    /// Cách hoạt động: Lấy tất cả assembly từ AppDomain, duyệt types tìm type khớp Name hoặc FullName. Assert kiểm tra không null.
    /// </summary>
    private static Type FindType(string typeName)
    {
        Type type = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);
        Assert.IsNotNull(type, $"Không tìm thấy type {typeName}.");
        return type;
    }

    /// <summary>
    /// Đọc giá trị field của object (dùng reflection).
    /// Cách hoạt động: Dùng GetField với BindingFlags tìm FieldInfo, Assert không null, gọi GetValue trả về.
    /// </summary>
    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
    }

    /// <summary>
    /// Set giá trị field của object (dùng reflection).
    /// Cách hoạt động: Dùng GetField với BindingFlags tìm FieldInfo, Assert không null, gọi SetValue gán giá trị mới.
    /// </summary>
    private static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        field.SetValue(target, value);
    }

    #endregion

    #region Hàm hỗ trợ logging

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

    /// <summary>
    /// Ghi log kết quả thực thi từng bước.
    /// Cách hoạt động: Thêm message vào executionDetails, gọi EmitInfo với prefix [Kết quả chạy][ENEMY].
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
    /// Cách hoạt động: Dùng switch-case so khớp testName với các case cố định, trả về mô tả tiếng Việt tương ứng.
    /// </summary>
    private static string GetVietnameseMeaning(string testName)
    {
        switch (testName)
        {
            case "ENEMY_SYSTEM_03_EnemyData_AssignStats_StoresCorrectValues":
                return "Dữ liệu enemy phải lưu đúng các chỉ số cơ bản.";
            case "ENEMY_SYSTEM_11_EnemySpawner_HasModifyEnemyStatsMethod":
                return "EnemySpawner phải có hàm scale stats theo phase.";
            case "ENEMY_SYSTEM_09_EnemyBase_HasPoolResetAPI":
                return "EnemyBase phải có API reset trạng thái khi trả về pool.";
            default:
                return "Kiểm tra thành phần hệ thống Enemy trong EditMode.";
        }
    }

    #endregion
}
