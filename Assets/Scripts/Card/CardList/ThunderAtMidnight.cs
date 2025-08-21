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
        // Implement the effect logic for ThunderAtMidnight here
        // Check if the current fp is enough to use this card
        if (playableListInforSO.player.fPInforSO.currentFP < cardInfo.fpCost)
        {
            Debug.LogWarning("Not enough FP to use BirthdayPresent card.");
            // CombatTextManager.Instance?
            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
            .GetCombatTextEffect("NOT ENOUGH FP", (transform as RectTransform).localPosition, isWorldPos: false);
            return null; // Not enough FP to apply the effect
        }
        playableListInforSO.player.isUsedCard = true;
        // Apply the card effect for UI
        // onUseCardUIEventChannel.EventChannel?.Invoke(); // Notify that the card is used
        // CardUIBase thisCardUI = GetComponent<CardUIBase>();
        if (thisCardUI != null)
        {
            thisCardUI.OnUseCard();
        } else
        {
            Debug.LogWarning("CardUIBase component not found on BirthdayPresent card.");
        }
        // Deduct the FP cost, both logically and visually
        playableListInforSO.player.fPInforSO.OnChangeFPEvent?.Invoke(-cardInfo.fpCost);
        playableListInforSO.player.fPInforSO.OnEndChangeFPEvent?.Invoke();
        // Change the player's emotion to Sorrow
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2SorrowEmotion();
        // Increase Dodge by 40% (moved into SetStatWithRounds)
        // playableListInforSO.player.charStatSO.SetStat(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f);
        // Sign into temporary stat boosts
        playableListInforSO.player.charStatSO.SetStatWithRounds(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f, cardInfo.dodgeBoost.numberOfRounds);
        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}
