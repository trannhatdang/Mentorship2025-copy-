using UnityEngine;

public class JoyEmotion : EffectEmotionBase
{
    // Ref in GameManager.
    [SerializeField] private VoidEventChannelSO _startTotalTurnEventSO;
    [SerializeField] private HPInforSO _hpInforSO;
    [SerializeField] float _healAmount = 30f; // Amount of health to heal each turn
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
    private void GetEffect()
    {
        // Implement the specific effects of Joy emotion here
        _hpInforSO.OnChangeHPEvent?.Invoke(_healAmount);
    }

}
