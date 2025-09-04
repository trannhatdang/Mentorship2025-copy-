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

        if (!_playerCardEffectController)
        {
            Debug.LogError("Player Card Effect Controller is not assigned in BrokenToy card.");
        }

        // Decrease enemy's atk by 25%
        _enemyCardEffectController.AddEffect(new StatBoost(CharStat.ATK, playableListInforSO.enemy.charStatSO.GetStat(CharStat.ATK) * cardInfo.eAtkBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.eAtkBoost.numberOfRounds, roundAdjustmentForTurnOrder: true));

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        // Change the player's emotion to Sorrow
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);

        return this.cardInfo;
    }
}

