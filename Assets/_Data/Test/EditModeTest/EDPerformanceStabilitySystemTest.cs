using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class EDPerformanceStabilitySystemTest
{
    #region Khai báo biến
    private DateTime testStartTime;
    private readonly List<string> executionDetails = new List<string>();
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
        EmitInfo($"[Bắt đầu][PERF][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][PERF][{testName}] Kiểm tra API hiệu năng và ổn định trong EditMode.");
    }

    /// <summary>
    /// [TearDown] - Hàm dọn dẹp sau mỗi test case.
    /// Mô tả: Log kết quả, log lỗi nếu có, ghi nhận thời gian.
    /// Cách hoạt động: Tính duration = DateTime.UtcNow - testStartTime. Đọc kết quả test, log PASS/FAIL. Nếu FAIL log chi tiết lỗi qua EmitError.
    /// </summary>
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

    #endregion

    #region Các hàm test case chính

    /// <summary>
    /// Test case: PERF_SYSTEM_02_ObjectPoolManager_HasSpawnAndReturnMethods
    /// Mô tả: Hệ thống pool phải có API spawn/return để tái sử dụng object.
    /// Cách hoạt động: Tìm Type ObjectPoolManager, dùng GetMethod tìm SpawnFromPool và ReturnToPool (Public). Assert không null, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: PERF_SYSTEM_05_TowerBuildingSystem_HasModeSwitchMethods
    /// Mô tả: Hệ thống build mode phải có API bật/tắt rõ ràng.
    /// Cách hoạt động: Tìm Type TowerBuildingSystem, dùng GetMethod tìm EnableBuildMode và DisableBuildMode (Public). Assert không null, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: PERF_SYSTEM_07_GameManager_HasReplayLevelMethod
    /// Mô tả: GameManager phải có API replay để kiểm tra độ ổn định nhiều lượt.
    /// Cách hoạt động: Tìm Type GameManager, dùng GetMethod tìm ReplayLevel (Public). Assert không null, log kết quả.
    /// </summary>
    [Test]
    public void PERF_SYSTEM_07_GameManager_HasReplayLevelMethod()
    {
        Type gmType = FindType("GameManager");
        MethodInfo replay = gmType.GetMethod("ReplayLevel", BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(replay, "Không tìm thấy method ReplayLevel.");

        LogExecution("Đã xác nhận GameManager có API ReplayLevel cho luồng stress replay.");
    }

    #endregion

    #region Các hàm hỗ trợ

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly.
    /// Cách hoạt động: Lấy assembly từ AppDomain, duyệt types tìm type khớp Name hoặc FullName. Assert không null.
    /// </summary>
    private static Type FindType(string typeName)
    {
        Type type = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);
        Assert.IsNotNull(type, $"Không tìm thấy type {typeName}.");
        return type;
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
    /// Cách hoạt động: Thêm message vào executionDetails, gọi EmitInfo với prefix [Kết quả chạy][PERF].
    /// </summary>
    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][PERF][{TestContext.CurrentContext.Test.Name}] {message}");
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

    #endregion
}
