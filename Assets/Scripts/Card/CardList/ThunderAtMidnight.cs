/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: ThunderAtMidnight class that inherits from CardBase.
This class implements the effect logic for the ThunderAtMidnight card.
*/
using CustomObjectPool;
using UnityEngine;

public class ThunderAtMidnight : CardBase
{
    public ThunderAtMidnight(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        
        playableListInforSO.player.isUsedCard = true;
        // Apply the card effect for UI
        // onUseCardUIEventChannel.EventChannel?.Invoke(); // Notify that the card is used
        
        // Change the player's emotion to Sorrow
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2SorrowEmotion();

        // Increase Dodge by 40% (moved into SetStatWithRounds)
        // playableListInforSO.player.charStatSO.SetStat(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f);
        // Sign into temporary stat boosts
        _statBoostEventChannel.RaiseEvent(new StatBoost(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.dodgeBoost.numberOfRounds));
        // playableListInforSO.player.charStatSO.SetStatWithRounds(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f, cardInfo.dodgeBoost.numberOfRounds);

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}
