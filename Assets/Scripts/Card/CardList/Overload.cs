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

        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);

        _playerCardEffectController.AddEffect(new StatBoost(CharStat.ATK, playableListInforSO.player.charStatSO.GetStat(CharStat.ATK), BoostType.Flat, 1));
        _enemyCardEffectController.AddEffect(new StatBoost(CharStat.ATK, playableListInforSO.enemy.charStatSO.GetStat(CharStat.ATK), BoostType.Flat, 1));

        if (cardInfo.emotionChange != EmotionState.None)
        {
            // Register into the SynergyManager to check for synergies
            SynergyManager.Instance.RegisterCard(cardInfo);
        }

        return this.cardInfo;
    }
}
