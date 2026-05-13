using UnityEngine;

public class ShiftMngt: MonoBehaviour
{
    //shiftData
    private int workDays = 5;
    public int currentDay = 0;
    private float timeConstraint = 600f;
    public float timeLeft = 0f;

    private bool shiftStart = false;

    private void Start()
    {
        startShift();
    }
    private void Update()
    {
        timeLeft -= Time.deltaTime;
        isShiftOver();
    }
    public bool startShift()
    {
        currentDay++;
        timeLeft = timeConstraint;
        return shiftStart;
    }
    public bool finishShift()
    {
        if (currentDay > workDays)
        {
            currentDay = 0;
            return true;
        }
        return false;
    }
    public bool isShiftOver()
    {
        if(timeLeft <= 0f)
        {
            timeLeft = 0f;
            return true;
        }
        return false;
    }
}

