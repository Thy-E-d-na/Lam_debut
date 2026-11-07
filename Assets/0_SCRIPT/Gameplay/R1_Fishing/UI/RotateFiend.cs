using UnityEngine;

public class RotateFiend : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 50f;
    private void Start()
    {
        
    }
    private void Update()
    {
        transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime);
    }
}
