using System;
using UnityEngine;

public class SpeedModified : MonoBehaviour
{
    public event Action<bool> isUseDrug, speedItemUsed;

    public void UseDrug() => isUseDrug?.Invoke(true);

    public void SpeedUp() => speedItemUsed?.Invoke(true);
}
