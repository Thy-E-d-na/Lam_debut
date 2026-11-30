using UnityEngine;
using UnityEngine.Rendering;
public class DebuffScreenFx : MonoBehaviour
{
    [SerializeField] private Volume volume;
    [SerializeField] private float day1Weight = 0.7f;
    [SerializeField] private float day2Weight = 1f;
    [SerializeField] private float fadeSpeed = 0.3f;
    private void Start()
    {
        volume.weight = 0f;
    }
    private void Update()
    {
        int level = CoreMngt.CoreInstance != null ? CoreMngt.CoreInstance.DebuffLevel : 0;

        float target = 0f;
        if (level == 1) target = day1Weight;
        else if (level == 2) target = day2Weight;
        volume.weight = Mathf.MoveTowards(volume.weight, target, fadeSpeed * Time.deltaTime);
    }
}
