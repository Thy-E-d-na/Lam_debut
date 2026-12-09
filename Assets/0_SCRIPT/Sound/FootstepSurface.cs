using UnityEngine;
// Put on a zone trigger box (layer FootstepZone). Tells PlayFootstep which steps to use inside this box.
public class FootstepSurface : MonoBehaviour
{
    [SerializeField] private SoundGroup steps;
    public SoundGroup Steps => steps;
}
