using CustomObjectPool;
using UnityEngine;

public class CreakInTheDark : CardBase
{
    public CreakInTheDark(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for CreakInTheDark here
        // Check if the current fp is enough to use this card
        if (playableListInforSO.player.fPInforSO.currentFP < cardInfo.fpCost)
        {
            Debug.LogWarning("Not enough FP to use BirthdayPresent card.");
            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
        //    CombatTextManager.Instance?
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
        // Change the player's emotion to Fear
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2FearEmotion();
        // Increase Dodge by 35% (moved into SetStatWithRounds)
        // playableListInforSO.player.charStatSO.SetStat(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f);
        // Sign into temporary stat boosts
        playableListInforSO.player.charStatSO.SetStatWithRounds(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f, cardInfo.dodgeBoost.numberOfRounds);
        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}