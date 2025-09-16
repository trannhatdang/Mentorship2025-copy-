using Cysharp.Threading.Tasks;
using UnityEngine;

public class FearEmotion : EmotionBase
{
    [SerializeField] protected CharStatSO _charStatSO;

    // Increase 50% dodge rate.
    protected float _dodgeAmount = 50f;
    protected float _actualDodgeAmount;
    public async override UniTask RegisterEffect()
    {
        await base.RegisterEffect();
        _actualDodgeAmount = _dodgeAmount;
        if(emotionHandler.previousEmotion != EmotionState.Fear)_charStatSO.SetStat(CharStat.Dodge, _actualDodgeAmount);
    }
    
    public async override UniTask UnregisterEffect()
    {
        await base.UnregisterEffect();
       if(emotionHandler.previousEmotion != EmotionState.Fear) _charStatSO.SetStat(CharStat.Dodge, -_actualDodgeAmount);
    }
}
