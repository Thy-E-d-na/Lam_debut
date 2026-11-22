using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private float duration = 0.4f;
    
    public IEnumerator Fade(float target, float customDuration = -1f)
    {
        float d = customDuration > 0 ? customDuration : duration;
        float start = group.alpha;
        float t = 0;
        group.blocksRaycasts = true;
        while (t < d)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(start, target, t / d);
            yield return null;
        }
        
        group.alpha = target;
        group.blocksRaycasts = target > 0;
    }
}
