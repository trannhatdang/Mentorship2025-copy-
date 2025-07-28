using UnityEngine;

public class NeutralEmotion : EmotionBase
{

    public override void RegisterEffect()
    {
        // Implement neutral emotion effects here
        Debug.Log("Neutral emotion effect registered.");
    }

    public override void UnregisterEffect()
    {
        // Implement logic to remove neutral emotion effects here
        Debug.Log("Neutral emotion effect unregistered.");
    }
}
