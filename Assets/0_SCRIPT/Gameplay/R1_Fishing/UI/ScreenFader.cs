using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private float duration = 0.4f;
    
    public IEnumerator Fade(float target)
    {
        float start = group.alpha;
        float t = 0;
        group.blocksRaycasts = true;
        while (t < duration)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }
        
        group.alpha = target;
        group.blocksRaycasts = target > 0;
    }
}
