using UnityEngine;

public class HPChange : ICardEffect
{

    protected float value;

    public int remainingRounds { get; set; } // Number of rounds the effect lasts

    protected BoostType boostType;
    private bool isAppliedEachRound;
    public bool isExpired { get; private set; }
    public HPChange(float value, BoostType boostType, int rounds, bool isAppliedEachRound = false)
    {
        this.value = value;
        this.boostType = boostType;
        this.isAppliedEachRound = isAppliedEachRound;
        this.remainingRounds = rounds;
        isExpired = rounds <= 0 ? true : false;
    }
    public void ApplyEffect(CardEffectController controller)
    {
        float addAmount = 0f;
        if (boostType == BoostType.Percentage)
        {
            // Convert percentage to flat value based on current stat
            float currentStatValue = controller.hpInfoSO.currentHP;
            addAmount = currentStatValue * (value / 100f);
        }
        controller.hpInfoSO.OnChangeHPEvent?.Invoke(addAmount);
    }

    public void OnTurnStart(CardEffectController controller)
    {
        remainingRounds--;
        if (remainingRounds < 0)
        {
            isExpired = true;
            OnExpire(controller);
        }
        if (isAppliedEachRound && !isExpired)
        {
            ApplyEffect(controller);
        }
    }

    public void OnExpire(CardEffectController controller)
    {
        Debug.Log("Healing of " + value + " in " + remainingRounds + " rounds has expired.");
    }

    public string ToStringEffect()
    {
        return "HP Change: " + (boostType == BoostType.Percentage ? value + "%" : value.ToString()) + ", Rounds: " + remainingRounds + (isAppliedEachRound ? " (Each Round)" : "");
    }
}
