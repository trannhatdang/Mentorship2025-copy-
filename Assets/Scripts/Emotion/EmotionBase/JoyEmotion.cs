using Cysharp.Threading.Tasks;
using UnityEngine;

public class JoyEmotion : EmotionBase
{
    // Ref in GameManager.
    // [SerializeField] private VoidEventChannelSO _startTotalTurnEventSO;
    // [SerializeField] private HPInforSO _hpInforSO;
    protected float _healAmount = 20f; // Amount of health to heal each turn
    public async override UniTask RegisterEffect()
    {
        await base.RegisterEffect();
        // _startTotalTurnEventSO.EventChannel += GetEffect;
        if(emotionHandler.previousEmotion != EmotionState.Joy) emotionHandler.GetCharacter().hpInforSO.OnChangeHPEvent?.Invoke(_healAmount);
    }
    public async override UniTask UnregisterEffect()
    {
        await base.UnregisterEffect();
        // _startTotalTurnEventSO.EventChannel -= GetEffect;
    }
    // private void GetEffect()
    // {
    //     // Implement the specific effects of Joy emotion here
    //     _hpInforSO.OnChangeHPEvent?.Invoke(_healAmount);
    // }

}
