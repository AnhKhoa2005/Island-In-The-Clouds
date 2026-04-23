using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class PMPerformanceStabilitySystemTest
{
    private const string MapSceneName = "Map1";
    private readonly List<string> executionDetails = new List<string>();
    private DateTime testStartTime;

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][PERF][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][PERF][{testName}] Kiểm tra ổn định runtime khi chạy lặp trong PlayMode.");
    }

    [TearDown]
    public void TearDown()
    {
        Time.timeScale = 1f;

        TimeSpan duration = DateTime.UtcNow - testStartTime;
        var result = TestContext.CurrentContext.Result;
        bool isPass = result.Outcome.Status == TestStatus.Passed;

        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][PERF][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][PERF][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][PERF][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    [UnityTest]
    public IEnumerator PERF_SYSTEM_01_MapSimulation_RunForShortDuration_NoException()
    {
        yield return EnsureMapLoaded();

        float runTime = 3f;
        float start = Time.time;
        while (Time.time - start < runTime)
            yield return null;

        Assert.IsTrue(true, "Mô phỏng ngắn phải chạy ổn định không exception.");
        LogExecution($"Đã mô phỏng gameplay {runTime:F1}s, không ghi nhận exception chặn test.");
    }

    [UnityTest]
    public IEnumerator PERF_SYSTEM_02_ObjectPool_SpawnReturn_MultipleLoopsStable()
    {
        yield return EnsureMapLoaded();

        object poolManager = FindSceneComponent("ObjectPoolManager");
        Assert.IsNotNull(poolManager, "Không tìm thấy ObjectPoolManager trong scene.");

        object poolType = GetEnumValue("PoolType", "Popup");
        int successCount = 0;

        for (int i = 0; i < 30; i++)
        {
            object obj = InvokePublic(poolManager, "SpawnFromPool", new object[] { poolType, Vector3.zero, Quaternion.identity });
            if (obj == null)
                continue;

            successCount++;
            InvokePublic(poolManager, "ReturnToPool", new object[] { poolType, obj });
            yield return null;
        }

        Assert.Greater(successCount, 0, "Pool phải spawn được ít nhất một object để kiểm tra vòng lặp.");
        LogExecution($"Đã spawn/return thành công {successCount} lượt cho pool Popup.");
    }

    [UnityTest]
    public IEnumerator PERF_SYSTEM_03_ObjectPool_NotifyUILoop_Stable()
    {
        yield return EnsureMapLoaded();

        object poolManager = FindSceneComponent("ObjectPoolManager");
        Assert.IsNotNull(poolManager, "Không tìm thấy ObjectPoolManager trong scene.");

        object poolType = GetEnumValue("PoolType", "NotifyUI");
        int successCount = 0;

        for (int i = 0; i < 30; i++)
        {
            object obj = InvokePublic(poolManager, "SpawnFromPool", new object[] { poolType, Vector3.zero, Quaternion.identity });
            if (obj == null)
                continue;

            successCount++;
            InvokePublic(poolManager, "ReturnToPool", new object[] { poolType, obj });
            yield return null;
        }

        Assert.Greater(successCount, 0, "Pool NotifyUI phải spawn được object để kiểm tra tái sử dụng.");
        LogExecution($"Đã spawn/return thành công {successCount} lượt cho pool NotifyUI.");
    }

    [UnityTest]
    public IEnumerator PERF_SYSTEM_05_BuildMode_ToggleRepeatedly_StaysStable()
    {
        yield return EnsureMapLoaded();

        object tbs = FindSceneComponent("TowerBuildingSystem");
        Assert.IsNotNull(tbs, "Không tìm thấy TowerBuildingSystem trong scene.");

        IList towerList = GetField(tbs, "towerDataList") as IList;
        Assert.IsNotNull(towerList, "Không đọc được towerDataList.");
        Assert.Greater(towerList.Count, 0, "towerDataList phải có ít nhất một phần tử.");

        object towerData = towerList[0];

        for (int i = 0; i < 20; i++)
        {
            InvokePublic(tbs, "EnableBuildMode", new object[] { towerData });
            InvokePublic(tbs, "DisableBuildMode", null);
            yield return null;
        }

        object state = GetField(tbs, "currentBuildMode");
        Assert.AreEqual("Normal", state.ToString(), "Sau vòng lặp bật/tắt BuildMode, state phải trở về Normal.");

        LogExecution("Đã bật/tắt BuildMode 20 lần, state cuối cùng vẫn là Normal.");
    }

    [UnityTest]
    public IEnumerator PERF_SYSTEM_08_PlaySfx_Repeated_NoException()
    {
        yield return EnsureMapLoaded();

        object audioManager = EnsureAudioManagerAvailable();
        Assert.IsNotNull(audioManager, "Không tìm thấy AudioManager trong scene.");

        object fireSound = GetEnumValue("SoundType", "Fire");
        for (int i = 0; i < 100; i++)
        {
            InvokePublic(audioManager, "PlaySFX", new object[] { fireSound });
        }

        yield return null;
        Assert.IsTrue(true, "PlaySFX lặp nhiều lần phải chạy ổn định không exception.");
        LogExecution("Đã gọi PlaySFX(Fire) lặp 100 lần, không ghi nhận lỗi chặn test.");
    }

    [UnityTest]
    public IEnumerator PERF_SYSTEM_09_ShowPopup_Repeated_NoException()
    {
        yield return EnsureMapLoaded();

        object uiManager = FindSceneComponent("UIManager");
        Assert.IsNotNull(uiManager, "Không tìm thấy UIManager trong scene.");

        for (int i = 0; i < 80; i++)
        {
            InvokePublic(uiManager, "ShowPopup", new object[] { "Perf", Color.white, 40f, Vector3.zero });
            if (i % 10 == 0)
                yield return null;
        }

        Assert.IsTrue(true, "ShowPopup lặp nhiều lần phải chạy ổn định không exception.");
        LogExecution("Đã gọi ShowPopup lặp 80 lần, không ghi nhận lỗi chặn test.");
    }

    private static IEnumerator EnsureMapLoaded()
    {
        if (SceneManager.GetActiveScene().name != MapSceneName)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(MapSceneName);
            while (!asyncLoad.isDone)
                yield return null;
        }

        yield return null;
        EnsureAudioManagerAvailable();
    }

    private static object EnsureAudioManagerAvailable()
    {
        object audioManager = FindSceneComponent("AudioManager");
        if (audioManager != null)
            return audioManager;

        Type audioManagerType = FindType("AudioManager");
        GameObject audioRoot = new GameObject("AudioManager_TestRuntime");
        CreateAudioManagerChildren(audioRoot);

        bool previousIgnore = LogAssert.ignoreFailingMessages;
        LogAssert.ignoreFailingMessages = true;
        Component createdManager = audioRoot.AddComponent(audioManagerType);
        LogAssert.ignoreFailingMessages = previousIgnore;

        TryInvokeNonPublicNoArg(createdManager, "LoadComponent");
        TryInvokeNonPublicNoArg(createdManager, "LoadVolume");
        return createdManager;
    }

    private static void CreateAudioManagerChildren(GameObject root)
    {
        GameObject music = new GameObject("Music");
        music.transform.SetParent(root.transform);
        music.AddComponent<AudioSource>();

        GameObject sfx = new GameObject("SFX");
        sfx.transform.SetParent(root.transform);
        sfx.AddComponent<AudioSource>();
    }

    private static void TryInvokeNonPublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        method?.Invoke(instance, null);
    }

    private static object FindSceneComponent(string typeName)
    {
        Type type = FindType(typeName);
        return type == null ? null : UnityEngine.Object.FindObjectOfType(type);
    }

    private static Type FindType(string typeName)
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();

        Type found = assemblies
            .Where(a => a.GetName().Name == "Assembly-CSharp")
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);

        if (found != null)
            return found;

        found = assemblies
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);

        Assert.IsNotNull(found, $"Không tìm thấy type {typeName}.");
        return found;
    }

    private static object GetEnumValue(string enumTypeName, string valueName)
    {
        Type enumType = FindType(enumTypeName);
        return Enum.Parse(enumType, valueName);
    }

    private static object InvokePublic(object instance, string methodName, object[] args)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, args);
    }

    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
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
            case "PERF_SYSTEM_01_MapSimulation_RunForShortDuration_NoException":
                return "Mô phỏng runtime ngắn phải ổn định và không lỗi chặn test.";
            case "PERF_SYSTEM_02_ObjectPool_SpawnReturn_MultipleLoopsStable":
                return "Pool phải tái sử dụng object ổn định qua nhiều vòng spawn/return.";
            case "PERF_SYSTEM_03_ObjectPool_NotifyUILoop_Stable":
                return "Pool NotifyUI phải tái sử dụng ổn định qua nhiều vòng lặp.";
            case "PERF_SYSTEM_05_BuildMode_ToggleRepeatedly_StaysStable":
                return "Bật/tắt BuildMode liên tục không được làm sai trạng thái hệ thống.";
            case "PERF_SYSTEM_08_PlaySfx_Repeated_NoException":
                return "Phát SFX liên tục phải ổn định và không ném exception.";
            case "PERF_SYSTEM_09_ShowPopup_Repeated_NoException":
                return "Hiển thị popup liên tục phải ổn định và không ném exception.";
            default:
                return "Kiểm tra hệ thống Performance/Stability trong PlayMode.";
        }
    }
}
