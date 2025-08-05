
public static class CalDamManager 
{
    public static float CalDamAfterDEF(float def, float inDam)
    {
        return inDam * (def / (def + 100));
    }
}
