# LSBridge

## 1. Planeacion
Controla la visibilidad de los puentes o caminos conectores entre áreas en el mapa de Selección de Nivel. El puente solo aparecerá (se activará) si el jugador ha desbloqueado el área correspondiente, lo cual ocurre generalmente tras derrotar al jefe del área anterior.

## 2. Algoritmo
1.  **Detección de Desbloqueo (Start)**: Al cargar el mapa de selección:
    *   Busca en `PlayerPrefs` la clave compuesta por el `areaName` seguido del sufijo `"_unlocked"`.
    *   Si la clave existe y su valor es `1`, el área está desbloqueada.
2.  **Visibilidad**: Si el área **no** está desbloqueada, el `GameObject` del puente se desactiva por completo, bloqueando visual y físicamente el acceso a la siguiente sección del mapa.

## 3. Pseudocodigo
```text
Clase LSBridge
    Variable areaName (Nombre de la zona)

    Inicio Metodo Start
        Variable desbloqueado = FALSO
        
        Si existe PlayerPrefs ("areaName_unlocked") Entonces
            Si el valor es 1 Entonces
                desbloqueado = VERDADERO
            Fin Si
        Fin Si

        Si desbloqueado es FALSO Entonces
            Desactivar este GameObject
        Fin Si
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LSBridge : MonoBehaviour
{
    public string areaName;

    void Start()
    {
        bool isUnlocked = false;
        
        if(PlayerPrefs.HasKey(areaName + "_unlocked"))
        {
            if(PlayerPrefs.GetInt(areaName + "_unlocked") == 1)
            {
                isUnlocked = true;
            }
        }

        if(!isUnlocked)
        {
            gameObject.SetActive(false);
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Cargar Escena Selección de Nivel] --> B[LSBridge: Leer PlayerPrefs]
    B --> C{¿Area Unlocked == 1?}
    C -->|Si| D[Mantener Puente Visible]
    C -->|No| E[Desactivar Objeto del Puente]
```

## 6. Hipervinculos
- [[BossBattleController]]
- [[LevelSelectController]]
- [[LSLevelEntry]]
