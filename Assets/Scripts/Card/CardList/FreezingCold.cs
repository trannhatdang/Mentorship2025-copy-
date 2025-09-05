using UnityEngine;

public class FreezingCold : CardBase
{
    public FreezingCold(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;

        if (_enemyCardEffectController is null)
        {
            Debug.LogError("Enemy Card Effect Controller is not assigned in FreezingCold card.");
        }
        _enemyCardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.Stun, (int) cardInfo.specialEffectRounds, roundAdjustmentForTurnOrder: true));
        SynergyManager.Instance.RegisterCard(cardInfo);
        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);
        return this.cardInfo;
    }
}
