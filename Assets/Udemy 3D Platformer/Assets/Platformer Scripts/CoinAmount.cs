using UnityEngine;

/// <summary>
/// A coin script that allows assigning a specific number of coins to give the player.
/// </summary>
public class CoinAmount : MonoBehaviour
{
    public int coinValue = 1;
    public GameObject pickupEffect;

    [Header("Settings")]
    public float rotationSpeed = 100f;

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (LevelManager.instance != null)
            {
                LevelManager.instance.AddCoins(coinValue);
            }

            if (pickupEffect != null)
            {
                Instantiate(pickupEffect, transform.position, Quaternion.identity);
            }

            AudioManager.instance.PlaySFXPitched(4);

            Destroy(gameObject);
        }
    }
}
