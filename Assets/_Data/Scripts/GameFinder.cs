using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Linq;


public class GameFinder : SingleTon<GameFinder>
{
    // === Vùng dành cho tính năng tìm đường dẫn trong Inspector (Dùng Odin) ===

    [Header("Tìm đường dẫn GameObject (Odin Inspector)")]
    [Tooltip("Tên GameObject mà bạn muốn tìm đường dẫn đầy đủ.")]
    [ValueDropdown("GetAllGameObjectNames")]
    [SerializeField]
    private string _targetObjectName = "";

    [Tooltip("Danh sách các đường dẫn đầy đủ của GameObject được tìm thấy. " +
             "Lưu ý: Chỉ tìm kiếm các GameObject đang hoạt động (Active).")]
    [ReadOnly]
    // ĐÃ SỬA LỖI CÚ PHÁP: Thuộc tính ShowIndexLabels được sử dụng thay vì IsShowIndexLabels.
    [ListDrawerSettings(ShowIndexLabels = true)]
    [SerializeField]
    private List<string> _foundFullPaths = new List<string> { "Chưa tìm kiếm..." };

    /// <summary>
    /// Phương thức này được gọi khi nhấn Button trong Inspector để tìm đường dẫn.
    /// </summary>
    [Button("Tìm Đường Dẫn Đầy Đủ (Full Path)")]
    private void FindFullPathInEditor()
    {
        if (string.IsNullOrEmpty(_targetObjectName))
        {
            _foundFullPaths = new List<string> { "Vui lòng chọn tên GameObject." };
            Debug.LogWarning("[GameFinder] Vui lòng chọn tên GameObject để tìm kiếm.");
            return;
        }

        // 1. Tìm tất cả GameObjects trong Scene có tên trùng khớp
        // Dùng FindObjectsOfType<GameObject>(true) để tìm cả Active và Inactive objects
        GameObject[] allObjects = FindObjectsOfType<GameObject>(true)
                                  .Where(go => go.name == _targetObjectName)
                                  .ToArray();

        if (allObjects.Length == 0)
        {
            _foundFullPaths = new List<string> { $"KHÔNG tìm thấy GameObject có tên '{_targetObjectName}'." };
            Debug.LogError($"[GameFinder] KHÔNG tìm thấy GameObject có tên '{_targetObjectName}'.");
            return;
        }

        // 2. Lấy đường dẫn của TẤT CẢ đối tượng tìm thấy
        _foundFullPaths.Clear();
        foreach (GameObject obj in allObjects)
        {
            string fullPath = GetFullPath(obj.transform);
            _foundFullPaths.Add(fullPath);
        }

        if (_foundFullPaths.Count > 1)
        {
            Debug.LogWarning($"[GameFinder] Tìm thấy {allObjects.Length} GameObject cùng tên '{_targetObjectName}'. " +
                             $"Vui lòng kiểm tra danh sách đường dẫn bên dưới!");
        }
        else if (_foundFullPaths.Count == 1)
        {
            Debug.Log($"[GameFinder] Đã tìm thấy đường dẫn đầy đủ cho '{_targetObjectName}': {_foundFullPaths[0]}");
        }
    }

    /// <summary>
    /// Thuộc tính giúp Odin Inspector tạo danh sách thả xuống từ tất cả tên GameObject trong Scene.
    /// </summary>
    private IEnumerable<string> GetAllGameObjectNames()
    {
        // Chỉ lấy tên các GameObject đang hoạt động (false) để làm gọn danh sách cho dropdown
        return FindObjectsOfType<GameObject>(false)
               .Select(go => go.name)
               .Distinct(); // Lấy tên duy nhất
    }

    /// <summary>
    /// Phương thức đệ quy để xây dựng đường dẫn đầy đủ từ Transform.
    /// </summary>
    private static string GetFullPath(Transform transform)
    {
        if (transform.parent == null)
        {
            // Đây là Root GameObject trong Scene
            return transform.name;
        }

        // Đệ quy lên parent và nối tên con vào sau
        return GetFullPath(transform.parent) + "/" + transform.name;
    }

    // =========================================================================
    // === Các phương thức tìm kiếm gốc (GIỮ NGUYÊN) ===

    /// <summary>
    /// ✅ Static method - Hoạt động cả Edit Mode và Play Mode
    /// Tìm Component từ đường dẫn đầy đủ (Root/Child/GrandChild...)
    /// </summary>
    /// <param name="fullPath">Ví dụ: "Canvas/WeaponShopPanel/MainWeaponPanel/..."</param>
    public static T FindStatic<T>(string fullPath) where T : Component
    {
        if (string.IsNullOrEmpty(fullPath)) return null;

        // 1. Tách tên Root và đường dẫn con
        string rootName;
        string childPath;

        int firstSlashIndex = fullPath.IndexOf('/');

        if (firstSlashIndex == -1)
        {
            rootName = fullPath;
            childPath = "";
        }
        else
        {
            rootName = fullPath.Substring(0, firstSlashIndex);
            childPath = fullPath.Substring(firstSlashIndex + 1);
        }

        // 2. Tìm Root GameObject trong Scene
        GameObject rootObj = GameObject.Find(rootName);

        if (rootObj == null)
        {
            Debug.LogWarning($"[GameFinder] Không tìm thấy Root GameObject '{rootName}' trong Scene!");
            return null;
        }

        // 3. Nếu path chỉ có mỗi tên Root
        if (string.IsNullOrEmpty(childPath))
        {
            T component = rootObj.GetComponent<T>();
            if (component == null)
                Debug.LogWarning($"[GameFinder] Object '{rootName}' KHÔNG có component {typeof(T).Name}");
            return component;
        }

        // 4. Tìm đường dẫn con từ Root
        Transform targetTransform = rootObj.transform.Find(childPath);

        if (targetTransform != null)
        {
            T component = targetTransform.GetComponent<T>();
            if (component == null)
                Debug.LogWarning($"[GameFinder] Có object '{childPath}' nhưng không có component {typeof(T).Name}");

            return component;
        }
        else
        {
            Debug.LogError($"[GameFinder] Tìm thấy Root '{rootName}' nhưng KHÔNG tìm thấy đường dẫn con: '{childPath}'");
            return null;
        }
    }

    /// <summary>
    /// Instance method - Gọi static method bên trong
    /// </summary>
    public T Find<T>(string fullPath) where T : Component
    {
        return FindStatic<T>(fullPath);
    }
}