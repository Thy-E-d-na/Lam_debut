using System.Collections.Generic;
using UnityEngine;

public class Fish_Soul : MonoBehaviour
{
    private static readonly List<Fish_Soul> all = new List<Fish_Soul>();

    private void OnEnable() => all.Add(this);
    private void OnDisable() => all.Remove(this);

    // Counts hands within radius of a point, ignoring height (x/z only)
    public static int CountNear(Vector3 point, float radius)
    {
        int count = 0;
        float r2 = radius * radius;
        foreach (var hand in all)
        {
            Vector3 d = hand.transform.position - point;
            d.y = 0f;
            if (d.sqrMagnitude <= r2) count++;
        }
        return count;
    }
}
