# BossDamageController

## 1. Planeacion
Este script funciona como el "punto débil" del jefe. Se coloca en las partes del jefe que pueden recibir daño para detectar cuando el jugador interactúa con ellas (por ejemplo, al saltar encima). Su función es avisar al controlador de la batalla que el jefe ha sido golpeado y asegurar que el jugador rebote de forma segura tras el ataque, evitando que sufra daños por el contacto.

## 2. Algoritmo
1.  **Vigilancia de contacto**: Al iniciar, el script localiza al jugador para saber con quién debe interactuar.
2.  **Detección de impacto**: Cuando algo entra en contacto con la zona de daño, el script verifica si se trata del jugador.
3.  **Procesamiento del golpe**:
    *   **Daño al jefe**: Envía una señal al controlador principal (`BossBattleController`) para restarle vida al jefe.
    *   **Rebote del jugador**: Activa la función de rebote en el personaje para lanzarlo hacia arriba, creando una transición de combate fluida y segura.

## 3. Pseudocodigo
```pseint
Proceso BossDamageController
    Definir JefeControlador, Jugador

    Al Iniciar:
        BuscarAlJugadorEnElNivel()
    Fin Al Iniciar

    Al TocarAlgo(Objeto):
        Si Objeto Es El Jugador Entonces
            AvisarAlJefeQueFueGolpeado()
            HacerQueElJugadorRebote()
        FinSi
    Fin Al TocarAlgo
FinProceso
```

## 4. Codigo

#### #Funcion_Start
#### #Funcion_OnTriggerEnter
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDamageController : MonoBehaviour
{
    public BossBattleController bossCon;
    private PlayerController player;

    private void Start()
    {
        player = FindObjectOfType<PlayerController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            bossCon.DamageBoss();
            player.Bounce();
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Contacto con zona de daño"] --> B{"¿Es el jugador?"}
    B -- "Sí" --> C["Enviar daño al BossBattleController"]
    C --> D["Activar rebote (Bounce) en el jugador"]
    D --> E["Fin del proceso de impacto"]
    B -- "No" --> F["Ignorar contacto"]
```

## 6. Hipervinculos
- [[BossBattleController]]
- [[PlayerController]]
- [[KillPlayer]]
