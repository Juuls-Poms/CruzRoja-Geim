# EconomyElement

## 1. Planeacion
Este objeto funciona como una fuente de ingresos pasiva o "mina". Una vez colocado en el mundo, genera monedas automáticamente por cada segundo que pase en el juego, sin necesidad de que el jugador realice ninguna acción. Es un componente clave para sistemas de juego donde el jugador puede mejorar su territorio para ganar dinero de forma constante a lo largo del tiempo.

## 2. Algoritmo
1.  **Reloj interno**: El script mide constantemente el paso del tiempo de forma muy precisa.
2.  **Generación automática**: 
    *   Cada vez que se completa un segundo exacto de tiempo real, el script activa el proceso de generación de dinero.
    *   Suma una cantidad fija de monedas (por ejemplo, 1 o 10 monedas) al bolsillo global del jugador.
3.  **Sincronización**: Al terminar cada segundo, el script reinicia su reloj interno pero mantiene cualquier "milésima" sobrante para asegurar que la generación de dinero sea perfectamente justa y constante, incluso si hay pequeñas pausas en la computadora.

## 3. Pseudocodigo
```pseint
Proceso EconomyElement
    Definir MonedasPorSegundo <- 1
    Definir Temporizador <- 0

    Cada Frame:
        Temporizador <- Temporizador + TiempoTranscurrido
        
        Si Temporizador >= 1.0 Segundo Entonces
            GenerarMonedas(MonedasPorSegundo)
            Temporizador <- Temporizador - 1.0 Segundo // Reiniciar reloj
        FinSi
    Fin Cada Frame

    Subproceso GenerarMonedas(Cantidad)
        Si ExisteSistemaCentral Entonces
            EnviarDineroAlBolsilloDelJugador(Cantidad)
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class EconomyElement : MonoBehaviour
{
    public int coinsPerSecond = 1;
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            timer -= 1f;
            GenerateCoins();
        }
    }

    private void GenerateCoins()
    {
        if (LevelManager.instance != null)
        {
            LevelManager.instance.AddCoins(coinsPerSecond);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Reloj midiendo el tiempo"] --> B{"¿Pasó un segundo?"}
    B -- "No" --> A
    B -- "Sí" --> C["Generar monedas automáticas"]
    C --> D["Reiniciar reloj (sin perder milésimas)"]
    D --> E["Avisar al contador central de dinero"]
    E --> A
```

## 6. Hipervinculos
- [[LevelManager]]
- [[RandomEconomyElement]]
