using UnityEngine;

public class BubbleBarrier : MonoBehaviour
{
    [SerializeField] private bool isProtected;
    public bool IsProtected => isProtected;

    public void SetProtected(bool value) => isProtected = value;
}
