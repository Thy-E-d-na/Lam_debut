using UnityEngine;

public class DestroyGameObj : MonoBehaviour
{
    private void Start()
    {
        Destroy(gameObject, 1f);
    }
}
