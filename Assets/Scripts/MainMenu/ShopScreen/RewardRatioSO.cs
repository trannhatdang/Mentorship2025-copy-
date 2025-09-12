using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "RewardRatioSO", menuName = "RatioReward/RewardRatioSO")]
public class RewardRatioSO : ScriptableObject
{
    [SerializeField] private GameObject _reward;

    [HideInInspector]
    public List<GameObject> rewardPool = new List<GameObject>();


    [SerializeField] private int _weight;

    private int _initNum = 1;


    
    public void Init()
    {
        for (int i = 0; i < _initNum; i++)
        {
            GameObject newReward = Instantiate(_reward);
            newReward.SetActive(false);
            rewardPool.Add(newReward);
        }
    }
    public GameObject GetReward()
    {
        return rewardPool[0];
    }
    public int GetWeight()
    {
        return _weight;
    }
}