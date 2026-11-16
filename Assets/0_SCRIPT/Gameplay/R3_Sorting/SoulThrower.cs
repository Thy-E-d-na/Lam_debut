using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
public class SoulThrower : MonoBehaviour
{
    [SerializeField] private float flightDuration = 2f;

    public event Action<SoulData> OnSoulLanded;

    public void Throw(SoulData soul, Vector3 start, Vector3 end, float apex)
    {
        if(soul == null) return;
        soul.isThrown = true;
        soul.GetComponent<SoulMovement>().enabled = false;
        if (soul.TryGetComponent(out NavMeshAgent agent)) agent.enabled = false;
        StartCoroutine(Fly(soul, start, end, apex)); 
    }
    IEnumerator Fly(SoulData soul, Vector3 start, Vector3 end, float apex)
    {
        float elapsed = 0f;
        while (elapsed < flightDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flightDuration);
            soul.transform.position = ArcPath.GetPoint(start, end, apex, t);
            yield return null;
        }
        soul.transform.position = end;
        soul.isThrown = true;
        OnSoulLanded?.Invoke(soul);
    }
}
