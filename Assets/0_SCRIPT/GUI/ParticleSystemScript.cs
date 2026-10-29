using UnityEngine;

public class ParticleSystemSCript : MonoBehaviour
{
    [SerializeField] private bool playOnBaitLand = true;
    private ParticleSystem ps;
    private BaitCaster bc;

    public void OnDestroy()
    {
        if (bc != null)
            bc.OnBaitLand -= PlayAt;
    }
    private void Start()
    {
        ps = GetComponent<ParticleSystem>();    
        if (playOnBaitLand)
        {
            bc = FindAnyObjectByType<BaitCaster>();
            bc.OnBaitLand += PlayAt;
        }
    }
    
    public void PlayAt(Vector3 p)
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        transform.position = p;
        ps.Play();
    }
    public void PlayVFX()
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.Play();
    }

}
