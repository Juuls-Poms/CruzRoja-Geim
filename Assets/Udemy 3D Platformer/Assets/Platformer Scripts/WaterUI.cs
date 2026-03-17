using UnityEngine;
using UnityEngine.UI;

public class WaterUI : MonoBehaviour
{
    [Header("UI Reference")]
    public Image waterFillImage;

    [Header("Ability Overlay")]
    [Tooltip("A separate UI Image that fades to 50% alpha when a water ability is active.")]
    public Image abilityOverlayImage;
    public float fadeSpeed = 3f;

    [Header("Stats Reference")]
    private WaterStat stats;

    void Start()
    {
        // Try to find the stats on the player
        if (PlayerController.instance != null)
        {
            stats = PlayerController.instance.GetComponent<WaterStat>();
        }

        if (stats == null)
        {
            stats = FindObjectOfType<WaterStat>();
        }

        // Start overlay fully transparent
        if (abilityOverlayImage != null)
        {
            Color c = abilityOverlayImage.color;
            c.a = 0f;
            abilityOverlayImage.color = c;
        }
    }

    void Update()
    {
        if (stats != null && waterFillImage != null)
        {
            // Update fill amount based on current water / max water
            waterFillImage.fillAmount = stats.currentWater / stats.maxWater;
        }

        // Ability overlay alpha
        if (abilityOverlayImage != null && PlayerController.instance != null)
        {
            bool abilityActive = PlayerController.instance.isWaterGunMode
                              || PlayerController.instance.isFlying
                              || PlayerController.instance.stopMoving; // stopMoving covers spin

            float targetAlpha = abilityActive ? 0.5f : 0f;
            Color col = abilityOverlayImage.color;
            col.a = Mathf.Lerp(col.a, targetAlpha, fadeSpeed * Time.deltaTime);
            abilityOverlayImage.color = col;
        }
    }
}
