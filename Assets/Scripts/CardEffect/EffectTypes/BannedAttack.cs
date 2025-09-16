using UnityEngine;

public class BannedAttack : ICardEffect
{
    public CharacterBase characterBase { get; private set; }
    

    public int remainingRounds { get; set; } // Number of rounds the effect lasts
    public bool isExpired { get; private set; }
    public BannedAttack(CharacterBase character, int rounds, bool roundAdjustmentForTurnOrder = false)
    {
        characterBase = character;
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
     
        
    }

    public void OnTurnStart(CardEffectController controller)
    {
        remainingRounds--;
        if (remainingRounds <= 0)
        {
            isExpired = true;
            OnExpire(controller);
        }
        if (!isExpired)
        {
            ApplyEffect(controller);
        }
    }

    public void OnExpire(CardEffectController controller)
    {
        // Reset the stat to its original value
        
        isExpired = true;
    }

    public int GetRemainingRounds()
    {
        return remainingRounds;
    }

    public string ToStringEffect()
    {
        return "";
    }

}
