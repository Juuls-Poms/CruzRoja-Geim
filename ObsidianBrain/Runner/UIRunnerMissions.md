# UIRunnerMissions

## 1. Planeación
Este script controla el panel de Misiones específico para el modo "Runner", usando una progresión interpolada visual de métricas. Se encarga de mostrar distancias objetivo alcanzadas y la recolección de coleccionables como "Perros" y "Migrantes". Presionar la tecla `TAB` oculta o muestra el panel principal suavemente mediante transiciones de opacidad para el panel, estrellas y las barras de progreso.

## 2. Algoritmo
1. **Configuraciones Iniciales (`Start`)**:
   - Esconde el panel desde el principio.
   - Aplica opacidad 0 a las "estrellas" usando un método auxiliar local (`SetImageAlpha`).
   - Calcula métricas iniciales (`CalculateTargets()`).
2. **Ciclo de Pantalla (`Update`)**:
   - Detecta si se pulsa `TAB` para alternar la visibilidad de todo el grupo del panel.
   - Si el panel está mostrado, avanza lentamente (interpolando con `MoveTowards`) desde los valores actuales de UI de las tres barras de las misiones (distancia, perros, migrantes) hacia su valor "objetivo".
   - Al mismo tiempo interpola el brillo (fade-in o fade-out) de cada "Estrella" de logro dependiendo de si la misión se completó.
3. **Asignación de Metas (`CalculateTargets`)**:
   - Extrae los marcadores globales desde `PlayerPrefs` que almacena el Runner.
   - Limita visualmente los máximos con `Mathf.Min`.
   - Calcula una progresión del `0.0` al `1.0` (porcentaje) del llenado de las barras comparando el actual con la meta.
   - Comprueba si lograste la meta para designar que el brillo objetivo a interpolar de esa estrella será `1` (completada) o `0` (vacía).

## 3. Pseudocódigo (PSeInt)
```pseint
Algoritmo UIRunnerMissions_Manejo
    Definir panelVisible Como Logico
    
    // Iniciar
    OcultarEstrellas()
    CalcularObjetivos()
    panelVisible <- Falso
    
    // Mientras Corre Juego
    Mientras JuegoCorriendo Hacer
        Si TeclaPresionada(TAB) Entonces
            panelVisible <- NO panelVisible
            GrupoPanel.Activo <- panelVisible
        FinSi
        
        Si panelVisible Entonces
            // Llenado gradual barras
            distanciaUI <- MoverHacia(distanciaUI, distanciaMeta, Tiempo*Speed)
            perrosUI <- MoverHacia(perrosUI, perrosMeta, Tiempo*Speed)
            migrantesUI <- MoverHacia(migrantesUI, migrantesMeta, Tiempo*Speed)
            
            // Llenado gradual estrellas (Mismo para las tres)
            estrellaDistanciaAlpha <- MoverHacia(estrellaDistanciaAlpha, metaAlpha, Tiempo*Speed)
        FinSi
    FinMientras
    
    Funcion CalcularObjetivos()
        distanciaObtenida <- LeerDeMemoria("Runner_MaxDistance")
        perrosObtenidos <- LeerDeMemoria("Runner_TotalDogs")
        
        distanciaMetaUI <- distanciaObtenida / DistanciaExigida
        estrellaMetaAlpha <- Si(distanciaObtenida >= DistanciaExigida, 1, 0)
    FinFuncion
FinAlgoritmo
```

