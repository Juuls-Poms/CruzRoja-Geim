# DeletePrefs

## 1. Planeación
**Descripción Mínima:** Utilidad de limpieza contundente para desarrolladores y pases de pruebas (WipeData).
**Explicación Escrita:** Script con motivos puramente analíticos o de depuración (`Testing`). Está diseñado para purgar violentamente y rebotar todo el historial salvado del ordenador global (`PlayerPrefs.DeleteAll()`). Útil para revertir progreso del juego a día 0 durante la compilación o probatura de estands de compras/recolecciones de cristales únicos. Puede invocar la sentencia bien sea durante la recarga de Play del nivel (`Start` con el flag `deleteOnStart`) o forzado haciendo click derecho en el componente por parte del desarrollador visual usando el comando `ContextMenu` inyectado nativo a la interfaz de Unity inspeccional.

## 2. Algoritmo
1. **`Start`**: Revisa un interruptor Booleano. Si la varita dice purgar y el juego es reproducido, arranca la aniquilación de base de datos de manera autónoma.
2. **`DeleteAllPrefs`**: Etiquetador subyacente de C# `[ContextMenu("...")]`. Agarra el globalizador estático del entorno `PlayerPrefs` y le emite la orden de destrucción masiva `DeleteAll()`, y lo asegura forzándolo contra disco con un `Save()`. Manda aviso log a consola.

## 3. Pseudocódigo
```pseint
Proceso DeletePrefs
    Definir BorrarEnCargaAuto <- Verdadero/Falso

    Al Iniciar:
        Si BorrarEnCargaAuto Es Verdadero Entonces
            DestruirInformacionDelDisco()
        FinSi
    Fin Al Iniciar

    Subproceso DestruirInformacionDelDisco() // Disponible desde Click Derecho del Editor
        PreferenciasFisicasGlobales.BorrarTodo()
        PreferenciasFisicasGlobales.Salvar()
        ImprimirAvisoEnConsola("Todo fué borrado compa.")
    Fin Subproceso
FinProceso
```

## 4. Código
```csharp
using UnityEngine;

/// <summary>
/// A utility script to delete all PlayerPrefs for testing purposes.
/// Attach to an object and use the context menu or call DeleteAllPrefs().
/// </summary>
public class DeletePrefs : MonoBehaviour
{
    [Header("Testing")]
    public bool deleteOnStart = false;

    private void Start()
    {
        if (deleteOnStart)
        {
            DeleteAllPrefs();
        }
    }

    [ContextMenu("Delete All PlayerPrefs")]
    public void DeleteAllPrefs()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("<b>DeletePrefs:</b> All PlayerPrefs have been deleted.");
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Start] --> B{¿deleteOnStart flag == true?}
    B -- Sí --> C[Saltar a DeleteAllPrefs]
    B -- No --> D[No hacer nada]
    
    E[Boton ContextMenu desde Interfaz Visual] --> F[DeleteAllPrefs]
    
    C & F --> G[PlayerPrefs.DeleteAll]
    G --> H[PlayerPrefs.Save forzoso al disco M2]
    H --> I[Imprimir a Sys.log]
```

## 6. Hipervínculos
- *(Herramienta de depuración agnóstica)*
