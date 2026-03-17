# PlayerPositionLoader

## 1. Planeacion
Este script es el "guía" del jugador. Su única misión es asegurarse de que, cada vez que entres a una escena, aparezcas exactamente donde el juego lo requiere. Ya sea que estés volviendo a la Villa después de una misión o moviéndote entre niveles, este script lee las coordenadas guardadas en la memoria y te sitúa en tu destino de forma instantánea y sin errores.

## 2. Algoritmo
1.  **Lectura de memoria**: Al cargar un nuevo mapa, el script comprueba si existe un "punto de retorno" guardado (como la plaza principal o la puerta de un nivel).
2.  **Preparación del salto**: Para que el teletransporte sea perfecto, desactiva momentáneamente los sistemas físicos del personaje. Esto evita que el jugador choque con el suelo o se quede atascado al moverse instantáneamente.
3.  **Ejecución del viaje**:
    *   **Prioridad Villa**: Si el juego indica que debes aparecer en la Villa, ese destino tiene prioridad.
    *   **Posición Local**: Si vuelves a un nivel específico, te sitúa en el último punto guardado de ese nivel.
4.  **Consumo de ticket**: Una vez realizado el salto, el script borra el destino de la memoria para que no aparezcas en el mismo sitio por error la próxima vez.
5.  **Ajuste de cámara**: Reactiva las físicas y le ordena a la cámara que salte junto al jugador para evitar desplazamientos visuales lentos.

## 3. Pseudocodigo
```pseint
Proceso PlayerPositionLoader
    Al Iniciar:
        EscenaActual = NombreDeEscena()
        
        Si DestinoVillaEstaEnMemoria() Entonces
            PuntoDestino = CargarCoordenadasVilla()
            MoverA(PuntoDestino)
            BorrarTicketVilla()
            Retornar
        FinSi

        Si DestinoLocalEstaEnMemoria(EscenaActual) Entonces
            PuntoDestino = CargarCoordenadasLocales()
            MoverA(PuntoDestino)
        FinSi
    Fin Al Iniciar

    Subproceso MoverA(Destino)
        BloquearFisicas()
        SituarJugadorEn(Destino)
        DesbloquearFisicas()
        ForzarSaltoCamara()
    Fin Subproceso
FinProceso
```

## 4. Codigo

#### #Funcion_Start
#### #Funcion_RestorePosition
#### #Funcion_MovePlayer_y_SnapCam
```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerPositionLoader : MonoBehaviour
{
    // El código completo reside en PlayerPositionLoader.cs
    // Gestiona: PlayerPrefs Position, CharacterController Toggling, Camera Snap.
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Escena cargada / Jugador aparece"] --> B{"¿Hay destino guardado en memoria?"}
    B -- "Villa (Prioridad)" --> C["Desactivar físicas del jugador"]
    B -- "Mapa Local" --> C
    B -- "Ninguno" --> D["Usar posición oficial del mapa (Spawn)"]
    C --> E["Teletransportar al jugador a las coordenadas X, Y, Z"]
    E --> F["Consumir ticket de viaje (Borrar datos)"]
    F --> G["Reactivar físicas y ajustar la cámara (Snap)"]
    G --> H["Jugador listo para jugar"]
    D --> H
```

## 6. Hipervinculos
- [[PlayerController]]
- [[CameraController]]
- [[UILevelProgress]]
- [[GameManager]]
