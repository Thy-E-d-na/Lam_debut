using UnityEngine;

public class SpeedModifier : MonoBehaviour
{
    private float drinkBonus;
    private float drinkTimeLeft;
    public float Multiplier => (1f + drinkBonus) * (CoreMngt.CoreInstance != null ? CoreMngt.CoreInstance.FuelMultiplier : 1f);
    private void Start()
    {
        CoreMngt.CoreInstance.OnItemUsed += HandleItemUsed;
    }
    private void Update()
    {
        if (drinkTimeLeft <= 0)
        {
            drinkBonus = 0;
            return;
        }
        drinkTimeLeft -= Time.deltaTime;
    }
    private void HandleItemUsed(ItemData item)
    {
        if (item.type != ItemType.SpeedItem) return;
        if (item is SpeedItemData speed)
        {
            drinkBonus = speed.speedBonus;
            drinkTimeLeft = speed.effectDuration;
        }
    }

    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null)
        {

            CoreMngt.CoreInstance.OnItemUsed -= HandleItemUsed;
        }
    }
}
