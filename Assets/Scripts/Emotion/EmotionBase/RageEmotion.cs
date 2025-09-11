using UnityEngine;
using Cysharp.Threading.Tasks;
public class RageEmotion : AngerEmotion
{
    public async override UniTask RegisterEffect()
    {
        await base.RegisterEffect();
        emotionHandler.GetCharacter().Attack(); // Immediately attack again when rage is registered.
    } 
    public async override UniTask UnregisterEffect()
    {
        await base.UnregisterEffect();
    }
}
