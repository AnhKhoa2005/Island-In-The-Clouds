using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class EDEnemySystemTest
{
    private DateTime testStartTime;
    private readonly List<string> executionDetails = new List<string>();

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][ENEMY][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][ENEMY][{testName}] Kiểm tra cấu trúc dữ liệu và API lõi của Enemy trong EditMode.");
    }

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

    [Test]
    public void ENEMY_SYSTEM_11_EnemySpawner_HasModifyEnemyStatsMethod()
    {
        Type spawnerType = FindType("EnemySpawner");
        MethodInfo method = spawnerType.GetMethod("ModifyEnemyStats", BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Không tìm thấy method ModifyEnemyStats trong EnemySpawner.");
        Assert.AreEqual("EnemyData", method.ReturnType.Name, "Kiểu trả về của ModifyEnemyStats phải là EnemyData.");

        LogExecution("Đã xác nhận EnemySpawner có method ModifyEnemyStats với kiểu trả về EnemyData.");
    }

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

    private static Type FindType(string typeName)
    {
        Type type = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);
        Assert.IsNotNull(type, $"Không tìm thấy type {typeName}.");
        return type;
    }

    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
    }

    private static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        field.SetValue(target, value);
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
}
