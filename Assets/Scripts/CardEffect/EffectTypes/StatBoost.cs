using UnityEngine;

public enum BoostType
{
    Flat,
    Percentage
}
public class StatBoost : ICardEffect 
{
    protected CharStat stat;
    protected float value;

    protected int remainingRounds;

    protected BoostType boostType;
    public StatBoost(CharStat stat, float value, BoostType boostType, int rounds)
    {
        this.stat = stat;
        this.value = value;
        this.boostType = boostType;
        this.remainingRounds = rounds;
        Debug.LogError(this.remainingRounds);
        isExpired = rounds <= 0 ? true : false;
    }
    public void ApplyEffect(CardEffectController controller)
    {
        if (boostType == BoostType.Percentage)
        {
            // Convert percentage to flat value based on current stat
            float currentStatValue = controller.charStatSO.GetStat(stat);
            value = currentStatValue * (value / 100f);
        }
        else
        {
            controller.charStatSO.SetStat(stat, value, init: false);
        }
    }

    public void OnTurnStart(CardEffectController controller)
    {
        remainingRounds--;
        if (remainingRounds < 0)
        {
            isExpired = true;
            OnExpire(controller);
        }
    }

    public void OnExpire(CardEffectController controller)
    {
        // Reset the stat to its original value
        controller.charStatSO.SetStat(stat, value, init: false);
    }

    public bool isExpired { get; private set; }
}
