using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
public class SoulThrower : MonoBehaviour
{
    public event Action<SoulData> OnSoulThrown;
    [SerializeField] private float flightDuration = 2f;

    public event Action<SoulData> OnSoulLanded;

    public void Throw(SoulData soul, Vector3 start, Vector3 end, float apex)
    {
        if (soul == null) return;
        soul.isThrown = true;
        soul.GetComponent<SoulMovement>().enabled = false;
        if (soul.TryGetComponent(out NavMeshAgent agent)) agent.enabled = false;
        OnSoulThrown?.Invoke(soul);
        StartCoroutine(Fly(soul, start, end, apex));
    }
    IEnumerator Fly(SoulData soul, Vector3 start, Vector3 end, float apex)
    {

        float elapsed = 0f;
        while (elapsed < flightDuration)
        {
            if (soul == null)
            {
                OnSoulLanded?.Invoke(null);
                yield break;
            }
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flightDuration);
            soul.transform.position = ArcPath.GetPoint(start, end, apex, t);
            yield return null;
        }
        if (soul == null)
        {
            OnSoulLanded?.Invoke(null);
            yield break;
        }
        soul.transform.position = end;

        yield return new WaitForFixedUpdate();
        if (soul == null)
        {
            OnSoulLanded?.Invoke(null);
            yield break;
        }
        OnSoulLanded?.Invoke(soul);
    }
}
