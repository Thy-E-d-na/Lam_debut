using System.Collections;
using TMPro;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private float duration = 0.4f;
    [SerializeField] private TMP_Text message;
    [SerializeField] private SoundData messageSound;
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
    public void SetMessage(string text)
    {
        if (message == null) return;
        message.text = text;
        message.gameObject.SetActive(!string.IsNullOrEmpty(text));

        // NEW: sound only when a real message is shown, not when it is cleared
        if (!string.IsNullOrEmpty(text) && messageSound != null) SoundMngt.Play(messageSound);
    }
}
