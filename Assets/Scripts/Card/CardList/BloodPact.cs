using UnityEngine;

public class BloodPact : CardBase
{
   public BloodPact(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;

        // Reduce 20% ATK in 2 rounds
        _playerCardEffectController.AddEffect(new StatBoost(CharStat.ATK, cardInfo.atkBoost.percentAmount, BoostType.Percentage, 2, roundAdjustmentForTurnOrder: false));

        // Heal 20% HP each round for 2 rounds
        _playerCardEffectController.AddEffect(new HPChange(cardInfo.hpHeal.percentAmount, BoostType.Percentage, (int) cardInfo.hpHeal.numberOfRounds, true));

        // If the card has an emotion change, register for synergy check
        if (cardInfo.emotionChange != EmotionState.None)
        {
            // Register into the SynergyManager to check for synergies
            SynergyManager.Instance.RegisterCard(cardInfo);
        }
        return this.cardInfo;
    } 
}
