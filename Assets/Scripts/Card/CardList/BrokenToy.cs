/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: BrokenToy class that inherits from CardBase.
This class implements the effect logic for the BrokenToy card.
*/
using CustomObjectPool;
using UnityEngine;

public class BrokenToy : CardBase
{
    public BrokenToy(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;

        // Change the player's emotion to Sorrow
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2SorrowEmotion();

        if (!_playerCardEffectController)
        {
            Debug.LogError("Player Card Effect Controller is not assigned in BrokenToy card.");
        }

        // Decrease enemy's atk by 25%
        _enemyCardEffectController.AddEffect(new StatBoost(CharStat.ATK, playableListInforSO.enemy.charStatSO.GetStat(CharStat.ATK) * cardInfo.eAtkBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.eAtkBoost.numberOfRounds, roundAdjustmentForTurnOrder: false));

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        return this.cardInfo;
    }
}

