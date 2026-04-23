using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapData", menuName = "ScriptableObjects/MapData", order = 1)]
[Serializable]
public class MapData : ScriptableObject
{
    [Header("Map Info==================================")]
    public int id;
    public string mapName;
    public int CoinStart;
    [Header("MainBase==================================")]
    public int mainBaseHealth;
    [Header("Towers==================================")]
    public List<TowerData> towerDatas = new List<TowerData>();
    [Header("Phases==================================")]
    public float timeBetweenPhases;

    public List<Phase> phases = new List<Phase>();
}

[Serializable]
public class Enemy
{
    public EnemyData enemyData;
    public int weight;
}

[Serializable]
public class Phase
{
    [Header("==========Phase Info")]
    public int phaseNumber;
    public float duration;
    public Vector2 spawnInterval;
    [Header("==========Percentage Increase Stats Per Phase")]
    [Range(0f, 5f)] public float healthIncreasePercentage;
    [Range(0f, 5f)] public float moveSpeedIncreasePercentage;
    [Range(0f, 5f)] public float damageIncreasePercentage;
    [Range(0f, 5f)] public float armorIncreasePercentage;

    [Header("==========Enemy Spawn Info")]
    public List<Enemy> enemies = new List<Enemy>();
}