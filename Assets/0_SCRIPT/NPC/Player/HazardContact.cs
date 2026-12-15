using UnityEngine;

public class HazardContact : MonoBehaviour
{
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.TryGetComponent(out HazardZone zone)) zone.Hit(gameObject);
    }
}
