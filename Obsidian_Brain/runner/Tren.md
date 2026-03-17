# Tren

## 1. Planeacion
Este script controla el movimiento de los trenes en el modo de juego "Runner". Los trenes actúan como obstáculos dinámicos que se mueven hacia el jugador, obligándolo a esquivarlos rápidamente para evitar una colisión. El script también se encarga de ahorrar recursos desactivando el tren una vez que ha quedado lo suficientemente atrás del jugador.

## 2. Algoritmo
1.  **Activación del motor**: El script comienza a funcionar solo cuando recibe el permiso de moverse, lo que permite sincronizar la llegada del tren con la del jugador.
2.  **Movimiento constante**: Mientras está activo, el tren se desplaza hacia atrás a una velocidad fija, simulando que viene de frente por los rieles.
3.  **Autodesactivación**: El script vigila la distancia con el jugador. Cuando el tren ha avanzado lo suficiente y ya se encuentra detrás del personaje, detiene su movimiento para liberar memoria y mejorar el rendimiento del juego.

## 3. Pseudocodigo
```pseint
Proceso Tren
    Definir Velocidad, HabilitadoParaMoverse <- Falso

    Cada Frame:
        Si HabilitadoParaMoverse Entonces
            MoverHaciaAtras(Velocidad)
            
            Si MiPosicionYaPasoAlJugador Entonces
                HabilitadoParaMoverse <- Falso
            FinSi
        FinSi
    Fin Cada Frame
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class Tren : MonoBehaviour
{
    [SerializeField] private float velocidad;
    public bool PuedeMoverse { get; set; }
    public PlayerController Player { get; set; }

    private void Update()
    {
        if (PuedeMoverse)
        {
            transform.Translate(Vector3.forward * -velocidad * Time.deltaTime);

            if (transform.position.z + 40 < Player.transform.position.z)
            {
                PuedeMoverse = false;
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Tren aparece en la vía"] --> B{"¿Tiene permiso para moverse?"}
    B -- "No" --> C["Esperar en su lugar"]
    B -- "Sí" --> D["Avanzar hacia el jugador (Eje Z negativo)"]
    D --> E{"¿Ya pasó de largo al jugador?"}
    E -- "No" --> D
    E -- "Sí" --> F["Detener movimiento para ahorrar recursos"]
```

## 6. Hipervinculos
- [[PlayerController]]
