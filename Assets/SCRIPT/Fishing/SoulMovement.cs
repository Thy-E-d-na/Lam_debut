using UnityEngine;
using UnityEngine.AI;

public class SoulMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    [SerializeField] private float moveSpeed = 5f;
}
