using UnityEngine;

public class JoyEmotion : EmotionBase
{
    // Ref in GameManager.
    // [SerializeField] private VoidEventChannelSO _startTotalTurnEventSO;
    // [SerializeField] private HPInforSO _hpInforSO;
    private float _healAmount = 20f; // Amount of health to heal each turn
    public override void RegisterEffect()
    {
        base.RegisterEffect();
        // _startTotalTurnEventSO.EventChannel += GetEffect;
        if(emotionHandler.previousEmotion != EmotionState.Joy) emotionHandler.GetCharacter().hpInforSO.OnChangeHPEvent?.Invoke(_healAmount);
    }
    public override void UnregisterEffect()
    {
        base.UnregisterEffect();
        // _startTotalTurnEventSO.EventChannel -= GetEffect;
    }
    // private void GetEffect()
    // {
    //     // Implement the specific effects of Joy emotion here
    //     _hpInforSO.OnChangeHPEvent?.Invoke(_healAmount);
    // }

}
