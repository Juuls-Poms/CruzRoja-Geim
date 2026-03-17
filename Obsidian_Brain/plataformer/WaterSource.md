# WaterSource

## 1. Planeacion
Representa una fuente de agua (como un pozo o río) en el mundo de juego. Su función es recargar el tanque de agua del jugador cuando este se encuentra dentro de su área de influencia (Trigger). También proporciona retroalimentación visual mediante partículas durante el proceso de recarga.

## 2. Algoritmo
1.  **Detección de Entrada (OnTriggerEnter)**: Identifica al jugador y marca `isNearWaterSource` como verdadero en el `PlayerController`, deteniendo el drenaje pasivo de agua.
2.  **Proceso de Recarga (OnTriggerStay)**:
    *   Mantiene activo el estado de "cerca de agua".
    *   Si el agua del jugador es menor al máximo:
        *   Incrementa el agua actual en `WaterStat` según el `refillRate`.
        *   Activa el sistema de partículas de recarga.
    *   Si el tanque está lleno:
        *   Detiene las partículas para indicar que no hay más recarga necesaria.
3.  **Detección de Salida (OnTriggerExit)**: Restablece el estado en el jugador para que el agua comience a drenarse de nuevo y apaga las partículas.

## 3. Pseudocodigo
```text
Clase WaterSource
    Variable refillRate (Velocidad de recarga)
    Variable refillParticle (Efecto visual)

    Metodo OnTriggerStay (otro)
        Si otro es Jugador Entonces
            Marcar PlayerController.isNearWaterSource = VERDADERO
            
            Si WaterStat.currentWater < WaterStat.maxWater Entonces
                Aumentar agua segun refillRate y tiempo
                Si particulas no estan reproduciendo Entonces Iniciar particulas
            Sino
                Detener particulas
            Fin Si
        Fin Si
    Fin Metodo

    Metodo OnTriggerExit (otro)
        Si otro es Jugador Entonces
            Marcar PlayerController.isNearWaterSource = FALSO
            Detener particulas
        Fin Si
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using UnityEngine;

public class WaterSource : MonoBehaviour
{
    [Header("Refill Settings")]
    public float refillRate = 25f;

    [Header("Optional UI / Feedback")]
    public ParticleSystem refillParticle;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerController.instance != null)
        {
            PlayerController.instance.isNearWaterSource = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerController.instance != null)
            {
                PlayerController.instance.isNearWaterSource = true;
            }
            
            if (WaterStat.instance != null)
            {
                if (WaterStat.instance.currentWater < WaterStat.instance.maxWater)
                {
                    WaterStat.instance.currentWater += refillRate * Time.deltaTime;
                    WaterStat.instance.currentWater = Mathf.Clamp(WaterStat.instance.currentWater, 0f, WaterStat.instance.maxWater);

                    if (refillParticle != null && !refillParticle.isPlaying)
                    {
                        refillParticle.Play();
                    }
                }
                else
                {
                    if (refillParticle != null && refillParticle.isPlaying)
                    {
                        refillParticle.Stop();
                    }
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerController.instance != null)
            {
                PlayerController.instance.isNearWaterSource = false;
            }

            if (refillParticle != null && refillParticle.isPlaying)
            {
                refillParticle.Stop();
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Jugador entra en Trigger] --> B[Marcar como Cerca de Agua]
    B --> C{¿Tanque Lleno?}
    C -->|No| D[Recargar Agua]
    D --> E[Activar Partículas]
    C -->|Si| F[Detener Partículas]
    
    G[Jugador sale de Trigger] --> H[Marcar como Lejos de Agua]
    H --> I[Detener Partículas]
```

## 6. Hipervinculos
- [[WaterStat]]
- [[PlayerController]]
- [[ProceduralTerrainGenerator]]
