using UnityEngine;

public class ItWasntMe : CardBase
{
    public ItWasntMe(CardInfoSO cardInfo) : base(cardInfo)
    { }
    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        // Get 20% of current player's hp
        float hp = playableListInforSO.player.hpInforSO.currentHP * cardInfo.hpHeal.percentAmount / 100f;

        // Use Bounceback as a trigger
        _enemyCardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.BounceBackDmg, value: hp));

        // Reduce hp
        playableListInforSO.player.hpInforSO.OnChangeHPEvent(hp);

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        if (cardInfo.emotionChange != EmotionState.None)
        {
            // Change emotion to Anger
            if (!SynergyManager.Instance.isSpecialEmotion) playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);

        }

        return cardInfo;
    }
}
