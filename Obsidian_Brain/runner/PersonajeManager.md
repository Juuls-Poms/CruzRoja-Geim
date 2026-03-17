# PersonajeManager

## 1. Planeacion
Este script es el encargado de recordar qué personaje ha elegido el jugador en la tienda. Su única misión es guardar esa elección en la memoria del dispositivo para que, la próxima vez que el jugador abra el juego, su personaje favorito ya esté seleccionado automáticamente y listo para la acción.

## 2. Algoritmo
1.  **Memoria de selección**: El script consulta permanentemente la memoria del juego para saber cuál es el número (índice) del personaje que el jugador utilizó por última vez.
2.  **Guardado de elección**: Cuando el jugador decide cambiar de personaje en la tienda, este script recibe el aviso y actualiza la memoria con la nueva preferencia.
3.  **Acceso rápido**: Funciona como un "Singleton", lo que permite que cualquier otra parte del juego pregunte rápidamente: "¿Qué personaje debemos mostrar ahora?".

## 3. Pseudocodigo
```pseint
Proceso PersonajeManager
    Definir ClaveMemoria <- "PERSONAJE_ELEGIDO"

    Funcion ObtenerPersonajeActual()
        Retornar CargarDeMemoria(ClaveMemoria, ValorPorDefecto = 0)
    Fin Funcion

    Subproceso GuardarNuevaSeleccion(NumeroDePersonaje)
        GuardarEnMemoriaPermanente(ClaveMemoria, NumeroDePersonaje)
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class PersonajeManager : Singleton<PersonajeManager>
{
    private string ULTIMO_SELECCIONADO_KEY = "PERSONAJE_SELECCIONADO";

    public int PersonajeSeleccionadoIndex => PlayerPrefs.GetInt(ULTIMO_SELECCIONADO_KEY, 0);

    public void SeleccionarPersonaje(PersonajeCard card)
    {
        PlayerPrefs.SetInt(ULTIMO_SELECCIONADO_KEY, card.Index);
        PlayerPrefs.Save();
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio del sistema de personajes"] --> B["Cargar último personaje usado desde la memoria"]
    C["Jugador elige un nuevo personaje en la tienda"] --> D["Recibir el número del personaje"]
    D --> E["Guardar el nuevo personaje favorito en la memoria"]
    E --> F["Confirmar selección para la siguiente partida"]
```

## 6. Hipervinculos
- [[Singleton]]
- [[PersonajeCard]]
- [[UITiendaPersonaje]]
