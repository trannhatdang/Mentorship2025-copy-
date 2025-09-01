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

        // Change the player's emotion to Fear
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2FearEmotion();

        // Increase Dodge by 35% (moved into SetStatWithRounds)
        if (!_enemyCardEffectController)
        {
            Debug.LogError("Enemy Card Effect Controller is not assigned in CreakInTheDark card.");
        }
        _playerCardEffectController.AddEffect(new StatBoost(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.dodgeBoost.numberOfRounds));
        _playerCardEffectController.AddEffect(new StatBoost(CharStat.DEF, playableListInforSO.player.charStatSO.GetStat(CharStat.DEF) * cardInfo.defBoost.percentAmount / 100f, BoostType.Percentage, (int) cardInfo.defBoost.numberOfRounds));

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}