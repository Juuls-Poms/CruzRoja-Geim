# EnemyController

## 1. Planeacion
Este script controla la inteligencia artificial básica de los enemigos. Su objetivo es patrullar una zona siguiendo una ruta fija, pero reaccionar de inmediato si el jugador se acerca demasiado, iniciando una persecución. También gestiona las interacciones físicas: el enemigo daña al jugador si lo toca de lado, pero muere de forma segura (aplastado) si el jugador le salta encima.

## 2. Algoritmo
1.  **Rutina de patrulla**: El enemigo camina entre varios puntos invisibles en el mapa. Al llegar a uno, elige el siguiente de forma aleatoria para que su movimiento no sea tan predecible.
2.  **Sistema de Radar**: Constantemente, el enemigo "escanea" su entorno. Si el jugador entra en su rango de visión, el enemigo da un pequeño salto de alerta y comienza a perseguirlo.
3.  **Combate y supervivencia**:
    *   **Ataque**: Si el enemigo choca lateralmente con el jugador, le resta vida.
    *   **Muerte (Pisada)**: Si el jugador cae sobre la cabeza del enemigo, este activa su "estado de muerte", encogiendo su cuerpo hasta desaparecer y activando efectos de partículas.
4.  **Gestión de estados**: El script cambia automáticamente entre "Caminar", "Perseguir", "Esperar" y "Morir" según lo que ocurra en la partida.

## 3. Pseudocodigo
```pseint
Proceso EnemyController
    Definir EstadoActual, PuntosRuta, ObjetivoJugador

    Cada Frame (Update):
        Si EstoyMuriendo Entonces
            EncogerCuerpoYDesaparecer()
        Sino
            CasosSegun(EstadoActual):
                Patrullando: 
                    MoverHaciaPuntoActual()
                    Si LlegoEntoncesElegirOtro()
                Persiguiendo:
                    CorrerHaciaJugador()
                    Si SeAlejaMuchoEntoncesRegresar()
                Esperando:
                    ContarTiempoDePausa()
            FinCasos

            Si DetectoJugadorEnRadar() Entonces
                AvisarYPerseguir()
            FinSi
        FinSi
    Fin Cada Frame
FinProceso
```

## 4. Codigo

#### #Maquina_de_Estados_Update
#### #Radar_Deteccion_Jugador
#### #Animacion_Squish_Muerte
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    // El código completo reside en EnemyController.cs
    // Incluye: FSM (Finite State Machine), Raycast Radar, Squish Animation (coroutine).
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Vigilancia (Estado Normal)"] --> B{"¿Jugador en rango de radar?"}
    B -- "Sí" --> C["Saltar (Alerta) y cambiar a Persecución"]
    B -- "No" --> D["Continuar Patrulla entre puntos"]
    C --> E{"¿Jugador se alejó o murió?"}
    E -- "Sí" --> F["Regresar a patrulla normal"]
    E -- "No" --> C
    D --> G{"¿Jugador saltó sobre mi cabeza?"}
    C --> G
    G -- "Sí" --> H["Estado de Muerte (Squish)"]
    H --> I["Instanciar partículas y Destruir"]
    G -- "No" --> J{"¿Choque lateral con jugador?"}
    J -- "Sí" --> K["Restar salud al jugador"]
    J -- "No" --> A
```

## 6. Hipervinculos
- [[PlayerHealthController]]
- [[PlayerController]]
- [[DamagePlayer]]
