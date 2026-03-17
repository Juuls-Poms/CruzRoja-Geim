using UnityEngine;

/// <summary>
/// 1.2 Water Source (Pozo): Refills the player's water stat while they stand inside the trigger.
/// </summary>
public class WaterSource : MonoBehaviour
{
    [Header("Refill Settings")]
    [Tooltip("Amount of water to refill per second.")]
    public float refillRate = 25f;

    [Header("Optional UI / Feedback")]
    [Tooltip("Particle system to play while refilling.")]
    public ParticleSystem refillParticle;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerController.instance != null)
        {
            PlayerController.instance.isNearWaterSource = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerController.instance != null)
            {
                PlayerController.instance.isNearWaterSource = true;
            }
            
            if (WaterStat.instance != null)
            {
                if (WaterStat.instance.currentWater < WaterStat.instance.maxWater)
                {
                    WaterStat.instance.currentWater += refillRate * Time.deltaTime;
                    WaterStat.instance.currentWater = Mathf.Clamp(WaterStat.instance.currentWater, 0f, WaterStat.instance.maxWater);

                    // Play particle effect if not already playing
                    if (refillParticle != null && !refillParticle.isPlaying)
                    {
                        refillParticle.Play();
                    }
                }
                else
                {
                    // Stop particle if full
                    if (refillParticle != null && refillParticle.isPlaying)
                    {
                        refillParticle.Stop();
                    }
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerController.instance != null)
            {
                PlayerController.instance.isNearWaterSource = false;
            }

            if (refillParticle != null && refillParticle.isPlaying)
            {
                refillParticle.Stop();
            }
        }
    }
}
