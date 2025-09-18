using UnityEngine;

public class AToyTrade : CardBase
{
    public AToyTrade(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();

        EmotionState playerEmotion = playableListInforSO.player.GetEmotionHandler().currentEmotion.GetCurrentEmotion();
        EmotionState enemyEmotion = playableListInforSO.enemy.GetEmotionHandler().currentEmotion.GetCurrentEmotion();

        cardInfo.emotionChange = enemyEmotion; // This card's emotion is determined by the player's emotion after receiving the effect

        SynergyManager.Instance.RegisterCard(cardInfo);

        playableListInforSO.enemy.GetEmotionHandler().ChangeEmotion(playerEmotion);
        if (!SynergyManager.Instance.isSpecialEmotion) playableListInforSO.player.GetEmotionHandler().ChangeEmotion(enemyEmotion);
        return this.cardInfo;
    }
}
