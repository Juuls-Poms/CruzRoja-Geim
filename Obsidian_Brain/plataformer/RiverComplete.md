# RiverComplete

## 1. Planeación
**Descripción Mínima:** Administrador de conclusión de un nivel, enfocado en mostrar una mini cinemática doble y un panel de UI Resultados.
**Explicación Escrita:** Se asemeja en espíritu a `LevelExit`, pero en vez de fundirse y sacarte forzosamente cargando otro nivel de la build, entabla una detención completa del jugador secuestrándole movilidad. Pasa la cámara entre dos planos fotográficos temporales (Tomas Estáticas usando Transform externos) dejando que fluyan los segundos. En la cúspide final, reasigna visibilidad al mouse del usuario y despliega la pantalla gráfica Final (`resultsPanel`) y marca la misión `RiverMissions` del log global.  Si tiene configurado que debe irse, arrastra al Player a la salida.

## 2. Algoritmo
1. **`OnTriggerEnter`**: Acciona la emboscada al chocar `Player` y marca la subrutina `SequenceRoutine`. Bloquea su re-llamado para evitar dobles misiones.
2. **Secuencia Cinemática (`SequenceRoutine`)**:
   - Accesa al patrón `PlayerController`. Corta las interacciones activando `stopMoving = true` e interrumpe cualquier salto empujando violentamente con `Vector3.down` la inercia del controller.
   - Traspasa la ubicación visual final de `CameraController` al ancla #1 por **4 segundos**.
   - Cambia repentinamente al ancla #2 por **1 segundo**.
   - Invoca el Canvas con SetActive, enciende la misión `UIMissions.instance.OnRiverFound` y regresa control al puntero Windows (`CursorLockMode.None`).
   - Disyuntiva de cierre: Espera 2 s. y empuja al esqueleto al Unity LoadScene si `changeSceneOnFinish` era dictaminado original.

## 3. Pseudocódigo
```pseint
Proceso RiverComplete
    Definir PanelesFinalesUI, NivelFuturo
    Definir EventoActivado <- Falso

    Subproceso EnColisionAvasalladora(Victima)
        Si Victima Etiqueta Es "Player" Y EventoActivado Falso Entonces
            EventoActivado <- Verdadero
            MisionDelRioCerrada <- Verdadero
            CorrerSecuenciaEspectaculo()
        FinSi
    Fin Subproceso

    Corrutina CorrerSecuenciaEspectaculo()
        ControlInvasorJugador = EncontrarJugador()
        ControlInvasorJugador.ParalisisTotal()
        
        CamaraFisica = EncontrarCamara()
        CamaraFisica.PosicionForzosa <- TomaCinematografica_1
        
        Esperar (4.0 Segundos)
        
        CamaraFisica.PosicionForzosa <- TomaCinematografica_2
        
        Esperar (1.0 Segundo)
        
        MostrarPuntajeUI(PanelesFinalesUI)
        RecuperarMouseParaUsuario()
        ManagerMisionesUI.MarcarRioComoFinalizado()
        
        Si CondicionPideCambiarDeEscena Entonces
            Esperar(2.0 Seg)
            NivelLoad.Cargar(NivelFuturo)
        FinSi
    Fin Corrutina
FinProceso
```

## 4. Código
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RiverComplete : MonoBehaviour
{
    [Header("Cameras")]
    public Transform camPos1;
    public Transform camPos2;

    [Header("UI")]
    public GameObject resultsPanel;

    [Header("Scene Transition")]
    public bool changeSceneOnFinish = false;
    public string nextSceneName;

    public bool isCompleted = false;
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !triggered)
        {
            triggered = true;
            isCompleted = true; // Set immediately as requested
            StartCoroutine(SequenceRoutine());
        }
    }

    private IEnumerator SequenceRoutine()
    {
        if (PlayerController.instance != null)
        {
            PlayerController.instance.stopMoving = true;
            PlayerController.instance.charCon.Move(Vector3.down * PlayerController.instance.gravityScale * Time.deltaTime);
        }

        CameraController cam = FindObjectOfType<CameraController>();
        
        if (cam != null && camPos1 != null)
        {
            cam.endCamPos = camPos1;
        }

        yield return new WaitForSeconds(4f);

        if (cam != null && camPos2 != null)
        {
            cam.endCamPos = camPos2;
        }

        yield return new WaitForSeconds(1f);

        if (resultsPanel != null)
        {
            resultsPanel.SetActive(true);
            isCompleted = true;

            if (UIMissions.instance != null)
                UIMissions.instance.OnRiverFound();
            
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (changeSceneOnFinish && !string.IsNullOrEmpty(nextSceneName))
        {
            yield return new WaitForSeconds(2f); // Wait a bit before changing
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[OnTriggerEnter] --> B{¿Tag == Player y aún NO triggered?}
    B -- Sí --> C[Anclar Triggered = true y Llamar Coroutine SequenceRoutine]
    
    C --> D[Pausar Fisicas/Jugador con stopMoving y empujarlo al suelo]
    D --> E[Redireccionar PosicionCamara --> camPos1 Toma 1]
    E --> F((Esperar 4 Segundos Ociosos))
    
    F --> G[Alterar PosicionCamara --> camPos2 Toma 2]
    G --> H((Esperar 1 Segundo))
    
    H --> I[Iluminar ResultsPanel Activo y Desbloquear Cursor.lockState]
    I --> J[Exigir a UIMissions que salve el check del River]
    
    J --> K{¿changeSceneOnFinish Dictado True?}
    K -- Sí --> L[Delay 2s y Load Scene Nivel Siguiente]
    K -- No --> M[Pausarse y quedar el submenú de nivel activo en fondo]
```

## 6. Hipervínculos
- [[PlayerController]]
- [[CameraController]]
- [[UIMissions]]
