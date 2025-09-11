using UnityEngine;
using Cysharp.Threading.Tasks;
public class ParanoiaEmotion : FearEmotion
{
    private float _dodgeBoost = 100f; // Paranoia causes 100% dodge rate
    public async override UniTask RegisterEffect()
    {
        await base.RegisterEffect();
        _actualDodgeAmount = _dodgeBoost;
        _charStatSO.SetStat(CharStat.Dodge, _actualDodgeAmount);
    }
    public async override UniTask UnregisterEffect()
    {
        await base.UnregisterEffect();
        _charStatSO.SetStat(CharStat.Dodge, -_actualDodgeAmount);
    }
}
