# AudioManagerLoader

## 1. Planeacion
Este script es un "asistente de emergencia" que se asegura de que el sonido siempre funcione, incluso si empiezas el juego directamente desde un nivel avanzado en lugar de pasar por el menú principal. Su única misión es revisar si el director de sonido (AudioManager) ya está presente en la escena; si no lo está, él mismo lo invoca y lo activa para que la música y los efectos suenen correctamente.

## 2. Algoritmo
1.  **Chequeo de seguridad**: Al despertar la escena, lo primero que hace el script es preguntar si ya existe un `AudioManager` activo.
2.  **Invocación**: Si el director de sonido brilla por su ausencia, el script utiliza un "molde" (Prefab) para crear una copia nueva del `AudioManager`.
3.  **Activación forzada**: Inmediatamente después de crearlo, le ordena que se inicialice y se convierta en el jefe oficial de sonido para ese nivel y los siguientes.

## 3. Pseudocodigo
```pseint
Proceso AudioManagerLoader
    Definir MoldeDeAudio

    Al Iniciar:
        Si NoExisteElJefeDeAudio Entonces
            NuevoJefe <- CrearCopiaDelMolde(MoldeDeAudio)
            NuevoJefe.TomarElMando()
        FinSi
    Fin Al Iniciar
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class AudioManagerLoader : MonoBehaviour
{
    public AudioManager theAM;

    private void Awake()
    {
        if(AudioManager.instance == null)
        {
            Instantiate(theAM).SetupInstance();
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Carga de Nivel"] --> B{"¿Hay música sonando?"}
    B -- "Sí" --> C["No hacer nada (el jefe ya está aquí)"]
    B -- "No" --> D["Crear una copia del AudioManager"]
    D --> E["Darle el mando para que empiece a sonar"]
    E --> F["Música y efectos habilitados"]
```

## 6. Hipervinculos
- [[AudioManager]]
