# WaterUI

## 1. Planeacion
Se encarga de la retroalimentación visual del sistema de agua. Gestiona tanto la barra de llenado del HUD como una capa de superposición (overlay) en pantalla que se activa cuando el jugador está usando habilidades especiales relacionadas con el agua o en estados de inactividad por uso de poderes.

## 2. Algoritmo
1.  **Inicialización (Start)**: Busca la referencia al `WaterStat` del jugador para poder leer sus valores de recurso.
2.  **Barra de Agua (Update)**: Actualiza el `fillAmount` de la imagen de la barra dividiendo el agua actual entre el máximo.
3.  **Capa de Habilidad (Update)**:
    *   Verifica en el `PlayerController` si alguna habilidad que consume agua está activa (Modo pistola, Vuelo, o Giro/StopMoving).
    *   Establece una opacidad objetivo (0.5 si está activo, 0 si no).
    *   Usa `Lerp` para desvanecer suavemente la imagen de superposición (`abilityOverlayImage`) hacia la opacidad objetivo, dando un efecto visual dinámico al usar poderes.

## 3. Pseudocodigo
```text
Clase WaterUI
    Variable waterFillImage (Barra)
    Variable abilityOverlayImage (Capa de pantalla)
    Variable stats (Referencia a WaterStat)

    Inicio Metodo Start
        stats = Obtener WaterStat del Player
        Color de Overlay inicial Alpha = 0
    Fin Metodo

    Inicio Metodo Update
        Si stats existe Entonces
            Barra.Llenado = stats.aguaActual / stats.aguaMaxima
        Fin Si

        Si AlgunaHabilidadActiva Entonces
            targetAlpha = 0.5
        Sino
            targetAlpha = 0
        Fin Si

        Overlay.Alpha = Suavizar(Actual, targetAlpha)
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using UnityEngine;
using UnityEngine.UI;

public class WaterUI : MonoBehaviour
{
    [Header("UI Reference")]
    public Image waterFillImage;

    [Header("Ability Overlay")]
    public Image abilityOverlayImage;
    public float fadeSpeed = 3f;

    private WaterStat stats;

    void Start()
    {
        if (PlayerController.instance != null)
        {
            stats = PlayerController.instance.GetComponent<WaterStat>();
        }

        if (stats == null)
        {
            stats = FindObjectOfType<WaterStat>();
        }

        if (abilityOverlayImage != null)
        {
            Color c = abilityOverlayImage.color;
            c.a = 0f;
            abilityOverlayImage.color = c;
        }
    }

    void Update()
    {
        if (stats != null && waterFillImage != null)
        {
            waterFillImage.fillAmount = stats.currentWater / stats.maxWater;
        }

        if (abilityOverlayImage != null && PlayerController.instance != null)
        {
            bool abilityActive = PlayerController.instance.isWaterGunMode
                              || PlayerController.instance.isFlying
                              || PlayerController.instance.stopMoving;

            float targetAlpha = abilityActive ? 0.5f : 0f;
            Color col = abilityOverlayImage.color;
            col.a = Mathf.Lerp(col.a, targetAlpha, fadeSpeed * Time.deltaTime);
            abilityOverlayImage.color = col;
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Inicio Update WaterUI] --> B[Leer Agua de WaterStat]
    B --> C[Actualizar Fill Barra HUD]
    C --> D{¿Habilidad Activa?}
    D -->|Si| E[Target Alpha = 0.5]
    D -->|No| F[Target Alpha = 0.0]
    E --> G[Lerp Color Overlay]
    F --> G
```

## 6. Hipervinculos
- [[WaterStat]]
- [[PlayerController]]
- [[UIController]]
