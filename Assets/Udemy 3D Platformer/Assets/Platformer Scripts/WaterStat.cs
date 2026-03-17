using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterStat : MonoBehaviour
{
    public static WaterStat instance;

    private void Awake()
    {
        instance = this;
    }

    [Header("Water Stat")]
    public float currentWater = 20f;
    public float maxWater = 100f;

    [Header("Decay Settings")]
    public float decayRate = 10f;

    // Returns true if stat was spent successfully
    public bool SpendWater(float amount)
    {
        if (currentWater >= amount)
        {
            currentWater -= amount;
            currentWater = Mathf.Clamp(currentWater, 0f, maxWater);
            return true;
        }
        return false;
    }

    // Regenerate water over time (optional — wire up or leave at 0)
    public float regenRate = 0f;

    private void Update()
    {
        if (regenRate > 0f)
        {
            currentWater = Mathf.Min(currentWater + regenRate * Time.deltaTime, maxWater);
        }

        // 1.1 Decay if not near Water Source
        if (PlayerController.instance != null && !PlayerController.instance.isNearWaterSource)
        {
            currentWater -= decayRate * Time.deltaTime;
            currentWater = Mathf.Clamp(currentWater, 0f, maxWater);
        }
    }
}
