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

public class PMWinLosePhaseSystemTest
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
    /// Cách hoạt động: Ghi nhận thời gian bắt đầu bằng DateTime.UtcNow, xóa danh sách executionDetails, lấy tên test từ TestContext, gọi EmitInfo log thông tin bắt đầu và mục tiêu test.
    /// </summary>

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][PHASE][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][PHASE][{testName}] Kiểm tra điều kiện thắng/thua và thông báo phase trong PlayMode.");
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
            EmitInfo($"[Kết quả chạy][PHASE][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][PHASE][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][PHASE][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    /// <summary>
    /// Test case: PHASE_SYSTEM_09_MainBaseTakeDamage_NotLethal_ReturnsFalse
    /// Mô tả: MainBase nhận damage không chí tử phải còn sống và trả false.
    /// Cách hoạt động: Load scene map, tìm MainBase, gọi Init(100) rồi TakeDamage(10). Kiểm tra trả về false và HP còn 90, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator PHASE_SYSTEM_09_MainBaseTakeDamage_NotLethal_ReturnsFalse()
    {
        yield return EnsureMapLoaded();
        object mainBase = FindSceneComponent("MainBase");
        Assert.IsNotNull(mainBase, "Không tìm thấy MainBase trong scene.");

        InvokePublic(mainBase, "Init", 100);
        bool isDie = (bool)InvokePublic(mainBase, "TakeDamage", 10);
        int hpAfter = Convert.ToInt32(GetProperty(mainBase, "CurrentHealth"));

        Assert.IsFalse(isDie, "TakeDamage không chí tử phải trả về false.");
        Assert.AreEqual(90, hpAfter, "HP sau khi nhận 10 damage từ 100 phải còn 90.");

        LogExecution($"MainBase nhận 10 damage: isDie={isDie}, HP còn lại={hpAfter}.");
    }

    /// <summary>
    /// Test case: PHASE_SYSTEM_10_MainBaseTakeDamage_Lethal_ReturnsTrueAndGameOver
    /// Mô tả: MainBase nhận damage chí tử phải trả true và game over.
    /// Cách hoạt động: Load scene map, tìm MainBase và GameManager, Init(20) rồi TakeDamage(25). Kiểm tra trả về true và CheckGameOver = true, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator PHASE_SYSTEM_10_MainBaseTakeDamage_Lethal_ReturnsTrueAndGameOver()
    {
        yield return EnsureMapLoaded();
        StabilizeCoreSingletons();
        object mainBase = FindSceneComponent("MainBase");
        object gameManager = FindSceneComponent("GameManager");
        object uiManager = FindSceneComponent("UIManager");

        Assert.IsNotNull(mainBase, "Không tìm thấy MainBase trong scene.");
        Assert.IsNotNull(gameManager, "Không tìm thấy GameManager trong scene.");
        Assert.IsNotNull(uiManager, "Không tìm thấy UIManager trong scene.");

        PruneDestroyedMenus(uiManager);

        InvokePublic(mainBase, "Init", 20);
        bool isDie = (bool)InvokePublic(mainBase, "TakeDamage", 25);
        bool isGameOver = (bool)InvokePublicNoArg(gameManager, "CheckGameOver");

        Assert.IsTrue(isDie, "TakeDamage chí tử phải trả về true.");
        Assert.IsTrue(isGameOver, "Sau khi base hết máu, CheckGameOver phải trả về true.");

        LogExecution($"MainBase nhận damage chí tử: isDie={isDie}, CheckGameOver={isGameOver}.");
    }

    /// <summary>
    /// Test case: PHASE_SYSTEM_01_PrepareFirstPhase_SetsNotStartedBeforeSpawn
    /// Mô tả: Chuẩn bị phase đầu phải đặt trạng thái chưa start trước khi spawn quái.
    /// Cách hoạt động: Load scene, tìm EnemySpawner, gọi PrepareFirstPhase. Kiểm tra IsStartedPhase = false và CurrentPhase không null, log kết quả.
    /// </summary>
    [UnityTest]
    public IEnumerator PHASE_SYSTEM_01_PrepareFirstPhase_SetsNotStartedBeforeSpawn()
    {
        yield return EnsureMapLoaded();
        object spawner = FindSceneComponent("EnemySpawner");
        Assert.IsNotNull(spawner, "Không tìm thấy EnemySpawner trong scene.");

        InvokePublicNoArg(spawner, "PrepareFirstPhase");
        yield return null;

        bool isStartedPhase = Convert.ToBoolean(GetProperty(spawner, "IsStartedPhase"));
        object currentPhase = GetProperty(spawner, "CurrentPhase");

        Assert.IsFalse(isStartedPhase, "Ngay sau PrepareFirstPhase, IsStartedPhase phải là false trước khi bắt đầu spawn.");
        Assert.IsNotNull(currentPhase, "CurrentPhase không được null sau PrepareFirstPhase.");

        LogExecution($"PrepareFirstPhase đã chạy: IsStartedPhase={isStartedPhase}, CurrentPhase={(currentPhase != null ? "hợp lệ" : "null")}.");
    }

    /// <summary>
    /// Test case: PHASE_SYSTEM_03_UpdateTimer_NotStarted_DoesNotIncrease
    /// Mô tả: Timer phase không được tăng nếu phase chưa bắt đầu.
    /// Cách hoạt động: Tạo Phase với duration=30, set IsStartedPhase=false, phaseTimer=5f. Gọi UpdateTimer, kiểm tra phaseTimer vẫn là 5f.
    /// </summary>
    [UnityTest]
    public IEnumerator PHASE_SYSTEM_03_UpdateTimer_NotStarted_DoesNotIncrease()
    {
        yield return EnsureMapLoaded();
        object spawner = FindSceneComponent("EnemySpawner");
        Assert.IsNotNull(spawner, "Không tìm thấy EnemySpawner trong scene.");

        object phase = Activator.CreateInstance(FindType("Phase"));
        SetField(phase, "duration", 30f);
        SetField(spawner, "currentPhase", phase);
        SetAutoProperty(spawner, "IsStartedPhase", false);
        SetField(spawner, "phaseTimer", 5f);

        InvokePrivateNoArg(spawner, "UpdateTimer");
        yield return null;

        float timerAfter = Convert.ToSingle(GetField(spawner, "phaseTimer"));
        Assert.AreEqual(5f, timerAfter, 0.0001f, "Khi phase chưa bắt đầu, phaseTimer không được tăng.");

        LogExecution($"UpdateTimer khi chưa start: phaseTimer={timerAfter:F3}.");
    }

    /// <summary>
    /// Test case: PHASE_SYSTEM_04_UpdateTimer_Started_IncreasesOverTime
    /// Mô tả: Timer phase phải tăng theo thời gian khi phase đã bắt đầu.
    /// Cách hoạt động: Tạo Phase với duration=30, set IsStartedPhase=true, phaseTimer=0. Gọi UpdateTimer 3 lần, kiểm tra phaseTimer > 0.
    /// </summary>
    [UnityTest]
    public IEnumerator PHASE_SYSTEM_04_UpdateTimer_Started_IncreasesOverTime()
    {
        yield return EnsureMapLoaded();
        object spawner = FindSceneComponent("EnemySpawner");
        Assert.IsNotNull(spawner, "Không tìm thấy EnemySpawner trong scene.");

        object phase = Activator.CreateInstance(FindType("Phase"));
        SetField(phase, "duration", 30f);
        SetField(spawner, "currentPhase", phase);
        SetAutoProperty(spawner, "IsStartedPhase", true);
        SetField(spawner, "phaseTimer", 0f);

        for (int i = 0; i < 3; i++)
        {
            yield return null;
            InvokePrivateNoArg(spawner, "UpdateTimer");
        }

        float timerAfter = Convert.ToSingle(GetField(spawner, "phaseTimer"));
        Assert.Greater(timerAfter, 0f, "Khi phase đã bắt đầu, phaseTimer phải tăng theo thời gian.");

        LogExecution($"UpdateTimer khi đã start: phaseTimer={timerAfter:F3}.");
    }

    /// <summary>
    /// Test case: PHASE_SYSTEM_02_NotifyStartPhase_RaisesOnUpdatePhaseEvent
    /// Mô tả: Bắt đầu phase phải phát sự kiện OnUpdatePhase đúng dữ liệu.
    /// Cách hoạt động: Reset event, đăng ký listener OnUpdatePhase. Tạo Phase(number=3, duration=77), gọi NotifyStartPhase. Kiểm tra raised=1, phase=3, totalTime=77.
    /// </summary>
    [UnityTest]
    public IEnumerator PHASE_SYSTEM_02_NotifyStartPhase_RaisesOnUpdatePhaseEvent()
    {
        yield return EnsureMapLoaded();
        object spawner = FindSceneComponent("EnemySpawner");
        object eventManager = GetEventManagerSingleton();

        Assert.IsNotNull(spawner, "Không tìm thấy EnemySpawner trong scene.");
        Assert.IsNotNull(eventManager, "Không tìm thấy EventManager trong scene.");

        ResetEventManagerSubscriptions();

        int raised = 0;
        float totalTime = 0f;
        int phaseNumber = 0;

        SubscribeGameEvent(eventManager, "OnUpdatePhase", payload =>
        {
            raised++;
            if (payload == null)
                return;

            totalTime = Convert.ToSingle(GetField(payload, "totalTime"));
            phaseNumber = Convert.ToInt32(GetField(payload, "phaseNumber"));
        });

        object phase = Activator.CreateInstance(FindType("Phase"));
        SetField(phase, "phaseNumber", 3);
        SetField(phase, "duration", 77f);

        InvokePrivate(spawner, "NotifyStartPhase", phase);
        yield return null;

        Assert.AreEqual(1, raised, "Sự kiện OnUpdatePhase phải được phát đúng 1 lần.");
        Assert.AreEqual(3, phaseNumber, "Phase number gửi qua event không đúng.");
        Assert.AreEqual(77f, totalTime, 0.0001f, "Total time gửi qua event không đúng.");

        LogExecution($"OnUpdatePhase phát {raised} lần, phase={phaseNumber}, totalTime={totalTime}.");
    }

    #endregion

    #region Các hàm hỗ trợ gameplay cho test

    /// <summary>
    /// Đảm bảo scene map đã được load, nếu chưa thì load.
    /// Cách hoạt động: Kiểm tra scene hiện tại, nếu chưa đúng thì LoadSceneAsync. Yield thêm 1 frame, gọi EnsureAudioManagerAvailable để đảm bảo AudioManager sẵn sàng.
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
        StabilizeCoreSingletons();
        ResetEventManagerSubscriptions();
        SanitizePoolQueue("Popup");
        SanitizePoolQueue("NotifyUI");

        object uiManager = GetSingletonInstance("UIManager");
        if (!IsUnityObjectAlive(uiManager))
            uiManager = FindSceneComponent("UIManager");

        PruneDestroyedMenus(uiManager);
    }

    /// <summary>
    /// Ổn định toàn bộ singleton bằng cách rebind từ scene hiện tại.
    /// Cách hoạt động: Gọi RebindSingletonFromScene cho từng singleton quan trọng.
    /// </summary>
    private static void StabilizeCoreSingletons()
    {
        RebindSingletonFromScene("GameManager");
        RebindSingletonFromScene("UIManager");
        RebindSingletonFromScene("AudioManager");
        RebindSingletonFromScene("TowerBuildingSystem");
        RebindSingletonFromScene("EventManager");
        RebindSingletonFromScene("ObjectPoolManager");
        RebindSingletonFromScene("ShopManager");
        RebindSingletonFromScene("EnemySpawner");
        RebindSingletonFromScene("DataManager");
    }

    /// <summary>
    /// Rebind singleton từ scene hiện tại.
    /// Cách hoạt động: Tìm component trong scene, nếu còn alive thì gán lại Instance static.
    /// </summary>
    private static void RebindSingletonFromScene(string typeName)
    {
        object sceneComponent = FindSceneComponent(typeName);
        if (!IsUnityObjectAlive(sceneComponent))
            return;

        SetSingletonInstance(typeName, sceneComponent);
    }

    /// <summary>
    /// Tìm component trong scene theo tên type.
    /// Cách hoạt động: Gọi FindType tìm Type, nếu null trả về null. Nếu tìm được thì gọi FindObjectOfType trả về instance đầu tiên.
    /// </summary>
    private static object FindSceneComponent(string typeName)
    {
        Type type = FindType(typeName);
        return type == null ? null : UnityEngine.Object.FindObjectOfType(type);
    }

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly (ưu tiên Assembly-CSharp).
    /// Cách hoạt động: Lấy tất cả assembly từ AppDomain. Lọc Assembly-CSharp trước, duyệt types tìm type khớp. Nếu không tìm được, duyệt toàn bộ.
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
    /// Đảm bảo AudioManager có sẵn trong scene, nếu chưa thì tạo mới.
    /// Cách hoạt động: Tìm AudioManager, nếu đã có thì trả về. Nếu chưa thì tạo GameObject "AudioManager_TestRuntime", tạo child Music/SFX, AddComponent AudioManager, gọi LoadComponent và LoadVolume.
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
    /// Cách hoạt động: Tạo GameObject "Music" và "SFX" với AudioSource làm child của root.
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
    /// Reset toàn bộ event subscriptions trong EventManager.
    /// Cách hoạt động: Lấy EventManager, đọc eventDictionary, gọi Clear().
    /// </summary>
    private static void ResetEventManagerSubscriptions()
    {
        object eventManager = GetEventManagerSingleton();
        if (eventManager == null)
            return;

        FieldInfo dictionaryField = eventManager.GetType().GetField("eventDictionary", BindingFlags.Instance | BindingFlags.NonPublic);
        IDictionary dictionary = dictionaryField?.GetValue(eventManager) as IDictionary;
        dictionary?.Clear();
    }

    /// <summary>
    /// Lấy EventManager singleton an toàn, fallback sang FindSceneComponent.
    /// Cách hoạt động: Gọi GetSingletonInstance, kiểm tra alive, nếu không thì tìm từ scene.
    /// </summary>
    private static object GetEventManagerSingleton()
    {
        object singleton = GetSingletonInstance("EventManager");
        if (IsUnityObjectAlive(singleton))
            return singleton;

        return FindSceneComponent("EventManager");
    }

    /// <summary>
    /// Lấy instance singleton bằng reflection lên field Instance static.
    /// Cách hoạt động: Tìm type, tìm SingleTon closed type, đọc field "Instance". Trả về nếu alive.
    /// </summary>
    private static object GetSingletonInstance(string typeName)
    {
        Type componentType = FindType(typeName);
        Type singletonType = FindSingletonClosedType(componentType);
        if (singletonType == null)
            return null;

        FieldInfo instanceField = singletonType.GetField("Instance", BindingFlags.Public | BindingFlags.Static);
        object instance = instanceField?.GetValue(null);
        return IsUnityObjectAlive(instance) ? instance : null;
    }

    /// <summary>
    /// Gán lại instance singleton bằng reflection.
    /// Cách hoạt động: Kiểm tra alive, tìm SingleTon type, gán lại field "Instance".
    /// </summary>
    private static void SetSingletonInstance(string typeName, object instance)
    {
        if (!IsUnityObjectAlive(instance))
            return;

        Type componentType = FindType(typeName);
        Type singletonType = FindSingletonClosedType(componentType);
        if (singletonType == null)
            return;

        FieldInfo instanceField = singletonType.GetField("Instance", BindingFlags.Public | BindingFlags.Static);
        instanceField?.SetValue(null, instance);
    }

    /// <summary>
    /// Kiểm tra UnityEngine.Object có còn sống không.
    /// Cách hoạt động: Kiểm tra null, nếu là UnityEngine.Object dùng toán tử != overloaded của Unity.
    /// </summary>
    private static bool IsUnityObjectAlive(object target)
    {
        if (target == null)
            return false;

        if (target is UnityEngine.Object unityObject)
            return unityObject != null;

        return true;
    }

    /// <summary>
    /// Tìm SingleTon closed type (base class generic) của component type.
    /// Cách hoạt động: Duyệt lên BaseType tìm type có GenericTypeDefinition là "SingleTon`1".
    /// </summary>
    private static Type FindSingletonClosedType(Type componentType)
    {
        Type current = componentType;
        while (current != null)
        {
            Type baseType = current.BaseType;
            if (baseType == null)
                return null;

            if (baseType.IsGenericType && baseType.GetGenericTypeDefinition().Name == "SingleTon`1")
                return baseType;

            current = baseType;
        }

        return null;
    }

    /// <summary>
    /// Dọn pool queue loại bỏ các object đã bị destroy.
    /// Cách hoạt động: Lấy ObjectPoolManager, dequeue hết, lọc giữ object còn usable, enqueue lại.
    /// </summary>
    private static void SanitizePoolQueue(string poolTypeName)
    {
        object poolManager = GetSingletonInstance("ObjectPoolManager");
        if (!IsUnityObjectAlive(poolManager))
            poolManager = FindSceneComponent("ObjectPoolManager");

        if (poolManager == null)
            return;

        FieldInfo poolDictionaryField = poolManager.GetType().GetField("poolDictionary", BindingFlags.Instance | BindingFlags.NonPublic);
        IDictionary poolDictionary = poolDictionaryField?.GetValue(poolManager) as IDictionary;
        if (poolDictionary == null)
            return;

        object poolType = GetEnumValue("PoolType", poolTypeName);
        if (!poolDictionary.Contains(poolType))
            return;

        object queueObject = poolDictionary[poolType];
        if (queueObject == null)
            return;

        Type queueType = queueObject.GetType();
        PropertyInfo countProperty = queueType.GetProperty("Count", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo dequeueMethod = queueType.GetMethod("Dequeue", BindingFlags.Instance | BindingFlags.Public);
        MethodInfo enqueueMethod = queueType.GetMethod("Enqueue", BindingFlags.Instance | BindingFlags.Public);

        if (countProperty == null || dequeueMethod == null || enqueueMethod == null)
            return;

        int originalCount = Convert.ToInt32(countProperty.GetValue(queueObject));
        List<GameObject> aliveObjects = new List<GameObject>(originalCount);

        for (int i = 0; i < originalCount; i++)
        {
            GameObject item = dequeueMethod.Invoke(queueObject, null) as GameObject;
            if (IsUsableGameObject(item))
                aliveObjects.Add(item);
        }

        for (int i = 0; i < aliveObjects.Count; i++)
            enqueueMethod.Invoke(queueObject, new object[] { aliveObjects[i] });
    }

    /// <summary>
    /// Kiểm tra GameObject có còn sử dụng được không.
    /// Cách hoạt động: Thử truy cập transform, nếu MissingReferenceException thì trả false.
    /// </summary>
    private static bool IsUsableGameObject(GameObject item)
    {
        if (item == null)
            return false;

        try
        {
            Transform _ = item.transform;
            return true;
        }
        catch (MissingReferenceException)
        {
            return false;
        }
    }

    /// <summary>
    /// Dọn các menu đã bị destroy ra khỏi dictionary menus của UIManager.
    /// Cách hoạt động: Duyệt dictionary, tìm entry lỗi, remove từng key.
    /// </summary>
    private static void PruneDestroyedMenus(object uiManager)
    {
        if (uiManager == null)
            return;

        FieldInfo menusField = uiManager.GetType().GetField("menus", BindingFlags.Instance | BindingFlags.NonPublic);
        IDictionary menus = menusField?.GetValue(uiManager) as IDictionary;
        if (menus == null)
            return;

        List<object> removedKeys = new List<object>();
        foreach (DictionaryEntry entry in menus)
        {
            UnityEngine.Object unityObj = entry.Value as UnityEngine.Object;
            if (unityObj == null)
            {
                removedKeys.Add(entry.Key);
                continue;
            }

            Component component = entry.Value as Component;
            if (component == null)
            {
                removedKeys.Add(entry.Key);
                continue;
            }

            if (component.gameObject == null)
                removedKeys.Add(entry.Key);
        }

        for (int i = 0; i < removedKeys.Count; i++)
            menus.Remove(removedKeys[i]);
    }

    /// <summary>
    /// Thử gọi method non-public không tham số, không Assert nếu không tìm thấy.
    /// Cách hoạt động: Dùng GetMethod với BindingFlags NonPublic | Instance tìm method. Nếu tìm được thì Invoke, nếu không thì bỏ qua.
    /// </summary>
    private static void TryInvokeNonPublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        method?.Invoke(instance, null);
    }

    /// <summary>
    /// Lấy giá trị enum theo tên.
    /// Cách hoạt động: Tìm type enum, dùng Enum.Parse chuyển chuỗi thành giá trị enum.
    /// </summary>
    private static object GetEnumValue(string enumTypeName, string valueName)
    {
        Type enumType = FindType(enumTypeName);
        return Enum.Parse(enumType, valueName);
    }

    /// <summary>
    /// Đăng ký lắng nghe event game.
    /// Cách hoạt động: Parse event thành enum, tìm Subscribe, gọi Invoke.
    /// </summary>
    private static void SubscribeGameEvent(object eventManager, string eventName, Action<object> handler)
    {
        object eventValue = GetEnumValue("GameEvent", eventName);
        MethodInfo subscribe = eventManager.GetType().GetMethod("Subscribe", BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(subscribe, "Không tìm thấy method Subscribe trong EventManager.");
        subscribe.Invoke(eventManager, new object[] { eventValue, handler });
    }

    /// <summary>
    /// Gọi method public có một tham số.
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance tìm method, Assert không null, gọi Invoke với tham số.
    /// </summary>
    private static object InvokePublic(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, new[] { arg });
    }

    /// <summary>
    /// Gọi method public không tham số.
    /// Cách hoạt động: Dùng GetMethod tìm method, Assert không null, Invoke với null.
    /// </summary>
    private static object InvokePublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, null);
    }

    /// <summary>
    /// Gọi method private không tham số.
    /// Cách hoạt động: Dùng GetMethod với NonPublic, Assert không null, Invoke với null.
    /// </summary>
    private static object InvokePrivateNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, null);
    }

    /// <summary>
    /// Gọi method private có một tham số.
    /// Cách hoạt động: Dùng GetMethod với NonPublic, Assert không null, Invoke với arg.
    /// </summary>
    private static object InvokePrivate(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, new[] { arg });
    }

    /// <summary>
    /// Đọc giá trị property của object.
    /// Cách hoạt động: Dùng GetProperty với BindingFlags tìm PropertyInfo, Assert không null, gọi GetValue trả về.
    /// </summary>
    private static object GetProperty(object target, string propertyName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        return property.GetValue(target);
    }

    /// <summary>
    /// Đọc giá trị field của object.
    /// Cách hoạt động: Dùng GetField với BindingFlags tìm FieldInfo, Assert không null, gọi GetValue trả về.
    /// </summary>
    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
    }

    /// <summary>
    /// Set giá trị field của object.
    /// Cách hoạt động: Dùng GetField với BindingFlags tìm FieldInfo, Assert không null, gọi SetValue gán giá trị mới.
    /// </summary>
    private static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        field.SetValue(target, value);
    }

    /// <summary>
    /// Set giá trị auto-property bằng cách ghi trực tiếp vào backing field.
    /// Cách hoạt động: Xây dựng tên backing field từ propertyName (&lt;Name&gt;k__BackingField), dùng GetField với BindingFlags tìm field, gọi SetValue để gán giá trị mới.
    /// </summary>
    private static void SetAutoProperty(object target, string propertyName, object value)
    {
        string backingField = $"<{propertyName}>k__BackingField";
        FieldInfo field = target.GetType().GetField(backingField, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy backing field cho property {propertyName}.");
        field.SetValue(target, value);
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
    /// Ghi log kết quả thực thi từng bước trong test.
    /// Cách hoạt động: Thêm message vào executionDetails, gọi EmitInfo với prefix [Kết quả chạy][PHASE].
    /// </summary>
    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][PHASE][{TestContext.CurrentContext.Test.Name}] {message}");
    }

    #endregion

    #region Hàm mapping ý nghĩa test

    /// <summary>
    /// Trả về ý nghĩa tiếng Việt của từng test case.
    /// Cách hoạt động: Dùng switch-case so khớp testName với các case cố định, trả về mô tả tiếng Việt tương ứng.
    /// </summary>
    private static string GetVietnameseMeaning(string testName)
    {
        switch (testName)
        {
            case "PHASE_SYSTEM_01_PrepareFirstPhase_SetsNotStartedBeforeSpawn":
                return "Chuẩn bị phase đầu phải đặt trạng thái chưa start trước khi spawn quái.";
            case "PHASE_SYSTEM_09_MainBaseTakeDamage_NotLethal_ReturnsFalse":
                return "MainBase nhận damage không chí tử phải còn sống và trả false.";
            case "PHASE_SYSTEM_10_MainBaseTakeDamage_Lethal_ReturnsTrueAndGameOver":
                return "MainBase nhận damage chí tử phải trả true và game over.";
            case "PHASE_SYSTEM_02_NotifyStartPhase_RaisesOnUpdatePhaseEvent":
                return "Bắt đầu phase phải phát sự kiện OnUpdatePhase đúng dữ liệu.";
            case "PHASE_SYSTEM_03_UpdateTimer_NotStarted_DoesNotIncrease":
                return "Timer phase không được tăng nếu phase chưa bắt đầu.";
            case "PHASE_SYSTEM_04_UpdateTimer_Started_IncreasesOverTime":
                return "Timer phase phải tăng theo thời gian khi phase đã bắt đầu.";
            default:
                return "Kiểm tra hệ thống Win/Lose và Phase trong PlayMode.";
        }
    }

    #endregion
}
