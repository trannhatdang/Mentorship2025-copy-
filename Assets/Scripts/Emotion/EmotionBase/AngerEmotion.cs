using Cysharp.Threading.Tasks;
using UnityEngine;

public class AngerEmotion : EmotionBase
{
    // [SerializeField] private CharStatSO _charStatSO;
    // [SerializeField] private float _atkAmount = 9f; // Amount of attack
    public async override UniTask RegisterEffect()
    {
        await base.RegisterEffect();
        // _charStatSO.SetStat(CharStat.ATK, _atkAmount);
        emotionHandler.GetCharacter().Attack(); // Immediately attack when anger is registered.
        // Debug.LogError("Anger effect");
    }
    public async override UniTask UnregisterEffect()
    {
        await base.UnregisterEffect();
        // _charStatSO.SetStat(CharStat.ATK, -_atkAmount);
    }

}
