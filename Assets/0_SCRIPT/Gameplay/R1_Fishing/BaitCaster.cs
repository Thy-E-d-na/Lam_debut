using UnityEngine;
using System.Collections;
using System;
public class BaitCaster : MonoBehaviour
{
    [SerializeField] private Transform bait;
    [SerializeField] private float flightDuration = 1f;
    private Room1Controller room1;
    private FishingAimController aim;
    private Coroutine flightRoutine;
    public event Action<Vector3> OnBaitLand;
    private void Start()
    {
        room1 = FindAnyObjectByType<Room1Controller>();
        aim = FindAnyObjectByType<FishingAimController>();
        room1.OnCastStart += HandleCastStart;
        room1.OnSessionEnd += HandleSessionEnd;
    }
    void HandleCastStart()
    {
        bait.transform.position = aim.StartPoint;
        bait.gameObject.SetActive(true);
        flightRoutine = StartCoroutine(Fly(aim.StartPoint, room1.CastPoint, aim.currentApex));
    }
    void HandleSessionEnd()
    {
        if (flightRoutine != null)
        {
            StopCoroutine(flightRoutine);
            flightRoutine = null;
            HideBait();
        }
    }
    private void OnDestroy()
    {
        room1.OnCastStart -= HandleCastStart;
        room1.OnSessionEnd -= HandleSessionEnd;
    }

    IEnumerator Fly(Vector3 start, Vector3 end, float apex)
    {
        float elapsed = 0f;
        while(elapsed < flightDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flightDuration);
            bait.position = ArcPath.GetPoint(start, end, apex, t);
            yield return null ;
        }
        bait.position = end;
        OnBaitLand?.Invoke(end);
    }
    public void HideBait() => bait.gameObject.SetActive(false);
}
