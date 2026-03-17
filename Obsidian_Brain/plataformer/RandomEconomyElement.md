# RandomEconomyElement

## 1. Planeacion
Este objeto es una versión avanzada del generador de monedas. En lugar de dar una cantidad fija cada segundo, este dispositivo expulsa "bolsas de dinero" con cantidades variables cada cierto intervalo de tiempo. Es ideal para edificios o puestos comerciales especiales que proporcionan recompensas más grandes y azarosas, añadiendo emoción al progreso del jugador.

## 2. Algoritmo
1.  **Intervalo de tiempo**: El script mide el paso de los segundos y espera a que se cumpla un tiempo determinado (por ejemplo, cada 1.5 segundos).
2.  **Generación aleatoria**: Cuando se cumple el tiempo, el script "lanza los dados" para decidir cuántas monedas entregar dentro de un rango predefinido (por ejemplo, entre 1 y 7 monedas).
3.  **Entrega y reinicio**: 
    *   Suma el premio obtenido al contador global de dinero del jugador.
    *   Reinicia su reloj interno para comenzar a contar el siguiente intervalo de generación, asegurándose de no perder milésimas de segundo entre cada entrega.

## 3. Pseudocodigo
```pseint
Proceso RandomEconomyElement
    Definir TiempoDeEspera <- 1.5
    Definir Minimo <- 1
    Definir Maximo <- 7
    Definir Reloj <- 0

    Cada Frame:
        Reloj <- Reloj + TiempoTranscurrido
        
        Si Reloj >= TiempoDeEspera Entonces
            CantidadPremiada <- Azar(Minimo, Maximo)
            EntregarDinero(CantidadPremiada)
            Reloj <- Reloj - TiempoDeEspera // Reiniciar sin perder tiempo
        FinSi
    Fin Cada Frame

    Subproceso EntregarDinero(Cantidad)
        EnviarACuentaBancariaJugador(Cantidad)
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class RandomEconomyElement : MonoBehaviour
{
    [Header("Generation Settings")]
    public float timeInterval = 1.5f;
    public int minCoins = 1;
    public int maxCoins = 7;
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= timeInterval)
        {
            timer -= timeInterval;
            GenerateRandomCoins();
        }
    }

    private void GenerateRandomCoins()
    {
        if (LevelManager.instance != null)
        {
            int amount = Random.Range(minCoins, maxCoins + 1);
            LevelManager.instance.AddCoins(amount);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Reloj de generación"] --> B{"¿Se cumplió el tiempo de espera?"}
    B -- "No" --> A
    B -- "Sí" --> C["Elegir cantidad de monedas al azar"]
    C --> D["Sumar monedas al bolsillo del jugador"]
    D --> E["Reiniciar reloj para el siguiente ciclo"]
    E --> A
```

## 6. Hipervinculos
- [[LevelManager]]
- [[EconomyElement]]
