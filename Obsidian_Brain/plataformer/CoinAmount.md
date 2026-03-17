# CoinAmount

## 1. Planeacion
Esta es una versión especial de la moneda común que permite entregar diferentes cantidades de dinero (por ejemplo, una moneda que otorgue 5 o 10 puntos en lugar de solo 1). Funciona de manera idéntica a la moneda normal, girando en el nivel para llamar la atención y desapareciendo al ser recolectada, pero suma un valor predefinido al contador del jugador.

## 2. Algoritmo
1.  **Giro constante**: Al igual que otros objetos valiosos, la moneda rota continuamente sobre su eje vertical para ser fácilmente visible.
2.  **Detección del jugador**: El script espera a que el personaje del jugador entre en contacto con la moneda.
3.  **Entrega de recompensa**: 
    *   Al producirse el contacto, el script le indica al sistema central (`LevelManager`) exactamente cuántas monedas debe sumar (utilizando el valor configurado para esa moneda específica).
4.  **Finalización y efectos**: 
    *   Activa un destello visual de brillo.
    *   Reproduce un sonido de moneda recolectada.
    *   Se elimina del juego para dejar el espacio libre.

## 3. Pseudocodigo
```pseint
Proceso CoinAmount
    Definir ValorDeEstaMoneda <- 5
    Definir VelocidadDeGiro <- 100

    Cada Frame:
        GirarEjeVertical(VelocidadDeGiro * Tiempo)
    Fin Cada Frame

    Subproceso AlTocarJugador()
        ManagerDeNivel.SumarPuntos(ValorDeEstaMoneda)
        MostrarEfectoBrillo()
        ReproducirSonidoMoneda()
        EliminarObjeto()
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class CoinAmount : MonoBehaviour
{
    public int coinValue = 1;
    public GameObject pickupEffect;
    public float rotationSpeed = 100f;

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (LevelManager.instance != null)
            {
                LevelManager.instance.AddCoins(coinValue);
            }

            if (pickupEffect != null)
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
    A["Moneda especial en el mapa"] --> B["Girar continuamente"]
    C["Jugador toca la moneda"] --> D["Sumar valor configurado (ej: 10 monedas)"]
    D --> E["Crear efecto visual y de sonido"]
    E --> F["Eliminar objeto del nivel"]
```

## 6. Hipervinculos
- [[LevelManager]]
- [[AudioManager]]
- [[Coin]]
