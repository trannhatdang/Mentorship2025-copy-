
public static class CalDamManager 
{
    public static float CalDamAfterDEF(float def, float inDam)
    {
        return inDam * (1 - (def / (def + 100)));
    }
}
