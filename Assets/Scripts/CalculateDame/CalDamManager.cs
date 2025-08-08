
using UnityEngine;

public static class CalDamManager
{
    public static float CalDamAfterDEF(float def, float inDam)
    {
        return inDam * (1 - (def / (def + 100)));
    }
    public static float PurifyFinalDam(float finalDam)
    {
        return (float)System.Math.Round(finalDam, 1);
        
    }
}
