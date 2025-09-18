using UnityEngine;

public class CallATimeout : CardBase
{
    public CallATimeout(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();

        // Add the effect to _enemyCardEffectController
        // playableListInforSO.enemy.GetEmotionHandler().Change2NeutralEmotion(); 

        _enemyCardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.EnemyBackToNeutral));

        cardInfo.emotionChange = EmotionState.Neutral; // This card's emotion is always Neutral

        SynergyManager.Instance.RegisterCard(cardInfo);
        if(!SynergyManager.Instance.isSpecialEmotion) playableListInforSO.player.GetEmotionHandler().Change2JoyEmotion();
        return this.cardInfo;
    }
    
}
