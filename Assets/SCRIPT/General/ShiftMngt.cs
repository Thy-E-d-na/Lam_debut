using UnityEngine;

public class ShiftMngt 
{
    private int workDays = 5;
    public int currentDay = 0;
    private float timeConstraint = 600f;
    public float timeLeft = 0f;


    public void startShift()
    {
        currentDay++;
        timeLeft = timeConstraint;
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
