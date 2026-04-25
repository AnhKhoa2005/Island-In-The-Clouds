using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class EDSoundSystemTest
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
        EmitInfo($"[Bắt đầu][SOUND][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][SOUND][{testName}] Kiểm tra API và enum âm thanh trong EditMode.");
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
            EmitInfo($"[Kết quả chạy][SOUND][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][SOUND][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][SOUND][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    #endregion

    #region Các hàm test case chính

    /// <summary>
    /// Test case: SOUND_SYSTEM_01_AudioManager_HasCorePlayMethods
    /// Mô tả: AudioManager phải có API phát nhạc và hiệu ứng.
    /// Cách hoạt động: Tìm Type AudioManager, dùng GetMethod tìm PlayMusic và PlaySFX (Public). Assert không null, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: SOUND_SYSTEM_05_AudioManager_HasVolumeMethods
    /// Mô tả: AudioManager phải có API chỉnh âm lượng nhạc và SFX.
    /// Cách hoạt động: Tìm Type AudioManager, dùng GetMethod tìm SetMusicVolume và SetSFXVolume (Public). Assert không null, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: SOUND_SYSTEM_13_SoundType_HasTowerAndSkillValues
    /// Mô tả: Enum âm thanh phải có đủ key cho bắn trụ và skill effect.
    /// Cách hoạt động: Tìm Type SoundType, lấy Enum.GetValues, kiểm tra chứa Fire, BuildTower, Bombardment, Explosion. Assert Contains, log kết quả.
    /// </summary>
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

    #endregion

    #region Các hàm hỗ trợ

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly (ưu tiên Assembly-CSharp).
    /// Cách hoạt động: Lấy assembly từ AppDomain, lọc Assembly-CSharp trước, duyệt types tìm khớp. Assert không null.
    /// </summary>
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
    /// Cách hoạt động: Thêm message vào executionDetails, gọi EmitInfo với prefix [Kết quả chạy][SOUND].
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
    /// Cách hoạt động: Dùng switch-case so khớp testName, trả về mô tả tiếng Việt.
    /// </summary>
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

    #endregion
}