## 4. Código (Chunks)
```csharp
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIRunnerMissions : MonoBehaviour
{
    // === CHUNK 1: Variables y Requisitos ===
    [Header("Mission Requirements")]
    public float targetDistance = 1000f;
    public int targetDogs = 5;
    public int targetMigrants = 3;

    [Header("UI Text & Fill References")]
    public TMP_Text textDistance, textDogs, textMigrants;
    public Image fillDistance, fillDogs, fillMigrants;
    public Image starDistance, starDogs, starMigrants;

    [Header("Panel Visibility")]
    public GameObject panelGroup;
    public float uiFadeSpeed = 5f;
    private bool showPanel = false;

    // Targets and Current interpolation values
    private float tFillDist, tFillDogs, tFillMigrants;
    private float cFillDist, cFillDogs, cFillMigrants;
    private float tStarDist, tStarDogs, tStarMigrants;
    private float cStarDist, cStarDogs, cStarMigrants;

    // === CHUNK 2: Ciclo Inicial ===
    private void Start()
    {
        if (panelGroup != null) panelGroup.SetActive(false);
        showPanel = false;

        SetImageAlpha(starDistance, 0f);
        SetImageAlpha(starDogs, 0f);
        SetImageAlpha(starMigrants, 0f);

        CalculateTargets();
    }

    private void OnEnable() => CalculateTargets();

    // === CHUNK 3: Lógica de Interfaz Interpolada ===
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            showPanel = !showPanel;
            if (panelGroup != null) panelGroup.SetActive(showPanel);
        }

        if (showPanel)
        {
            // Interpolar fills
            cFillDist = Mathf.MoveTowards(cFillDist, tFillDist, Time.deltaTime);
            cFillDogs = Mathf.MoveTowards(cFillDogs, tFillDogs, Time.deltaTime);
            cFillMigrants = Mathf.MoveTowards(cFillMigrants, tFillMigrants, Time.deltaTime);

            if (fillDistance != null) fillDistance.fillAmount = cFillDist;
            if (fillDogs != null) fillDogs.fillAmount = cFillDogs;
            if (fillMigrants != null) fillMigrants.fillAmount = cFillMigrants;

            // Interpolar estrellas alpha
            cStarDist = Mathf.MoveTowards(cStarDist, tStarDist, uiFadeSpeed * Time.deltaTime);
            cStarDogs = Mathf.MoveTowards(cStarDogs, tStarDogs, uiFadeSpeed * Time.deltaTime);
            cStarMigrants = Mathf.MoveTowards(cStarMigrants, tStarMigrants, uiFadeSpeed * Time.deltaTime);

            SetImageAlpha(starDistance, cStarDist);
            SetImageAlpha(starDogs, cStarDogs);
            SetImageAlpha(starMigrants, cStarMigrants);
        }
    }

    private void SetImageAlpha(Image img, float alpha)
    {
        if (img != null)
        {
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }
    }

    // === CHUNK 4: Cálculo de Metas Globales ===
    public void CalculateTargets()
    {
        float currentDist = PlayerPrefs.GetFloat("Runner_MaxDistance", 0f);
        int currentDogs = PlayerPrefs.GetInt("Runner_TotalDogs", 0);
        int currentMigrants = PlayerPrefs.GetInt("Runner_TotalMigrants", 0);

        currentDist = Mathf.Min(currentDist, targetDistance);
        currentDogs = Mathf.Min(currentDogs, targetDogs);
        currentMigrants = Mathf.Min(currentMigrants, targetMigrants);

        if (textDistance != null) textDistance.text = string.Format("{0:0} / {1:0}", currentDist, targetDistance);
        if (textDogs != null) textDogs.text = string.Format("{0} / {1}", currentDogs, targetDogs);
        if (textMigrants != null) textMigrants.text = string.Format("{0} / {1}", currentMigrants, targetMigrants);

        tFillDist = targetDistance > 0 ? currentDist / targetDistance : 0f;
        tFillDogs = targetDogs > 0 ? (float)currentDogs / targetDogs : 0f;
        tFillMigrants = targetMigrants > 0 ? (float)currentMigrants / targetMigrants : 0f;

        tStarDist = currentDist >= targetDistance ? 1f : 0f;
        tStarDogs = currentDogs >= targetDogs ? 1f : 0f;
        tStarMigrants = currentMigrants >= targetMigrants ? 1f : 0f;
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Start UIRunnerMissions] --> B[Ocultar panel y estrellas]
    B --> C[CalculateTargets]
    C --> D[Leer PlayerPrefs]
    D --> E[Calcular llenado destino 0-1]
    E --> F[Calcular estrella destino 0 o 1] 
    
    G[Update] --> H{Tecla TAB?}
    H -- Sí --> I[Alternar panelGroup y showPanel]
    
    J{showPanel?}
    J -- Sí --> K[Mover llenado hacía llenado destino]
    J -- Sí --> L[Mover estrella alpha hacia alpha destino]
```

## 6. Hipervínculos
*No hay referencias explícitas a otros scripts locales en este archivo.*
