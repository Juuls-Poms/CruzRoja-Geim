# UIMissions

## 1. Planeacion
Este script controla la interfaz de usuario que rastrea las misiones secundarias en los niveles de plataforma (por ejemplo, limpiar suciedad o restaurar estructuras). Su función es contar los objetivos cumplidos, informar al jugador sobre su avance y guardar permanentemente los logros alcanzados. Así, el jugador puede ver qué misiones ha completado incluso si sale del nivel y regresa más tarde.

## 2. Algoritmo
1.  **Conteo inicial**: Al comenzar el nivel, el script busca y cuenta automáticamente todos los objetivos que el jugador debe cumplir (como manchas de suciedad o plataformas por restaurar).
2.  **Rastreo en tiempo real**: Cada vez que el jugador cumple un objetivo, el script actualiza sus contadores internos y cambia el texto en pantalla para reflejar el progreso actual (ejemplo: "3 / 10").
3.  **Detección de eventos especiales**: Para ciertas misiones únicas (como encontrar un río oculto), el script vigila constantemente elementos clave en el escenario para detectar el momento exacto en que se cumple la misión.
4.  **Logros y guardado**: Cuando una misión llega al 100%:
    *   Muestra una estrella dorada en el menú para celebrar el éxito.
    *   Guarda este logro en la memoria del juego para que permanezca completado de forma persistente.

## 3. Pseudocodigo
```pseint
Proceso UIMissions
    Definir TotalObjetivos, ObjetivosRestantes
    Definir MisionCompletada <- Falso

    Al Iniciar:
        TotalObjetivos <- ContarTodosLosObjetivosEnElMapa()
        ObjetivosRestantes <- TotalObjetivos
        CargarMisionesAnterioresDeMemoria()
        ActualizarTextoPantalla()
    Fin Al Iniciar

    Subproceso AlCumplirObjetivo()
        ObjetivosRestantes <- ObjetivosRestantes - 1
        ActualizarTextoPantalla()
        
        Si ObjetivosRestantes == 0 Entonces
            MarcarMisionComoCompletada()
            GuardarProgresoEnMemoriaPermanente()
            MostrarEstrellaDorada()
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIMissions : MonoBehaviour
{
    public static UIMissions instance;

    [Header("UI Text")]
    public TMP_Text dirtText;
    public TMP_Text platformText;
    public TMP_Text riverText;

    [Header("Stars/Checkmarks")]
    public GameObject dirtStar;
    public GameObject platformStar;
    public GameObject riverStar;

    private int totalDirt, dirtLeft;
    private int totalPlatforms, platformsLeft;
    private bool riverCompleted;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        if (dirtStar != null) dirtStar.SetActive(false);
        if (platformStar != null) platformStar.SetActive(false);
        if (riverStar != null) riverStar.SetActive(false);

        InitializeLevel();
        LoadProgress();
        UpdateUI();
    }

    private void Update()
    {
        if (!riverCompleted)
        {
            RiverComplete river = FindObjectOfType<RiverComplete>();
            if (river != null && river.isCompleted) OnRiverFound();
        }
    }

    private void InitializeLevel()
    {
        totalDirt = GameObject.FindGameObjectsWithTag("Dirt").Length;
        dirtLeft = totalDirt;

        DryPlatform[] platforms = FindObjectsOfType<DryPlatform>();
        totalPlatforms = 0;
        platformsLeft = 0;
        foreach (var p in platforms)
        {
            if (!p.isCompleted)
            {
                totalPlatforms++;
                platformsLeft++;
            }
        }
    }

    public void OnDirtCleaned()
    {
        dirtLeft--;
        UpdateUI();
    }

    public void OnPlatformCompleted()
    {
        platformsLeft--;
        UpdateUI();
    }

    public void OnRiverFound()
    {
        riverCompleted = true;
        ActivateStar(riverStar, "RiverMissions");
        UpdateUI();
    }

    private string SceneKey(string baseName)
    {
        return baseName + "_" + SceneManager.GetActiveScene().name;
    }

    private void ActivateStar(GameObject star, string prefKey)
    {
        if (star != null) star.SetActive(true);
        PlayerPrefs.SetInt(SceneKey(prefKey), 1);
        PlayerPrefs.Save();
    }

    private void UpdateUI()
    {
        if (dirtText != null) dirtText.text = (totalDirt - dirtLeft) + "/" + totalDirt;
        if (platformText != null) platformText.text = (totalPlatforms - platformsLeft) + "/" + totalPlatforms;
        if (riverText != null) riverText.text = riverCompleted ? "1/1" : "0/1";

        if (dirtLeft == 0 && totalDirt > 0) ActivateStar(dirtStar, "DirtMissions");
        if (platformsLeft == 0 && totalPlatforms > 0) ActivateStar(platformStar, "PlatformMissions");
    }

    private void LoadProgress()
    {
        if (PlayerPrefs.GetInt(SceneKey("DirtMissions"), 0) == 1 && dirtStar != null) dirtStar.SetActive(true);
        if (PlayerPrefs.GetInt(SceneKey("PlatformMissions"), 0) == 1 && platformStar != null) platformStar.SetActive(true);
        if (PlayerPrefs.GetInt(SceneKey("RiverMissions"), 0) == 1)
        {
            riverCompleted = true;
            if (riverStar != null) riverStar.SetActive(true);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio del nivel"] --> B["Contar misiones y cargar progreso previo"]
    B --> C["Actualizar textos en pantalla"]
    
    D["Jugador cumple un objetivo"] --> E["Restar del contador de pendientes"]
    E --> F{"¿Se cumplieron todos?"}
    F -- "Sí" --> G["Mostrar estrella dorada y guardar logro"]
    F -- "No" --> C
    G --> C
```

## 6. Hipervinculos
- [[RiverComplete]]
- [[DryPlatform]]
- [[UIController]]
- [[Dirt]]
