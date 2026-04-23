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
    private const string MapSceneName = "Map1";
    private DateTime testStartTime;
    private readonly List<string> executionDetails = new List<string>();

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
        EmitInfo($"[Kết quả chạy][TOWER][{TestContext.CurrentContext.Test.Name}] {message}");
    }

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

    private static IEnumerator LoadMapScene()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(MapSceneName);
        while (!asyncLoad.isDone)
            yield return null;
    }

    private static object GetTowerBuildingSystem()
    {
        Type type = FindType("TowerBuildingSystem");
        object tbs = UnityEngine.Object.FindObjectOfType(type);
        Assert.IsNotNull(tbs, "Không tìm thấy TowerBuildingSystem trong scene.");
        return tbs;
    }

    private static object GetFirstTowerData(object tbs)
    {
        object listObj = GetField(tbs, "towerDataList");
        IList list = listObj as IList;
        Assert.IsNotNull(list);
        Assert.IsTrue(list.Count > 0, "TowerDataList đang rỗng.");
        return list[0];
    }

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

    private static void InvokePublic(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method: {methodName}");
        method.Invoke(instance, arg == null ? null : new[] { arg });
    }

    private static void InvokePrivateNoArgs(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, $"Không tìm thấy method: {methodName}");
        method.Invoke(instance, null);
    }

    private static object InvokePrivate(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, $"Không tìm thấy method: {methodName}");
        return method.Invoke(instance, new[] { arg });
    }

    private static object GetProperty(object target, string propertyName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(property, $"Không tìm thấy property: {propertyName}");
        return property.GetValue(target);
    }

    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = FindField(target.GetType(), fieldName);
        return field.GetValue(target);
    }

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
}
