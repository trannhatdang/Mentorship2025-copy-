using Cysharp.Threading.Tasks;
using UnityEngine;

public class SorrowEmotion : EmotionBase
{
    protected float _sharedDamRatio = 30f; // Share 50% of the damage taken to the opponent.
                                         // [SerializeField] private CharStatSO _charStatSO;
                                         // private float _defAmount = 7f; // Amount of defense to increase each turn
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    public async override UniTask RegisterEffect()
    {
        await base.RegisterEffect();
        // _charStatSO.SetStat(CharStat.DEF, _charStatSO.GetStat(CharStat.DEF) + _defAmount);

    }
    public async override UniTask UnregisterEffect()
    {
        await base.UnregisterEffect();
        // _charStatSO.SetStat(CharStat.DEF, _charStatSO.GetStat(CharStat.DEF) - _defAmount);

    }
    
    public virtual float ShareInDam(float damage)
    {
        float sharedDamage = damage * (_sharedDamRatio / 100f);
        if (emotionHandler.GetCharacter() is Player)
        {
            _playableListInforSO.enemy.hpInforSO.OnChangeHPEvent?.Invoke(-sharedDamage);
        }
        else
        {   
            _playableListInforSO.player.hpInforSO.OnChangeHPEvent?.Invoke(-sharedDamage);
        }
        return damage - sharedDamage;
    }
}
