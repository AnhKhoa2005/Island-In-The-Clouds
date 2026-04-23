using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class EDSoundSystemTest
{
    private DateTime testStartTime;
    private readonly List<string> executionDetails = new List<string>();

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][SOUND][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][SOUND][{testName}] Kiểm tra API và enum âm thanh trong EditMode.");
    }

    [TearDown]
    public void TearDown()
    {
        TimeSpan duration = DateTime.UtcNow - testStartTime;
        var result = TestContext.CurrentContext.Result;
        bool isPass = result.Outcome.Status == TestStatus.Passed;

        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][SOUND][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][SOUND][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][SOUND][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    [Test]
    public void SOUND_SYSTEM_01_AudioManager_HasCorePlayMethods()
    {
        Type audioType = FindType("AudioManager");
        MethodInfo playMusic = audioType.GetMethod("PlayMusic", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo playSfx = audioType.GetMethod("PlaySFX", BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(playMusic, "Không tìm thấy method PlayMusic.");
        Assert.IsNotNull(playSfx, "Không tìm thấy method PlaySFX.");

        LogExecution("Đã xác nhận AudioManager có PlayMusic và PlaySFX.");
    }

    [Test]
    public void SOUND_SYSTEM_05_AudioManager_HasVolumeMethods()
    {
        Type audioType = FindType("AudioManager");
        MethodInfo setMusic = audioType.GetMethod("SetMusicVolume", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo setSfx = audioType.GetMethod("SetSFXVolume", BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(setMusic, "Không tìm thấy method SetMusicVolume.");
        Assert.IsNotNull(setSfx, "Không tìm thấy method SetSFXVolume.");

        LogExecution("Đã xác nhận AudioManager có API chỉnh âm lượng nhạc và SFX.");
    }

    [Test]
    public void SOUND_SYSTEM_13_SoundType_HasTowerAndSkillValues()
    {
        Type soundType = FindType("SoundType");
        Array values = Enum.GetValues(soundType);
        List<string> names = values.Cast<object>().Select(v => v.ToString()).ToList();

        Assert.Contains("Fire", names, "SoundType thiếu giá trị Fire.");
        Assert.Contains("BuildTower", names, "SoundType thiếu giá trị BuildTower.");
        Assert.Contains("Bombardment", names, "SoundType thiếu giá trị Bombardment.");
        Assert.Contains("Explosion", names, "SoundType thiếu giá trị Explosion.");

        LogExecution("Đã xác nhận SoundType chứa Fire, BuildTower, Bombardment, Explosion.");
    }

    private static Type FindType(string typeName)
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();

        Type type = assemblies
            .Where(a => a.GetName().Name == "Assembly-CSharp")
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);

        if (type != null)
            return type;

        type = assemblies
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
        EmitInfo($"[Kết quả chạy][SOUND][{TestContext.CurrentContext.Test.Name}] {message}");
    }

    private static string GetVietnameseMeaning(string testName)
    {
        switch (testName)
        {
            case "SOUND_SYSTEM_01_AudioManager_HasCorePlayMethods":
                return "AudioManager phải có API phát nhạc và hiệu ứng.";
            case "SOUND_SYSTEM_05_AudioManager_HasVolumeMethods":
                return "AudioManager phải có API chỉnh âm lượng nhạc và SFX.";
            case "SOUND_SYSTEM_13_SoundType_HasTowerAndSkillValues":
                return "Enum âm thanh phải có đủ key cho bắn trụ và skill effect.";
            default:
                return "Kiểm tra thành phần hệ thống Sound trong EditMode.";
        }
    }
}
