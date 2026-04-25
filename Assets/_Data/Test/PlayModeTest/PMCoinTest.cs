using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class PMCoinTest
{
    #region Khai báo biến và hằng số
    private const string MapSceneName = "Map1";
    private readonly List<GameObject> createdObjects = new List<GameObject>();
    private readonly List<string> executionDetails = new List<string>();
    private object shopManager;
    private DateTime testStartTime;


    #endregion

    #region Thiết lập và dọn dẹp test

    /// <summary>
    /// [SetUp] - Hàm khởi tạo trước mỗi test case.
    /// Mô tả: Reset lại các biến, log thông tin bắt đầu test, ghi nhận thời gian bắt đầu.
    /// Cách hoạt động: Ghi nhận thời gian bắt đầu bằng DateTime.UtcNow, xóa danh sách executionDetails, lấy tên test hiện tại từ TestContext, gọi EmitInfo để log thông tin bắt đầu và mục tiêu của test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][COIN][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][COIN][{testName}] Kiểm tra dòng tiền khi chiến đấu trong PlayMode.");
    }


    /// <summary>
    /// [TearDown] - Hàm dọn dẹp sau mỗi test case.
    /// Mô tả: Hủy các object tạo tạm, log kết quả, log lỗi nếu có, ghi nhận thời gian thực thi.
    /// Cách hoạt động: Duyệt ngược danh sách createdObjects và gọi DestroyImmediate từng object, xóa danh sách. Tính thời gian thực thi bằng hiệu DateTime.UtcNow - testStartTime. Đọc kết quả test từ TestContext, log PASS/FAIL cùng thời gian. Nếu FAIL thì log thêm chi tiết lỗi qua EmitError.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        for (int i = createdObjects.Count - 1; i >= 0; i--)
        {
            if (createdObjects[i] != null)
                UnityEngine.Object.DestroyImmediate(createdObjects[i]);
        }
        createdObjects.Clear();

        TimeSpan duration = DateTime.UtcNow - testStartTime;
        var result = TestContext.CurrentContext.Result;
        bool isPass = result.Outcome.Status == TestStatus.Passed;
        string status = isPass ? "PASS" : "FAIL";
        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][COIN][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][COIN][{TestContext.CurrentContext.Test.Name}] {status} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][COIN][{TestContext.CurrentContext.Test.Name}] {result.Message}");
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
    /// Cách hoạt động: Thêm message vào danh sách executionDetails để theo dõi tiến trình, sau đó gọi EmitInfo với prefix [Kết quả chạy][COIN] kèm tên test hiện tại và nội dung message.
    /// </summary>
    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][COIN][{TestContext.CurrentContext.Test.Name}] {message}");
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
            case "COIN_01_InitCoin_FromMapCoinStart": return "Khởi tạo coin từ dữ liệu map phải đúng giá trị đầu vào.";
            case "COIN_16_EnemyDie_AddsCoinReward": return "Địch chết phải cộng coin thưởng đúng số lượng.";
            case "COIN_17_EnemyNotDead_DoesNotAddCoin": return "Địch chưa chết thì coin không được cộng.";
            case "COIN_18_BountyHunter_AddsExtraCoinOnKill": return "BountyHunter phải cộng thêm coin khi kết liễu địch.";
            case "COIN_27_EnemyDie_RaisesOnUpdateCoinEvent": return "Khi địch chết phải bắn event cập nhật coin và coin tăng đúng.";
            default: return "Thực thi test PlayMode hệ thống coin.";
        }
    }

    #endregion


    #region Các hàm test case chính

    /// <summary>
    /// Test case: COIN_01_InitCoin_FromMapCoinStart
    /// Mô tả: Kiểm tra khởi tạo coin từ dữ liệu map.
    /// Cách hoạt động: Load scene map, tìm ShopManager, gọi Init(250), kiểm tra coin đúng 250, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator COIN_01_InitCoin_FromMapCoinStart()
    {
        yield return EnsureMapLoaded();

        shopManager = FindSceneComponent("ShopManager");
        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");

        MethodInfo initMethod = shopManager.GetType().GetMethod("Init", BindingFlags.Instance | BindingFlags.Public);
        initMethod.Invoke(shopManager, new object[] { 250 });
        yield return null;

        Assert.AreEqual(250, GetCoin());
        LogExecution("Coin khởi tạo thành công: 250.");
    }


    /// <summary>
    /// Test case: COIN_16_EnemyDie_AddsCoinReward
    /// Mô tả: Địch chết phải cộng coin thưởng đúng số lượng.
    /// Cách hoạt động: Set coin về 0, tạo enemy, gây sát thương chết địch, kiểm tra coin tăng đúng, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator COIN_16_EnemyDie_AddsCoinReward()
    {
        yield return EnsureMapLoaded();
        shopManager = FindSceneComponent("ShopManager");
        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");

        SetCoin(0);
        int beforeCoin = GetCoin();
        object enemy = CreateEnemy(maxHealth: 30, coinReward: 25);

        object killDamage = CreateFinalDamageInfo(999, "Normal", 25);
        bool dead = (bool)InvokePublic(enemy, "TakeDamage", killDamage);
        yield return null;

        Assert.IsTrue(dead);
        int afterCoin = GetCoin();
        Assert.AreEqual(25, afterCoin);
        LogExecution($"Địch chết: coin {beforeCoin} -> {afterCoin}, cộng {afterCoin - beforeCoin}.");
    }


    /// <summary>
    /// Test case: COIN_17_EnemyNotDead_DoesNotAddCoin
    /// Mô tả: Địch chưa chết thì coin không được cộng.
    /// Cách hoạt động: Set coin, tạo enemy máu nhiều, gây sát thương không chết, kiểm tra coin không đổi, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator COIN_17_EnemyNotDead_DoesNotAddCoin()
    {
        yield return EnsureMapLoaded();
        shopManager = FindSceneComponent("ShopManager");
        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");

        SetCoin(10);
        int beforeCoin = GetCoin();
        object enemy = CreateEnemy(maxHealth: 100, coinReward: 40);

        object hitDamage = CreateFinalDamageInfo(15, "Normal", 40);
        bool dead = (bool)InvokePublic(enemy, "TakeDamage", hitDamage);
        yield return null;

        Assert.IsFalse(dead);
        int afterCoin = GetCoin();
        Assert.AreEqual(10, afterCoin);
        LogExecution($"Địch chưa chết: coin giữ nguyên {beforeCoin} -> {afterCoin}.");
    }


    /// <summary>
    /// Test case: COIN_18_BountyHunter_AddsExtraCoinOnKill
    /// Mô tả: BountyHunter phải cộng thêm coin khi kết liễu địch.
    /// Cách hoạt động: Set coin, tạo enemy, gây sát thương chết địch, gọi OnKill của BountyHunter, kiểm tra coin tăng gấp đôi, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator COIN_18_BountyHunter_AddsExtraCoinOnKill()
    {
        yield return EnsureMapLoaded();
        shopManager = FindSceneComponent("ShopManager");
        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");

        SetCoin(0);
        int beforeCoin = GetCoin();
        object enemy = CreateEnemy(maxHealth: 20, coinReward: 30);

        object killDamage = CreateFinalDamageInfo(999, "Critical", 30);
        bool dead = (bool)InvokePublic(enemy, "TakeDamage", killDamage);
        Assert.IsTrue(dead);

        object bountyHunter = ScriptableObject.CreateInstance(FindType("BountyHunter"));
        MethodInfo onKill = bountyHunter.GetType().GetMethod("OnKill", BindingFlags.Instance | BindingFlags.Public);
        onKill.Invoke(bountyHunter, new[] { null, enemy });
        yield return null;

        int afterCoin = GetCoin();
        Assert.AreEqual(60, afterCoin);
        LogExecution($"Kill thường + BountyHunter: coin {beforeCoin} -> {afterCoin}, cộng {afterCoin - beforeCoin}.");
    }


    /// <summary>
    /// Test case: COIN_27_EnemyDie_RaisesOnUpdateCoinEvent
    /// Mô tả: Khi địch chết phải bắn event cập nhật coin và coin tăng đúng.
    /// Cách hoạt động: Load map, tìm ShopManager và EventManager, đăng ký lắng nghe event, tạo enemy, giết địch, kiểm tra event được raise và coin tăng đúng, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator COIN_27_EnemyDie_RaisesOnUpdateCoinEvent()
    {
        yield return EnsureMapLoaded();

        shopManager = FindSceneComponent("ShopManager");
        object eventManager = FindSceneComponent("EventManager");
        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");
        Assert.IsNotNull(eventManager, "Không tìm thấy EventManager trong scene.");

        int raised = 0;
        SubscribeGameEvent(eventManager, "OnUpdateCoin", _ => raised++);

        SetCoin(0);
        int beforeCoin = GetCoin();
        object enemy = CreateEnemy(maxHealth: 30, coinReward: 15);
        object killDamage = CreateFinalDamageInfo(999, "Normal", 15);

        bool dead = (bool)InvokePublic(enemy, "TakeDamage", killDamage);
        yield return null;

        Assert.IsTrue(dead);
        Assert.GreaterOrEqual(raised, 1);
        int afterCoin = GetCoin();
        Assert.AreEqual(15, afterCoin);
        LogExecution($"Địch chết bắn event OnUpdateCoin {raised} lần, coin {beforeCoin} -> {afterCoin}.");
    }

    #endregion


    #region Các hàm hỗ trợ gameplay cho test

    /// <summary>
    /// Đảm bảo scene map đã được load, nếu chưa thì load.
    /// Cách hoạt động: Kiểm tra tên scene hiện tại qua SceneManager.GetActiveScene(). Nếu đã đúng MapSceneName thì yield break ngay. Nếu chưa thì gọi SceneManager.LoadSceneAsync để load scene bất đồng bộ và chờ cho đến khi asyncLoad.isDone.
    /// </summary>
    private static IEnumerator EnsureMapLoaded()
    {
        if (SceneManager.GetActiveScene().name == MapSceneName)
            yield break;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(MapSceneName);
        while (!asyncLoad.isDone)
            yield return null;
    }


    /// <summary>
    /// Tìm component trong scene theo tên type.
    /// Cách hoạt động: Gọi FindType để tìm Type theo tên, nếu null thì trả về null. Nếu tìm được type thì gọi FindObjectOfType để tìm instance đầu tiên của type đó trong scene hiện tại.
    /// </summary>
    private object FindSceneComponent(string typeName)
    {
        Type type = FindType(typeName);
        return type == null ? null : UnityEngine.Object.FindObjectOfType(type);
    }


    /// <summary>
    /// Tạo enemy giả lập cho test với số máu và coinReward tùy ý.
    /// Cách hoạt động: Tạo GameObject "Enemy" cùng các child (Model với Animator, HeadPoint, MidPoint, FootPoint, Dummy). Tắt LogAssert rồi AddComponent HitFeedback và EnemyBase. Gán các field/property cần thiết (headPoint, midPoint, footPoint, hitFeedback, Agent, Anim) qua reflection. Tạo EnemyData và EnemyStats ScriptableObject, gán coinReward, maxHealth, baseMoveSpeed, damage, armor. Cuối cùng gán enemyData và currentHealth cho enemy.
    /// </summary>
    private object CreateEnemy(int maxHealth, int coinReward)
    {
        GameObject go = new GameObject("Enemy");
        createdObjects.Add(go);

        GameObject model = new GameObject("Model");
        model.transform.SetParent(go.transform);
        model.AddComponent<Animator>();

        GameObject headPoint = new GameObject("HeadPoint");
        headPoint.transform.SetParent(go.transform);
        GameObject midPoint = new GameObject("MidPoint");
        midPoint.transform.SetParent(go.transform);
        GameObject footPoint = new GameObject("FootPoint");
        footPoint.transform.SetParent(go.transform);

        GameObject dummyHit = new GameObject("Dummy");
        dummyHit.transform.SetParent(go.transform);

        bool previousIgnore = LogAssert.ignoreFailingMessages;
        LogAssert.ignoreFailingMessages = true;
        NavMeshAgent agent = go.AddComponent<NavMeshAgent>();
        Component hitFeedback = go.AddComponent(FindType("HitFeedback"));
        Component enemy = go.AddComponent(FindType("EnemyBase"));
        LogAssert.ignoreFailingMessages = previousIgnore;

        SetField(hitFeedback, "pathDotweenAnimation", "Dummy");
        SetField(enemy, "headPoint", headPoint.transform);
        SetField(enemy, "midPoint", midPoint.transform);
        SetField(enemy, "footPoint", footPoint.transform);
        SetField(enemy, "hitFeedback", hitFeedback);
        SetProperty(enemy, "Agent", agent);
        SetProperty(enemy, "Anim", model.GetComponent<Animator>());

        ScriptableObject enemyData = ScriptableObject.CreateInstance(FindType("EnemyData"));
        SetField(enemyData, "coinReward", coinReward);

        object enemyStats = Activator.CreateInstance(FindType("EnemyStats"));
        SetField(enemyStats, "maxHealth", maxHealth);
        SetField(enemyStats, "baseMoveSpeed", 1f);
        SetField(enemyStats, "damage", 1);
        SetField(enemyStats, "armor", 0);
        SetField(enemyData, "enemyStats", enemyStats);

        SetField(enemy, "enemyData", enemyData);
        SetField(enemy, "currentHealth", maxHealth);
        return enemy;
    }


    /// <summary>
    /// Tạo thông tin sát thương cuối cùng cho enemy (dùng cho test damage/coin).
    /// Cách hoạt động: Tạo instance FinalDamageInfo qua Activator.CreateInstance, sau đó dùng SetField để gán damage, damageType (parse từ enum DamageType) và coinReward vào object.
    /// </summary>
    private object CreateFinalDamageInfo(int damage, string damageTypeName, int coinReward)
    {
        object info = Activator.CreateInstance(FindType("FinalDamageInfo"));
        SetField(info, "damage", damage);
        SetField(info, "damageType", GetEnumValue("DamageType", damageTypeName));
        SetField(info, "coinReward", coinReward);
        return info;
    }


    /// <summary>
    /// Set giá trị coin cho ShopManager.
    /// Cách hoạt động: Dùng reflection lấy PropertyInfo của property "Coin" (public) từ shopManager, sau đó gọi SetValue để gán giá trị coin mới.
    /// </summary>
    private void SetCoin(int value)
    {
        PropertyInfo property = shopManager.GetType().GetProperty("Coin", BindingFlags.Instance | BindingFlags.Public);
        property.SetValue(shopManager, value);
    }


    /// <summary>
    /// Lấy giá trị coin hiện tại từ ShopManager.
    /// Cách hoạt động: Dùng reflection lấy PropertyInfo của property "Coin" (public) từ shopManager, gọi GetValue để đọc giá trị hiện tại và ép kiểu về int để trả về.
    /// </summary>
    private int GetCoin()
    {
        PropertyInfo property = shopManager.GetType().GetProperty("Coin", BindingFlags.Instance | BindingFlags.Public);
        return (int)property.GetValue(shopManager);
    }


    /// <summary>
    /// Gọi method public có tham số cho object (dùng reflection).
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance để tìm method theo tên. Assert kiểm tra method không null. Gọi method.Invoke với tham số truyền vào dưới dạng mảng object và trả về kết quả.
    /// </summary>
    private static object InvokePublic(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method: {methodName}");
        return method.Invoke(instance, new[] { arg });
    }


    /// <summary>
    /// Đăng ký lắng nghe event game cho test (dùng cho event như OnUpdateCoin).
    /// Cách hoạt động: Tìm type enum GameEvent, parse tên event thành giá trị enum. Dùng reflection tìm method "Subscribe" trên EventManager, Assert không null, rồi gọi Invoke với eventValue và handler callback.
    /// </summary>
    private static void SubscribeGameEvent(object eventManager, string eventName, Action<object> handler)
    {
        Type gameEventType = FindType("GameEvent");
        object eventValue = Enum.Parse(gameEventType, eventName);
        MethodInfo method = eventManager.GetType().GetMethod("Subscribe", BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, "Không tìm thấy method EventManager.Subscribe");
        method.Invoke(eventManager, new object[] { eventValue, handler });
    }


    /// <summary>
    /// Set giá trị cho field private/protected của object (dùng reflection).
    /// Cách hoạt động: Gọi FindField để tìm FieldInfo theo tên (hỗ trợ cả lớp cha), sau đó gọi field.SetValue để gán giá trị mới cho field trên target object.
    /// </summary>
    private static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = FindField(target.GetType(), fieldName);
        field.SetValue(target, value);
    }


    /// <summary>
    /// Set giá trị cho property của object (dùng reflection).
    /// Cách hoạt động: Dùng GetProperty với BindingFlags Public | NonPublic | Instance để tìm PropertyInfo theo tên. Assert kiểm tra property không null, rồi gọi property.SetValue để gán giá trị mới.
    /// </summary>
    private static void SetProperty(object target, string propertyName, object value)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(property, $"Không tìm thấy property: {propertyName}");
        property.SetValue(target, value);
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
    /// Lấy giá trị enum theo tên (dùng reflection).
    /// Cách hoạt động: Gọi FindType để tìm Type của enum theo tên, sau đó dùng Enum.Parse để chuyển chuỗi valueName thành giá trị enum tương ứng và trả về.
    /// </summary>
    private static object GetEnumValue(string enumTypeName, string valueName)
    {
        Type enumType = FindType(enumTypeName);
        return Enum.Parse(enumType, valueName);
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
