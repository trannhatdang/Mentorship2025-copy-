/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: BirthdayPresent class that inherits from CardBase.
This class implements the effect logic for the BirthdayPresent card.
*/
using CustomObjectPool;
using UnityEngine;

public class BirthdayPresent : CardBase
{
    public BirthdayPresent(CardInfoSO cardInfo) : base(cardInfo)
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
        
        // Increase the HP 30%
        playableListInforSO.player.hpInforSO.OnChangeHPEvent?.Invoke(playableListInforSO.player.hpInforSO.maxHP * cardInfo.hpHeal.percentAmount / 100f);
        
        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        return this.cardInfo;
    }
}

