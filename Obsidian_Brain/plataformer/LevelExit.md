# LevelExit

## 1. Planeacion
Este script funciona como la "meta" del nivel. Su trabajo es detectar cuándo el jugador ha completado el recorrido y entrar en acción para finalizar la partida. Activa animaciones especiales (como la apertura de un portal), cambia la música a una de victoria y prepara todo para que el jugador pase al siguiente nivel de forma automática y fluida.

## 2. Algoritmo
1.  **Ambiente musical**: Al iniciar la escena, el script le indica al sistema de audio qué canción de fondo debe sonar para ese nivel específico.
2.  **Detección de llegada**: El script espera pacientemente a que el jugador toque la zona de meta.
3.  **Secuencia de victoria**:
    *   **Bloqueo**: Una vez activada, la meta se bloquea para evitar que los efectos se repitan si el jugador sigue moviéndose.
    *   **Visuales**: Activa la animación del objeto de meta (cofre, puerta, etc.) y enfoca la cámara en un ángulo especial de triunfo.
    *   **Sonido**: Detiene la música normal y hace sonar la fanfarria de victoria y efectos de éxito.
4.  **Carga de nivel**: Envía una orden al `LevelManager` indicando el nombre de la siguiente escena que debe ser cargada para continuar la aventura.

## 3. Pseudocodigo
```pseint
Proceso LevelExit
    Definir SiguienteEscena, YaSali <- Falso

    Al Iniciar:
        ReproducirMusicaDeNivel()
    Fin Al Iniciar

    Al TocarMeta(Objeto):
        Si Objeto Es Jugador Y No YaSali Entonces
            YaSali <- Verdadero
            
            IniciarAnimacionMeta()
            ReproducirMusicaVictoria()
            
            FijarCamaraEnPuntoCinematico()
            AvisarAlGestorDeNiveles(SiguienteEscena)
        FinSi
    Fin Al TocarMeta
FinProceso
```

## 4. Codigo

#### #Funcion_Start
#### #Funcion_OnTriggerEnter
#### #Finalizar_Nivel_y_Musica
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelExit : MonoBehaviour
{
    public string levelToLoad;
    private bool exiting;
    public Animator anim;
    public Transform camPos;

    void Start()
    {
        AudioManager.instance.PlayMusic(2);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player" && !exiting)
        {
            exiting = true;
            anim.SetBool("active", true);
            LevelManager.instance.EndLevel(levelToLoad);
            FindObjectOfType<CameraController>().endCamPos = camPos;
            AudioManager.instance.PlayMusic(4);
            AudioManager.instance.PlaySFX(8);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Jugador explora el nivel"] --> B{"¿Entró en la zona de meta?"}
    B -- "Sí" --> C["Desactivar controles y bloquear meta"]
    C --> D["Activar animación de apertura/victoria"]
    D --> E["Cambiar música a fanfarria de triunfo"]
    E --> F["Mover cámara a posición cinematográfica"]
    F --> G["Cargar la siguiente escena (NivelSiguiente)"]
    B -- "No" --> A
```

## 6. Hipervinculos
- [[LevelManager]]
- [[AudioManager]]
- [[CameraController]]
