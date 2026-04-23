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
    private const string MapSceneName = "Map1";
    private readonly List<string> executionDetails = new List<string>();
    private DateTime testStartTime;

    [SetUp]
    public void SetUp()
    {
        testStartTime = DateTime.UtcNow;
        executionDetails.Clear();
        string testName = TestContext.CurrentContext.Test.Name;
        EmitInfo($"[Bắt đầu][PHASE][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][PHASE][{testName}] Kiểm tra điều kiện thắng/thua và thông báo phase trong PlayMode.");
    }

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

    private static void RebindSingletonFromScene(string typeName)
    {
        object sceneComponent = FindSceneComponent(typeName);
        if (!IsUnityObjectAlive(sceneComponent))
            return;

        SetSingletonInstance(typeName, sceneComponent);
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

    private static void ResetEventManagerSubscriptions()
    {
        object eventManager = GetEventManagerSingleton();
        if (eventManager == null)
            return;

        FieldInfo dictionaryField = eventManager.GetType().GetField("eventDictionary", BindingFlags.Instance | BindingFlags.NonPublic);
        IDictionary dictionary = dictionaryField?.GetValue(eventManager) as IDictionary;
        dictionary?.Clear();
    }

    private static object GetEventManagerSingleton()
    {
        object singleton = GetSingletonInstance("EventManager");
        if (IsUnityObjectAlive(singleton))
            return singleton;

        return FindSceneComponent("EventManager");
    }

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

    private static bool IsUnityObjectAlive(object target)
    {
        if (target == null)
            return false;

        if (target is UnityEngine.Object unityObject)
            return unityObject != null;

        return true;
    }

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

    private static void TryInvokeNonPublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        method?.Invoke(instance, null);
    }

    private static object GetEnumValue(string enumTypeName, string valueName)
    {
        Type enumType = FindType(enumTypeName);
        return Enum.Parse(enumType, valueName);
    }

    private static void SubscribeGameEvent(object eventManager, string eventName, Action<object> handler)
    {
        object eventValue = GetEnumValue("GameEvent", eventName);
        MethodInfo subscribe = eventManager.GetType().GetMethod("Subscribe", BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(subscribe, "Không tìm thấy method Subscribe trong EventManager.");
        subscribe.Invoke(eventManager, new object[] { eventValue, handler });
    }

    private static object InvokePublic(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, new[] { arg });
    }

    private static object InvokePublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, null);
    }

    private static object InvokePrivateNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, null);
    }

    private static object InvokePrivate(object instance, string methodName, object arg)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, new[] { arg });
    }

    private static object GetProperty(object target, string propertyName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        return property.GetValue(target);
    }

    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
    }

    private static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        field.SetValue(target, value);
    }

    private static void SetAutoProperty(object target, string propertyName, object value)
    {
        string backingField = $"<{propertyName}>k__BackingField";
        FieldInfo field = target.GetType().GetField(backingField, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, $"Không tìm thấy backing field cho property {propertyName}.");
        field.SetValue(target, value);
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
        EmitInfo($"[Kết quả chạy][PHASE][{TestContext.CurrentContext.Test.Name}] {message}");
    }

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
}
