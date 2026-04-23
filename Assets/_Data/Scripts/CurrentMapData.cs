using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CurrentMapData", menuName = "ScriptableObjects/CurrentMapData", order = 1)]
public class CurrentMapData : ScriptableObject
{
    public MapData mapData;
    public bool hasLoading = false;
}
