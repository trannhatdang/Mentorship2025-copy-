using UnityEngine;

public class FearEmotion : EffectEmotionBase
{
    [SerializeField] private CharStatSO _charStatSO;
    [SerializeField] private float _dodgeAmount = 3f; // Amount of defense to increase each turn
    public override void RegisterEffect()
    {
        base.RegisterEffect();
        _charStatSO.SetStat(CharStat.Dodge, _charStatSO.GetStat(CharStat.DEF) + _dodgeAmount);
    }
    
    public override void UnregisterEffect()
    {
        base.UnregisterEffect();
        _charStatSO.SetStat(CharStat.Dodge, _charStatSO.GetStat(CharStat.DEF) - _dodgeAmount);
    }
}
