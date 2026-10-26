using System.Drawing;
using UnityEngine;

public class SoulSpawn : MonoBehaviour
{
    [SerializeField] private GameObject fishSoul;
    [SerializeField] private int fishCount = 5;
    [SerializeField] private float spawnRadius = 20f;
    private BaitCaster baitCaster;
    private void Start()
    {
        baitCaster = GetComponent<BaitCaster>();
        baitCaster.OnBaitLand += HandleBaitLanded;
    }
    void HandleBaitLanded(Vector3 p)
    {
        Debug.Log("Spawn " + fishCount + " fish around " + p);
    }
    private void OnDestroy()
    {
        baitCaster.OnBaitLand -= HandleBaitLanded;
    }
}
