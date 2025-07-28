using UnityEngine;

public class JoyEmotion : EffectEmotionBase
{
    [SerializeField] private VoidEventChannelSO _startTotalTurnEventSO;
    public override void RegisterEffect()
    {
        base.RegisterEffect();
        _startTotalTurnEventSO.EventChannel += GetEffect;

    }
    public override void UnregisterEffect()
    {
        base.UnregisterEffect();
        _startTotalTurnEventSO.EventChannel -= GetEffect;
    }
    public override void GetEffect()
    {
        // Implement the specific effects of Joy emotion here
        Debug.Log("Joy emotion effect applied.");
    }
}
