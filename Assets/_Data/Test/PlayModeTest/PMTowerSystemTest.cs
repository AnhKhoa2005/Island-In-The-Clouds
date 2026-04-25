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

public class PMTowerSystemTest
{
    #region Khai báo biến và hằng số
    private const string MapSceneName = "Map1";
    private DateTime testStartTime;
    private readonly List<string> executionDetails = new List<string>();
    #endregion

    #region Thiết lập và dọn dẹp test

    /// <summary>
    /// [SetUp] - Hàm khởi tạo trước mỗi test case.
    /// Mô tả: Reset lại các biến, log thông tin bắt đầu test, ghi nhận thời gian bắt đầu.
    /// Cách hoạt động: Ghi nhận thời gian bắt đầu bằng DateTime.UtcNow, xóa danh sách executionDetails, lấy tên test hiện tại từ TestContext, gọi GetVietnameseMeaning để lấy mô tả, gọi EmitInfo để log thông tin bắt đầu và mục tiêu test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        string meaning = GetVietnameseMeaning(testName);
        EmitInfo($"[Bắt đầu][TOWER][{testName}] {meaning}");
        EmitInfo($"[Mục tiêu][TOWER][{testName}] Kiểm tra hành vi hệ thống trụ trong PlayMode.");
    }

    /// <summary>
    /// [TearDown] - Hàm dọn dẹp sau mỗi test case.
    /// Mô tả: Log kết quả, log lỗi nếu có, ghi nhận thời gian thực thi.
    /// Cách hoạt động: Tính thời gian thực thi bằng hiệu DateTime.UtcNow - testStartTime. Đọc kết quả test từ TestContext, log PASS/FAIL cùng thời gian. Nếu FAIL thì log thêm chi tiết lỗi qua EmitError.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        TimeSpan duration = DateTime.UtcNow - testStartTime;
        var result = TestContext.CurrentContext.Result;
        bool isPass = result.Outcome.Status == TestStatus.Passed;
        string status = isPass ? "PASS" : "FAIL";
        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][TOWER][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo các assert trong test.");

        EmitInfo($"[Kết thúc][TOWER][{TestContext.CurrentContext.Test.Name}] {status} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][TOWER][{TestContext.CurrentContext.Test.Name}] {result.Message}");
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
    /// Cách hoạt động: Thêm message vào danh sách executionDetails để theo dõi tiến trình, sau đó gọi EmitInfo với prefix [Kết quả chạy][TOWER] kèm tên test hiện tại và nội dung message.
    /// </summary>
    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][TOWER][{TestContext.CurrentContext.Test.Name}] {message}");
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
            case "TOWER_SYSTEM_01_EnableBuildMode_SpawnsGhostObjects": return "Bật chế độ xây phải sinh ghost ổn định cho toàn bộ loại trụ và skill được cấu hình trong map.";
            case "TOWER_SYSTEM_02_InvalidBuildNode_ReturnsFalse": return "Node không hợp lệ thì không được phép xây.";
            case "TOWER_SYSTEM_03_ValidBuildNode_PrepareBuild_SetsState": return "Node hợp lệ phải chuyển trạng thái sang chuẩn bị xây.";
            case "TOWER_SYSTEM_04_CancelBuild_ClosesPrepareBuild": return "Hủy xây phải đưa trạng thái về bình thường.";
            case "TOWER_SYSTEM_05_BuildTower_SpawnsTower": return "Xây trụ thành công phải sinh tower và đánh dấu node đã xây.";
            case "TOWER_SYSTEM_06_DisableBuildMode_ClearsGhosts": return "Tắt chế độ xây phải xóa ghost ở node chưa xây.";
            case "TOWER_SYSTEM_07_InvalidBuildNode_SpamStillFalse": return "Spam click node lỗi vẫn phải trả về không thể xây.";
            case "TOWER_SYSTEM_08_Warmup_AllowsFireAfterDelay": return "Sau warmup, trạng thái trụ phải chuyển sang sẵn sàng bắn.";
            case "TOWER_SYSTEM_09_BuildTower_AssignsTowerIdentityAndClonedData": return "Trụ mới phải nhận đúng định danh node và clone dữ liệu.";
            case "TOWER_SYSTEM_10_BuiltNode_CheckBuildNodeReturnsFalse": return "Node đã xây thì không được xây chồng lần nữa.";
            case "TOWER_SYSTEM_11_EnableBuildMode_SpawnsGhostOnlyOnUnbuiltNodes": return "Ghost chỉ xuất hiện ở node chưa xây.";
            case "TOWER_SYSTEM_12_OpenTowerActionMenu_SetsUpgradeStateAndSelectedTower": return "Mở menu nâng cấp phải chọn đúng trụ và vào trạng thái Upgrade.";
            case "TOWER_SYSTEM_13_CloseTowerActionMenu_ResetsSelectedAndState": return "Đóng menu nâng cấp phải xóa chọn trụ và về trạng thái Normal.";
            case "TOWER_SYSTEM_14_DestroyTower_ResetsBuildNodeState": return "Phá trụ phải reset node về trạng thái ban đầu.";
            default: return "Thực thi test hành vi hệ thống Tower.";
        }
    }

    #endregion


    #region Các hàm test case chính

    /// <summary>
    /// Test case: TOWER_SYSTEM_01_EnableBuildMode_SpawnsGhostObjects
    /// Mô tả: Bật chế độ xây phải sinh ghost ổn định cho toàn bộ loại trụ và skill được cấu hình trong map.
    /// Cách hoạt động: Load scene map, tìm TowerBuildingSystem, đọc towerDataList. Duyệt từng towerData: đọc poolType và towerSkill, bật BuildMode, kiểm tra ghostObject trên build node, tắt BuildMode kiểm tra ghost bị xóa. Cuối cùng kiểm tra độ phủ tower pool và skill, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_01_EnableBuildMode_SpawnsGhostObjects()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();

        IList towerDataList = GetField(tbs, "towerDataList") as IList;
        Assert.IsNotNull(towerDataList, "Không đọc được towerDataList trong TowerBuildingSystem.");
        Assert.Greater(towerDataList.Count, 0, "towerDataList phải có dữ liệu để kiểm tra độ phủ tower/skill.");

        HashSet<string> expectedTowerPools = new HashSet<string>
        {
            "FirstStrikeTower",
            "FlameTower",
            "FrostTower",
            "PoisonTower",
            "SiegeTower",
            "GoldHuntingTower"
        };

        HashSet<string> expectedSkills = new HashSet<string>
        {
            "FirstStrike",
            "BurningShot",
            "FrostSlow",
            "VenomStack",
            "Bombardment",
            "BountyHunter"
        };

        HashSet<string> seenTowerPools = new HashSet<string>();
        HashSet<string> seenSkills = new HashSet<string>();

        for (int i = 0; i < towerDataList.Count; i++)
        {
            object towerData = towerDataList[i];
            object poolType = GetField(towerData, "poolType");
            string poolTypeName = poolType.ToString();
            seenTowerPools.Add(poolTypeName);

            object towerSkill = GetField(towerData, "towerSkill");
            Assert.IsNotNull(towerSkill, $"TowerData {poolTypeName} phải có towerSkill.");
            string skillName = towerSkill.GetType().Name;
            seenSkills.Add(skillName);

            InvokePublic(tbs, "EnableBuildMode", towerData);
            yield return null;

            object buildNode = GetFirstBuildNode(tbs, requireNotBuilt: true);
            object ghostObject = GetField(buildNode, "ghostObject");
            Assert.IsNotNull(ghostObject, $"Bật BuildMode cho {poolTypeName} phải sinh ghostObject.");

            InvokePublic(tbs, "DisableBuildMode", null);
            yield return null;

            object ghostAfterDisable = GetField(buildNode, "ghostObject");
            Assert.IsNull(ghostAfterDisable, $"Tắt BuildMode cho {poolTypeName} phải xóa ghostObject.");
        }

        foreach (string poolName in expectedTowerPools)
            Assert.IsTrue(seenTowerPools.Contains(poolName), $"Thiếu tower type {poolName} trong towerDataList của map.");

        foreach (string skillName in expectedSkills)
            Assert.IsTrue(seenSkills.Contains(skillName), $"Thiếu tower skill {skillName} trong dữ liệu tower của map.");

        LogExecution($"Độ phủ tower đã thấy: {string.Join(", ", seenTowerPools)} | Độ phủ skill đã thấy: {string.Join(", ", seenSkills)}.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_02_InvalidBuildNode_ReturnsFalse
    /// Mô tả: Node không hợp lệ thì không được phép xây.
    /// Cách hoạt động: Load scene map, tìm TowerBuildingSystem, tạo RaycastHit giả lập invalid. Gọi CheckBuildNode private, kiểm tra trả về false, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_02_InvalidBuildNode_ReturnsFalse()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();

        RaycastHit hit = CreateInvalidHit();
        yield return new WaitForSeconds(1f);
        bool canBuild = (bool)InvokePrivate(tbs, "CheckBuildNode", hit);

        Assert.IsFalse(canBuild);
        LogExecution($"Kết quả kiểm tra node lỗi: canBuild = {canBuild}.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_03_ValidBuildNode_PrepareBuild_SetsState
    /// Mô tả: Node hợp lệ phải chuyển trạng thái sang chuẩn bị xây.
    /// Cách hoạt động: Load scene map, tìm TowerBuildingSystem, lấy towerData đầu tiên. Bật BuildMode, tạo RaycastHit đến build node đầu tiên, gọi PrepareBuild. Kiểm tra currentBuildMode = "PrepareBuild", log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_03_ValidBuildNode_PrepareBuild_SetsState()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object towerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        RaycastHit hit = CreateHitForFirstBuildNode(tbs);

        InvokePrivate(tbs, "PrepareBuild", hit);
        yield return null;

        object state = GetField(tbs, "currentBuildMode");
        Assert.AreEqual("PrepareBuild", state.ToString());
        LogExecution($"Trạng thái hiện tại sau PrepareBuild: {state}.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_04_CancelBuild_ClosesPrepareBuild
    /// Mô tả: Hủy xây phải đưa trạng thái về bình thường.
    /// Cách hoạt động: Load scene map, bật BuildMode, PrepareBuild trên node hợp lệ. Gọi ClosePrepareBuild. Kiểm tra currentBuildMode = "Normal", log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_04_CancelBuild_ClosesPrepareBuild()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object towerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        RaycastHit hit = CreateHitForFirstBuildNode(tbs);
        InvokePrivate(tbs, "PrepareBuild", hit);

        InvokePublic(tbs, "ClosePrepareBuild", null);
        yield return null;

        object state = GetField(tbs, "currentBuildMode");
        Assert.AreEqual("Normal", state.ToString());
        LogExecution($"Đã hủy build, trạng thái trả về: {state}.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_05_BuildTower_SpawnsTower
    /// Mô tả: Xây trụ thành công phải sinh tower và đánh dấu node đã xây.
    /// Cách hoạt động: Load scene map, bật BuildMode, PrepareBuild, gọi BuildTower. Đọc buildNode kiểm tra isBuilt = true và towerObject không null, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_05_BuildTower_SpawnsTower()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object towerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        RaycastHit hit = CreateHitForFirstBuildNode(tbs);
        InvokePrivate(tbs, "PrepareBuild", hit);

        InvokePublic(tbs, "BuildTower", null);
        yield return null;

        object buildNode = GetBuildNodeByHit(tbs, hit);
        bool isBuilt = (bool)GetField(buildNode, "isBuilt");
        object towerObject = GetField(buildNode, "towerObject");
        Assert.IsTrue(isBuilt);
        Assert.IsNotNull(towerObject);
        LogExecution($"Đã xây trụ thành công, isBuilt = {isBuilt}, towerObject = {(towerObject != null ? "Có" : "Không")}.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_06_DisableBuildMode_ClearsGhosts
    /// Mô tả: Tắt chế độ xây phải xóa ghost ở node chưa xây.
    /// Cách hoạt động: Load scene map, bật BuildMode rồi tắt BuildMode. Kiểm tra ghostObject trên node chưa xây phải là null, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_06_DisableBuildMode_ClearsGhosts()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object towerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        InvokePublic(tbs, "DisableBuildMode", null);
        yield return null;

        object buildNode = GetFirstBuildNode(tbs, requireNotBuilt: true);
        object ghostObject = GetField(buildNode, "ghostObject");
        Assert.IsNull(ghostObject);
        LogExecution("Đã tắt BuildMode, ghostObject ở node chưa xây đã được xóa.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_07_InvalidBuildNode_SpamStillFalse
    /// Mô tả: Spam click node lỗi vẫn phải trả về không thể xây.
    /// Cách hoạt động: Load scene map, tạo RaycastHit invalid, gọi CheckBuildNode 3 lần. Kiểm tra cả 3 lần đều trả về false, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_07_InvalidBuildNode_SpamStillFalse()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        RaycastHit hit = CreateInvalidHit();

        bool first = (bool)InvokePrivate(tbs, "CheckBuildNode", hit);
        bool second = (bool)InvokePrivate(tbs, "CheckBuildNode", hit);
        bool third = (bool)InvokePrivate(tbs, "CheckBuildNode", hit);

        Assert.IsFalse(first);
        Assert.IsFalse(second);
        Assert.IsFalse(third);
        LogExecution($"Kết quả 3 lần CheckBuildNode với node lỗi: {first}/{second}/{third}.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_08_Warmup_AllowsFireAfterDelay
    /// Mô tả: Sau warmup, trạng thái trụ phải chuyển sang sẵn sàng bắn.
    /// Cách hoạt động: Load scene map, xây trụ, đọc warmupTime và isWarmingUp trước warmup. Chờ warmupTime + 0.1s, đọc isWarmingUp sau. Assert trạng thái thay đổi đúng, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_08_Warmup_AllowsFireAfterDelay()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object towerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        RaycastHit hit = CreateHitForFirstBuildNode(tbs);
        InvokePrivate(tbs, "PrepareBuild", hit);
        InvokePublic(tbs, "BuildTower", null);
        yield return null;

        object buildNode = GetBuildNodeByHit(tbs, hit);
        GameObject towerObject = GetField(buildNode, "towerObject") as GameObject;
        Assert.IsNotNull(towerObject);

        Component towerBase = towerObject.GetComponent(FindType("TowerBase"));
        float warmupTime = (float)GetField(towerBase, "warmupTime");
        bool warmingUpBefore = (bool)GetField(towerBase, "isWarmingUp");

        yield return new WaitForSeconds(warmupTime + 0.1f);
        bool warmingUpAfter = (bool)GetField(towerBase, "isWarmingUp");

        Assert.IsFalse(warmingUpBefore);
        Assert.IsTrue(warmingUpAfter);
        LogExecution($"WarmupTime = {warmupTime:F2}s, trước đợi isWarmingUp = {warmingUpBefore}, sau đợi isWarmingUp = {warmingUpAfter}.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_09_BuildTower_AssignsTowerIdentityAndClonedData
    /// Mô tả: Trụ mới phải nhận đúng định danh node và clone dữ liệu.
    /// Cách hoạt động: Load scene map, xây trụ. Đọc UDID của buildNode và tower, Assert bằng nhau. Đọc TowerData runtime, Assert khác instance với selectedTowerData (đã clone), log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_09_BuildTower_AssignsTowerIdentityAndClonedData()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object selectedTowerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", selectedTowerData);
        RaycastHit hit = CreateHitForFirstBuildNode(tbs);
        InvokePrivate(tbs, "PrepareBuild", hit);
        InvokePublic(tbs, "BuildTower", null);
        yield return null;

        object buildNode = GetBuildNodeByHit(tbs, hit);
        GameObject towerObject = GetField(buildNode, "towerObject") as GameObject;
        Assert.IsNotNull(towerObject);

        Component towerBase = towerObject.GetComponent(FindType("TowerBase"));
        Assert.IsNotNull(towerBase);

        string nodeUdid = (string)GetField(buildNode, "UDID");
        string towerUdid = (string)GetProperty(towerBase, "UDID");
        object runtimeTowerData = GetProperty(towerBase, "TowerData");

        Assert.AreEqual(nodeUdid, towerUdid);
        Assert.AreNotSame(selectedTowerData, runtimeTowerData);
        LogExecution($"UDID node = {nodeUdid}, UDID tower = {towerUdid}, dữ liệu tower đã clone độc lập.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_10_BuiltNode_CheckBuildNodeReturnsFalse
    /// Mô tả: Node đã xây thì không được xây chồng lần nữa.
    /// Cách hoạt động: Load scene map, xây trụ trên node, gọi CheckBuildNode lại với hit cũ. Assert trả về false, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_10_BuiltNode_CheckBuildNodeReturnsFalse()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object towerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        RaycastHit hit = CreateHitForFirstBuildNode(tbs);
        InvokePrivate(tbs, "PrepareBuild", hit);
        InvokePublic(tbs, "BuildTower", null);
        yield return null;

        bool canBuildAgain = (bool)InvokePrivate(tbs, "CheckBuildNode", hit);
        Assert.IsFalse(canBuildAgain);
        LogExecution($"Node đã xây kiểm tra lại: canBuildAgain = {canBuildAgain}.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_11_EnableBuildMode_SpawnsGhostOnlyOnUnbuiltNodes
    /// Mô tả: Ghost chỉ xuất hiện ở node chưa xây.
    /// Cách hoạt động: Load scene map, xây trụ trên node đầu tiên. Bật lại BuildMode, kiểm tra node đã xây không có ghost, kiểm tra vẫn có ghost trên node chưa xây, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_11_EnableBuildMode_SpawnsGhostOnlyOnUnbuiltNodes()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object towerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        RaycastHit hit = CreateHitForFirstBuildNode(tbs);
        InvokePrivate(tbs, "PrepareBuild", hit);
        InvokePublic(tbs, "BuildTower", null);
        yield return null;

        object builtNode = GetBuildNodeByHit(tbs, hit);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        yield return null;

        object builtNodeGhost = GetField(builtNode, "ghostObject");
        Assert.IsNull(builtNodeGhost);
        Assert.IsTrue(HasGhostOnAnyUnbuiltNode(tbs));
        LogExecution("Node đã xây không có ghost; vẫn có ghost trên ít nhất một node chưa xây.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_12_OpenTowerActionMenu_SetsUpgradeStateAndSelectedTower
    /// Mô tả: Mở menu nâng cấp phải chọn đúng trụ và vào trạng thái Upgrade.
    /// Cách hoạt động: Load scene map, xây trụ, lấy TowerBase component. Gọi OpenTowerActionMenu private. Kiểm tra selectedTowerBase không null và currentBuildMode = "Upgrade", log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_12_OpenTowerActionMenu_SetsUpgradeStateAndSelectedTower()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object towerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        RaycastHit hit = CreateHitForFirstBuildNode(tbs);
        InvokePrivate(tbs, "PrepareBuild", hit);
        InvokePublic(tbs, "BuildTower", null);
        yield return null;

        object buildNode = GetBuildNodeByHit(tbs, hit);
        GameObject towerObject = GetField(buildNode, "towerObject") as GameObject;
        Component towerBase = towerObject.GetComponent(FindType("TowerBase"));

        InvokePrivate(tbs, "OpenTowerActionMenu", towerBase);
        yield return null;

        object selectedTower = GetField(tbs, "selectedTowerBase");
        object state = GetField(tbs, "currentBuildMode");

        Assert.IsNotNull(selectedTower);
        Assert.AreEqual("Upgrade", state.ToString());
        LogExecution($"Mở action menu thành công, selectedTowerBase {(selectedTower != null ? "đã gán" : "chưa gán")}, state = {state}.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_13_CloseTowerActionMenu_ResetsSelectedAndState
    /// Mô tả: Đóng menu nâng cấp phải xóa chọn trụ và về trạng thái Normal.
    /// Cách hoạt động: Load scene map, xây trụ, mở action menu, rồi gọi CloseTowerActionMenu. Kiểm tra selectedTowerBase = null và currentBuildMode = "Normal", log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_13_CloseTowerActionMenu_ResetsSelectedAndState()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object towerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        RaycastHit hit = CreateHitForFirstBuildNode(tbs);
        InvokePrivate(tbs, "PrepareBuild", hit);
        InvokePublic(tbs, "BuildTower", null);
        yield return null;

        object buildNode = GetBuildNodeByHit(tbs, hit);
        GameObject towerObject = GetField(buildNode, "towerObject") as GameObject;
        Component towerBase = towerObject.GetComponent(FindType("TowerBase"));

        InvokePrivate(tbs, "OpenTowerActionMenu", towerBase);
        InvokePrivateNoArgs(tbs, "CloseTowerActionMenu");
        yield return null;

        object selectedTower = GetField(tbs, "selectedTowerBase");
        object state = GetField(tbs, "currentBuildMode");

        Assert.IsNull(selectedTower);
        Assert.AreEqual("Normal", state.ToString());
        LogExecution($"Đóng action menu thành công, selectedTowerBase = null, state = {state}.");
    }

    /// <summary>
    /// Test case: TOWER_SYSTEM_14_DestroyTower_ResetsBuildNodeState
    /// Mô tả: Phá trụ phải reset node về trạng thái ban đầu.
    /// Cách hoạt động: Load scene map, xây trụ, mở action menu, gọi DestroyTower. Kiểm tra isBuilt = false, towerObject = null, poolType = "None", log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator TOWER_SYSTEM_14_DestroyTower_ResetsBuildNodeState()
    {
        yield return LoadMapScene();
        object tbs = GetTowerBuildingSystem();
        object towerData = GetFirstTowerData(tbs);

        InvokePublic(tbs, "EnableBuildMode", towerData);
        RaycastHit hit = CreateHitForFirstBuildNode(tbs);
        InvokePrivate(tbs, "PrepareBuild", hit);
        InvokePublic(tbs, "BuildTower", null);
        yield return null;

        object buildNode = GetBuildNodeByHit(tbs, hit);
        GameObject towerObject = GetField(buildNode, "towerObject") as GameObject;
        Component towerBase = towerObject.GetComponent(FindType("TowerBase"));

        InvokePrivate(tbs, "OpenTowerActionMenu", towerBase);
        InvokePrivateNoArgs(tbs, "DestroyTower");
        yield return null;

        bool isBuilt = (bool)GetField(buildNode, "isBuilt");
        object towerAfterDestroy = GetField(buildNode, "towerObject");
        object poolType = GetField(buildNode, "poolType");

        Assert.IsFalse(isBuilt);
        Assert.IsNull(towerAfterDestroy);
        Assert.AreEqual("None", poolType.ToString());
        LogExecution($"Đã phá trụ: isBuilt = {isBuilt}, towerObject = null, poolType = {poolType}.");
    }

    #endregion


    #region Các hàm hỗ trợ gameplay cho test

    /// <summary>
    /// Load scene map bất đồng bộ.
    /// Cách hoạt động: Gọi SceneManager.LoadSceneAsync(MapSceneName), chờ trong vòng lặp yield return null cho đến khi asyncLoad.isDone.
    /// </summary>
    private static IEnumerator LoadMapScene()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(MapSceneName);
        while (!asyncLoad.isDone)
            yield return null;
    }

    /// <summary>
    /// Tìm TowerBuildingSystem trong scene hiện tại.
    /// Cách hoạt động: Gọi FindType để lấy Type "TowerBuildingSystem", dùng FindObjectOfType tìm instance trong scene. Assert kiểm tra không null, trả về object.
    /// </summary>
    private static object GetTowerBuildingSystem()
    {
        Type type = FindType("TowerBuildingSystem");
        object tbs = UnityEngine.Object.FindObjectOfType(type);
        Assert.IsNotNull(tbs, "Không tìm thấy TowerBuildingSystem trong scene.");
        return tbs;
    }

    /// <summary>
    /// Lấy TowerData đầu tiên từ towerDataList của TowerBuildingSystem.
    /// Cách hoạt động: Đọc field "towerDataList" từ TBS, ép kiểu về IList, Assert không null và Count > 0, trả về phần tử đầu tiên.
    /// </summary>
    private static object GetFirstTowerData(object tbs)
    {
        object listObj = GetField(tbs, "towerDataList");
        IList list = listObj as IList;
        Assert.IsNotNull(list);
        Assert.IsTrue(list.Count > 0, "TowerDataList đang rỗng.");
        return list[0];
    }

    /// <summary>
    /// Lấy build node đầu tiên phù hợp từ danh sách buildNodes.
    /// Cách hoạt động: Đọc field "buildNodes" từ TBS, ép về IList. Duyệt từng node, nếu requireNotBuilt thì chỉ trả node có isBuilt = false. Nếu không yêu cầu thì trả node đầu tiên. Assert fail nếu không tìm thấy.
    /// </summary>
    private static object GetFirstBuildNode(object tbs, bool requireNotBuilt)
    {
        object listObj = GetField(tbs, "buildNodes");
        IList list = listObj as IList;
        Assert.IsNotNull(list);
        foreach (object node in list)
        {
            if (!requireNotBuilt)
                return node;

            bool isBuilt = (bool)GetField(node, "isBuilt");
            if (!isBuilt)
                return node;
        }
        Assert.Fail("Không tìm thấy build node phù hợp.");
        return null;
    }

    /// <summary>
    /// Tạo RaycastHit hướng đến build node đầu tiên chưa xây.
    /// Cách hoạt động: Lấy build node đầu tiên chưa xây, đọc GameObject "node". Lấy Collider, tính origin từ Camera.main hoặc vị trí node + Vector3.up*5f. Bắn Raycast từ origin về nodeObject, Assert hit thành công, trả về RaycastHit.
    /// </summary>
    private static RaycastHit CreateHitForFirstBuildNode(object tbs)
    {
        object buildNode = GetFirstBuildNode(tbs, requireNotBuilt: true);
        GameObject nodeObject = GetField(buildNode, "node") as GameObject;
        Assert.IsNotNull(nodeObject);

        Collider collider = nodeObject.GetComponent<Collider>();
        Assert.IsNotNull(collider, "BuildNode đang thiếu collider.");

        Vector3 origin = Camera.main != null ? Camera.main.transform.position : nodeObject.transform.position + Vector3.up * 5f;
        Vector3 direction = (nodeObject.transform.position - origin).normalized;
        Ray ray = new Ray(origin, direction);

        RaycastHit hit;
        bool hitResult = collider.Raycast(ray, out hit, 100f);
        Assert.IsTrue(hitResult, "Raycast tới BuildNode thất bại.");
        return hit;
    }

    /// <summary>
    /// Tìm BuildNode trong danh sách theo collider của RaycastHit.
    /// Cách hoạt động: Đọc danh sách buildNodes, duyệt từng node đọc GameObject "node". So sánh nodeObject với hit.collider.gameObject, nếu khớp thì trả về node. Assert fail nếu không tìm thấy.
    /// </summary>
    private static object GetBuildNodeByHit(object tbs, RaycastHit hit)
    {
        object listObj = GetField(tbs, "buildNodes");
        IList list = listObj as IList;
        Assert.IsNotNull(list);

        foreach (object node in list)
        {
            GameObject nodeObject = GetField(node, "node") as GameObject;
            if (nodeObject == hit.collider.gameObject)
                return node;
        }

        Assert.Fail("Không tìm thấy BuildNode theo collider vừa raycast.");
        return null;
    }

    /// <summary>
    /// Tạo RaycastHit giả lập cho node không hợp lệ.
    /// Cách hoạt động: Tạo GameObject "InvalidBuildNode" với tag Untagged và BoxCollider. Bắn Raycast từ trên xuống, Assert hit thành công, trả về RaycastHit.
    /// </summary>
    private static RaycastHit CreateInvalidHit()
    {
        GameObject dummy = new GameObject("InvalidBuildNode");
        dummy.tag = "Untagged";
        BoxCollider collider = dummy.AddComponent<BoxCollider>();

        Vector3 origin = dummy.transform.position + Vector3.up * 5f;
        Ray ray = new Ray(origin, Vector3.down);
        RaycastHit hit;
        bool hitResult = collider.Raycast(ray, out hit, 100f);
        Assert.IsTrue(hitResult, "Raycast tới collider giả lập thất bại.");
        return hit;
    }

    /// <summary>
    /// Gọi method public có một tham số cho object (dùng reflection).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance để tìm method theo tên. Assert kiểm tra method không null. Gọi method.Invoke, nếu arg là null thì truyền null, ngược lại truyền dưới dạng mảng object.
    /// </summary>
    private static void InvokePublic(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method: {methodName}");
        method.Invoke(instance, arg == null ? null : new[] { arg });
    }

    /// <summary>
    /// Gọi method private không tham số cho object (dùng reflection).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags NonPublic | Instance để tìm method theo tên. Assert kiểm tra method không null. Gọi method.Invoke với args null.
    /// </summary>
    private static void InvokePrivateNoArgs(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, $"Không tìm thấy method: {methodName}");
        method.Invoke(instance, null);
    }

    /// <summary>
    /// Gọi method private có một tham số cho object (dùng reflection).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags NonPublic | Instance để tìm method theo tên. Assert kiểm tra method không null. Gọi method.Invoke với tham số truyền vào dưới dạng mảng object và trả về kết quả.
    /// </summary>
    private static object InvokePrivate(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, $"Không tìm thấy method: {methodName}");
        return method.Invoke(instance, new[] { arg });
    }

    /// <summary>
    /// Đọc giá trị property của object (dùng reflection).
    /// Cách hoạt động: Dùng GetProperty với BindingFlags Public | NonPublic | Instance để tìm PropertyInfo theo tên. Assert kiểm tra property không null. Gọi property.GetValue để đọc giá trị và trả về.
    /// </summary>
    private static object GetProperty(object target, string propertyName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(property, $"Không tìm thấy property: {propertyName}");
        return property.GetValue(target);
    }

    /// <summary>
    /// Đọc giá trị field của object (dùng reflection, hỗ trợ lớp cha).
    /// Cách hoạt động: Gọi FindField để tìm FieldInfo theo tên (duyệt cả BaseType), gọi field.GetValue để đọc giá trị và trả về.
    /// </summary>
    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = FindField(target.GetType(), fieldName);
        return field.GetValue(target);
    }

    /// <summary>
    /// Tìm field theo tên, hỗ trợ cả lớp cha (dùng reflection).
    /// Cách hoạt động: Duyệt từ type hiện tại lên BaseType, ở mỗi cấp gọi GetField với BindingFlags NonPublic | Public | Instance. Dừng khi tìm được field hoặc hết chuỗi kế thừa. Assert kiểm tra field không null trước khi trả về.
    /// </summary>
    private static FieldInfo FindField(Type type, string fieldName)
    {
        FieldInfo field = null;
        Type currentType = type;
        while (currentType != null && field == null)
        {
            field = currentType.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            currentType = currentType.BaseType;
        }
        Assert.IsNotNull(field, $"Không tìm thấy field: {fieldName}");
        return field;
    }

    /// <summary>
    /// Kiểm tra có ghost trên bất kỳ node chưa xây nào không.
    /// Cách hoạt động: Đọc danh sách buildNodes, duyệt từng node. Bỏ qua node có isBuilt = true. Đọc ghostObject, nếu khác null thì trả về true. Nếu duyệt hết mà không tìm thấy thì trả về false.
    /// </summary>
    private static bool HasGhostOnAnyUnbuiltNode(object tbs)
    {
        object listObj = GetField(tbs, "buildNodes");
        IList list = listObj as IList;
        Assert.IsNotNull(list);

        foreach (object node in list)
        {
            bool isBuilt = (bool)GetField(node, "isBuilt");
            if (isBuilt)
                continue;

            object ghost = GetField(node, "ghostObject");
            if (ghost != null)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly (ưu tiên Assembly-CSharp).
    /// Cách hoạt động: Lấy tất cả assembly từ AppDomain.CurrentDomain. Lọc assembly có tên "Assembly-CSharp" trước, duyệt types tìm type khớp FullName hoặc Name. Nếu tìm được thì trả về ngay. Nếu không, duyệt toàn bộ assembly còn lại để tìm type.
    /// </summary>
    private static Type FindType(string typeName)
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();

        Type found = assemblies
            .Where(assembly => assembly.GetName().Name == "Assembly-CSharp")
            .SelectMany(assembly => assembly.GetTypes())
            .FirstOrDefault(type => type.FullName == typeName || type.Name == typeName);

        if (found != null)
            return found;

        return assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .FirstOrDefault(type => type.FullName == typeName || type.Name == typeName);
    }

    #endregion
}
