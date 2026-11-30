using UnityEngine;
using UnityEngine.Rendering;
public class StaffPresenceFX : MonoBehaviour
{
    [SerializeField] Transform staff;
    [SerializeField] Volume volume;
    [SerializeField] float farDistance = 25f; 
    [SerializeField] float nearDistance = 3f;
    [SerializeField] float fogDensityNormal = 0f;
    [SerializeField] float fogDensityMax = 0.15f;
    [SerializeField] AnimationCurve curve = AnimationCurve.Linear(0, 0, 1, 1);
    private void Update()
    {
        float t = 0f;
        if (staff != null && staff.gameObject.activeInHierarchy)
        {
            float dist = Vector3.Distance(transform.position, staff.position);
            t = Mathf.InverseLerp(farDistance, nearDistance, dist);
            t = curve.Evaluate(t);
        }
        ApplyEffect(t);
    }
    void ApplyEffect(float t)
    {
        volume.weight = t;
        RenderSettings.fogDensity = Mathf.Lerp(fogDensityNormal, fogDensityMax, t);
    }
}
