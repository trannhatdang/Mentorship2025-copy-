// /* CURRENTLY NOT IN USE
// Handle card effects that are looped every turn.
// */
// using UnityEngine;

// public class ICardEffectLoop : ICardEffect
// {
//     ICardEffect _effect;
//     public int remainingRounds { get; set; }
//     public ICardEffectLoop(ICardEffect effect, int rounds)
//     {
//         _effect = effect;
//         remainingRounds = rounds;
//     }

//     public void OnTurnStart(CardEffectController controller)
//     {
//         _effect.OnTurnStart(controller);
//         remainingRounds--;
//         if (remainingRounds < 0)
//         {
//             OnExpire(controller);
//         }
//     }

//     public void OnExpire(CardEffectController controller)
//     {
//         _effect.OnExpire(controller);
//     }
//     public void ApplyEffect(CardEffectController controller)
//     {
//         _effect.ApplyEffect(controller);
//     }
//     public bool isExpired => remainingRounds < 0;
//     public string ToStringEffect()
//     {
//         return $"ICardEffectLoop: Effect({_effect.ToStringEffect()}), Remaining Rounds: {remainingRounds}";
//     }
// }
