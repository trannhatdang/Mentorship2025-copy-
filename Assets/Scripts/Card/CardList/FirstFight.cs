/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: FirstFight class that inherits from CardBase.
This class implements the effect logic for the FirstFight card.
*/
using UnityEngine;

public class FirstFight : CardBase
{
    public FirstFight(CardInfoSO cardInfo) : base(cardInfo)
    {
    }
    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for BirthdayPresent here
        Debug.Log("Applying BirthdayPresent effect:" + this.cardInfo.cardEffectDescription);
        return this.cardInfo;
    }
}
