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

public class PMUISystemTest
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
        EmitInfo($"[Bắt đầu][UI][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][UI][{testName}] Kiểm tra trạng thái menu và luồng hiển thị UI trong PlayMode.");
    }

    [TearDown]
    public void TearDown()
    {
        Time.timeScale = 1f;

        TimeSpan duration = DateTime.UtcNow - testStartTime;
        var result = TestContext.CurrentContext.Result;
        bool isPass = result.Outcome.Status == TestStatus.Passed;

        if (executionDetails.Count == 0)
            EmitInfo($"[Kết quả chạy][UI][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][UI][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][UI][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    [UnityTest]
    public IEnumerator UI_SYSTEM_01_ChangeMenu_HUD_UpdatesCurrentMenuType()
    {
        yield return EnsureMapLoaded();
        object uiManager = FindSceneComponent("UIManager");
        Assert.IsNotNull(uiManager, "Không tìm thấy UIManager trong scene.");

        object hudEnum = GetEnumValue("MenuType", "HUDMenu");
        InvokePublic(uiManager, "ChangeMenu", new[] { hudEnum, false, null });
        yield return null;

        object currentMenuType = GetProperty(uiManager, "CurrentMenuType");
        Assert.AreEqual("HUDMenu", currentMenuType.ToString(), "CurrentMenuType phải là HUDMenu sau ChangeMenu.");

        LogExecution($"Đổi menu thành công, CurrentMenuType={currentMenuType}.");
    }

    [UnityTest]
    public IEnumerator UI_SYSTEM_02_CloseAllMenus_AllMenuObjectsInactive()
    {
        yield return EnsureMapLoaded();
        object uiManager = FindSceneComponent("UIManager");
        Assert.IsNotNull(uiManager, "Không tìm thấy UIManager trong scene.");

        PruneDestroyedMenus(uiManager);

        InvokePublicNoArg(uiManager, "CloseAllMenus");
        yield return null;

        PruneDestroyedMenus(uiManager);

        object menusObj = GetField(uiManager, "menus");
        int totalMenu = 0;
        int inactiveCount = 0;

        IEnumerable entries = menusObj as IEnumerable;
        foreach (object entry in entries)
        {
            object menuBase = GetProperty(entry, "Value");
            GameObject menuObj = ((Component)menuBase).gameObject;
            totalMenu++;
            if (!menuObj.activeSelf)
                inactiveCount++;
        }

        Assert.Greater(totalMenu, 0, "Danh sách menu phải có ít nhất một phần tử.");
        Assert.AreEqual(totalMenu, inactiveCount, "Tất cả menu phải ở trạng thái đóng sau CloseAllMenus.");

        LogExecution($"CloseAllMenus đã đóng {inactiveCount}/{totalMenu} menu.");
    }

    [UnityTest]
    public IEnumerator UI_SYSTEM_05_ShowCoinPopup_CallsWithoutException()
    {
        yield return EnsureMapLoaded();
        StabilizeCoreSingletons();
        object uiManager = FindSceneComponent("UIManager");
        Assert.IsNotNull(uiManager, "Không tìm thấy UIManager trong scene.");

        PruneDestroyedMenus(uiManager);

        SanitizePoolQueue("Popup");
        SanitizePoolQueue("NotifyUI");

        InvokePublic(uiManager, "ShowCoinPopup", new object[] { 25, Vector3.zero });
        yield return null;

        Assert.IsTrue(true, "ShowCoinPopup phải chạy ổn định không phát sinh exception.");
        LogExecution("Đã gọi ShowCoinPopup(25, Vector3.zero) thành công.");
    }

    [UnityTest]
    public IEnumerator UI_SYSTEM_06_SetShopCoin_RaisesOnUpdateCoinEvent()
    {
        yield return EnsureMapLoaded();
        object shopManager = FindSceneComponent("ShopManager");
        object eventManager = GetEventManagerSingleton();

        Assert.IsNotNull(shopManager, "Không tìm thấy ShopManager trong scene.");
        Assert.IsNotNull(eventManager, "Không tìm thấy EventManager trong scene.");

        // Cô lập test: loại listener tồn đọng từ các test chạy trước.
        ResetEventManagerSubscriptions();

        int raisedCount = 0;
        Action<object> listener = _ => raisedCount++;
        SubscribeGameEvent(eventManager, "OnUpdateCoin", listener);

        try
        {
            SetProperty(shopManager, "Coin", 100);
            yield return null;
        }
        finally
        {
            UnsubscribeGameEvent(eventManager, "OnUpdateCoin", listener);
        }

        Assert.AreEqual(1, raisedCount, "Set Coin phải phát OnUpdateCoin đúng một lần.");
        LogExecution($"Set Coin=100, số lần nhận OnUpdateCoin={raisedCount}.");
    }

    [UnityTest]
    public IEnumerator UI_SYSTEM_09_GameManagerWin_OpensResultMenu()
    {
        yield return EnsureMapLoaded();
        StabilizeCoreSingletons();
        object gameManager = FindSceneComponent("GameManager");
        object uiManager = FindSceneComponent("UIManager");

        Assert.IsNotNull(gameManager, "Không tìm thấy GameManager trong scene.");
        Assert.IsNotNull(uiManager, "Không tìm thấy UIManager trong scene.");

        ResetEventManagerSubscriptions();
        PruneDestroyedMenus(uiManager);

        InvokePublicNoArg(gameManager, "Win");
        yield return null;

        PruneDestroyedMenus(uiManager);

        object currentMenuType = GetProperty(uiManager, "CurrentMenuType");
        Assert.AreEqual("ResultMenu", currentMenuType.ToString(), "Win phải mở ResultMenu.");

        LogExecution($"GameManager.Win đã mở menu kết quả: {currentMenuType}.");
    }

    [UnityTest]
    public IEnumerator UI_SYSTEM_10_GameManagerLose_OpensResultMenu()
    {
        yield return EnsureMapLoaded();
        StabilizeCoreSingletons();
        object gameManager = FindSceneComponent("GameManager");
        object uiManager = FindSceneComponent("UIManager");

        Assert.IsNotNull(gameManager, "Không tìm thấy GameManager trong scene.");
        Assert.IsNotNull(uiManager, "Không tìm thấy UIManager trong scene.");

        ResetEventManagerSubscriptions();
        PruneDestroyedMenus(uiManager);

        InvokePublicNoArg(gameManager, "Lose");
        yield return null;

        PruneDestroyedMenus(uiManager);

        object currentMenuType = GetProperty(uiManager, "CurrentMenuType");
        Assert.AreEqual("ResultMenu", currentMenuType.ToString(), "Lose phải mở ResultMenu.");

        LogExecution($"GameManager.Lose đã mở menu kết quả: {currentMenuType}.");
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

    private static object GetEnumValue(string enumTypeName, string valueName)
    {
        Type enumType = FindType(enumTypeName);
        string[] enumNames = Enum.GetNames(enumType);
        string resolvedName = enumNames.FirstOrDefault(name => string.Equals(name, valueName, StringComparison.OrdinalIgnoreCase));
        if (resolvedName == null)
            resolvedName = enumNames.FirstOrDefault(name => name.IndexOf(valueName, StringComparison.OrdinalIgnoreCase) >= 0);

        Assert.IsNotNull(resolvedName, $"Không tìm thấy giá trị enum {valueName} trong {enumTypeName}.");
        return Enum.Parse(enumType, resolvedName, true);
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

    private static void SubscribeGameEvent(object eventManager, string eventName, Action<object> handler)
    {
        object eventValue = GetEnumValue("GameEvent", eventName);
        MethodInfo subscribe = eventManager.GetType().GetMethod("Subscribe", BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(subscribe, "Không tìm thấy method Subscribe trong EventManager.");
        subscribe.Invoke(eventManager, new object[] { eventValue, handler });
    }

    private static void UnsubscribeGameEvent(object eventManager, string eventName, Action<object> handler)
    {
        object eventValue = GetEnumValue("GameEvent", eventName);
        MethodInfo unsubscribe = eventManager.GetType().GetMethod("Unsubscribe", BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(unsubscribe, "Không tìm thấy method Unsubscribe trong EventManager.");
        unsubscribe.Invoke(eventManager, new object[] { eventValue, handler });
    }

    private static void InvokePublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        method.Invoke(instance, null);
    }

    private static object InvokePublic(object instance, string methodName, object[] args)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, args);
    }

    private static object GetProperty(object target, string propertyName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        return property.GetValue(target);
    }

    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
    }

    private static void SetProperty(object target, string propertyName, object value)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        property.SetValue(target, value);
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
        EmitInfo($"[Kết quả chạy][UI][{TestContext.CurrentContext.Test.Name}] {message}");
    }

    private static string GetVietnameseMeaning(string testName)
    {
        switch (testName)
        {
            case "UI_SYSTEM_01_ChangeMenu_HUD_UpdatesCurrentMenuType":
                return "Đổi menu sang HUD phải cập nhật CurrentMenuType đúng.";
            case "UI_SYSTEM_02_CloseAllMenus_AllMenuObjectsInactive":
                return "CloseAllMenus phải đóng toàn bộ menu đang có.";
            case "UI_SYSTEM_05_ShowCoinPopup_CallsWithoutException":
                return "Hiển thị coin popup phải chạy ổn định và không phát sinh lỗi.";
            case "UI_SYSTEM_06_SetShopCoin_RaisesOnUpdateCoinEvent":
                return "Thay đổi coin trong ShopManager phải phát event OnUpdateCoin đúng số lần.";
            case "UI_SYSTEM_09_GameManagerWin_OpensResultMenu":
                return "Khi thắng trận phải hiển thị ResultMenu.";
            case "UI_SYSTEM_10_GameManagerLose_OpensResultMenu":
                return "Khi thua trận phải hiển thị ResultMenu.";
            default:
                return "Kiểm tra hành vi UI trong PlayMode.";
        }
    }
}
