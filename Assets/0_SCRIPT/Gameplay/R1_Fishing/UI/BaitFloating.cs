using UnityEngine;

public class BaitFloating : MonoBehaviour
{
    private float phase;
    private float baseLocalY;
    [SerializeField] private float amplitude;
    [SerializeField] private float speedMul;
    [SerializeField] private float deltaY;
    private float speed;

    private void Start()
    {
        baseLocalY = transform.localPosition.y;
        phase = Random.Range(0f, 6.28f);
        speed = Random.Range(5, speedMul);//1,2f
        Debug.Log(speed);
    }
    private void Update()
    {
        Vector3 y = transform.localPosition;
        y.y = baseLocalY + amplitude * Mathf.Sin(Time.time * speed + phase) - deltaY;
        transform.localPosition = y;
    }
  
   
}


