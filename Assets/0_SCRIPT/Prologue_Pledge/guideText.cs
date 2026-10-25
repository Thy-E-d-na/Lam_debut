using TMPro;
using UnityEngine;
public class guideText : MonoBehaviour
{
   [SerializeField]private TMP_Text _text;
    [SerializeField]private float _fadeSpeed = 4f;
    private void Start()
    {
        _text = GetComponent<TMP_Text>();   
    }
    private void Update()
    {
        if(_text != null) ForText();
    }
   
    void ForText()
    {
        float alpha = Mathf.Sin(Time.time * _fadeSpeed) * 0.5f + 0.5f;
        Color c = _text.color;
        c.a = alpha;
        _text.color = c;
        if (Input.GetMouseButtonDown(0))
        {
            Destroy(gameObject);
        }
    }
}
