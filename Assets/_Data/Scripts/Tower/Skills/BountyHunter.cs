using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BountyHunter", menuName = "ScriptableObjects/Tower Skills/Bounty Hunter")]
public class BountyHunter : TowerSkill
{
    public override void OnKill(TowerBase tower, EnemyBase enemy)
    {
        int coinReward = enemy.EnemyData.coinReward;
        ShopManager.Instance.Coin += coinReward;
        UIManager.Instance.ShowCoinPopup(coinReward, enemy.transform.position);
    }
}
