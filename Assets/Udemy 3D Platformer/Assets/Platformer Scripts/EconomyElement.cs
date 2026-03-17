using UnityEngine;

/// <summary>
/// 0.5 Elemento d compra: Generates a fixed number of coins per second.
/// </summary>
public class EconomyElement : MonoBehaviour
{
    [Header("Generation Settings")]
    public int coinsPerSecond = 1;
    
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            timer -= 1f;
            GenerateCoins();
        }
    }

    private void GenerateCoins()
    {
        if (LevelManager.instance != null)
        {
            LevelManager.instance.AddCoins(coinsPerSecond);
            // Optional: Play a tiny UI effect or sound here
        }
    }
}
