using UnityEngine;

public class Genesis : CardBase
{
    public Genesis(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        playableListInforSO.player.isUsedCard = true;
        playableListInforSO.enemy.GetEmotionHandler().Change2NeutralEmotion();
        cardInfo.emotionChange = EmotionState.Neutral; // This card's emotion is always Neutral
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
    
}
