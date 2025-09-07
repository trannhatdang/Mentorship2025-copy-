using Cysharp.Threading.Tasks;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class FearEmotion : EmotionBase
{
    [SerializeField] private CharStatSO _charStatSO;

    // Increase 50% dodge rate.
    private float _dodgeAmount = 50f;
    private float _actualDodgeAmount;
    public async override UniTask RegisterEffect()
    {
        await base.RegisterEffect();
        _actualDodgeAmount = _dodgeAmount;
        _charStatSO.SetStat(CharStat.Dodge, _actualDodgeAmount);
    }
    
    public async override UniTask UnregisterEffect()
    {
        await base.UnregisterEffect();
        _charStatSO.SetStat(CharStat.Dodge, -_actualDodgeAmount);
    }
}
