using UnityEngine;

public class LostSoul : MonoBehaviour
{
    private Vector3 pivot;
    private float radius, height, duration, elapsed;

    public void Begin(float radius, float height, float duration)
    {
        pivot = transform.position;
        this.radius = radius;
        this.height = height;
        this.duration = duration;
    }

    private void Update()
    {
        if (duration <= 0f) return;
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);

        float angle = t * Mathf.PI * 2f;            
        float r = radius * Mathf.Sin(t * Mathf.PI); 
        transform.position = pivot + new Vector3(Mathf.Cos(angle) * r, height * t, Mathf.Sin(angle) * r);

        if (t >= 1f) Destroy(gameObject);
    }
}
