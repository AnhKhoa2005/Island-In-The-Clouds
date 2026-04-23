using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PoolData", menuName = "ScriptableObjects/PoolData", order = 1)]
public class PoolData : ScriptableObject
{
    public PoolType poolType;
    public GameObject prefab;
    public int initialSize = 10;
    public int maxSize = 50;
    public string parentName;
}
