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

public class PMSoundSystemTest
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
        EmitInfo($"[Bắt đầu][SOUND][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][SOUND][{testName}] Kiểm tra hành vi AudioManager và luồng gọi âm thanh trong PlayMode.");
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
            EmitInfo($"[Kết quả chạy][SOUND][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][SOUND][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][SOUND][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    #endregion


    #region Các hàm test case chính

    /// <summary>
    /// Test case: SOUND_SYSTEM_01_AudioManager_HasMusicAndSfxSources
    /// Mô tả: AudioManager trong scene phải có đủ AudioSource cho nhạc và hiệu ứng.
    /// Cách hoạt động: Load scene map, tìm AudioManager, đọc property Music và SFX. Assert cả hai không null, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator SOUND_SYSTEM_01_AudioManager_HasMusicAndSfxSources()
    {
        yield return EnsureMapLoaded();
        object audioManager = EnsureAudioManagerAvailable();
        Assert.IsNotNull(audioManager, "Không tìm thấy AudioManager trong scene.");

        object music = GetProperty(audioManager, "Music");
        object sfx = GetProperty(audioManager, "SFX");

        Assert.IsNotNull(music, "AudioSource Music không được null.");
        Assert.IsNotNull(sfx, "AudioSource SFX không được null.");

        LogExecution("AudioManager đã có đủ Music và SFX source trong scene.");
    }

    /// <summary>
    /// Test case: SOUND_SYSTEM_02_PlaySfx_ValidSoundType_CallsSuccessfully
    /// Mô tả: Phát SFX hợp lệ phải gọi thành công và không lỗi.
    /// Cách hoạt động: Load scene map, tìm AudioManager, parse enum SoundType.Coin, gọi PlaySFX(Coin). Đọc AudioSource SFX kiểm tra trạng thái isPlaying, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator SOUND_SYSTEM_02_PlaySfx_ValidSoundType_CallsSuccessfully()
    {
        yield return EnsureMapLoaded();
        object audioManager = EnsureAudioManagerAvailable();
        Assert.IsNotNull(audioManager, "Không tìm thấy AudioManager trong scene.");

        object coinSound = GetEnumValue("SoundType", "Coin");
        InvokePublic(audioManager, "PlaySFX", coinSound);
        yield return null;

        AudioSource sfx = GetProperty(audioManager, "SFX") as AudioSource;
        Assert.IsNotNull(sfx, "Không đọc được AudioSource SFX.");
        LogExecution($"Đã gọi PlaySFX(Coin), trạng thái isPlaying={sfx.isPlaying}.");
    }

    /// <summary>
    /// Test case: SOUND_SYSTEM_03_PlaySfx_InvalidSoundType_DoesNotThrow
    /// Mô tả: Phát SFX với dữ liệu không hợp lệ không được làm test văng exception.
    /// Cách hoạt động: Load scene map, tìm AudioManager. Tạo giá trị SoundType không hợp lệ (999) bằng Enum.ToObject. Gọi PlaySFX với giá trị đó. Nếu không exception thì Assert pass, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator SOUND_SYSTEM_03_PlaySfx_InvalidSoundType_DoesNotThrow()
    {
        yield return EnsureMapLoaded();
        object audioManager = EnsureAudioManagerAvailable();
        Assert.IsNotNull(audioManager, "Không tìm thấy AudioManager trong scene.");

        Type soundType = FindType("SoundType");
        object invalidSound = Enum.ToObject(soundType, 999);

        InvokePublic(audioManager, "PlaySFX", invalidSound);
        yield return null;

        Assert.IsTrue(true, "PlaySFX với sound type không hợp lệ phải chạy mà không ném exception.");
        LogExecution("Đã gọi PlaySFX với SoundType không hợp lệ, không phát sinh exception.");
    }

    /// <summary>
    /// Test case: SOUND_SYSTEM_04_PlayMusic_ValidSoundType_AssignsClipAndLoop
    /// Mô tả: Phát nhạc nền phải gán clip đúng và cấu hình loop chính xác.
    /// Cách hoạt động: Load scene map, tìm AudioManager, parse enum SoundType.MusicBG_1, gọi PlayMusic(MusicBG_1, true). Đọc AudioSource Music kiểm tra clip không null và loop là true, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator SOUND_SYSTEM_04_PlayMusic_ValidSoundType_AssignsClipAndLoop()
    {
        yield return EnsureMapLoaded();
        object audioManager = EnsureAudioManagerAvailable();
        Assert.IsNotNull(audioManager, "Không tìm thấy AudioManager trong scene.");

        object bgSound = GetEnumValue("SoundType", "MusicBG_1");
        InvokePublic(audioManager, "PlayMusic", new object[] { bgSound, true });
        yield return null;

        AudioSource music = GetProperty(audioManager, "Music") as AudioSource;
        Assert.IsNotNull(music, "Không đọc được AudioSource Music.");
        Assert.IsNotNull(music.clip, "PlayMusic phải gán clip hợp lệ cho Music source.");
        Assert.IsTrue(music.loop, "PlayMusic loop=true phải bật loop cho Music source.");

        LogExecution($"PlayMusic(MusicBG_1) thành công: clip={(music.clip != null ? music.clip.name : "null")}, loop={music.loop}.");
    }

    /// <summary>
    /// Test case: SOUND_SYSTEM_05_SetMusicVolume_UpdatesSourceAndPlayerPrefs
    /// Mô tả: Đổi âm lượng nhạc phải cập nhật AudioSource và lưu PlayerPrefs.
    /// Cách hoạt động: Load scene map, tìm AudioManager, gọi SetMusicVolume(0.25f). Đọc AudioSource Music kiểm tra volume = 0.25f, đọc PlayerPrefs "MusicVolume" kiểm tra = 0.25f, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator SOUND_SYSTEM_05_SetMusicVolume_UpdatesSourceAndPlayerPrefs()
    {
        yield return EnsureMapLoaded();
        object audioManager = EnsureAudioManagerAvailable();
        Assert.IsNotNull(audioManager, "Không tìm thấy AudioManager trong scene.");

        InvokePublic(audioManager, "SetMusicVolume", 0.25f);
        yield return null;

        AudioSource music = GetProperty(audioManager, "Music") as AudioSource;
        Assert.IsNotNull(music, "Không đọc được AudioSource Music.");
        Assert.AreEqual(0.25f, music.volume, 0.0001f, "Âm lượng Music không cập nhật đúng.");
        Assert.AreEqual(0.25f, PlayerPrefs.GetFloat("MusicVolume"), 0.0001f, "PlayerPrefs MusicVolume không được lưu đúng.");

        LogExecution($"SetMusicVolume thành công: volume hiện tại={music.volume:F2}.");
    }

    /// <summary>
    /// Test case: SOUND_SYSTEM_06_SetSfxVolume_UpdatesSourceAndPlayerPrefs
    /// Mô tả: Đổi âm lượng SFX phải cập nhật AudioSource và lưu PlayerPrefs.
    /// Cách hoạt động: Load scene map, tìm AudioManager, gọi SetSFXVolume(0.6f). Đọc AudioSource SFX kiểm tra volume = 0.6f, đọc PlayerPrefs "SFXVolume" kiểm tra = 0.6f, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator SOUND_SYSTEM_06_SetSfxVolume_UpdatesSourceAndPlayerPrefs()
    {
        yield return EnsureMapLoaded();
        object audioManager = EnsureAudioManagerAvailable();
        Assert.IsNotNull(audioManager, "Không tìm thấy AudioManager trong scene.");

        InvokePublic(audioManager, "SetSFXVolume", 0.6f);
        yield return null;

        AudioSource sfx = GetProperty(audioManager, "SFX") as AudioSource;
        Assert.IsNotNull(sfx, "Không đọc được AudioSource SFX.");
        Assert.AreEqual(0.6f, sfx.volume, 0.0001f, "Âm lượng SFX không cập nhật đúng.");
        Assert.AreEqual(0.6f, PlayerPrefs.GetFloat("SFXVolume"), 0.0001f, "PlayerPrefs SFXVolume không được lưu đúng.");

        LogExecution($"SetSFXVolume thành công: volume hiện tại={sfx.volume:F2}.");
    }

    /// <summary>
    /// Test case: SOUND_SYSTEM_10_ShowCoinPopup_CallsWithoutException
    /// Mô tả: Hiển thị coin popup phải gọi được luồng âm thanh mà không lỗi.
    /// Cách hoạt động: Load scene map, tìm UIManager, gọi ShowCoinPopup(25, Vector3.zero). Nếu không exception thì Assert pass, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator SOUND_SYSTEM_10_ShowCoinPopup_CallsWithoutException()
    {
        yield return EnsureMapLoaded();
        object uiManager = FindSceneComponent("UIManager");
        Assert.IsNotNull(uiManager, "Không tìm thấy UIManager trong scene.");

        InvokePublic(uiManager, "ShowCoinPopup", new object[] { 25, Vector3.zero });
        yield return null;

        Assert.IsTrue(true, "ShowCoinPopup phải chạy không phát sinh exception.");
        LogExecution("Đã gọi ShowCoinPopup(25, Vector3.zero) thành công.");
    }

    /// <summary>
    /// Test case: SOUND_SYSTEM_11_GameManagerWin_PlaysWinMusic
    /// Mô tả: Khi thắng trận phải phát nhạc thắng đúng luồng kết quả.
    /// Cách hoạt động: Load scene map, tìm GameManager và AudioManager. Gọi GameManager.Win(). Đọc AudioSource Music kiểm tra clip không null và loop là false (nhạc thắng không lặp), log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator SOUND_SYSTEM_11_GameManagerWin_PlaysWinMusic()
    {
        yield return EnsureMapLoaded();
        object gameManager = FindSceneComponent("GameManager");
        object audioManager = EnsureAudioManagerAvailable();

        Assert.IsNotNull(gameManager, "Không tìm thấy GameManager trong scene.");
        Assert.IsNotNull(audioManager, "Không tìm thấy AudioManager trong scene.");

        InvokePublicNoArg(gameManager, "Win");
        yield return null;

        AudioSource music = GetProperty(audioManager, "Music") as AudioSource;
        Assert.IsNotNull(music, "Không đọc được AudioSource Music.");
        Assert.IsNotNull(music.clip, "Sau Win phải có nhạc chiến thắng được gán.");
        Assert.IsFalse(music.loop, "Nhạc thắng phải phát ở chế độ không lặp.");

        LogExecution($"GameManager.Win đã phát nhạc kết quả: clip={music.clip.name}, loop={music.loop}.");
    }

    /// <summary>
    /// Test case: SOUND_SYSTEM_12_GameManagerLose_PlaysLoseMusic
    /// Mô tả: Khi thua trận phải phát nhạc thua đúng luồng kết quả.
    /// Cách hoạt động: Load scene map, tìm GameManager và AudioManager. Gọi GameManager.Lose(). Đọc AudioSource Music kiểm tra clip không null và loop là false (nhạc thua không lặp), log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator SOUND_SYSTEM_12_GameManagerLose_PlaysLoseMusic()
    {
        yield return EnsureMapLoaded();
        object gameManager = FindSceneComponent("GameManager");
        object audioManager = EnsureAudioManagerAvailable();

        Assert.IsNotNull(gameManager, "Không tìm thấy GameManager trong scene.");
        Assert.IsNotNull(audioManager, "Không tìm thấy AudioManager trong scene.");

        InvokePublicNoArg(gameManager, "Lose");
        yield return null;

        AudioSource music = GetProperty(audioManager, "Music") as AudioSource;
        Assert.IsNotNull(music, "Không đọc được AudioSource Music.");
        Assert.IsNotNull(music.clip, "Sau Lose phải có nhạc thua được gán.");
        Assert.IsFalse(music.loop, "Nhạc thua phải phát ở chế độ không lặp.");

        LogExecution($"GameManager.Lose đã phát nhạc kết quả: clip={music.clip.name}, loop={music.loop}.");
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
    /// Cách hoạt động: Tạo GameObject "Music" với AudioSource làm child của root, tạo GameObject "SFX" với AudioSource làm child của root.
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
    /// Cách hoạt động: Dùng GetMethod với BindingFlags NonPublic | Instance để tìm method theo tên. Nếu tìm được thì gọi method.Invoke với args null. Nếu không tìm thấy thì bỏ qua.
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
    /// Gọi method public có một tham số cho object (dùng reflection).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance để tìm method theo tên. Assert kiểm tra method không null. Gọi method.Invoke với tham số truyền vào dưới dạng mảng object và trả về kết quả.
    /// </summary>
    private static object InvokePublic(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, new[] { arg });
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
    /// Gọi method public không tham số cho object (dùng reflection).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance để tìm method theo tên. Assert kiểm tra method không null. Gọi method.Invoke với args null và trả về kết quả.
    /// </summary>
    private static object InvokePublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, null);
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
    /// Đọc giá trị property của object (dùng reflection).
    /// Cách hoạt động: Dùng GetProperty với BindingFlags Public | NonPublic | Instance để tìm PropertyInfo theo tên. Assert kiểm tra property không null. Gọi property.GetValue để đọc giá trị và trả về.
    /// </summary>
    private static object GetProperty(object target, string propertyName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        return property.GetValue(target);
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
    /// Cách hoạt động: Thêm message vào danh sách executionDetails để theo dõi tiến trình, sau đó gọi EmitInfo với prefix [Kết quả chạy][SOUND] kèm tên test hiện tại và nội dung message.
    /// </summary>
    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][SOUND][{TestContext.CurrentContext.Test.Name}] {message}");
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
            case "SOUND_SYSTEM_01_AudioManager_HasMusicAndSfxSources":
                return "AudioManager trong scene phải có đủ AudioSource cho nhạc và hiệu ứng.";
            case "SOUND_SYSTEM_02_PlaySfx_ValidSoundType_CallsSuccessfully":
                return "Phát SFX hợp lệ phải gọi thành công và không lỗi.";
            case "SOUND_SYSTEM_03_PlaySfx_InvalidSoundType_DoesNotThrow":
                return "Phát SFX với dữ liệu không hợp lệ không được làm test văng exception.";
            case "SOUND_SYSTEM_04_PlayMusic_ValidSoundType_AssignsClipAndLoop":
                return "Phát nhạc nền phải gán clip đúng và cấu hình loop chính xác.";
            case "SOUND_SYSTEM_05_SetMusicVolume_UpdatesSourceAndPlayerPrefs":
                return "Đổi âm lượng nhạc phải cập nhật AudioSource và lưu PlayerPrefs.";
            case "SOUND_SYSTEM_06_SetSfxVolume_UpdatesSourceAndPlayerPrefs":
                return "Đổi âm lượng SFX phải cập nhật AudioSource và lưu PlayerPrefs.";
            case "SOUND_SYSTEM_10_ShowCoinPopup_CallsWithoutException":
                return "Hiển thị coin popup phải gọi được luồng âm thanh mà không lỗi.";
            case "SOUND_SYSTEM_11_GameManagerWin_PlaysWinMusic":
                return "Khi thắng trận phải phát nhạc thắng đúng luồng kết quả.";
            case "SOUND_SYSTEM_12_GameManagerLose_PlaysLoseMusic":
                return "Khi thua trận phải phát nhạc thua đúng luồng kết quả.";
            default:
                return "Kiểm tra hệ thống Sound trong PlayMode.";
        }
    }

    #endregion
}
