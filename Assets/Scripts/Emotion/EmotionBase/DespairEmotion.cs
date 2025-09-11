using Cysharp.Threading.Tasks;
using UnityEngine;

public class DespairEmotion : SorrowEmotion
{
    // ------------ properties ------------
    private float _defMultiplier = 2f; // Despair causes 20% more damage

    public async override UniTask RegisterEffect()
    {
        if (emotionHandler.GetCharacter() is Player)
        {
            _sharedDamRatio *= _defMultiplier; // Increase the shared damage ratio
        }
        else
        {
            Debug.LogWarning("DespairEmotion is not applied to Player.");
        }
        await base.RegisterEffect();
    }
}
