using UnityEngine;

public class AngerEmotion : EmotionBase
{
    // [SerializeField] private CharStatSO _charStatSO;
    // [SerializeField] private float _atkAmount = 9f; // Amount of attack
    public override void RegisterEffect()
    {
        base.RegisterEffect();
        // _charStatSO.SetStat(CharStat.ATK, _atkAmount);
        emotionHandler.GetCharacter().Attack(); // Immediately attack when anger is registered.
    }
    public override void UnregisterEffect()
    {
        base.UnregisterEffect();
        // _charStatSO.SetStat(CharStat.ATK, -_atkAmount);
    }

}
