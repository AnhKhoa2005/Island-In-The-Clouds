using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class EDPerformanceStabilitySystemTest
{
    private DateTime testStartTime;
    private readonly List<string> executionDetails = new List<string>();

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][PERF][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][PERF][{testName}] Kiểm tra API hiệu năng và ổn định trong EditMode.");
    }

    [TearDown]
    public void TearDown()
    {
        TimeSpan duration = DateTime.UtcNow - testStartTime;
        var result = TestContext.CurrentContext.Result;
        bool isPass = result.Outcome.Status == TestStatus.Passed;

        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][PERF][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][PERF][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][PERF][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    [Test]
    public void PERF_SYSTEM_02_ObjectPoolManager_HasSpawnAndReturnMethods()
    {
        Type poolType = FindType("ObjectPoolManager");
        MethodInfo spawn = poolType.GetMethod("SpawnFromPool", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo ret = poolType.GetMethod("ReturnToPool", BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(spawn, "Không tìm thấy method SpawnFromPool.");
        Assert.IsNotNull(ret, "Không tìm thấy method ReturnToPool.");

        LogExecution("Đã xác nhận ObjectPoolManager có API SpawnFromPool/ReturnToPool.");
    }

    [Test]
    public void PERF_SYSTEM_05_TowerBuildingSystem_HasModeSwitchMethods()
    {
        Type tbsType = FindType("TowerBuildingSystem");
        MethodInfo enable = tbsType.GetMethod("EnableBuildMode", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo disable = tbsType.GetMethod("DisableBuildMode", BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(enable, "Không tìm thấy method EnableBuildMode.");
        Assert.IsNotNull(disable, "Không tìm thấy method DisableBuildMode.");

        LogExecution("Đã xác nhận TowerBuildingSystem có API bật/tắt BuildMode.");
    }

    [Test]
    public void PERF_SYSTEM_07_GameManager_HasReplayLevelMethod()
    {
        Type gmType = FindType("GameManager");
        MethodInfo replay = gmType.GetMethod("ReplayLevel", BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(replay, "Không tìm thấy method ReplayLevel.");

        LogExecution("Đã xác nhận GameManager có API ReplayLevel cho luồng stress replay.");
    }

    private static Type FindType(string typeName)
    {
        Type type = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);
        Assert.IsNotNull(type, $"Không tìm thấy type {typeName}.");
        return type;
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
        EmitInfo($"[Kết quả chạy][PERF][{TestContext.CurrentContext.Test.Name}] {message}");
    }

    private static string GetVietnameseMeaning(string testName)
    {
        switch (testName)
        {
            case "PERF_SYSTEM_02_ObjectPoolManager_HasSpawnAndReturnMethods":
                return "Hệ thống pool phải có API spawn/return để tái sử dụng object.";
            case "PERF_SYSTEM_05_TowerBuildingSystem_HasModeSwitchMethods":
                return "Hệ thống build mode phải có API bật/tắt rõ ràng để test vòng lặp.";
            case "PERF_SYSTEM_07_GameManager_HasReplayLevelMethod":
                return "GameManager phải có API replay để kiểm tra độ ổn định nhiều lượt.";
            default:
                return "Kiểm tra thành phần hệ thống Performance/Stability trong EditMode.";
        }
    }
}
