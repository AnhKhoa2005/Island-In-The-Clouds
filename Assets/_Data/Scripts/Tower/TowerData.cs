using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Tower Data", menuName = "ScriptableObjects/Tower Data", order = 51)]
public class TowerData : ScriptableObject
{
    public int id;
    public string towerName;
    public Sprite icon;
    public PoolType poolType;
    public int price;

    //Stat
    public TowerStats towerStats;
    //Skill
    public TowerSkill towerSkill;

}
