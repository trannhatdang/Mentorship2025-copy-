/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: BrokenToy class that inherits from CardBase.
This class implements the effect logic for the BrokenToy card.
*/
using UnityEngine;

public class BrokenToy : CardBase
{
    public BrokenToy(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for BrokenToy here
        // Debug.Log("Applying BrokenToy effect: " + this.cardInfo.cardEffectDescription);
        // cardContainer.choicePanel.ApplyCardEffect(cardInfo);
        return this.cardInfo;
    }
}

