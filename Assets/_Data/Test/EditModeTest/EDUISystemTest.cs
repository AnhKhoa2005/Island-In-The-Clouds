using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class EDUISystemTest
{
    private DateTime testStartTime;
    private readonly List<string> executionDetails = new List<string>();

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][UI][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][UI][{testName}] Kiểm tra API lõi UI trong EditMode.");
    }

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
        EmitInfo($"[Kết quả chạy][UI][{TestContext.CurrentContext.Test.Name}] {message}");
    }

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
}
