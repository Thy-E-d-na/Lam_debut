using UnityEngine;

public class SpeedModifier : MonoBehaviour
{
    private float drinkBonus;
    private float drinkTimeLeft;
    private float slowFactor = 1f; 
    private float slowTimeLeft;
    public float Multiplier => (1f + drinkBonus) * (CoreMngt.CoreInstance != null ? CoreMngt.CoreInstance.FuelMultiplier : 1f) * SlowMultiplier;
    private float SlowMultiplier => slowTimeLeft > 0 ? slowFactor : 1f;
    private void Start()
    {
        CoreMngt.CoreInstance.OnItemUsed += HandleItemUsed;
        if (SaveMngt.SaveInstance != null) SaveMngt.SaveInstance.ApplyPendingDrink(this);
    }
    private void Update()
    {
        if (drinkTimeLeft > 0) drinkTimeLeft -= Time.deltaTime; else drinkBonus = 0;
        if (slowTimeLeft > 0) slowTimeLeft -= Time.deltaTime;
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
    public void ApplySlow(float factor, float duration)
    {
        slowFactor = factor;
        slowTimeLeft = duration;
    }
    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null)
        {

            CoreMngt.CoreInstance.OnItemUsed -= HandleItemUsed;
        }
    }
    public void ExportTo(SaveData data)
    {
        data._drinkBonus = drinkTimeLeft > 0 ? drinkBonus : 0f;
        data._drinkTimeLeft = Mathf.Max(0f, drinkTimeLeft);
    }

    public void SetDrink(float bonus, float timeLeft)
    {
        drinkBonus = bonus;
        drinkTimeLeft = timeLeft;
    }
}
