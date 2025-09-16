using UnityEngine;

public class DisarmEffectTest : MonoBehaviour
{
    [SerializeField] private PlayableListInforSO playableListInforSO;
    public void ApplyDisarmEffect()
    {
        var disarmEffect = new SpecialEffect(SpecialEffectType.DisArm, rounds: 2);
        playableListInforSO.player.cardEffectController.AddEffect(disarmEffect);
        Debug.Log("Disarm effect applied to player for 2 rounds.");
    }
    
}
