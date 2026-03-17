using UnityEngine;

/// <summary>
/// 0.6 Elemento d compra aleatorio: Generates a random number of coins every 1.5 seconds.
/// </summary>
public class RandomEconomyElement : MonoBehaviour
{
    [Header("Generation Settings")]
    public float timeInterval = 1.5f;
    public int minCoins = 1;
    public int maxCoins = 7;
    
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= timeInterval)
        {
            timer -= timeInterval;
            GenerateRandomCoins();
        }
    }

    private void GenerateRandomCoins()
    {
        if (LevelManager.instance != null)
        {
            int amount = Random.Range(minCoins, maxCoins + 1);
            LevelManager.instance.AddCoins(amount);
            // Optional: Show floating text or particle
        }
    }
}
