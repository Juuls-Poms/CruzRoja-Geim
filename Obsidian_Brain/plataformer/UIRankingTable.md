# UIRankingTable

## 1. Planeacion
Script diseñado para generar una tabla de clasificación (Ranking) ficticia en la interfaz de usuario. Combina el mejor puntaje real del jugador con datos aleatorios para poblar una lista competitiva, simulando una tabla de líderes local.

## 2. Algoritmo
1.  **Limpieza**: Antes de generar, destruye todos los elementos existentes dentro del objeto contenedor (`contentParent`).
2.  **Generación de Datos**:
    *   Crea una lista de entradas de clasificación.
    *   La primera entrada siempre toma el puntaje almacenado del jugador (`MI_MEJOR_PUNTAJE`).
    *   Las entradas restantes se generan con nombres aleatorios de una lista predefinida y puntajes aleatorios entre 1,000 y 10,000.
3.  **Ordenamiento**: Ordena la lista de mayor a menor puntaje de forma descendente.
4.  **Instanciación**:
    *   Por cada entrada en la lista, instancia un prefab (`entryPrefab`).
    *   Busca los componentes de texto en la instancia para asignar el nombre (con su posición #) y el puntaje formateado.

## 3. Pseudocodigo
```text
Clase UIRankingTable
    Variable contentParent (Contenedor)
    Variable entryPrefab (Plantilla)
    Arreglo de nombres posibles

    Inicio Metodo GenerateFakeRankings
        Destruir hijos de contentParent
        Crear lista de RankingEntry

        Para i desde 0 hasta totalEntries
            Si i es 0 Entonces
                Puntaje = ObtenerPuntajeJugador()
            Sino
                Puntaje = Aleatorio(1000, 10000)
            Fin Si
            Nombre = SeleccionarNombreAleatorio()
            Añadir a lista
        Fin Para

        Ordenar lista por Puntaje Descendente

        Para cada entrada en lista
            instancia = Instanciar(entryPrefab, contentParent)
            instancia.TextoNombre = "#Pos + Nombre"
            instancia.TextoPuntaje = Puntaje
        Fin Para
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIRankingTable : MonoBehaviour
{
    [System.Serializable]
    public class RankingEntry
    {
        public string playerName;
        public int score;
    }

    [Header("UI References")]
    public Transform contentParent;
    public GameObject entryPrefab;

    [Header("Generation Settings")]
    public int totalEntries = 10;
    public string[] possibleNames = { "Juuls", "Alex77", "ShadowHunter", "ProPlayer", "UnityDev", "RunnerFan", "GamerX", "Speedy", "Nova", "Zephyr" };

    private void Start()
    {
        GenerateFakeRankings();
    }

    public void GenerateFakeRankings()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        List<RankingEntry> entries = new List<RankingEntry>();

        for (int i = 0; i < totalEntries; i++)
        {
            RankingEntry entry = new RankingEntry();
            entry.playerName = possibleNames[Random.Range(0, possibleNames.Length)];
            
            if (i == 0) entry.score = PlayerPrefs.GetInt("MI_MEJOR_PUNTAJE", 5000);
            else entry.score = Random.Range(1000, 10000);
            
            entries.Add(entry);
        }

        entries.Sort((a, b) => b.score.CompareTo(a.score));

        for (int i = 0; i < entries.Count; i++)
        {
            GameObject newEntry = Instantiate(entryPrefab, contentParent);
            
            Text[] texts = newEntry.GetComponentsInChildren<Text>();
            if (texts.Length >= 2)
            {
                texts[0].text = "#" + (i + 1) + " " + entries[i].playerName;
                texts[1].text = entries[i].score.ToString("N0");
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Inicio Ranking] --> B[Limpiar contentParent]
    B --> C[Generar Lista RankingEntry]
    C --> D[Asignar Score Player a la primera entrada]
    D --> E[Llenar resto con Nombres y Scores Aleatorios]
    E --> F[Ordenar Descendiente]
    F --> G{Por cada entrada}
    G --> H[Instanciar entryPrefab]
    H --> I[Configurar textos de Nombre y Score]
    I --> J[Fin]
```

## 6. Hipervinculos
- [[MainMenu]]
- [[UIController]]
