# Coin

## 1. Planeacion
Este script controla las monedas de oro que el jugador puede recolectar a lo largo del nivel. Las monedas giran constantemente sobre sí mismas para llamar la atención del jugador. Cuando el personaje toca una moneda, esta se suma a su contador global, se reproduce un sonido de tintineo junto con un efecto visual, y el objeto desaparece de la escena. Además, estas monedas tienen la capacidad de ser atraídas magnéticamente hacia una posición específica si es necesario (por ejemplo, después de derrotar a un enemigo).

## 2. Algoritmo
1.  **Giro constante**: Mientras la moneda no ha sido recolectada, rota automáticamente sobre su propio eje para verse dinámica y atractiva.
2.  **Atracción (Movimiento especial)**: Mediante una función denominada "MoveToOffset", la moneda puede desplazarse de forma fluida hacia una posición objetivo, aumentando su velocidad de giro mientras vuela.
3.  **Detección de recolección**:
    *   El script detecta cuando el jugador entra en contacto físico con la moneda.
    *   Envía una orden al gestor del nivel (`LevelManager`) para incrementar el total de monedas del jugador.
    *   Crea un destello visual (partículas) y reproduce un sonido de moneda recolectada.
    *   Finalmente, la moneda se elimina del juego para mantener el rendimiento y limpiar el camino.

## 3. Pseudocodigo
```pseint
Proceso Coin
    Definir EstaSiendoAtraida <- Falso

    Cada Frame:
        Si No EstaSiendoAtraida Entonces
            RotarMonedaEnEjeVertical(VelocidadLenta)
        FinSi
    Fin Cada Frame

    Subproceso AlTocarJugador()
        InformarAlManager("Sumar 1 Moneda")
        MostrarBrilloVisual()
        ReproducirSonido("Tintineo")
        BorrarMonedaDelJuego()
    Fin Subproceso

    Subproceso VolarHaciaPosicion(Destino)
        EstaSiendoAtraida <- Verdadero
        MoverseSuavementeHacia(Destino)
        RotarMonedaEnEjeVertical(VelocidadRapida)
        EstaSiendoAtraida <- Falso
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject pickupEffect;
    private bool isMovingToOffset = false;
    private Collider col;
    private Rigidbody rb;

    private void Awake()
    {
        col = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!isMovingToOffset)
        {
            transform.Rotate(0f, 100f * Time.deltaTime, 0f, Space.World);
        }
    }

    public void MoveToOffset(Vector3 targetPos)
    {
        StartCoroutine(MoveRoutine(targetPos));
    }

    private IEnumerator MoveRoutine(Vector3 targetPos)
    {
        isMovingToOffset = true;
        if (col != null) col.enabled = false;
        if (rb != null) rb.isKinematic = true;

        Vector3 startPos = transform.position;
        float duration = 1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = t * t * (3f - 2f * t); // Suavizado de movimiento

            transform.position = Vector3.Lerp(startPos, targetPos, t);
            transform.Rotate(0f, 300f * Time.deltaTime, 0f, Space.World);
            yield return null;
        }

        transform.position = targetPos;
        isMovingToOffset = false;
        if (col != null) col.enabled = true;
        if (rb != null) rb.isKinematic = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            LevelManager.instance.GetCoin();
            if(pickupEffect != null)
            {
                Instantiate(pickupEffect, transform.position, Quaternion.identity);
            }
            AudioManager.instance.PlaySFXPitched(4);
            Destroy(gameObject);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Moneda en el nivel"] --> B{"¿Está siendo atraída?"}
    B -- "No" --> C["Girar lentamente sobre sí misma"]
    B -- "Sí" --> D["Moverse rápidamente hacia el objetivo"]
    
    E["Jugador toca la moneda"] --> F["Sumar moneda al contador global"]
    F --> G["Crear destello de luz y sonido"]
    G --> H["Eliminar moneda del nivel"]
```

## 6. Hipervinculos
- [[LevelManager]]
- [[AudioManager]]
- [[PlayerController]]
