using UnityEngine;

public class PushedTooFar : CardBase
{
    public PushedTooFar(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for PushedTooFar here
        // Debug.Log("Applying PushedTooFar effect: " + this.cardInfo.cardEffectDescription);
        // cardContainer.choicePanel.ApplyCardEffect(cardInfo);
        return this.cardInfo;
    }
} 
