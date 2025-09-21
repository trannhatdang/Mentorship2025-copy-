using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "RatioRewardListSO", menuName = "RatioReward/RatioRewardListSO", order = 0)]
public class RatioRewardListSO : ScriptableObject
{
    public List<RewardRatioSO> rewardList = new List<RewardRatioSO>();

    private int _sumWeight = 0;
    public void Init()
    {
        _sumWeight = 0;
        foreach (var rewardSO in rewardList)
        {
            rewardSO.Init();
            _sumWeight += rewardSO.GetWeight();
        }

        float sumRatio = 0f;
        for (int i = 0; i < rewardList.Count - 1; i++)
        {
            rewardList[i].ratio = (float)Math.Round((double)rewardList[i].GetWeight() / _sumWeight, 4) * 100f;
            sumRatio += rewardList[i].ratio;
        }
        rewardList[rewardList.Count - 1].ratio = (float)Math.Round((double)(100f - sumRatio), 2);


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
