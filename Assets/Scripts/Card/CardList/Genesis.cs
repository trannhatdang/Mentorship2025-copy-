using UnityEngine;

public class Genesis : CardBase
{
    public Genesis(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;

        // Add the effect to _enemyCardEffectController
        // playableListInforSO.enemy.GetEmotionHandler().Change2NeutralEmotion(); 

        _enemyCardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.EnemyBackToNeutral));

        cardInfo.emotionChange = EmotionState.Neutral; // This card's emotion is always Neutral

        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
    
}
