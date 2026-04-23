using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class EDWinLosePhaseSystemTest
{
    private DateTime testStartTime;
    private readonly List<string> executionDetails = new List<string>();

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][PHASE][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][PHASE][{testName}] Kiểm tra API điều kiện thắng/thua và phase trong EditMode.");
    }

    [TearDown]
    public void TearDown()
    {
        TimeSpan duration = DateTime.UtcNow - testStartTime;
        var result = TestContext.CurrentContext.Result;
        bool isPass = result.Outcome.Status == TestStatus.Passed;

        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][PHASE][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][PHASE][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][PHASE][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    [Test]
    public void PHASE_SYSTEM_01_EnemySpawner_HasPrepareAndNotifyMethods()
    {
        Type spawnerType = FindType("EnemySpawner");
        MethodInfo prepare = spawnerType.GetMethod("PrepareFirstPhase", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo notify = spawnerType.GetMethod("NotifyStartPhase", BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(prepare, "Không tìm thấy method PrepareFirstPhase.");
        Assert.IsNotNull(notify, "Không tìm thấy method NotifyStartPhase.");

        LogExecution("Đã xác nhận EnemySpawner có hàm chuẩn bị phase và thông báo phase.");
    }

    [Test]
    public void PHASE_SYSTEM_11_GameManager_HasReplayAndNextLevelMethods()
    {
        Type gmType = FindType("GameManager");
        MethodInfo replay = gmType.GetMethod("ReplayLevel", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo next = gmType.GetMethod("NextLevel", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo check = gmType.GetMethod("CheckGameOver", BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(replay, "Không tìm thấy method ReplayLevel.");
        Assert.IsNotNull(next, "Không tìm thấy method NextLevel.");
        Assert.IsNotNull(check, "Không tìm thấy method CheckGameOver.");

        LogExecution("Đã xác nhận GameManager có ReplayLevel, NextLevel, CheckGameOver.");
    }

    [Test]
    public void PHASE_SYSTEM_02_Phase_CanStoreDurationAndPhaseNumber()
    {
        object phase = Activator.CreateInstance(FindType("Phase"));
        SetField(phase, "phaseNumber", 2);
        SetField(phase, "duration", 45f);

        Assert.AreEqual(2, Convert.ToInt32(GetField(phase, "phaseNumber")), "phaseNumber không đúng.");
        Assert.AreEqual(45f, Convert.ToSingle(GetField(phase, "duration")), 0.0001f, "duration không đúng.");

        LogExecution("Đã gán dữ liệu Phase thành công: phaseNumber=2, duration=45.");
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
        EmitInfo($"[Kết quả chạy][PHASE][{TestContext.CurrentContext.Test.Name}] {message}");
    }

    private static string GetVietnameseMeaning(string testName)
    {
        switch (testName)
        {
            case "PHASE_SYSTEM_01_EnemySpawner_HasPrepareAndNotifyMethods":
                return "EnemySpawner phải có luồng chuẩn bị và thông báo phase.";
            case "PHASE_SYSTEM_11_GameManager_HasReplayAndNextLevelMethods":
                return "GameManager phải có API replay và chuyển màn kế tiếp.";
            case "PHASE_SYSTEM_02_Phase_CanStoreDurationAndPhaseNumber":
                return "Dữ liệu Phase phải lưu đúng số đợt và thời lượng.";
            default:
                return "Kiểm tra thành phần hệ thống Win/Lose và Phase trong EditMode.";
        }
    }
}
