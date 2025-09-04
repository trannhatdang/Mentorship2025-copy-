using UnityEngine;

public class Collapse : CardBase
{
    public Collapse(CardInfoSO cardInfo) : base(cardInfo)
    { }
    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;

        // Get 20% of current player's hp
        float hp = playableListInforSO.player.hpInforSO.currentHP * cardInfo.hpHeal.percentAmount / 100f;

        // Use Bounceback as a trigger
        _enemyCardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.BounceBackDmg, value: hp));

        // Reduce hp
        playableListInforSO.player.hpInforSO.OnChangeHPEvent(-hp);


        if (cardInfo.emotionChange != EmotionState.None)
        {
            // Change emotion to Anger
            playableListInforSO.player.GetEmotionHandler().ChangeEmotion(cardInfo.emotionChange);

            // Register into the SynergyManager to check for synergies
            SynergyManager.Instance.RegisterCard(cardInfo);
        }
        return cardInfo;
    }
}
