using UnityEngine;

public class Floating : MonoBehaviour
{
    private float phase;
    private float baseLocalY;
    [SerializeField] private float amplitude;
    [SerializeField] private float speedMul;
    [SerializeField] private float deltaY;
    private float speed;
    [SerializeField] private float speedMul_PoolFish;

    private void Start()
    {
        baseLocalY = transform.localPosition.y;
        phase = Random.Range(0f, 6.28f);
        speed = Random.Range(0.8f, speedMul);//1,2f
        speedMul_PoolFish = Random.Range(3, speedMul_PoolFish);
    }
    private void Update()
    {
        if(gameObject.CompareTag("FishPool"))
        {
            FishPool();
        }
        else
        {
            FishUI();
        }
    }
    void FishUI()
    {
        Vector3 y = transform.localPosition;
        y.y = baseLocalY + amplitude * Mathf.Sin(Time.time * speed + phase) - deltaY;
        transform.localPosition = y;
    }
    void FishPool()
    {
        Vector3 y = transform.localPosition;
        y.y = baseLocalY + amplitude * Mathf.Sin(Time.time * speedMul_PoolFish + phase);
        transform.localPosition = y;
    }
}
