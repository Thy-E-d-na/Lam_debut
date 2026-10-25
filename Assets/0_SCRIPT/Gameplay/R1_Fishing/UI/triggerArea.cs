using System;
using UnityEngine;
using UnityEngine.UI;

public class triggerArea : MonoBehaviour
{
    private Image _img;
    [SerializeField] private float _speed = 4f;
    
    private void Start()
    {
        _img = GetComponent<Image>();
    }
    private void Update()
    {
        float alpha = Mathf.Sin(Time.time * _speed) * 0.5f + 0.5f;
        Color c = _img.color;
        c.g = alpha;
        _img.color = c;
    }
  
}
