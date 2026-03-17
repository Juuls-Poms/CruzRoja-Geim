# Singleton

## 1. Planeacion
Este script es una plantilla maestra que usamos para crear scripts "especiales" o únicos, como los que llevan el control de las monedas o la vida del jugador. Su función es garantizar que solo exista una copia de ese script en todo el juego (un Singleton) y que sea fácil de encontrar por cualquier otro código, evitando que haya confusión o datos duplicados.

## 2. Algoritmo
1.  **Unicidad**: Cada vez que se intenta acceder a un script basado en esta plantilla, el código primero revisa si ya existe uno. Si no lo encuentra, él mismo lo crea.
2.  **Persistencia opcional**: Ofrece la opción de ser un script "inmortal" (`DontDestroyOnLoad`), lo que significa que no desaparecerá al cambiar de nivel, manteniendo tu información a salvo durante todo el viaje.
3.  **Control de clones**: Si por algún error el juego intenta crear una segunda copia de un script que ya existe, esta plantilla detecta al intruso y lo elimina de inmediato, asegurando que siempre haya un solo jefe al mando.

## 3. Pseudocodigo
```pseint
Proceso SingletonMaster
    Definir InstanciaUnica
    Definir DebeSerInmortal

    Funcion ObtenerInstancia()
        Si NoExisteInstancia Entonces
            BuscarEnElJuego()
            Si SigueSinExistir Entonces
                CrearObjetoNuevo()
            FinSi
        FinSi
        Retornar InstanciaUnica
    Fin Funcion

    Al Iniciar:
        Si DebeSerInmortal Entonces
            Si YaHayUnJefe Entonces
                EliminarEsteClon()
            Sino
                VolverseInmortal()
            FinSi
        FinSi
    Fin Al Iniciar
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Component
{
    [SerializeField] private bool activarDontDestroy;
    
    private static T _instancia;
    public static T Instancia
    {
        get
        {
            if (_instancia == null)
            {
                _instancia = FindObjectOfType<T>();
                if (_instancia == null)
                {
                    GameObject nuevoGO = new GameObject();
                    _instancia = nuevoGO.AddComponent<T>();
                }
            }
            return _instancia;
        }
    }

    protected virtual void Awake()
    {
        if (activarDontDestroy)
        {
            if (_instancia == null)
            {
                _instancia = this as T;
            }
            else
            {
                Destroy(gameObject);
            }
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            _instancia = this as T;
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Alguien pide el script 'Jefe'"] --> B{"¿Ya existe?"}
    B -- "No" --> C["Buscarlo en el nivel o crear uno nuevo"]
    B -- "Sí" --> D["Entregar el jefe que ya tenemos"]
    C --> D
    E["El script intenta nacer (Awake)"] --> F{"¿Debe ser inmortal?"}
    F -- "Sí" --> G{"¿Ya existe otro jefe?"}
    G -- "Sí" --> H["Auto-eliminarse (eres un clon)"]
    G -- "No" --> I["Sobrevivir y protegerse"]
    F -- "No" --> J["Funcionar solo en este nivel"]
```

## 6. Hipervinculos
- [[MonedaManager]]
- [[PersonajeManager]]
- [[GameManager]]
- [[UIManager]]
- [[SoundManager]]
