using UnityEngine;

public class Echo : CardBase
{
    public Echo(CardInfoSO cardInfo) : base(cardInfo)
    {
    } 
   
    public override CardInfoSO GetEffect()
    {
        playableListInforSO.player.isUsedCard = true;

        // Apply the card effect for UI
        onUseCardUIEventChannel.EventChannel?.Invoke(); // Notify that the card is used

        // Change player's emotion to Anger
        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);

        // Raise the BounceBackDmg event
        playableListInforSO.player.BounceBackDmg(playableListInforSO.player._latestDmgTaken);

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        return this.cardInfo;
    }   
}
