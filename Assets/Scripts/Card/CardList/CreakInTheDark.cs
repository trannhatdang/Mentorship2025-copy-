using CustomObjectPool;
using UnityEngine;

public class CreakInTheDark : CardBase
{
    public CreakInTheDark(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;

        // Increase Def by 35% 
        if (!_enemyCardEffectController)
        {
            Debug.LogError("Enemy Card Effect Controller is not assigned in CreakInTheDark card.");
        }

        _playerCardEffectController.AddEffect(new StatBoost(CharStat.DEF, cardInfo.defBoost.percentAmount, BoostType.Percentage, (int) cardInfo.defBoost.numberOfRounds, roundAdjustmentForTurnOrder: true));

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        // Change the player's emotion to Fear
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);

        return this.cardInfo;
    }
}