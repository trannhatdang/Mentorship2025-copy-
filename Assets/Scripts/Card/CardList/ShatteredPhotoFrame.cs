/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: ShatteredPhotoFrame class that inherits from CardBase.
This class implements the effect logic for the ShatteredPhotoFrame card.
*/
using UnityEngine;

public class ShatteredPhotoFrame : CardBase
{
    public ShatteredPhotoFrame(CardInfoSO cardInfo) : base(cardInfo)
    {
    }
    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for ShatteredPhotoFrame here
        // Debug.Log("Applying ShatteredPhotoFrame effect: " + this.cardInfo.cardEffectDescription);
        // cardContainer.choicePanel.ApplyCardEffect(cardInfo);

        /*
        USE playableListInforSO TO HANDLE EFFECT, DO NOT NEED TO USE CHOICE PANEL.
        */
        return this.cardInfo;
    }
}
