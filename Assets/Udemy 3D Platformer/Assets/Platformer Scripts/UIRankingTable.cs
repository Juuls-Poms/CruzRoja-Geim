using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// 0.11 Fake Ranking Table: Generates a list of randomized local rankings.
/// Place this on your Ranking Panel.
/// </summary>
public class UIRankingTable : MonoBehaviour
{
    [System.Serializable]
    public class RankingEntry
    {
        public string playerName;
        public int score;
    }

    [Header("UI References")]
    public Transform contentParent;    // The scroll view content or vertical layout group
    public GameObject entryPrefab;     // A prefab with Name and Score text components

    [Header("Generation Settings")]
    public int totalEntries = 10;
    public string[] possibleNames = { "Juuls", "Alex77", "ShadowHunter", "ProPlayer", "UnityDev", "RunnerFan", "GamerX", "Speedy", "Nova", "Zephyr" };

    private void Start()
    {
        GenerateFakeRankings();
    }

    public void GenerateFakeRankings()
    {
        // Clear existing
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        List<RankingEntry> entries = new List<RankingEntry>();

        // Generate and Sort
        for (int i = 0; i < totalEntries; i++)
        {
            RankingEntry entry = new RankingEntry();
            entry.playerName = possibleNames[Random.Range(0, possibleNames.Length)];
            
            // If it's the first one, let's make it the player's high score (optional)
            if (i == 0) entry.score = PlayerPrefs.GetInt("MI_MEJOR_PUNTAJE", 5000);
            else entry.score = Random.Range(1000, 10000);
            
            entries.Add(entry);
        }

        // Sort descending
        entries.Sort((a, b) => b.score.CompareTo(a.score));

        // Instantiate
        for (int i = 0; i < entries.Count; i++)
        {
            GameObject newEntry = Instantiate(entryPrefab, contentParent);
            
            // Assuming the prefab has two Text or TextMeshPro components
            // For simplicity, we search in children
            Text[] texts = newEntry.GetComponentsInChildren<Text>();
            if (texts.Length >= 2)
            {
                texts[0].text = "#" + (i + 1) + " " + entries[i].playerName;
                texts[1].text = entries[i].score.ToString("N0");
            }
            
            // Tip: if you use TMP, change 'Text' to 'TextMeshProUGUI'
        }
    }
}
