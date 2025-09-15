using Cysharp.Threading.Tasks;
using UnityEngine;

public class DespairEmotion : SorrowEmotion
{
    // ------------ properties ------------
    [SerializeField] private EmotionStateEventChannelSO _onSpecialEmotionEndEventSO;
    private float _defMultiplier = 2f; // Despair causes 20% more damage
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
        // if (emotionHandler.GetCharacter() is Player)
        // {
        //     _sharedDamRatio *= _defMultiplier; // Increase the shared damage ratio
        // }
        // else
        // {
        //     Debug.LogWarning("DespairEmotion is not applied to Player.");
        // }
        // Player currentPlayer = emotionHandler.GetCharacter() as Player;
        // currentPlayer.cardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.LoopBounceBackDmgWithHeal, 2, 0, BoostType.Flat, true, true));
        // currentPlayer.cardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.HealFromAttack, 2, 0, BoostType.Flat, true, true));
        await base.RegisterEffect();
    }
    public async override UniTask UnregisterEffect()
    {
        _onSpecialEmotionEndEventSO?.RaiseEvent(this.currentEmotion);
        // if (emotionHandler.GetCharacter() is Player)
        // {
        //     _sharedDamRatio /= _defMultiplier; // Revert the shared damage ratio
        // }
        // else
        // {
        //     Debug.LogWarning("DespairEmotion is not applied to Player.");
        // }
        // Player currentPlayer = emotionHandler.GetCharacter() as Player;
        // currentPlayer.cardEffectController.AddEffect(new EmotionLock(EmotionState.Neutral, 1));
        // currentPlayer.cardEffectController.AddEffect(new StatBoost(CharStat.ATK, -50, BoostType.Percentage, 2, true, false));
        await base.UnregisterEffect();
    }
}
