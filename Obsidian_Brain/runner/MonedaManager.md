# MonedaManager

## 1. Planeacion
Este script es el corazón de la economía del juego. Su función principal es llevar la cuenta de cuántas monedas totales tiene el jugador y asegurarse de que esa cantidad se guarde permanentemente en la memoria del dispositivo. Permite que el jugador gane dinero durante la partida y que pueda gastarlo en la tienda para comprar nuevos personajes o mejoras, manteniendo sus ahorros incluso después de cerrar el juego.

## 2. Algoritmo
1.  **Carga de datos (Inicio)**: En el momento en que el juego arranca, el script busca en la memoria del teléfono o computadora el saldo de monedas guardado anteriormente.
2.  **Añadir dinero**: Cada vez que el jugador recolecta una moneda o gana una recompensa, el script suma esa cantidad al total y guarda el nuevo saldo inmediatamente.
3.  **Gastar dinero**: Cuando el jugador quiere comprar algo, el script verifica primero si tiene suficientes monedas. Si el saldo alcanza, resta el costo y actualiza la memoria.
4.  **Acceso global**: Al ser un "Singleton", cualquier otro script del juego puede comunicarse fácilmente con él para informarle sobre ganancias o gastos de dinero.

## 3. Pseudocodigo
```pseint
Proceso MonedaManager
    Definir MonedasTotales
    Definir ClaveDeMemoria <- "DINERO_JUGADOR"

    Al Iniciar:
        MonedasTotales <- CargarDeMemoria(ClaveDeMemoria)
    Fin Al Iniciar

    Subproceso GanarDinero(Cantidad)
        MonedasTotales <- MonedasTotales + Cantidad
        GuardarEnMemoria(ClaveDeMemoria, MonedasTotales)
    Fin Subproceso

    Subproceso ComprarObjeto(Precio)
        Si MonedasTotales >= Precio Entonces
            MonedasTotales <- MonedasTotales - Precio
            GuardarEnMemoria(ClaveDeMemoria, MonedasTotales)
            Retornar Exito
        Sino
            Retornar Fallo
        FinSi
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class MonedaManager : Singleton<MonedaManager>
{
    public int MonedasTotales { get; private set; }
    private string MONEDAS_KEY = "MIS_MONEDAS";

    protected override void Awake()
    {
        base.Awake();
        MonedasTotales = PlayerPrefs.GetInt(MONEDAS_KEY);
    }

    private void Update()
    {
        // Tecla de prueba para añadir monedas en el editor
        if (Input.GetKeyDown(KeyCode.C))
        {
            AñadirMonedas(1);
        }
    }

    public void AñadirMonedas(int cantidad)
    {
        MonedasTotales += cantidad;
        PlayerPrefs.SetInt(MONEDAS_KEY, MonedasTotales);
        PlayerPrefs.Save();
    }

    public void GastarMonedas(int cantidad)
    {
        if (MonedasTotales >= cantidad)
        {
            MonedasTotales -= cantidad;
            PlayerPrefs.SetInt(MONEDAS_KEY, MonedasTotales);
            PlayerPrefs.Save();
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio del juego"] --> B["Cargar ahorros desde memoria"]
    
    C["Jugador gana monedas"] --> D["Sumar al total"]
    D --> E["Guardar saldo actualizado"]
    
    F["Jugador quiere comprar algo"] --> G{"¿Tiene suficiente dinero?"}
    G -- "Sí" --> H["Restar costo y guardar saldo"]
    G -- "No" --> I["Denegar compra"]
```

## 6. Hipervinculos
- [[Singleton]]
- [[UITiendaPersonaje]]
- [[Coin]]
