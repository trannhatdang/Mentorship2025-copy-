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
        // Apply the card effect for UI
        // onUseCardUIEventChannel.EventChannel?.Invoke(); // Notify that the card is used
        
        // Change the player's emotion to Anger
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2AngerEmotion();

        // Increase ATK by 25% (moved into SetStatWithRounds)
        // playableListInforSO.player.charStatSO.SetStat(CharStat.ATK, playableListInforSO.player.charStatSO.GetStat(CharStat.ATK) * cardInfo.atkBoost.percentAmount / 100f);
        // Sign into temporary stat boosts
        // playableListInforSO.player.charStatSO.SetStatWithRounds(CharStat.ATK, playableListInforSO.player.charStatSO.GetStat(CharStat.ATK) * cardInfo.atkBoost.percentAmount / 100f, cardInfo.atkBoost.numberOfRounds);
        if (!_playerCardEffectController)
        {
            Debug.LogError("Player Card Effect Controller is not assigned in PushedTooFar card.");
        }
        _playerCardEffectController.AddEffect(new StatBoost(CharStat.ATK, playableListInforSO.player.charStatSO.GetStat(CharStat.ATK) * cardInfo.atkBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.atkBoost.numberOfRounds));
        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
} 
