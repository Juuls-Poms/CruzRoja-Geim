# LevelSelectController

## 1. Planeacion
Controlador de interfaz para la escena de Selección de Nivel. Gestiona la visualización de la caja de información (`InfoBox`) que aparece cuando el jugador se posiciona sobre un punto de nivel, proporcionando retroalimentación visual mediante animaciones de escala suaves.

## 2. Algoritmo
1.  **Singleton**: Proporciona un punto de acceso global para que los puntos de nivel (`LSLevelEntry`) puedan invocar el mostrado/ocultado de información.
2.  **Estado Inicial (Start)**: Almacena la escala original del cuadro de información y lo oculta (escala cero) para prepararlo para la primera transición.
3.  **Transiciones (Show/Hide)**:
    *   Utiliza corrutinas para animar la escala del objeto (`ScaleBox`).
    *   Detiene corrutinas previas para evitar conflictos de animación si el jugador entra y sale rápidamente de un punto.
4.  **Animación (ScaleBox)**: Realiza un `Lerp` entre dos vectores de escala durante un tiempo determinado, actualizando el `localScale` en cada frame.

## 3. Pseudocodigo
```text
Clase LevelSelectController (Singleton)
    Variable levelInfoBox (Objeto UI)
    Variable levelText, actionText (TMP)

    Inicio Metodo Start
        Guardar escala original
        Establecer escala a (0,0,0)
        Desactivar levelInfoBox
    Fin Metodo

    Inicio Metodo ShowLevelInfoBox
        Activar levelInfoBox
        Iniciar Corrutina Escalar de 0 a Original
    Fin Metodo

    Inicio Metodo HideLevelInfoBox
        Iniciar Corrutina Escalar de Original a 0
        Desactivar objeto al finalizar
    Fin Metodo

    Metodo Corrutina Escalar (desde, hasta, tiempo)
        Mientras tiempo transcurrido < duracion
            EscalaObjeto = Interpolar(desde, hasta, progreso)
        Fin Mientras
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelSelectController : MonoBehaviour
{
    public static LevelSelectController instance;

    private void Awake()
    {
        instance = this;
    }

    public GameObject levelInfoBox;
    public TMP_Text levelText, actionText;

    private Vector3 originalScale;
    private Coroutine showHideCoroutine;

    private void Start()
    {
        AudioManager.instance.PlayMusic(1);
        if (levelInfoBox != null)
        {
            originalScale = levelInfoBox.transform.localScale;
            levelInfoBox.transform.localScale = Vector3.zero;
            levelInfoBox.SetActive(false);
        }
    }

    public void ShowLevelInfoBox()
    {
        if (levelInfoBox == null) return;
        if (showHideCoroutine != null) StopCoroutine(showHideCoroutine);
        levelInfoBox.SetActive(true);
        showHideCoroutine = StartCoroutine(ScaleBox(Vector3.zero, originalScale, 0.3f));
    }

    public void HideLevelInfoBox()
    {
        if (levelInfoBox == null) return;
        if (showHideCoroutine != null) StopCoroutine(showHideCoroutine);
        showHideCoroutine = StartCoroutine(ScaleAndDeactivate(originalScale, Vector3.zero, 0.3f));
    }

    private IEnumerator ScaleBox(Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            levelInfoBox.transform.localScale = Vector3.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        levelInfoBox.transform.localScale = to;
    }

    private IEnumerator ScaleAndDeactivate(Vector3 from, Vector3 to, float duration)
    {
        yield return StartCoroutine(ScaleBox(from, to, duration));
        levelInfoBox.SetActive(false);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Jugador toca Punto de Nivel] --> B[Llamar ShowLevelInfoBox]
    B --> C[Activar Objeto]
    C --> D[Animar Escala 0 -> 1]
    
    E[Jugador sale del Punto] --> F[Llamar HideLevelInfoBox]
    F --> G[Animar Escala 1 -> 0]
    G --> H[Desactivar Objeto]
```

## 6. Hipervinculos
- [[LSLevelEntry]]
- [[UIController]]
- [[AudioManager]]
- [[LSBridge]]
