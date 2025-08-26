using UnityEngine;
using System;
[CreateAssetMenu(fileName = "SpecialEffectEventChannel", menuName = "Event Channel/SpecialEffectEventChannel")]
public class SpecialEffectEventChannel : ScriptableObject
{
   public event Action<SpecialEffect> OnSpecialEffectApplied;

   public void RaiseEvent(SpecialEffect specialEffect)
   {
       OnSpecialEffectApplied?.Invoke(specialEffect);
   }
}
