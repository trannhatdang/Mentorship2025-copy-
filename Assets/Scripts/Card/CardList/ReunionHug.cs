using CustomObjectPool;
using UnityEngine;

public class ReunionHug : CardBase
{
    public ReunionHug(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    { 
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;
        // Apply the card effect for UI
        // onUseCardUIEventChannel.EventChannel?.Invoke(); // Notify that the card is used
        
        // Change the player's emotion to Joy
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2JoyEmotion();

        // stay Joy for the next 2 rounds
        _playerCardEffectController.AddEffect(new EmotionLock(EmotionState.Joy, (int) cardInfo.specialEffectRounds));

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
} 