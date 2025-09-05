using CustomObjectPool;
using UnityEngine;

public class FallenPetal : CardBase
{
    public FallenPetal(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();        
        playableListInforSO.player.isUsedCard = true;

        if (!_playerCardEffectController)
        {
            Debug.LogError("Player Card Effect Controller is not assigned in FallenPetal card.");
        }

        // Decrease enemy's DEF by 25% in 2 Rounds
        _enemyCardEffectController.AddEffect(new StatBoost(CharStat.DEF, playableListInforSO.enemy.charStatSO.GetStat(CharStat.DEF) * cardInfo.eDefBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.eDefBoost.numberOfRounds, roundAdjustmentForTurnOrder: true));

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        // Change the player's emotion to Sorrow
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);
        return this.cardInfo;
    }
}