using Cysharp.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class NeutralEmotion : EmotionBase
{

    public async override UniTask RegisterEffect()
    {
        // Implement neutral emotion effects here
        await base.RegisterEffect();
    }

    public async override UniTask UnregisterEffect()
    {
        // Implement logic to remove neutral emotion effects here
        await base.UnregisterEffect();
    }
}
