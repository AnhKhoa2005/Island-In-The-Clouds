using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class EDWinLosePhaseSystemTest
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
        EmitInfo($"[Bắt đầu][PHASE][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][PHASE][{testName}] Kiểm tra API điều kiện thắng/thua và phase trong EditMode.");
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

        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][PHASE][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][PHASE][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][PHASE][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    #endregion

    #region Các hàm test case chính

    /// <summary>
    /// Test case: PHASE_SYSTEM_01_EnemySpawner_HasPrepareAndNotifyMethods
    /// Mô tả: EnemySpawner phải có luồng chuẩn bị và thông báo phase.
    /// Cách hoạt động: Tìm Type EnemySpawner, dùng GetMethod tìm PrepareFirstPhase (Public) và NotifyStartPhase (NonPublic). Assert không null, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: PHASE_SYSTEM_11_GameManager_HasReplayAndNextLevelMethods
    /// Mô tả: GameManager phải có API replay và chuyển màn kế tiếp.
    /// Cách hoạt động: Tìm Type GameManager, dùng GetMethod tìm ReplayLevel, NextLevel, CheckGameOver (Public). Assert không null, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: PHASE_SYSTEM_02_Phase_CanStoreDurationAndPhaseNumber
    /// Mô tả: Dữ liệu Phase phải lưu đúng số đợt và thời lượng.
    /// Cách hoạt động: Tạo Phase, gán phaseNumber=2, duration=45. Đọc lại Assert các giá trị, log kết quả.
    /// </summary>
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

    #endregion

    #region Các hàm hỗ trợ

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly.
    /// Cách hoạt động: Lấy assembly từ AppDomain, duyệt types tìm khớp. Assert không null.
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
    /// Đọc giá trị field của object.
    /// Cách hoạt động: Dùng GetField với BindingFlags tìm FieldInfo, Assert không null, gọi GetValue trả về.
    /// </summary>
    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
    }

    /// <summary>
    /// Set giá trị field của object.
    /// Cách hoạt động: Dùng GetField với BindingFlags tìm FieldInfo, Assert không null, gọi SetValue gán giá trị.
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
    /// Cách hoạt động: Thêm message vào executionDetails, gọi EmitInfo với prefix [Kết quả chạy][PHASE].
    /// </summary>
    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][PHASE][{TestContext.CurrentContext.Test.Name}] {message}");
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

    #endregion
}
