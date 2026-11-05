using System.Collections.Generic;
using UnityEngine;

public class Boids : MonoBehaviour
{
    [SerializeField] private float wanderRadius = 15f;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float turnSpeed = 2f;
    [SerializeField] private float arriveDistance = 1f;
    private Vector3 ogPos;
    private Vector3 target;
    private void Start()
    {
        ogPos = transform.position;
        target = PickTarget();
    }
    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if(dir.sqrMagnitude > 1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
        }
        if (Vector3.Distance(transform.position, target) < arriveDistance)
        {
            target = PickTarget();
        }
    }
    Vector3 PickTarget()
    {
        Vector2 c = Random.insideUnitCircle * wanderRadius;
        return new Vector3(ogPos.x + c.x, transform.position.y ,ogPos.z + c.y);
    }
}
