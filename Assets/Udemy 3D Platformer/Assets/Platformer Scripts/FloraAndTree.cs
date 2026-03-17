using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles both Tree and Flora interactions.
/// Drops a designated amount of coins when hit by Player Spin or Player Water Raycast,
/// plays an animation, emits a particle, and destroys itself.
/// </summary>
public class FloraAndTree : MonoBehaviour
{
    [Header("Settings")]
    public int coinAmount = 5;
    public string animationTrigger = "Grow"; // "treegrew" or "FloraGrew"
    public GameObject coinPrefab;
    public ParticleSystem burstParticle;

    private bool isCleaned = false;
    private Animator anim;
    private Collider waterSpinCollider;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCleaned) return;

        if (other.CompareTag("Player"))
        {
            // Specifically check for SphereCollider if requested, or just detect trigger
            if (other is SphereCollider || other.isTrigger)
            {
                Clean();
            }
        }
    }

    public void Clean()
    {
        if (isCleaned) return;
        isCleaned = true;

        // Burst Coins
        if (coinPrefab != null)
        {
            for (int i = 0; i < coinAmount; i++)
            {
                GameObject newCoin = Instantiate(coinPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
                Coin coinScript = newCoin.GetComponent<Coin>();
                if (coinScript != null)
                {
                    Vector2 flatOffset = Random.insideUnitCircle * 3f;
                    Vector3 randomOffset = new Vector3(flatOffset.x, 0f, flatOffset.y);
                    
                    coinScript.MoveToOffset(transform.position + randomOffset);
                }
            }
        }

        // Emit Particle
        if (burstParticle != null)
        {
            ParticleSystem p = Instantiate(burstParticle, transform.position, Quaternion.identity);
            p.Play();
        }

        // Animation and Destruction
        StartCoroutine(CleanRoutine());
    }

    private IEnumerator CleanRoutine()
    {
        if (anim != null)
        {
            anim.SetTrigger(animationTrigger);
            // Wait roughly for animation duration (defaulting to 1.5s if we can't tell)
            yield return new WaitForSeconds(1.5f); 
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
        }

        
    }
}
