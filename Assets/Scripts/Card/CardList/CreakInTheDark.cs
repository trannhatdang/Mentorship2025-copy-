using UnityEngine;

public class CreakInTheDark : CardBase
{
    public CreakInTheDark(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for CreakInTheDark here
        // Debug.Log("Applying CreakInTheDark effect: " + this.cardInfo.cardEffectDescription);
        // cardContainer.choicePanel.ApplyCardEffect(cardInfo);
        return this.cardInfo;
    }
}