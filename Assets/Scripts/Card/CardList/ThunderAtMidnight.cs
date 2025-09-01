/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: ThunderAtMidnight class that inherits from CardBase.
This class implements the effect logic for the ThunderAtMidnight card.
*/
using CustomObjectPool;
using UnityEngine;

public class ThunderAtMidnight : CardBase
{
    public ThunderAtMidnight(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;

        // Change the player's emotion to Sorrow
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);

        float random = Random.Range(0f, 100f);
        if (random < 50)
        {
            // Increase DODGE by 20%
            // Trigger round adjustment for turn order to keep the effect until the end of next turn.
            _playerCardEffectController.AddEffect(new StatBoost(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f, BoostType.Flat, (int)cardInfo.dodgeBoost.numberOfRounds, roundAdjustmentForTurnOrder: true));
        }
        else
        {
            // Decrease ATK by 10%
            _playerCardEffectController.AddEffect(new StatBoost(CharStat.ATK, playableListInforSO.player.charStatSO.GetStat(CharStat.ATK) * cardInfo.atkBoost.percentAmount / 100f, BoostType.Flat, (int)cardInfo.atkBoost.numberOfRounds, roundAdjustmentForTurnOrder: true));
        }

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}
