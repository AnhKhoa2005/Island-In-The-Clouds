using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.EventSystems;
using System.Linq;

public class TowerBuildingSystem : SingleTon<TowerBuildingSystem>
{
    [SerializeField] LayerMask buildNodeLayerMask;
    [Header("=====The tower currently selected to build=====")]
    [SerializeField] TowerData selectedTowerDataToBuild;
    public TowerData SelectedTowerDataToBuild => selectedTowerDataToBuild;
    [SerializeField] RaycastHit selectedHitToBuild;

    [Header("=====The tower that has already been built is currently being selected.=====")]
    [SerializeField] TowerBase selectedTowerBase;
    public TowerBase SelectedTowerBase => selectedTowerBase;

    [Header("=====Tower Data=====")]
    [SerializeField] List<TowerData> towerDataList = new List<TowerData>();
    public List<TowerData> TowerDataList => towerDataList;

    [Header("=====Prefabs Tower Item=====")]
    [SerializeField] string pathTowerItemPrefab = "Prefabs/UI/TowerItem";
    [SerializeField] GameObject towerItemPrefab;
    public GameObject TowerItemPrefab => towerItemPrefab;

    [Header("=====Build Nodes=====")]
    [SerializeField] string pathBuildNodes = "BuildNodes";
    [SerializeField] List<BuildNodes> buildNodes = new List<BuildNodes>();

    [Serializable]
    public class BuildNodes
    {
        [Header("Node Info")]
        public string UDID;
        public GameObject node;
        public bool isBuilt;

        [Header("Tower Info")]
        public PoolType poolType = PoolType.None;
        public GameObject towerObject;
        [Header("Ghost Object")]
        public GameObject ghostObject;
    }
    [SerializeField] Vector3 offsetTower = new Vector3(0, 1f, 0);
    [SerializeField] Vector3 offsetSmoke = new Vector3(0, 1f, 0);

    public enum BuildModeState
    {
        None = 0,
        Normal = 1,
        Build = 2,
        PrepareBuild = 3,
        Upgrade = 4
    }

    [SerializeField] BuildModeState currentBuildMode = BuildModeState.Normal;

    [SerializeField] float rayDistance = 100f;

    private bool ignoreInputThisFrame = false;


    #region Loads
    private void LoadTowerData(List<TowerData> towerDatas)
    {
        towerDataList.Clear();
        foreach (TowerData towerData in towerDatas)
        {
            towerDataList.Add(towerData);
        }

        towerDataList = towerDataList.OrderBy(t => t.id).ToList();
    }

    private void LoadBuildNodes()
    {
        var map = GameObject.FindGameObjectWithTag("Map").gameObject;
        var buildNodes = map.transform.Find(pathBuildNodes);

        if (buildNodes != null)
        {
            this.buildNodes.Clear();
            foreach (Transform child in buildNodes.transform)
            {
                BuildNodes buildNode = new BuildNodes()
                {
                    UDID = Guid.NewGuid().ToString(),
                    node = child.gameObject,
                    isBuilt = false,
                    poolType = PoolType.None,
                    towerObject = null
                };
                this.buildNodes.Add(buildNode);
            }
        }
    }
    protected override void LoadComponent()
    {
        LoadTowerItemPrefab();
    }

    private void LoadTowerItemPrefab() => towerItemPrefab = Resources.Load<GameObject>(pathTowerItemPrefab);

    #endregion

    #region Init and Method Unity
    public UniTask Init(List<TowerData> towerDatas)
    {
        LoadTowerData(towerDatas);
        LoadBuildNodes();
        SubscribeEvent();

        return UniTask.CompletedTask;
    }
    void SubscribeEvent()
    {
        UnSubscribeEvent();

        EventManager.Instance.Subscribe(GameEvent.OnBuildTower, _ => BuildTower());
        EventManager.Instance.Subscribe(GameEvent.OnCloseBuildMenu, _ => ClosePrepareBuild());
        EventManager.Instance.Subscribe(GameEvent.OnDestroyTower, _ => DestroyTower());
        EventManager.Instance.Subscribe(GameEvent.OnCloseTowerActionMenu, _ => CloseTowerActionMenu());
        EventManager.Instance.Subscribe(GameEvent.OnCloseUpgradeMenu, _ => CloseUpgradeMenu());
    }

    void UnSubscribeEvent()
    {
        EventManager.Instance.Unsubscribe(GameEvent.OnBuildTower, _ => BuildTower());
        EventManager.Instance.Unsubscribe(GameEvent.OnCloseBuildMenu, _ => ClosePrepareBuild());
        EventManager.Instance.Unsubscribe(GameEvent.OnDestroyTower, _ => DestroyTower());
        EventManager.Instance.Unsubscribe(GameEvent.OnCloseTowerActionMenu, _ => CloseTowerActionMenu());
        EventManager.Instance.Unsubscribe(GameEvent.OnCloseUpgradeMenu, _ => CloseUpgradeMenu());
    }
    void OnDestroy()
    {
        UnSubscribeEvent();
    }

