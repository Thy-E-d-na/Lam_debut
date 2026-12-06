using UnityEngine;

public class LampSway : MonoBehaviour
{
    [SerializeField] float distance = 1f;
    [SerializeField] float speed = 1f;
    Vector3 startPos;
    private void Awake()
    {
        startPos = transform.localPosition;
    }
    private void Update()
    {
        float offset = Mathf.Sin(Time.time * speed) * distance;
        transform.localPosition = startPos + Vector3.forward * offset;
    }
}
