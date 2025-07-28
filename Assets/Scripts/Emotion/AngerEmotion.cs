using UnityEngine;

public class AngerEmotion : EffectEmotionBase
{
    [SerializeField] private CharStatSO _charStatSO;
    [SerializeField] private float _atkAmount = 5f; // Amount of attack
    public override void RegisterEffect()
    {
        base.RegisterEffect();
        Debug.Log("Anger emotion effect applied.");
        _charStatSO.SetStat(CharStat.ATK, _charStatSO.GetStat(CharStat.ATK) + _atkAmount);
    }
    public override void UnregisterEffect()
    {
        base.UnregisterEffect();
        Debug.Log("Anger emotion effect stopped applying.");
        _charStatSO.SetStat(CharStat.ATK, _charStatSO.GetStat(CharStat.ATK) - _atkAmount);
    }

}
