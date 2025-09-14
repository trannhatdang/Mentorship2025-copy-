using UnityEngine;

public static class Utils 
{
    public static bool GetPercent(float percent)
    {
        return Random.Range(0f, 101f) <= percent;
    }
    public static Rect RectTransformToScreenSpace(RectTransform transform)
    {
        Vector2 size = Vector2.Scale(transform.rect.size, transform.lossyScale);
        return new Rect((Vector2)transform.position - (size * 0.5f), size);
    }
}
