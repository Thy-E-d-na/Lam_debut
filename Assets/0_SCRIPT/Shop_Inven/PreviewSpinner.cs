using UnityEngine;

public class PreviewSpinner : MonoBehaviour
{
    [SerializeField] private float speed = 30f;
    private void Update()
    {
        transform.Rotate(0f, speed * Time.deltaTime, 0f);
    }
}
