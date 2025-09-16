using UnityEngine;
using Cysharp.Threading.Tasks;
public class TheLastWave : CardBase
{
    public TheLastWave(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();

        // Reduce 20% ATK in 2 rounds
        _playerCardEffectController.AddEffect(new StatBoost(CharStat.ATK, cardInfo.atkBoost.percentAmount, BoostType.Percentage, 2, roundAdjustmentForTurnOrder: false));

        // Heal 20% HP each round for 2 rounds
        _playerCardEffectController.AddEffect(new HPChange(cardInfo.hpHeal.percentAmount, BoostType.Percentage, (int)cardInfo.hpHeal.numberOfRounds, true));

        _ = EffectHelper();
        if (cardInfo.emotionChange != EmotionState.None)
        {
            // Register into the SynergyManager to check for synergies
        }
        return this.cardInfo;
    } 
    private async UniTask EffectHelper()
    {
        await UniTask.Delay(500);
        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
    }
}
