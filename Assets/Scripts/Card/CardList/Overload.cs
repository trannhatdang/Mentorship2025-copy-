using UnityEngine;

public class Overload : CardBase
{
    public Overload(CardInfoSO cardInfo) : base(cardInfo)
    {

    } 
   
    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;

        _playerCardEffectController.AddEffect(new StatBoost(CharStat.ATK, playableListInforSO.player.charStatSO.GetStat(CharStat.ATK), BoostType.Flat, 1, roundAdjustmentForTurnOrder: true));
        _enemyCardEffectController.AddEffect(new StatBoost(CharStat.ATK, playableListInforSO.enemy.charStatSO.GetStat(CharStat.ATK), BoostType.Flat, 1, roundAdjustmentForTurnOrder: true));

        if (cardInfo.emotionChange != EmotionState.None)
        {
            // Register into the SynergyManager to check for synergies
            SynergyManager.Instance.RegisterCard(cardInfo);
        }

        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);

        return this.cardInfo;
    }
}
