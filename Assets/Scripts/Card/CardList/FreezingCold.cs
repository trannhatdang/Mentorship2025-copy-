using UnityEngine;

public class FreezingCold : CardBase
{
    public FreezingCold(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        playableListInforSO.player.isUsedCard = true;
        playableListInforSO.player.GetEmotionHandler().Change2FearEmotion();
        if (!_enemyCardEffectController)
        {
            Debug.LogError("Enemy Card Effect Controller is not assigned in FreezingCold card.");
        }
        _enemyCardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.Stun, 2));
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}
