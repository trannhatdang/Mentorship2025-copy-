using CustomObjectPool;
using UnityEngine;

public class TestOPM : MonoBehaviour
{
    public GameObject reward;
    public void test()
    {
        reward = Instantiate(reward);
        reward.gameObject.SetActive(false);
        RewardEvent.RaiseEvent(reward, true);
    }
    
}
