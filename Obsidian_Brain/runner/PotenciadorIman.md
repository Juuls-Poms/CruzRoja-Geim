# PotenciadorIman

## 1. Planeacion
Este script controla el ítem "Imán" que el jugador puede recoger durante la carrera. Al tocarlo, se activa un poder especial que atrae automáticamente todas las monedas y diamantes cercanos hacia el jugador durante unos segundos. Esto facilita la recolección de tesoros sin tener que pasar exactamente sobre ellos, ayudando al jugador a progresar más rápido.

## 2. Algoritmo
1.  **Detección de recolección**: El script utiliza un sensor (Trigger) para detectar si el jugador toca el imán.
2.  **Activación del poder**: Al ser recogido, el script realiza tres acciones inmediatas:
    *   Reproduce un sonido de "objeto especial obtenido".
    *   Envía un aviso a todo el sistema indicando que el efecto del imán debe activarse por un tiempo determinado (por ejemplo, 10 segundos).
    *   Cualquier moneda en el escenario reaccionará a este aviso empezando a volar hacia el bolsillo del jugador.
3.  **Desaparición**: El imán se desactiva de la escena una vez entregado su poder, dejando el camino libre para el jugador.

## 3. Pseudocodigo
```pseint
Proceso PotenciadorIman
    Definir DuracionDelPoder <- 10

    Subproceso AlSerTocadoPorJugador()
        ReproducirSonidoDeItem()
        ActivarAtracciónMagnetica(DuracionDelPoder)
        DesactivarEsteItem()
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using System;
using UnityEngine;

public class PotenciadorIman : MonoBehaviour
{
    public static event Action<float> EventoIman;
    [SerializeField] private float duracion;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.itemClip);
            EventoIman?.Invoke(duracion);
            gameObject.SetActive(false);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Jugador toca el imán"] --> B["Reproducir sonido de éxito"]
    B --> C["Emitir señal de 'Imán Activado' con su duración"]
    C --> D["Desaparecer de la pista"]
    E["Monedas cercanas"] --> F{"¿Imán activo?"}
    F -- "Sí" --> G["Volar hacia el jugador"]
```

## 6. Hipervinculos
- [[RunnerCollectible]]
- [[PlayerController]]
- [[SoundManager]]
