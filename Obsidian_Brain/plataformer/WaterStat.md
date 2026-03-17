# WaterStat

## 1. Planeacion
Manager del recurso "Agua" del jugador en el 3D Platformer. Controla la capacidad máxima, el consumo por habilidades, la regeneración pasiva y el drenaje constante cuando el jugador se encuentra lejos de una fuente de agua. Es el núcleo del sistema de supervivencia y energía del personaje.

## 2. Algoritmo
1.  **Singleton**: Mantiene una instancia estática para ser consultada fácilmente por otros sistemas (UI, Poderes).
2.  **Gasto (SpendWater)**: Método público que intenta restar una cantidad de agua. Si el balance es suficiente, realiza la resta y devuelve éxito; de lo contrario, falla para impedir la habilidad.
3.  **Bucle de Recurso (Update)**:
    *   **Regeneración**: Si se configura un `regenRate`, el agua se recupera automáticamente con el tiempo.
    *   **Drenaje Seco**: Si el `PlayerController` informa que el jugador **no** está cerca de una fuente de agua (`!isNearWaterSource`), el agua disminuye según el `decayRate`.
    *   **Clampeado**: Asegura que el nivel de agua siempre esté entre 0 y el valor máximo.

## 3. Pseudocodigo
```text
Clase WaterStat (Singleton)
    Variable currentWater (Agua Actual)
    Variable maxWater (Capacidad Maxima)
    Variable decayRate (Tasa de perdida)

    Metodo Publico SpendWater (cantidad)
        Si currentWater >= cantidad Entonces
            currentWater = currentWater - cantidad
            Retornar EXITOSO
        Fin Si
        Retornar FALLIDO
    Fin Metodo

    Inicio Metodo Update
        Si hay regeneracion Entonces
            Smar agua (regenRate * tiempo)
        Fin Si

        Si Player NO esta cerca de fuente de agua Entonces
            Restar agua (decayRate * tiempo)
        Fin Si

        Limitar agua entre 0 y maxWater
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterStat : MonoBehaviour
{
    public static WaterStat instance;

    private void Awake()
    {
        instance = this;
    }

    [Header("Water Stat")]
    public float currentWater = 20f;
    public float maxWater = 100f;

    [Header("Decay Settings")]
    public float decayRate = 10f;

    public bool SpendWater(float amount)
    {
        if (currentWater >= amount)
        {
            currentWater -= amount;
            currentWater = Mathf.Clamp(currentWater, 0f, maxWater);
            return true;
        }
        return false;
    }

    public float regenRate = 0f;

    private void Update()
    {
        if (regenRate > 0f)
        {
            currentWater = Mathf.Min(currentWater + regenRate * Time.deltaTime, maxWater);
        }

        if (PlayerController.instance != null && !PlayerController.instance.isNearWaterSource)
        {
            currentWater -= decayRate * Time.deltaTime;
            currentWater = Mathf.Clamp(currentWater, 0f, maxWater);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Inicio Update] --> B{¿Hay Regeneración?}
    B -->|Si| C[Sumar Agua]
    B -->|No| D{¿Cerca de Agua?}
    D -->|Si| E[No restar agua]
    D -->|No| F[Restar Agua progresivamente]
    F --> G[Clampear entre 0 y Max]
    C --> G
    
    H[Llamada SpendWater] --> I{¿Suficiente Agua?}
    I -->|Si| J[Restar y retornar True]
    I -->|No| K[Retornar False]
```

## 6. Hipervinculos
- [[PlayerController]]
- [[WaterSource]]
- [[WaterUI]]
- [[ProceduralTerrainGenerator]]
