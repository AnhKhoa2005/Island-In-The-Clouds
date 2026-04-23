using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using InspectorGadgets.Attributes;
using UnityEngine.Timeline;
using Sirenix.OdinInspector;
using System.Linq;

public class DataManager : SingleTon<DataManager>
{
    [Header("==========Pool Data")]
    [SerializeField] string pathPoolData = "ScriptableObject/PoolData";
    [SerializeField] List<PoolData> poolDataList = new List<PoolData>();
    public List<PoolData> PoolDataList => poolDataList;

    [Header("==========Map Data")]
    [SerializeField] string pathMapData = "ScriptableObject/MapData";
    [SerializeField] List<MapData> mapDataList = new List<MapData>();
    public List<MapData> MapDataList => mapDataList;


    public UniTask Init()
    {
        LoadPoolData();
        LoadMapData();
        return UniTask.CompletedTask;
    }


    private void LoadMapData()
    {
        mapDataList = new List<MapData>(Resources.LoadAll<MapData>(pathMapData));
        mapDataList = mapDataList.OrderBy(map => map.id).ToList();
    }

    private void LoadPoolData()
    {
        poolDataList = new List<PoolData>(Resources.LoadAll<PoolData>(pathPoolData));
    }
}

