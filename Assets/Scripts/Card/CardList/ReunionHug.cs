using UnityEngine;

public class ReunionHug : CardBase
{
    public ReunionHug(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for ReunionHug here
        // Debug.Log("Applying ReunionHug effect: " + this.cardInfo.cardEffectDescription);
        // cardContainer.choicePanel.ApplyCardEffect(cardInfo);
        return this.cardInfo;
    }
} 