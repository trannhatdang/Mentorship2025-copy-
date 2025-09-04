using CustomObjectPool;
using UnityEngine;

public class ThankYouNote : CardBase
{
    public ThankYouNote(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;

        float random = Random.Range(0f, 100f);
        if (random < 50)
        {
            // Increase the HP 10%
            playableListInforSO.player.hpInforSO.OnChangeHPEvent?.Invoke(playableListInforSO.player.hpInforSO.maxHP * cardInfo.hpHeal.percentAmount / 100f);
        }
        else
        {
            // Increase ATK by 20%
            _playerCardEffectController.AddEffect(new StatBoost(CharStat.ATK, playableListInforSO.player.charStatSO.GetStat(CharStat.ATK) * cardInfo.atkBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.atkBoost.numberOfRounds));
        }

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        // Change the player's emotion to Joy
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2JoyEmotion();
        return this.cardInfo;
    }
} 