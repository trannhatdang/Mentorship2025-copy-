using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RatioRewardListSO", menuName = "RatioReward/RatioRewardListSO", order = 0)]
public class RatioRewardListSO : ScriptableObject
{
    public List<RewardRatioSO> rewardList = new List<RewardRatioSO>();

    private int _sumWeight = 0;
    public void Init()
    {
        foreach (var rewardSO in rewardList)
        {
            rewardSO.Init();
            _sumWeight += rewardSO.GetWeight();
        }


    }
    public GameObject ReceiveReward()
    {


        int ranNum = UnityEngine.Random.Range(0, _sumWeight + 1);
        int _curWeight = 0;
        foreach (var rewardSO in rewardList)
        {
            _curWeight += rewardSO.GetWeight();
            if (ranNum <= _curWeight)
            {
                return rewardSO.GetReward();
            }
        }
        return null;
    }
}
