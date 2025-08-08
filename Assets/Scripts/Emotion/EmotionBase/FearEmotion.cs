using UnityEngine;

public class FearEmotion : EffectEmotionBase
{
    [SerializeField] private CharStatSO _charStatSO;

    // Increase 20% dodge rate.
    [SerializeField] private float _dodgeAmount = 20f;
    private float _actualDodgeAmount;
    public override void RegisterEffect()
    {
        base.RegisterEffect();
        _actualDodgeAmount = _charStatSO.GetStat(CharStat.Dodge) * (_dodgeAmount / 100f);
        _charStatSO.SetStat(CharStat.Dodge, _actualDodgeAmount);
    }
    
    public override void UnregisterEffect()
    {
        base.UnregisterEffect();
        _charStatSO.SetStat(CharStat.Dodge, -_actualDodgeAmount);
    }
}
