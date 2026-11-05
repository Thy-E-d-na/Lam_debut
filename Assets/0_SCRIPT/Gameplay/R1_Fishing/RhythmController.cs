using System;
using UnityEngine;
using UnityEngine.UI;

public class RhythmController : MonoBehaviour
{
    [SerializeField] private Slider rhythmSlider;
    [SerializeField] private float zoneMin = 0.9f, zoneMax = 1.1f;

    private float trackpointSpeed;
    public float currentValue;
    public event Action OnExit;
    public bool isRunning;
    private bool exitNotified;
    public bool isInZone => currentValue >= zoneMin && currentValue <= zoneMax;

  
    public void StartRound(float speed)
    {
        currentValue = 0f;
        trackpointSpeed = speed;
        exitNotified = false;            
        isRunning = true;
        if(!rhythmSlider.gameObject.activeSelf) rhythmSlider.gameObject.SetActive(true);
    }
    private void Update()
    {
        if (!isRunning) return;

        currentValue += trackpointSpeed * Time.deltaTime;

        if (!exitNotified && currentValue > zoneMax)
        {
            exitNotified = true;          
            OnExit?.Invoke();
        }

        if (currentValue >= rhythmSlider.maxValue)
        {
            currentValue = rhythmSlider.maxValue;
            isRunning = false;            
        }

        rhythmSlider.value = currentValue;
    }
    public void StopCrisis()
    {
        rhythmSlider.gameObject.SetActive(false);
    }
    public void StopSequence()
    {
        isRunning = false;

    }
}
