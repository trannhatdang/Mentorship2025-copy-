using UnityEngine;

public class PlayerIconController : BaseIconController
{
    [SerializeField] private CardEffectEventChannel playerReceivedEffectEventChannel;
    private void OnEnable()
    {
        playerReceivedEffectEventChannel.eventChannel += OnReceivedEffect;
    }
    private void OnDisable()
    {
        playerReceivedEffectEventChannel.eventChannel -= OnReceivedEffect;
    }
}
