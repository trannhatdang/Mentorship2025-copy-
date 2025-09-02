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

        // Increase the HP 20%
        playableListInforSO.player.hpInforSO.OnChangeHPEvent?.Invoke(playableListInforSO.player.hpInforSO.currentHP * cardInfo.hpHeal.percentAmount / 100f);
        
        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
} 