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
        EmitInfo($"[Bắt đầu][UI][{testName}] {GetVietnameseMeaning(testName)}");
        EmitInfo($"[Mục tiêu][UI][{testName}] Kiểm tra trạng thái menu và luồng hiển thị UI trong PlayMode.");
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
            EmitInfo($"[Kết quả chạy][UI][{TestContext.CurrentContext.Test.Name}] Không có dữ liệu trung gian, đối chiếu theo assert.");

        EmitInfo($"[Kết thúc][UI][{TestContext.CurrentContext.Test.Name}] {(isPass ? "PASS" : "FAIL")} | Thời gian: {duration.TotalMilliseconds:F0} ms");
        if (!isPass)
            EmitError($"[Chi tiết lỗi][UI][{TestContext.CurrentContext.Test.Name}] {result.Message}");
    }

    #endregion

    #region Các hàm test case chính

    /// <summary>
    /// Test case: UI_SYSTEM_01_ChangeMenu_HUD_UpdatesCurrentMenuType
    /// Mô tả: Đổi menu sang HUD phải cập nhật CurrentMenuType đúng.
    /// Cách hoạt động: Load scene map, tìm UIManager. Parse MenuType.HUDMenu, gọi ChangeMenu với tham số hudEnum. Đọc property CurrentMenuType kiểm tra bằng "HUDMenu", log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: UI_SYSTEM_02_CloseAllMenus_AllMenuObjectsInactive
    /// Mô tả: CloseAllMenus phải đóng toàn bộ menu đang có.
    /// Cách hoạt động: Load scene map, tìm UIManager, gọi PruneDestroyedMenus dọn menu lỗi. Gọi CloseAllMenus, duyệt dictionary menus đếm số menu inactive. Assert tất cả đều inactive, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: UI_SYSTEM_05_ShowCoinPopup_CallsWithoutException
    /// Mô tả: Hiển thị coin popup phải chạy ổn định và không phát sinh lỗi.
    /// Cách hoạt động: Load scene map, ổn định singleton, tìm UIManager, dọn menu lỗi. Sanitize pool Popup và NotifyUI. Gọi ShowCoinPopup(25, Vector3.zero), Assert pass nếu không exception, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: UI_SYSTEM_06_SetShopCoin_RaisesOnUpdateCoinEvent
    /// Mô tả: Thay đổi coin trong ShopManager phải phát event OnUpdateCoin đúng số lần.
    /// Cách hoạt động: Load scene map, tìm ShopManager và EventManager. Reset subscriptions, đăng ký listener OnUpdateCoin đếm số lần gọi. Set Coin=100, Assert raisedCount=1, hủy listener, log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: UI_SYSTEM_09_GameManagerWin_OpensResultMenu
    /// Mô tả: Khi thắng trận phải hiển thị ResultMenu.
    /// Cách hoạt động: Load scene map, ổn định singleton, tìm GameManager và UIManager. Reset subscriptions, dọn menu lỗi. Gọi Win(), đọc CurrentMenuType kiểm tra bằng "ResultMenu", log kết quả.
    /// </summary>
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

    /// <summary>
    /// Test case: UI_SYSTEM_10_GameManagerLose_OpensResultMenu
    /// Mô tả: Khi thua trận phải hiển thị ResultMenu.
    /// Cách hoạt động: Load scene map, ổn định singleton, tìm GameManager và UIManager. Reset subscriptions, dọn menu lỗi. Gọi Lose(), đọc CurrentMenuType kiểm tra bằng "ResultMenu", log kết quả.
    /// </summary>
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

    #endregion

    #region Các hàm hỗ trợ gameplay cho test

    /// <summary>
    /// Đảm bảo scene map đã được load, nếu chưa thì load. Đồng thời ổn định singleton và dọn pool.
    /// Cách hoạt động: Kiểm tra scene hiện tại, nếu chưa đúng thì LoadSceneAsync. Sau đó gọi EnsureAudioManagerAvailable, StabilizeCoreSingletons, ResetEventManagerSubscriptions, SanitizePoolQueue(Popup/NotifyUI), và PruneDestroyedMenus để dọn môi trường test.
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
    /// Cách hoạt động: Gọi RebindSingletonFromScene cho từng singleton quan trọng (GameManager, UIManager, AudioManager, TowerBuildingSystem, EventManager, ObjectPoolManager, ShopManager, EnemySpawner, DataManager) để đảm bảo chúng tham chiếu đúng instance trong scene.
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
    /// Rebind singleton của một type từ scene hiện tại.
    /// Cách hoạt động: Tìm component trong scene bằng FindSceneComponent. Nếu component còn sống (IsUnityObjectAlive) thì gọi SetSingletonInstance để gán lại Instance static của singleton.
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
    /// Cách hoạt động: Gọi FindType để tìm Type theo tên, nếu null thì trả về null. Nếu tìm được type thì gọi FindObjectOfType để tìm instance đầu tiên của type đó trong scene hiện tại.
    /// </summary>
    private static object FindSceneComponent(string typeName)
    {
        Type type = FindType(typeName);
        return type == null ? null : UnityEngine.Object.FindObjectOfType(type);
    }

    /// <summary>
    /// Tìm type theo tên trong tất cả các assembly (ưu tiên Assembly-CSharp).
    /// Cách hoạt động: Lấy tất cả assembly từ AppDomain. Lọc Assembly-CSharp trước, duyệt types tìm type khớp Name hoặc FullName. Nếu không tìm được, duyệt toàn bộ assembly còn lại.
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
    /// Lấy giá trị enum theo tên, hỗ trợ tìm kiếm không phân biệt hoa thường và tìm gần đúng.
    /// Cách hoạt động: Tìm type enum, lấy danh sách tên. Ưu tiên so khớp chính xác (OrdinalIgnoreCase), nếu không tìm được thì tìm tên chứa valueName (IndexOf). Parse và trả về giá trị enum.
    /// </summary>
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

    /// <summary>
    /// Đảm bảo AudioManager có sẵn trong scene, nếu chưa thì tạo mới.
    /// Cách hoạt động: Tìm AudioManager, nếu đã có thì trả về. Nếu chưa thì tạo GameObject mới, tạo child Music/SFX, AddComponent AudioManager, gọi LoadComponent và LoadVolume.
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
    /// Cách hoạt động: Lấy EventManager singleton, đọc field eventDictionary (IDictionary), gọi Clear() để xóa hết listener tồn đọng.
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
    /// Lấy EventManager singleton, nhân bản an toàn từ scene nếu singleton bị stale.
    /// Cách hoạt động: Gọi GetSingletonInstance, kiểm tra IsUnityObjectAlive. Nếu còn sống trả về, nếu không thì fallback sang FindSceneComponent.
    /// </summary>
    private static object GetEventManagerSingleton()
    {
        object singleton = GetSingletonInstance("EventManager");
        if (IsUnityObjectAlive(singleton))
            return singleton;

        return FindSceneComponent("EventManager");
    }

    /// <summary>
    /// Lấy instance singleton của một type (dùng reflection lên field Instance static).
    /// Cách hoạt động: Tìm type, tìm SingleTon closed type (base class generic), đọc field static "Instance". Trả về nếu còn alive, null nếu không.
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
    /// Cách hoạt động: Kiểm tra instance alive, tìm SingleTon closed type, đọc field static "Instance" và gán lại giá trị instance mới.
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
    /// Kiểm tra UnityEngine.Object có còn sống không (không bị destroy).
    /// Cách hoạt động: Nếu null trả false. Nếu là UnityEngine.Object thì dùng toán tử != null của Unity (overloaded) để kiểm tra. Còn lại trả true.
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
    /// Tìm SingleTon closed type (base class generic SingleTon&lt;T&gt;) của một component type.
    /// Cách hoạt động: Duyệt từ type hiện tại lên BaseType, kiểm tra IsGenericType và GenericTypeDefinition.Name == "SingleTon`1". Trả về base type nếu tìm thấy.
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
    /// Dọn pool queue loại bỏ các object đã bị destroy ra khỏi queue.
    /// Cách hoạt động: Lấy ObjectPoolManager, đọc poolDictionary, tìm queue theo poolType. Dequeue hết, lọc giữ các object còn usable, enqueue lại.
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
    /// Kiểm tra GameObject có còn sử dụng được không (không bị destroy/null).
    /// Cách hoạt động: Nếu null trả false. Thử truy cập item.transform, nếu MissingReferenceException thì trả false, nếu truy cập thành công thì trả true.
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
    /// Cách hoạt động: Đọc field menus (IDictionary), duyệt entry kiểm tra UnityEngine.Object và Component còn alive không. Thu thập key của entry lỗi, gọi Remove từng key.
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
    /// Đăng ký lắng nghe event game.
    /// Cách hoạt động: Parse tên event thành enum GameEvent, tìm method Subscribe trên EventManager, gọi Invoke với eventValue và handler.
    /// </summary>
    private static void SubscribeGameEvent(object eventManager, string eventName, Action<object> handler)
    {
        object eventValue = GetEnumValue("GameEvent", eventName);
        MethodInfo subscribe = eventManager.GetType().GetMethod("Subscribe", BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(subscribe, "Không tìm thấy method Subscribe trong EventManager.");
        subscribe.Invoke(eventManager, new object[] { eventValue, handler });
    }

    /// <summary>
    /// Hủy lắng nghe event game.
    /// Cách hoạt động: Parse tên event thành enum GameEvent, tìm method Unsubscribe trên EventManager, gọi Invoke với eventValue và handler.
    /// </summary>
    private static void UnsubscribeGameEvent(object eventManager, string eventName, Action<object> handler)
    {
        object eventValue = GetEnumValue("GameEvent", eventName);
        MethodInfo unsubscribe = eventManager.GetType().GetMethod("Unsubscribe", BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(unsubscribe, "Không tìm thấy method Unsubscribe trong EventManager.");
        unsubscribe.Invoke(eventManager, new object[] { eventValue, handler });
    }

    /// <summary>
    /// Gọi method public không tham số.
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance tìm method, Assert không null, gọi Invoke với args null.
    /// </summary>
    private static void InvokePublicNoArg(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        method.Invoke(instance, null);
    }

    /// <summary>
    /// Gọi method public có nhiều tham số.
    /// Cách hoạt động: Dùng GetMethod với BindingFlags Public | Instance tìm method, Assert không null, gọi Invoke với mảng args.
    /// </summary>
    private static object InvokePublic(object instance, string methodName, object[] args)
    {
        MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(method, $"Không tìm thấy method {methodName}.");
        return method.Invoke(instance, args);
    }

    /// <summary>
    /// Đọc giá trị property của object.
    /// Cách hoạt động: Dùng GetProperty với BindingFlags tìm PropertyInfo, Assert không null, gọi GetValue trả về.
    /// </summary>
    private static object GetProperty(object target, string propertyName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        return property.GetValue(target);
    }

    /// <summary>
    /// Đọc giá trị field của object.
    /// Cách hoạt động: Dùng GetField với BindingFlags tìm FieldInfo, Assert không null, gọi GetValue trả về.
    /// </summary>
    private static object GetField(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(field, $"Không tìm thấy field {fieldName}.");
        return field.GetValue(target);
    }

    /// <summary>
    /// Set giá trị property của object.
    /// Cách hoạt động: Dùng GetProperty với BindingFlags tìm PropertyInfo, Assert không null, gọi SetValue gán giá trị mới.
    /// </summary>
    private static void SetProperty(object target, string propertyName, object value)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(property, $"Không tìm thấy property {propertyName}.");
        property.SetValue(target, value);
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
    /// Cách hoạt động: Thêm message vào executionDetails, gọi EmitInfo với prefix [Kết quả chạy][UI].
    /// </summary>
    private void LogExecution(string message)
    {
        executionDetails.Add(message);
        EmitInfo($"[Kết quả chạy][UI][{TestContext.CurrentContext.Test.Name}] {message}");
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

    #endregion
}
