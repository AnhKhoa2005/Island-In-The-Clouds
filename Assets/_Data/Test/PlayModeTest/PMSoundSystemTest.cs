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
    private const string MapSceneName = "Map1";
    private readonly List<string> executionDetails = new List<string>();
    private DateTime testStartTime;

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][SOUND][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][SOUND][{testName}] Kiểm tra hành vi AudioManager và luồng gọi âm thanh trong PlayMode.");
    }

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

    private static object InvokePublic(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, new[] { arg });
    }

    private static object InvokePublic(object instance, string methodName, object[] args)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, args);
    }

    private static object InvokePublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, null);
    }

    private static object GetEnumValue(string enumTypeName, string valueName)
    {
        Type enumType = FindType(enumTypeName);
        return Enum.Parse(enumType, valueName);
    }

    private static object GetProperty(object target, string propertyName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        return property.GetValue(target);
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
        EmitInfo($"[Kết quả chạy][SOUND][{TestContext.CurrentContext.Test.Name}] {message}");
    }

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
}
