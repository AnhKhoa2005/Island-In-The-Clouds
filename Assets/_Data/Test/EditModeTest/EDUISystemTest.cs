using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class EDUISystemTest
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
        EmitInfo($"[Bắt đầu][UI][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][UI][{testName}] Kiểm tra API lõi UI trong EditMode.");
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
            EmitInfo($"[Kết quả chạy][UI][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][UI][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][UI][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    #endregion

    #region Các hàm test case chính

    /// <summary>
    /// Test case: UI_SYSTEM_01_UIManager_HasChangeMenuMethod
    /// Mô tả: UIManager phải có API đổi menu và đóng toàn bộ menu.
    /// Cách hoạt động: Tìm Type UIManager, dùng GetMethod tìm ChangeMenu và CloseAllMenus (Public). Assert không null, log kết quả.
    /// </summary>
    [Test]
    public void UI_SYSTEM_01_UIManager_HasChangeMenuMethod()
    {
        Type uiType = FindType("UIManager");
        MethodInfo changeMenu = uiType.GetMethod("ChangeMenu", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo closeAll = uiType.GetMethod("CloseAllMenus", BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(changeMenu, "Không tìm thấy method ChangeMenu trong UIManager.");
        Assert.IsNotNull(closeAll, "Không tìm thấy method CloseAllMenus trong UIManager.");

        LogExecution("Đã xác nhận UIManager có method ChangeMenu và CloseAllMenus.");
    }

    /// <summary>
    /// Test case: UI_SYSTEM_08_PhaseInfo_CanStorePhaseData
    /// Mô tả: PhaseInfo phải lưu đúng dữ liệu phase để cập nhật HUD.
    /// Cách hoạt động: Tạo PhaseInfo, gán phaseNumber=3, totalTime=120, currentTime=5. Đọc lại Assert các giá trị, log kết quả.
    /// </summary>
    [Test]
    public void UI_SYSTEM_08_PhaseInfo_CanStorePhaseData()
    {
        object phaseInfo = Activator.CreateInstance(FindType("PhaseInfo"));
        SetField(phaseInfo, "phaseNumber", 3);
        SetField(phaseInfo, "totalTime", 120f);
        SetField(phaseInfo, "currentTime", 5f);

        Assert.AreEqual(3, Convert.ToInt32(GetField(phaseInfo, "phaseNumber")), "PhaseNumber không lưu đúng.");
        Assert.AreEqual(120f, Convert.ToSingle(GetField(phaseInfo, "totalTime")), 0.0001f, "TotalTime không lưu đúng.");

        LogExecution("Đã lưu dữ liệu PhaseInfo thành công: phase=3, totalTime=120.");
    }

    /// <summary>
    /// Test case: UI_SYSTEM_09_ResultData_CanStoreWinLoseFlags
    /// Mô tả: ResultData phải lưu đúng cờ thắng/thua và next level.
    /// Cách hoạt động: Tạo ResultData, gán isWin=true, hasNextLevel=false. Đọc lại Assert các giá trị, log kết quả.
    /// </summary>
    [Test]
    public void UI_SYSTEM_09_ResultData_CanStoreWinLoseFlags()
    {
        object resultData = Activator.CreateInstance(FindType("ResultData"));
        SetField(resultData, "isWin", true);
        SetField(resultData, "hasNextLevel", false);

        Assert.IsTrue((bool)GetField(resultData, "isWin"), "isWin không được gán đúng.");
        Assert.IsFalse((bool)GetField(resultData, "hasNextLevel"), "hasNextLevel không được gán đúng.");

        LogExecution("Đã gán ResultData: isWin=true, hasNextLevel=false.");
    }

    #endregion

    #region Các hàm hỗ trợ

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly.
    /// Cách hoạt động: Lấy assembly từ AppDomain, duyệt types tìm type khớp. Assert không null.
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
    /// Cách hoạt động: Thêm message vào executionDetails, gọi EmitInfo với prefix [Kết quả chạy][UI].
    /// </summary>
    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][UI][{TestContext.CurrentContext.Test.Name}] {message}");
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
            case "UI_SYSTEM_01_UIManager_HasChangeMenuMethod":
                return "UIManager phải có API đổi menu và đóng toàn bộ menu.";
            case "UI_SYSTEM_08_PhaseInfo_CanStorePhaseData":
                return "PhaseInfo phải lưu đúng dữ liệu phase để cập nhật HUD.";
            case "UI_SYSTEM_09_ResultData_CanStoreWinLoseFlags":
                return "ResultData phải lưu đúng cờ thắng/thua và next level.";
            default:
                return "Kiểm tra thành phần hệ thống UI trong EditMode.";
        }
    }

    #endregion
}
