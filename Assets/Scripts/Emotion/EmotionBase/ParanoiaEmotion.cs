using UnityEngine;
using Cysharp.Threading.Tasks;
public class ParanoiaEmotion : FearEmotion
{
    // ------------ properties ------------
    [SerializeField] private EmotionStateEventChannelSO _onSpecialEmotionEndEventSO;
    private float _dodgeBoost = 100f; // Paranoia causes 100% dodge rate
    protected override void Awake()
    {
        emotionHandler = transform.parent.parent.GetComponent<EmotionHandler>();
        if (emotionHandler == null)
        {
            Debug.LogWarning("EmotionHandler not found in parent.");
        }
    }
    public async override UniTask RegisterEffect()
    {
        await base.RegisterEffect();
        // _actualDodgeAmount = _dodgeBoost;
        // _charStatSO.SetStat(CharStat.Dodge, _actualDodgeAmount);
    }
    public async override UniTask UnregisterEffect()
    {
        _onSpecialEmotionEndEventSO?.RaiseEvent(this.currentEmotion);
        await base.UnregisterEffect();
        // _charStatSO.SetStat(CharStat.Dodge, -_actualDodgeAmount);
        // Player currentPlayer = emotionHandler.GetCharacter() as Player;
        // currentPlayer.cardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.Stun, 1, 0, BoostType.Flat, true, true));
        // currentPlayer.cardEffectController.AddEffect(new EmotionLock(EmotionState.Neutral, 1));
    }
}
