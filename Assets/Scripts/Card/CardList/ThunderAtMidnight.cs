/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: ThunderAtMidnight class that inherits from CardBase.
This class implements the effect logic for the ThunderAtMidnight card.
*/
using UnityEngine;

public class ThunderAtMidnight : CardBase
{
    public ThunderAtMidnight(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for ThunderAtMidnight here
        // Debug.Log("Applying ThunderAtMidnight effect: " + this.cardInfo.cardEffectDescription);
        // cardContainer.choicePanel.ApplyCardEffect(cardInfo);

        /*
        USE playableListInforSO TO HANDLE EFFECT, DO NOT NEED TO USE CHOICE PANEL.
        */
        return this.cardInfo;
    }
}
