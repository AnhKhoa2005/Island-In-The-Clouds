using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "ScriptableObjects/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public int id;
    public string enemyName;
    public PoolType poolType;
    public int coinReward;
    public EnemyStats enemyStats;
}
