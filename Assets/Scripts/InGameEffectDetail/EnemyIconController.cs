using UnityEngine;

public class EnemyIconController : BaseIconController
{
    [SerializeField] private CardEffectEventChannel enemyReceivedEffectEventChannel;
    private void OnEnable()
    {
        enemyReceivedEffectEventChannel.eventChannel += OnReceivedEffect;
    }
    private void OnDisable()
    {
        enemyReceivedEffectEventChannel.eventChannel -= OnReceivedEffect;
    }
}
