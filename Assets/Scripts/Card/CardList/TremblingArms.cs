using UnityEngine;

public class TremblingArms : CardBase
{
    public TremblingArms(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();

        // Apply the card effect for UI
        onUseCardUIEventChannel.EventChannel?.Invoke(); // Notify that the card is used

        // Get the last dmg taken from player
        float dmg = playableListInforSO.player.GetDataLog(PlayerDataLog.DamageTakenLastRound);
        _enemyCardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.BounceBackDmg, value: dmg));

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        // Change player's emotion to the specified emotion 
        if(!SynergyManager.Instance.isSpecialEmotion)playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);

        return this.cardInfo;
    }
}
