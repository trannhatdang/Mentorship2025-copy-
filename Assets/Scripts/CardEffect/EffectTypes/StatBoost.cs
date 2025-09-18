using UnityEngine;

public class StatBoost : ICardEffect
{
    public CharStat stat { get; private set; } // The stat to be boosted
    public float value { get; private set; } // The amount to boost (can be flat or percentage)

    public int remainingRounds { get; set; } // Number of rounds the effect lasts

    protected BoostType boostType;
    private bool isAppliedEachRound;
    public bool isExpired { get; private set; }
    private float _flatValueOnApply;
    public StatBoost(CharStat stat, float value, BoostType boostType, int rounds, bool isAppliedEachRound = false, bool roundAdjustmentForTurnOrder = false)
    {
        this.stat = stat;
        this.value = value;
        this.boostType = boostType;
        this.isAppliedEachRound = isAppliedEachRound;
        if (roundAdjustmentForTurnOrder)
        {
            this.remainingRounds = rounds + 1;
        }
        else
        {
            this.remainingRounds = rounds;
        }
        isExpired = rounds <= 0 ? true : false;
    }
    public void ApplyEffect(CardEffectController controller)
    {
        float addAmount = 0f;
        if (boostType == BoostType.Percentage)
        {
            // Convert percentage to flat value based on current stat
            float currentStatValue = controller.charStatSO.GetStat(stat);
            _flatValueOnApply = currentStatValue * (value / 100f);
            // addAmount = currentStatValue + _flatValueOnApply;
            addAmount = _flatValueOnApply;
        }
        else
        {
            _flatValueOnApply = value;
            addAmount = value;
        }
        controller.charStatSO.SetStat(stat, addAmount, init: false);
    }

    public void OnTurnStart(CardEffectController controller)
    {
        remainingRounds--;
        if (remainingRounds <= 0)
        {
            isExpired = true;
            // OnExpire(controller);
        }
        if (isAppliedEachRound && !isExpired)
        {
            ApplyEffect(controller);
        }
    }

    public void OnExpire(CardEffectController controller)
    {
        // Reset the stat to its original value
        controller.charStatSO.SetStat(stat, -_flatValueOnApply, init: false);
        Debug.Log("Statboost of " + stat + " by " + _flatValueOnApply + " has expired.");
        isExpired = true;
    }

    public int GetRemainingRounds()
    {
        return remainingRounds;
    }

    public string ToStringEffect()
    {
        if (boostType == BoostType.Percentage)
        {
            if (value > 0)
                return $"Boost {stat} by {value}% (+{_flatValueOnApply}) for {remainingRounds} rounds.";
            else
                return $"Reduce {stat} by {value}% ({_flatValueOnApply}) for {remainingRounds} rounds.";
        }
        else
        {
            if (value > 0)
                return $"Boost {stat} by {value} for {remainingRounds} rounds.";
            else
                return $"Reduce {stat} by {value} for {remainingRounds} rounds.";
        }
    }

}
