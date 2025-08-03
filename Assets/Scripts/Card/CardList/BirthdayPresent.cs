/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: BirthdayPresent class that inherits from CardBase.
This class implements the effect logic for the BirthdayPresent card.
*/
using UnityEngine;

public class BirthdayPresent : CardBase
{
    public BirthdayPresent(CardInfoSO cardInfo) : base(cardInfo)
    {
    }
    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for BirthdayPresent here
        // Debug.Log("Applying BirthdayPresent effect:" + this.cardInfo.cardEffectDescription);
        // cardContainer.choicePanel.ApplyCardEffect(cardInfo);

        /*
        USE playableListInforSO TO HANDLE EFFECT, DO NOT NEED TO USE CHOICE PANEL.
        */
        playableListInforSO.player.hpInforSO.OnChangeHPEvent?.Invoke(10f);
        return this.cardInfo;
    }
}

