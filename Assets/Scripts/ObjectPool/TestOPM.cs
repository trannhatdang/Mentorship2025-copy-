using CustomObjectPool;
using UnityEngine;

public class TestOPM : MonoBehaviour
{
    public float strength = 1f;
    public float duration = 1f;
    public void Test()
    {
        CamShakeEvent.RaiseEvent(strength, duration, isShakedUI: true);
    }
}
