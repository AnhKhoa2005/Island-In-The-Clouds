using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;
using System.Linq;

public class GameManager : SingleTon<GameManager>
{
    [SerializeField] string pathCurrentMapData = "ScriptableObject/CurrentMapData/CurrentMapData";
    [SerializeField] CurrentMapData currentMapData;
    [SerializeField] MainBase mainBase;
    public MainBase MainBase => mainBase;

    protected async void Start()
    {
        await InitSoon();
        await RunInitFlow();
    }

    protected override void LoadComponent()
    {
        base.LoadComponent();
        if (currentMapData == null)
            currentMapData = Resources.Load<CurrentMapData>(pathCurrentMapData);

    }
    public async UniTask InitDatas()
    {
        //Phải khởi tạo data trước
        if (DataManager.Instance != null)
            await DataManager.Instance.Init();

        await Init();

        if (ObjectPoolManager.Instance != null)
            await ObjectPoolManager.Instance.Init(DataManager.Instance.PoolDataList);

        if (!currentMapData.hasLoading) //Gán Data của map hiện tại nếu không load bằng load level
        {
            AssignCurrentMapDataWhenNotLoadLevel();
        }

        string name = SceneManager.GetActiveScene().name;
        if (currentMapData.mapData == null || name.Equals("MainMenu")) //Nếu không có map nào hoặc đó là MainMenu thì khỏi cần khởi tạo mấy cái bên dưới
            return;

        if (TowerBuildingSystem.Instance != null)
            await TowerBuildingSystem.Instance.Init(currentMapData.mapData.towerDatas);

        if (ShopManager.Instance != null)
            await ShopManager.Instance.Init(currentMapData.mapData.CoinStart);

        if (EnemySpawner.Instance != null)
            await EnemySpawner.Instance.Init(currentMapData.mapData);

        InitMainBase();
    }

    public UniTask Init()
    {

        return UniTask.CompletedTask;
    }

    public UniTask InitSoon()
    {
        DOTween.SetTweensCapacity(5000, 500);
        UIManager.Instance.Init();
        return UniTask.CompletedTask;
    }

    private void InitMainBase()
    {
        if (mainBase == null)
            mainBase = FindObjectOfType<MainBase>();

        if (mainBase == null || currentMapData.mapData == null)
            return;

        mainBase.Init(currentMapData.mapData.mainBaseHealth);
    }


    private void AssignCurrentMapDataWhenNotLoadLevel()
    {
        string name = SceneManager.GetActiveScene().name;
        currentMapData.mapData = DataManager.Instance.MapDataList.Find(m => m.mapName == name);
    }
    public async UniTask RunInitFlow()
    {
        //Nếu không LoadScene thì bật UI
        // if (!currentMapData.hasLoading)
        UIManager.Instance.ChangeMenu(MenuType.LoadingMenu);

        await InitDatas();

        await UniTask.Delay(2000); //Giả lập thời gian load

        UIManager.Instance.CloseAllMenus();
        if (currentMapData.mapData == null)
            TimelineController.Instance.PlayTimeline("CutScene_1");
        else
            EnemySpawner.Instance.PrepareFirstPhase();

        currentMapData.hasLoading = false;
    }

    public void LoadLevel(MapData mapData)
    {
        currentMapData.mapData = mapData;
        LoadSceneAsync(mapData.mapName);
    }

    private async void LoadSceneAsync(string sceneName)
    {
        UIManager.Instance.ChangeMenu(MenuType.LoadingMenu);
        currentMapData.hasLoading = true;
        //Load bất đồng bộ

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            await UniTask.Yield();
        }
    }

    public void NextLevel()
    {
        int nextIndex = DataManager.Instance.MapDataList.IndexOf(currentMapData.mapData) + 1;
        MapData nextMapData = null;

        // Check bounds trước khi truy cập
        if (nextIndex < DataManager.Instance.MapDataList.Count)
        {
            nextMapData = DataManager.Instance.MapDataList[nextIndex];
        }

        if (nextMapData != null)
            LoadLevel(nextMapData);
    }
    public void ReplayLevel()
    {
        if (currentMapData.mapData == null)
            return;

        LoadSceneAsync(currentMapData.mapData.mapName);
    }
    public void GoToMainMenu()
    {
        this.currentMapData.mapData = null;
        LoadSceneAsync("MainMenu");
    }

    void OnApplicationQuit()
    {
        currentMapData.mapData = null;
        currentMapData.hasLoading = false;
    }

    public bool CheckGameOver()
    {
        if (mainBase.CurrentHealth > 0)
            return false;

        return true;
    }
    public void Lose()
    {
        ResultData resultData = new ResultData()
        {
            isWin = false,
            hasNextLevel = false
        };
        UIManager.Instance.ChangeMenu(MenuType.ResultMenu, true, resultData);
        AudioManager.Instance.PlayMusic(SoundType.Lose, false);
        TowerBuildingSystem.Instance.SetNone();
    }

    public void Win()
    {
        int nextIndex = DataManager.Instance.MapDataList.IndexOf(currentMapData.mapData) + 1;
        MapData nextMapData = null;

        // Check bounds trước khi truy cập
        if (nextIndex < DataManager.Instance.MapDataList.Count)
        {
            nextMapData = DataManager.Instance.MapDataList[nextIndex];
        }

        ResultData resultData = new ResultData()
        {
            isWin = true,
            hasNextLevel = nextMapData != null
        };
        UIManager.Instance.ChangeMenu(MenuType.ResultMenu, true, resultData);
        AudioManager.Instance.PlayMusic(SoundType.Win, false);
        TowerBuildingSystem.Instance.SetNone();
    }

    public void OpenMainMenu()
    {
        AudioManager.Instance.PlayMusic(SoundType.MusicBG_1);
        UIManager.Instance.ChangeMenu(MenuType.MainMenu);
    }

}
