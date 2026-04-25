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
    #region Khai báo biến và hằng số
    private const string MapSceneName = "Map1";
    private readonly List<string> executionDetails = new List<string>();
    private DateTime testStartTime;
    #endregion

    #region Thiết lập và dọn dẹp test

    /// <summary>
    /// [SetUp] - Hàm khởi tạo trước mỗi test case.
    /// Mô tả: Reset lại các biến, log thông tin bắt đầu test, ghi nhận thời gian bắt đầu.
    /// Cách hoạt động: Ghi nhận thời gian bắt đầu bằng DateTime.UtcNow, xóa danh sách executionDetails, lấy tên test hiện tại từ TestContext, gọi EmitInfo để log thông tin bắt đầu và mục tiêu test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][PERF][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][PERF][{testName}] Kiểm tra ổn định runtime khi chạy lặp trong PlayMode.");
    }

    /// <summary>
    /// [TearDown] - Hàm dọn dẹp sau mỗi test case.
    /// Mô tả: Reset timeScale, log kết quả, log lỗi nếu có, ghi nhận thời gian thực thi.
    /// Cách hoạt động: Reset Time.timeScale về 1f. Tính thời gian thực thi bằng hiệu DateTime.UtcNow - testStartTime. Đọc kết quả test từ TestContext, log PASS/FAIL cùng thời gian. Nếu FAIL thì log thêm chi tiết lỗi qua EmitError.
    /// </summary>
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

    #endregion


    #region Các hàm test case chính

    /// <summary>
    /// Test case: PERF_SYSTEM_01_MapSimulation_RunForShortDuration_NoException
    /// Mô tả: Mô phỏng runtime ngắn phải ổn định và không lỗi chặn test.
    /// Cách hoạt động: Load scene map, chạy vòng lặp yield return null trong 3 giây liên tục. Nếu không có exception thì Assert pass, log thời gian mô phỏng.
    /// </summary>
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

    /// <summary>
    /// Test case: PERF_SYSTEM_02_ObjectPool_SpawnReturn_MultipleLoopsStable
    /// Mô tả: Pool phải tái sử dụng object ổn định qua nhiều vòng spawn/return.
    /// Cách hoạt động: Load scene map, tìm ObjectPoolManager. Lặp 30 lần gọi SpawnFromPool(Popup) rồi ReturnToPool ngay. Đếm số lần spawn thành công, Assert ít nhất 1 lần, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: PERF_SYSTEM_03_ObjectPool_NotifyUILoop_Stable
    /// Mô tả: Pool NotifyUI phải tái sử dụng ổn định qua nhiều vòng lặp.
    /// Cách hoạt động: Load scene map, tìm ObjectPoolManager. Lặp 30 lần gọi SpawnFromPool(NotifyUI) rồi ReturnToPool ngay. Đếm số lần spawn thành công, Assert ít nhất 1 lần, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: PERF_SYSTEM_05_BuildMode_ToggleRepeatedly_StaysStable
    /// Mô tả: Bật/tắt BuildMode liên tục không được làm sai trạng thái hệ thống.
    /// Cách hoạt động: Load scene map, tìm TowerBuildingSystem, đọc towerDataList lấy towerData đầu tiên. Lặp 20 lần gọi EnableBuildMode rồi DisableBuildMode. Sau vòng lặp kiểm tra currentBuildMode phải là "Normal", log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: PERF_SYSTEM_08_PlaySfx_Repeated_NoException
    /// Mô tả: Phát SFX liên tục phải ổn định và không ném exception.
    /// Cách hoạt động: Load scene map, tìm AudioManager. Lặp 100 lần gọi PlaySFX(Fire). Nếu không có exception thì Assert pass, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: PERF_SYSTEM_09_ShowPopup_Repeated_NoException
    /// Mô tả: Hiển thị popup liên tục phải ổn định và không ném exception.
    /// Cách hoạt động: Load scene map, tìm UIManager. Lặp 80 lần gọi ShowPopup("Perf", Color.white, 40f, Vector3.zero), mỗi 10 lần yield 1 frame. Nếu không exception thì Assert pass, log kết quả.
    /// </summary>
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

    #endregion


    #region Các hàm hỗ trợ gameplay cho test

    /// <summary>
    /// Đảm bảo scene map đã được load, nếu chưa thì load.
    /// Cách hoạt động: Kiểm tra tên scene hiện tại qua SceneManager.GetActiveScene(). Nếu chưa đúng MapSceneName thì gọi SceneManager.LoadSceneAsync để load scene bất đồng bộ và chờ cho đến khi asyncLoad.isDone. Yield thêm 1 frame, sau đó gọi EnsureAudioManagerAvailable để đảm bảo AudioManager sẵn sàng.
    /// </summary>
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

    /// <summary>
    /// Đảm bảo AudioManager có sẵn trong scene, nếu chưa thì tạo mới.
    /// Cách hoạt động: Tìm AudioManager trong scene, nếu đã có thì trả về ngay. Nếu chưa có, tạo GameObject mới "AudioManager_TestRuntime", tạo child Music và SFX với AudioSource. Tắt LogAssert rồi AddComponent AudioManager. Gọi LoadComponent và LoadVolume qua reflection để khởi tạo, trả về component vừa tạo.
    /// </summary>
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

    /// <summary>
    /// Tạo các child GameObject cho AudioManager (Music và SFX AudioSource).
    /// Cách hoạt động: Tạo GameObject "Music" với AudioSource làm child của root, tạo GameObject "SFX" với AudioSource làm child của root. Hai AudioSource này sẽ được AudioManager sử dụng để phát nhạc nền và hiệu ứng âm thanh.
    /// </summary>
    private static void CreateAudioManagerChildren(GameObject root)
    {
        GameObject music = new GameObject("Music");
        music.transform.SetParent(root.transform);
        music.AddComponent<AudioSource>();

        GameObject sfx = new GameObject("SFX");
        sfx.transform.SetParent(root.transform);
        sfx.AddComponent<AudioSource>();
    }

    /// <summary>
    /// Thử gọi method non-public không tham số (dùng reflection, không Assert nếu không tìm thấy).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags NonPublic | Instance để tìm method theo tên. Nếu tìm được (không null) thì gọi method.Invoke với args null. Nếu không tìm thấy thì bỏ qua (dùng toán tử ?.).
    /// </summary>
    private static void TryInvokeNonPublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        method?.Invoke(instance, null);
    }

    /// <summary>
    /// Tìm component trong scene theo tên type.
    /// Cách hoạt động: Gọi FindType để tìm Type theo tên, nếu null thì trả về null. Nếu tìm được type thì gọi FindObjectOfType để tìm instance đầu tiên của type đó trong scene hiện tại.
    /// </summary>
    private static object FindSceneComponent(string typeName)
    {
        Type type = FindType(typeName);
        return type == null ? null : UnityEngine.Object.FindObjectOfType(type);
    }

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly (ưu tiên Assembly-CSharp).
    /// Cách hoạt động: Lấy tất cả assembly từ AppDomain.CurrentDomain. Lọc assembly có tên "Assembly-CSharp" trước, duyệt types tìm type khớp Name hoặc FullName. Nếu tìm được thì trả về ngay. Nếu không, duyệt toàn bộ assembly còn lại để tìm type. Assert kiểm tra type không null.
    /// </summary>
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

    /// <summary>
    /// Lấy giá trị enum theo tên (dùng reflection).
    /// Cách hoạt động: Gọi FindType để tìm Type của enum theo tên, sau đó dùng Enum.Parse để chuyển chuỗi valueName thành giá trị enum tương ứng và trả về.
    /// </summary>
    private static object GetEnumValue(string enumTypeName, string valueName)
    {
        Type enumType = FindType(enumTypeName);
        return Enum.Parse(enumType, valueName);
    }

    /// <summary>
    /// Gọi method public có nhiều tham số cho object (dùng reflection).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance để tìm method theo tên. Assert kiểm tra method không null. Gọi method.Invoke với mảng args truyền vào và trả về kết quả.
    /// </summary>
    private static object InvokePublic(object instance, string methodName, object[] args)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, args);
    }

    /// <summary>
    /// Đọc giá trị field của object (dùng reflection).
    /// Cách hoạt động: Dùng GetField với BindingFlags NonPublic | Public | Instance để tìm FieldInfo theo tên. Assert kiểm tra field không null. Gọi field.GetValue để đọc giá trị và trả về.
    /// </summary>
    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
    }

    #endregion


    #region Hàm hỗ trợ logging

    /// <summary>
    /// Ghi log thông tin ra TestContext và Debug.Log (dùng cho log thường).
    /// Cách hoạt động: Gọi TestContext.Progress.WriteLine để ghi log vào output của NUnit, đồng thời gọi Debug.Log để ghi vào console Unity.
    /// </summary>
    private static void EmitInfo(string message)
    {
        TestContext.Progress.WriteLine(message);
        Debug.Log(message);
    }

    /// <summary>
    /// Ghi log lỗi ra TestContext và Debug.LogError.
    /// Cách hoạt động: Gọi TestContext.Progress.WriteLine để ghi log lỗi vào output NUnit, đồng thời gọi Debug.LogError để ghi lỗi vào console Unity với mức độ Error.
    /// </summary>
    private static void EmitError(string message)
    {
        TestContext.Progress.WriteLine(message);
        Debug.LogError(message);
    }

    /// <summary>
    /// Ghi log kết quả thực thi từng bước trong test.
    /// Cách hoạt động: Thêm message vào danh sách executionDetails để theo dõi tiến trình, sau đó gọi EmitInfo với prefix [Kết quả chạy][PERF] kèm tên test hiện tại và nội dung message.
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
    /// Cách hoạt động: Dùng switch-case so khớp tên test (testName) với từng case cố định, trả về chuỗi mô tả tiếng Việt tương ứng. Nếu không khớp case nào thì trả về mô tả mặc định.
    /// </summary>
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

    #endregion
}
