# UIRunnerMissions

## 1. Planeacion
Este script controla el panel visual que muestra las misiones y objetivos durante el modo de juego "Runner" (como la distancia recorrida o los personajes rescatados). Su objetivo principal es informar al jugador en tiempo real sobre su progreso y mostrar qué tan cerca está de superar sus récords personales, utilizando barras de progreso animadas y estrellas doradas para celebrar los nuevos logros alcanzados.

## 2. Algoritmo
1.  **Lectura de datos**: El script consulta constantemente el estado de la partida actual y los mejores récords guardados en la memoria del dispositivo para saber qué números mostrar.
2.  **Barras de progreso**: 
    *   Calcula qué porcentaje de la misión se ha completado.
    *   Llena visualmente las barras de forma suave y fluida para que el avance se sienta natural y dinámico.
3.  **Estrellas de victoria**: Cuando el jugador iguala o supera un récord anterior, el script activa una estrella dorada mediante un efecto de desvanecimiento suave para indicar que el objetivo ha sido cumplido.
4.  **Actualización de textos**: Muestra indicadores numéricos claros (ejemplo: "100 / 500 metros") para que el jugador sepa exactamente cuánto le falta para su siguiente meta.

## 3. Pseudocodigo
```pseint
Proceso UIRunnerMissions
    Definir RecordDistancia, ProgresoActualDistancia
    Definir AlphaEstrella <- 0

    Cada Frame:
        ObtenerDatosDelJuego()
        
        // Calcular objetivos visuales
        PorcentajeRelleno <- ProgresoActualDistancia / RecordDistancia
        AnimarBarraSuavemente(PorcentajeRelleno)

        // Verificar récord
        Si ProgresoActualDistancia >= RecordDistancia Entonces
            AlphaEstrella <- 1 // Mostrar estrella
        Sino
            AlphaEstrella <- 0 // Esconder estrella
        FinSi
        
        ActualizarTextoUI(ProgresoActualDistancia + " / " + RecordDistancia)
        AnimarTransparenciaEstrella(AlphaEstrella)
    Fin Cada Frame
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIRunnerMissions : MonoBehaviour
{
    [Header("UI Text References")]
    public TMP_Text textDistance;
    public TMP_Text textDogs;
    public TMP_Text textMigrants;

    [Header("UI Fill References")]
    public Image fillDistance;
    public Image fillDogs;
    public Image fillMigrants;

    [Header("UI Star References")]
    public Image starDistance;
    public Image starDogs;
    public Image starMigrants;

    public float uiFadeSpeed = 5f;

    private float tFillDist, tFillDogs, tFillMigrants;
    private float cFillDist, cFillDogs, cFillMigrants;
    private float tStarDist, tStarDogs, tStarMigrants;
    private float cStarDist, cStarDogs, cStarMigrants;

    private void Start()
    {
        SetImageAlpha(starDistance, 0f);
        SetImageAlpha(starDogs, 0f);
        SetImageAlpha(starMigrants, 0f);
    }

    private void Update()
    {
        CalculateTargets();

        // Animación suave de las barras
        cFillDist = Mathf.MoveTowards(cFillDist, tFillDist, Time.deltaTime);
        cFillDogs = Mathf.MoveTowards(cFillDogs, tFillDogs, Time.deltaTime);
        cFillMigrants = Mathf.MoveTowards(cFillMigrants, tFillMigrants, Time.deltaTime);

        if (fillDistance != null) fillDistance.fillAmount = cFillDist;
        if (fillDogs != null) fillDogs.fillAmount = cFillDogs;
        if (fillMigrants != null) fillMigrants.fillAmount = cFillMigrants;

        // Animación suave de las estrellas
        cStarDist = Mathf.MoveTowards(cStarDist, tStarDist, uiFadeSpeed * Time.deltaTime);
        cStarDogs = Mathf.MoveTowards(cStarDogs, tStarDogs, uiFadeSpeed * Time.deltaTime);
        cStarMigrants = Mathf.MoveTowards(cStarMigrants, tStarMigrants, uiFadeSpeed * Time.deltaTime);

        SetImageAlpha(starDistance, cStarDist);
        SetImageAlpha(starDogs, cStarDogs);
        SetImageAlpha(starMigrants, cStarMigrants);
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

    public void CalculateTargets()
    {
        float currentDist = 0f;
        int currentDogs = 0, currentMigrants = 0;

        if (GameManager.Instancia != null)
        {
            currentDist = GameManager.Instancia.DistanciaRecorrida;
            currentDogs = GameManager.Instancia.DogsRescuedThisRun;
            currentMigrants = GameManager.Instancia.MigrantsHelpedThisRun;
        }

        float recordDist = PlayerPrefs.GetFloat("Runner_MaxDistance", 100f);
        int recordDogs = PlayerPrefs.GetInt("Runner_MaxDogs", 1);
        int recordMigrants = PlayerPrefs.GetInt("Runner_MaxMigrants", 1);

        float targetDist = Mathf.Max(recordDist, currentDist, 1f);
        int targetDogs = Mathf.Max(recordDogs, currentDogs, 1);
        int targetMigrants = Mathf.Max(recordMigrants, currentMigrants, 1);

        if (textDistance != null) textDistance.text = string.Format("{0:0} / {1:0}", currentDist, targetDist);
        if (textDogs != null) textDogs.text = string.Format("{0} / {1}", currentDogs, targetDogs);
        if (textMigrants != null) textMigrants.text = string.Format("{0} / {1}", currentMigrants, targetMigrants);

        tFillDist = currentDist / targetDist;
        tFillDogs = (float)currentDogs / targetDogs;
        tFillMigrants = (float)currentMigrants / targetMigrants;

        tStarDist = (currentDist >= recordDist) ? 1f : 0f;
        tStarDogs = (currentDogs >= recordDogs) ? 1f : 0f;
        tStarMigrants = (currentMigrants >= recordMigrants) ? 1f : 0f;
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Cada cuadro (Update)"] --> B["Consultar progreso y récords"]
    B --> C["Calcular porcentaje de cumplimiento"]
    C --> D["Llenar barras de progreso suavemente"]
    D --> E{"¿Récord superado?"}
    E -- "Sí" --> F["Mostrar estrella dorada poco a poco"]
    E -- "No" --> G["Mantener estrella oculta"]
    F & G --> H["Actualizar contadores numéricos en pantalla"]
```

## 6. Hipervinculos
- [[GameManager]]
- [[UIManager]]
- [[MonedaManager]]
