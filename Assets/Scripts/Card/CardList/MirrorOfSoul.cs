using UnityEngine;

public class MirrorOfSoul : CardBase
{
    public MirrorOfSoul(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;

        EmotionState playerEmotion = playableListInforSO.player.GetEmotionHandler().currentEmotion.GetCurrentEmotion();
        EmotionState enemyEmotion = playableListInforSO.enemy.GetEmotionHandler().currentEmotion.GetCurrentEmotion();

        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(enemyEmotion);
        playableListInforSO.enemy.GetEmotionHandler().ChangeEmotion(playerEmotion);

        Debug.Log("Mirror of Soul: Player and Enemy emotions have been swapped.");

        cardInfo.emotionChange = playerEmotion; // This card's emotion is determined by the player's emotion after receiving the effect

        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }    
}
