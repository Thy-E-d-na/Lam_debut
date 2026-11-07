using UnityEngine;

public class Floating : MonoBehaviour
{
    private float phase;
    private float baseLocalY;
    [SerializeField] private float amplitude;
    [SerializeField] private float speedMul;

    private void Start()
    {
        baseLocalY = transform.localPosition.y;
        phase = Random.Range(0f, 6.28f);
        speedMul = Random.Range(0.8f, 1.2f);
    }
    private void Update()
    {
        Vector3 y = transform.localPosition;
        y.y = baseLocalY + amplitude * Mathf.Sin(Time.time * speedMul + phase);
        transform.localPosition = y;
    }
}
