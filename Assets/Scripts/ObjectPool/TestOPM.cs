using CustomObjectPool;
using UnityEngine;

public class TestOPM : MonoBehaviour
{
    public CharacterBase player;
    public void test()
    {
        player.GetHit(10, EmotionState.Neutral);
    }
    
}
