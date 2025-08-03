using UnityEngine;

public class FallenPetal : CardBase
{
    public FallenPetal(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        // Implement the effect logic for FallenPetal here
        // Debug.Log("Applying FallenPetal effect: " + this.cardInfo.cardEffectDescription);
        // cardContainer.choicePanel.ApplyCardEffect(cardInfo);
        return this.cardInfo;
    }
}