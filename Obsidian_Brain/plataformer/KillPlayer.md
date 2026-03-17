# KillPlayer

## 1. Planeacion
Este script se utiliza para zonas de peligro extremo donde el jugador muere instantáneamente, como caer al vacío o en un barranco sin fondo. A diferencia de los obstáculos normales que solo quitan un corazón, este script hace que el jugador aparezca de nuevo en el último punto de control de forma inmediata.

## 2. Algoritmo
1.  **Detección de caída**: Se coloca normalmente en el fondo de los niveles (fuera de la vista) cubriendo todo el suelo.
2.  **Identificación**: Detecta si el objeto que cae es el "Player".
3.  **Muerte instantánea**: Ignora la vida actual del jugador y activa directamente el sistema de reaparición (`Respawn`) del gestor de niveles. Esto optimiza el flujo de juego, ya que el jugador regresa a la acción sin esperar a que se agoten sus corazones uno por uno.

## 3. Pseudocodigo
```pseint
Proceso KillPlayer
    Subproceso AlCaerEnElVacio(Infortunado)
        Si Infortunado Es "Jugador" Entonces
            ReiniciarNivelDesdeCheckpoint()
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class KillPlayer : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            if (LevelManager.instance != null)
            {
                LevelManager.instance.Respawn();
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Jugador cae al vacío o zona letal"] --> B{"¿Es el jugador?"}
    B -- "No" --> C["Ignorar caída"]
    B -- "Sí" --> D["Activar reaparición inmediata (Respawn)"]
    D --> E["Jugador vuelve al último punto seguro"]
```

## 6. Hipervinculos
- [[LevelManager]]
