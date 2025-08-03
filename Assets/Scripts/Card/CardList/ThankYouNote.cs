using UnityEngine;

public class ThankYouNote : CardBase
{
    public ThankYouNote(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for ThankYouNote here
        // Debug.Log("Applying ThankYouNote effect: " + this.cardInfo.cardEffectDescription);
        // cardContainer.choicePanel.ApplyCardEffect(cardInfo);
        return this.cardInfo;
    }
} 