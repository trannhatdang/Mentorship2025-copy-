using UnityEngine;

public class JoyEmotion : EffectEmotionBase
{
    [SerializeField] private VoidEventChannelSO _startTotalTurnEventSO;
    [SerializeField] private HPInforSO _hpInforSO;
    [SerializeField] float _healAmount = 5f; // Amount of health to heal each turn
    public override void RegisterEffect()
    {
        base.RegisterEffect();
        Debug.Log("Joy registers.");
        _startTotalTurnEventSO.EventChannel += GetEffect;

    }
    public override void UnregisterEffect()
    {
        base.UnregisterEffect();
        Debug.Log("Joy unregisters.");
        _startTotalTurnEventSO.EventChannel -= GetEffect;
    }
    private void GetEffect()
    {
        // Implement the specific effects of Joy emotion here
        Debug.Log("Joy emotion effect applied.");

        _hpInforSO.OnChangeHPEvent?.Invoke(_healAmount);
    }

}