    #endregion

    #region Update Mode
    void Update()
    {
        BuildMode();
        NormalMode();
    }
    #endregion

    #region Methods Build Tower

    public void SetNormalMode() => currentBuildMode = BuildModeState.Normal;
    public void SetNone() => currentBuildMode = BuildModeState.None;
    private void NormalMode()
    {
        if (currentBuildMode != BuildModeState.Normal)
            return;

        // Bỏ qua input frame đầu tiên sau khi vào normal mode
        if (ignoreInputThisFrame)
        {
            ignoreInputThisFrame = false;
            return;
        }

        if (!TryGetPointerUpPosition(out Vector3 inputPosition))
            return;

        if (IsPointerOverUI())
            return;

        Ray ray = Camera.main.ScreenPointToRay(inputPosition);
        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, buildNodeLayerMask)) //Nếu chạm vào tower
        {
            if (!CheckTowerBuilt(hit))
                return;

            foreach (var buildNode in buildNodes)
            {
                if (buildNode.node != hit.collider.gameObject)
                    continue;

                //Getcomponent tower để lấy towerdata 
                var tower = buildNode.towerObject.GetComponent<TowerBase>();

                if (tower == null)
                    return;

                OpenTowerActionMenu(tower);
            }
        }
    }

    private void DestroyTower()
    {
        foreach (var buildNode in buildNodes)
        {
            if (buildNode.UDID != selectedTowerBase.UDID)
                continue;

            ObjectPoolManager.Instance.ReturnToPool(buildNode.poolType, buildNode.towerObject);

            buildNode.poolType = PoolType.None;
            buildNode.towerObject = null;
            buildNode.isBuilt = false;

            Vector3 smokePosition = buildNode.node.transform.position + this.offsetTower + this.offsetSmoke;
            CreateSmokeEffect(smokePosition, 0);
        }

        CloseTowerActionMenu();
    }

    private void OpenTowerActionMenu(TowerBase towerBase)
    {
        selectedTowerBase = towerBase;
        UIManager.Instance.ChangeMenu(MenuType.TowerActionMenu);
        currentBuildMode = BuildModeState.Upgrade;
    }
    private void CloseTowerActionMenu()
    {
        selectedTowerBase = null;
        ignoreInputThisFrame = true;
        currentBuildMode = BuildModeState.Normal;
    }

    private void CloseUpgradeMenu()
    {
        selectedTowerBase = null;
        ignoreInputThisFrame = true;
        currentBuildMode = BuildModeState.Normal;
    }
    private void BuildMode() // Bắn tia để bật UI
    {
        if (currentBuildMode != BuildModeState.Build)
            return;

        // Bỏ qua input frame đầu tiên sau khi vào build mode
        if (ignoreInputThisFrame)
        {
            ignoreInputThisFrame = false;
            return;
        }

        if (!TryGetPointerUpPosition(out Vector3 inputPosition))
            return;

        if (IsPointerOverUI())
            return;

        Ray ray = Camera.main.ScreenPointToRay(inputPosition);
        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, buildNodeLayerMask)) //Nếu chạm vào vật thể
        {
            if (CheckBuildNode(hit))
            {
                PrepareBuild(hit);
            }
            else
            {
                UIManager.Instance.ShowNotify("Hãy chọn đúng vị trí để xây", Color.red);
                AudioManager.Instance.PlaySFX(SoundType.Warning);
                DisableBuildMode();
            }
        }
        else //Nêu không chạm vào vật thể nào
        {
            UIManager.Instance.ShowNotify("Hãy chọn đúng vị trí để xây", Color.red);
            AudioManager.Instance.PlaySFX(SoundType.Warning);
            DisableBuildMode();
        }
    }

    public void BuildTower()
    {
        //Xây tháp tại vị trí đã chọn
        foreach (var buildNode in buildNodes)
        {
            if (buildNode.node != selectedHitToBuild.collider.gameObject)
                continue;

            Vector3 towerPosition = buildNode.node.transform.position + offsetTower;
            GameObject tower = ObjectPoolManager.Instance.SpawnFromPool(selectedTowerDataToBuild.poolType,
                                                                        towerPosition,
                                                                        Quaternion.identity);

            if (tower == null)
                return;

            tower.GetComponent<TowerBase>().Init(selectedTowerDataToBuild, buildNode.UDID);

            buildNode.poolType = selectedTowerDataToBuild.poolType;
            buildNode.towerObject = tower;
            buildNode.isBuilt = true;

            //Tạo hiệu ứng khói xây dựng
            CreateSmokeEffect(towerPosition + offsetSmoke);
            AudioManager.Instance.PlaySFX(SoundType.BuildTower);
        }

        ClosePrepareBuild();
    }
    private void PrepareBuild(RaycastHit hit)
    {
        EnableHighlightGhostObject(hit);
        UIManager.Instance.ChangeMenu(MenuType.BuildMenu);

        selectedHitToBuild = hit;
        currentBuildMode = BuildModeState.PrepareBuild;
    }

    public void ClosePrepareBuild()
    {
        DisableHighlightGhostObject();
        DisableBuildMode();
        UIManager.Instance.ChangeMenu(MenuType.HUDMenu);
    }
    public void EnableBuildMode(TowerData towerData)
    {
        //Tạo các ghost tower trên các build 
        ClearGhostTowers();
        foreach (var buildNode in buildNodes)
        {
            if (!buildNode.isBuilt)
            {
                Vector3 offsetGhost = buildNode.node.transform.position + offsetTower;
                var ghostTower = ObjectPoolManager.Instance.SpawnFromPool(PoolType.GhostObject, offsetGhost, Quaternion.identity);
                buildNode.ghostObject = ghostTower;
            }
        }

        DisableHighlightGhostObject();

        selectedTowerDataToBuild = towerData; // Lưu towerData đã chọn để sử dụng để xây sau này
        ignoreInputThisFrame = true; // Bỏ qua input frame đầu để tránh trigger ngay
        currentBuildMode = BuildModeState.Build;
    }

    public void DisableBuildMode()
    {
        // Xử lý khi thoát chế độ xây dựng
        ClearGhostTowers();

        ignoreInputThisFrame = true; // Bỏ qua input frame đầu để tránh trigger ngay
        currentBuildMode = BuildModeState.Normal;
    }
    #endregion

    #region Highlight Ghost Object
    private void EnableHighlightGhostObject(RaycastHit hit)
    {
        foreach (var buildNode in buildNodes)
        {
            if (buildNode.node != hit.collider.gameObject)
                continue;

            // Highlight ghost object
            if (buildNode.ghostObject == null)
                return;
            // Thay đổi màu sắc hoặc hiệu ứng của ghost object để làm nổi bật
            Renderer renderer = buildNode.ghostObject.GetComponent<Renderer>();
            if (renderer == null)
                return;

            renderer.material.color = Color.yellow; // Ví dụ: đổi màu thành xanh lá cây
        }
    }


    private void DisableHighlightGhostObject()
    {
        foreach (var buildNode in buildNodes)
        {
            // Highlight ghost object
            if (buildNode.ghostObject == null)
                continue;
            // Thay đổi màu sắc hoặc hiệu ứng của ghost object để làm nổi bật
            Renderer renderer = buildNode.ghostObject.GetComponent<Renderer>();
            if (renderer == null)
                return;

            renderer.material.color = Color.green; // Ví dụ: đổi màu thành xanh lá cây
        }
    }
    #endregion

    #region Methods Support
    private void ClearGhostTowers()
    {
        foreach (var buildNode in buildNodes)
        {
            if (buildNode.ghostObject != null)
            {
                ObjectPoolManager.Instance.ReturnToPool(PoolType.GhostObject, buildNode.ghostObject);
                buildNode.ghostObject = null;
            }
        }
    }

    private bool CheckBuildNode(RaycastHit hit)
    {
        //Kiểm tra xem có chạm vào BuildNode không
        if (!hit.collider.CompareTag("BuildNode"))
            return false;

        //Kiểm tra xem BuildNode đã có tháp chưa
        foreach (var buildNode in buildNodes)
        {
            if (buildNode.node == hit.collider.gameObject && buildNode.isBuilt)
                return false;
        }

        return true;
    }

    private bool CheckTowerBuilt(RaycastHit hit)
    {
        //Kiểm tra xem có chạm vào BuildNode nào không
        if (!hit.collider.CompareTag("BuildNode"))
            return false;

        //Kiểm tra xem BuildNode đã có tháp chưa
        foreach (var buildNode in buildNodes)
        {
            if (buildNode.node != hit.collider.gameObject) //Lọc qua các BuildNode khác
                continue;

            if (!buildNode.isBuilt) //Nếu BuildNode chưa có tháp thì return false
                return false;
        }

        return true;
    }

    private async void CreateSmokeEffect(Vector3 offsetTower, float delay = 0.3f)
    {
        //Đợi tháp đặt xuống rồi tạo hiệu ứng khói
        await UniTask.Delay(TimeSpan.FromSeconds(delay));
        GameObject smokeEffect = ObjectPoolManager.Instance.SpawnFromPool(PoolType.SmokeBuildTower,
                                                                        offsetTower,
                                                                        Quaternion.identity);
        //Hủy hiệu ứng khói sau 1 giây      
        await UniTask.Delay(TimeSpan.FromSeconds(1));
        ObjectPoolManager.Instance.ReturnToPool(PoolType.SmokeBuildTower, smokeEffect);
    }



    private bool IsPointerOverUI()
    {
        if (Input.touchCount > 0)
            return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);

        return EventSystem.current.IsPointerOverGameObject();
    }

    private bool TryGetPointerUpPosition(out Vector3 position)
    {
        // Mobile
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended)
        {
            position = Input.GetTouch(0).position;
            return true;
        }

        // PC
        if (Input.GetMouseButtonUp(0))
        {
            position = Input.mousePosition;
            return true;
        }

        position = default;
        return false;

    }
    #endregion
}