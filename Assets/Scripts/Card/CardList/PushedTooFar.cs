using CustomObjectPool;
using UnityEngine;

public class PushedTooFar : CardBase
{
    public PushedTooFar(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;
        

        // Increase ATK by 25% and CRIT chance by 60% (moved into SetStatWithRounds)
        if (!_playerCardEffectController)
        {
            Debug.LogError("Player Card Effect Controller is not assigned in PushedTooFar card.");
        }

        _playerCardEffectController.AddEffect(new StatBoost(CharStat.Crit, playableListInforSO.player.charStatSO.GetStat(CharStat.Crit) * cardInfo.critBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.critBoost.numberOfRounds));
        _playerCardEffectController.AddEffect(new StatBoost(CharStat.ATK, playableListInforSO.player.charStatSO.GetStat(CharStat.ATK) * cardInfo.atkBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.atkBoost.numberOfRounds));

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        // Change the player's emotion to Anger, and attack also
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2AngerEmotion();

        return this.cardInfo;
    }
} 
