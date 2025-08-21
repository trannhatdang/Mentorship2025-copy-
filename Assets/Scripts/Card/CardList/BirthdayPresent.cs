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
        // Implement the effect logic for BirthdayPresent here
        // Check if the current fp is enough to use this card
        if (playableListInforSO.player.fPInforSO.currentFP < cardInfo.fpCost)
        {
            Debug.LogWarning("Not enough FP to use BirthdayPresent card.");
            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?.
            // CombatTextManager.Instance?.
            GetCombatTextEffect("NOT ENOUGH FP", (transform as RectTransform).localPosition, isWorldPos: false);
            return null; // Not enough FP to apply the effect
        }
        playableListInforSO.player.isUsedCard = true;
        // Apply the card effect for UI
        // onUseCardUIEventChannel.EventChannel?.Invoke(); // Notify that the card is used
        // CardUIBase thisCardUI = GetComponent<CardUIBase>();
        if (thisCardUI != null)
        {
            thisCardUI.OnUseCard();
        }
        else
        {
            Debug.LogWarning("CardUIBase component not found on BirthdayPresent card.");
        }
        // Deduct the FP cost, both logically and visually
        playableListInforSO.player.fPInforSO.OnChangeFPEvent?.Invoke(-cardInfo.fpCost);
        playableListInforSO.player.fPInforSO.OnEndChangeFPEvent?.Invoke();
        // Change the player's emotion to Joy
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2JoyEmotion();
        // Increase the HP 30%
        playableListInforSO.player.hpInforSO.OnChangeHPEvent?.Invoke(playableListInforSO.player.hpInforSO.maxHP * cardInfo.hpHeal.percentAmount / 100f);
        // Ensure the HP does not exceed the maximum HP
        if (playableListInforSO.player.hpInforSO.currentHP > playableListInforSO.player.hpInforSO.maxHP)
        {
            playableListInforSO.player.hpInforSO.OnChangeHPEvent?.Invoke(playableListInforSO.player.hpInforSO.maxHP - playableListInforSO.player.hpInforSO.currentHP);
        }
        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}

