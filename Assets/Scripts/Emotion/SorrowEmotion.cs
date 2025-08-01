using UnityEngine;

public class SorrowEmotion : EffectEmotionBase
{
    [SerializeField] private CharStatSO _charStatSO;
    [SerializeField] private float _defAmount = 2f; // Amount of defense to increase each turn
    public override void RegisterEffect()
    {
        base.RegisterEffect();
        _charStatSO.SetStat(CharStat.DEF, _charStatSO.GetStat(CharStat.DEF) + _defAmount);
        
    }
    public override void UnregisterEffect()
    {
        base.UnregisterEffect();
        _charStatSO.SetStat(CharStat.DEF, _charStatSO.GetStat(CharStat.DEF) - _defAmount);
        
    }
}
