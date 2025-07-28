using UnityEngine;

public class SorrowEmotion : EffectEmotionBase
{
    [SerializeField] private CharStatSO _charStatSO;
    [SerializeField] private float _defAmount = 2f; // Amount of defense to increase each turn
    public override void RegisterEffect()
    {
        base.RegisterEffect();
        Debug.Log("Sorrow emotion effect applied.");
        _charStatSO.SetStat(CharStat.DEF, _charStatSO.GetStat(CharStat.DEF) + _defAmount);
        
    }
    public override void UnregisterEffect()
    {
        base.UnregisterEffect();
        Debug.Log("Sorrow emotion effect stopped applying.");
        _charStatSO.SetStat(CharStat.DEF, _charStatSO.GetStat(CharStat.DEF) - _defAmount);
        
    }
}
