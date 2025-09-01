using UnityEngine;

public class SorrowEmotion : EffectEmotionBase
{
    private float _sharedDamRatio = 50f; // Share 50% of the damage taken to the opponent.
                                         // [SerializeField] private CharStatSO _charStatSO;
                                         // private float _defAmount = 7f; // Amount of defense to increase each turn
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    public override void RegisterEffect()
    {
        base.RegisterEffect();
        // _charStatSO.SetStat(CharStat.DEF, _charStatSO.GetStat(CharStat.DEF) + _defAmount);

    }
    public override void UnregisterEffect()
    {
        base.UnregisterEffect();
        // _charStatSO.SetStat(CharStat.DEF, _charStatSO.GetStat(CharStat.DEF) - _defAmount);

    }
    
    public float ShareInDam(float damage)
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
