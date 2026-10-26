using UnityEngine;

public static class ArcPath 
{
    public static Vector3 GetPoint(Vector3 start, Vector3 end, float apexHeight, float t)
    {
        return Vector3.Lerp(start,end,t) + Vector3.up * (apexHeight * 4f * t * (1f - t));
    }
}
