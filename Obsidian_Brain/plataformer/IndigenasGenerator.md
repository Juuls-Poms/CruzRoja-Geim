# IndigenasGenerator

## 1. Planeacion
Script encargado de la población dinámica de NPCs (Indígenas) en el nivel. Genera prefijos de forma aleatoria sobre superficies válidas dentro de un área definida por un `BoxCollider`. Asegura una distribución natural evitando que los NPCs se solapen o aparezcan demasiado cerca unos de otros, y ajusta su altura automáticamente al terreno mediante raycasts.

## 2. Algoritmo
1.  **Definición de Límites (Start)**: Si el objeto tiene un `BoxCollider`, usa sus dimensiones y centro para definir el área de generación; de lo contrario, usa valores manuales.
2.  **Cálculo de Población (Generate)**: Determina una cantidad aleatoria de NPCs basada en el `averageCount` (con una variación de +/- 2).
3.  **Bucle de Colocación (While)**:
    *   Genera coordenadas X y Z aleatorias dentro de los límites.
    *   **Validación de Cercanía**: Compara la nueva posición con las ya utilizadas (`usedPositions`). Si la distancia es menor a `minDistance`, descarta la posición y reintenta.
    *   **Detección de Suelo**: Lanza un Raycast desde arriba hacia abajo en la posición elegida. Si impacta con una superficie:
        *   Instancia un prefab aleatorio del arreglo `indigenaPrefabs`.
        *   Configura los límites de movimiento del NPC recién creado pasándole `boundsCenter` y `boundsSize`.
4.  **Control de Intentos**: Utiliza un contador de intentos para evitar bucles infinitos en caso de que el área sea demasiado pequeña para la cantidad solicitada.

## 3. Pseudocodigo
```text
Clase IndigenasGenerator
    Variable indigenaPrefabs (Arreglo)
    Variable averageCount, minDistance
    Variable usedPositions (Lista de posiciones ocupadas)

    Inicio Metodo Generate
        cantidad = Aleatorio(averageCount - 2, averageCount + 2)
        Mientras (puestos < cantidad Y intentos < maximo)
            posXZ = GenerarCoordenadaAleatoriaEnBounds()
            
            Si posXZ esta CercaDeCualquierPunto(usedPositions) Entonces
                Continuar Siguiente Intento
            Fin Si
            
            Lanzar Raycast hacia abajo
            Si ImpactaSuelo Entonces
                Agregar posXZ a usedPositions
                npc = Instanciar(PrefabAleatorio)
                Configurar limites en componente Indigena del npc
                puestos = puestos + 1
            Fin Si
        Fin Mientras
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using System.Collections.Generic;
using UnityEngine;

public class IndigenasGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] indigenaPrefabs;

    [Header("Generation Settings")]
    public int averageCount = 5;
    public float minDistance = 3f;

    [Header("Bounds")]
    public Vector3 boundsCenter;
    public Vector3 boundsSize = new Vector3(40f, 20f, 40f);

    private List<Vector2> usedPositions = new List<Vector2>();

    private void Start()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box != null)
        {
            boundsCenter = box.center + transform.position;
            boundsSize = box.size;
        }

        Generate();
    }

    public void Generate()
    {
        if (indigenaPrefabs == null || indigenaPrefabs.Length == 0) return;

        int count = Random.Range(Mathf.Max(1, averageCount - 2), averageCount + 3);
        int attempts = 0, placed = 0, maxAttempts = count * 50;

        while (placed < count && attempts < maxAttempts)
        {
            attempts++;
            float randX = boundsCenter.x + Random.Range(-boundsSize.x / 2f, boundsSize.x / 2f);
            float randZ = boundsCenter.z + Random.Range(-boundsSize.z / 2f, boundsSize.z / 2f);
            Vector2 flatPos = new Vector2(randX, randZ);

            bool tooClose = false;
            foreach (var p in usedPositions)
            {
                if (Vector2.Distance(p, flatPos) < minDistance) { tooClose = true; break; }
            }
            if (tooClose) continue;

            Vector3 rayOrigin = new Vector3(randX, boundsCenter.y + boundsSize.y / 2f + 1f, randZ);
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, boundsSize.y + 5f))
            {
                usedPositions.Add(flatPos);
                GameObject selected = indigenaPrefabs[Random.Range(0, indigenaPrefabs.Length)];
                GameObject npc = Instantiate(selected, hit.point, Quaternion.identity, transform);
                
                Indigena indigena = npc.GetComponent<Indigena>();
                if (indigena != null)
                {
                    indigena.movementBoundsCenter = boundsCenter;
                    indigena.movementBoundsSize = boundsSize;
                }
                placed++;
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Inicio Generación] --> B[Calcular Cantidad Aleatoria]
    B --> C{¿Ya se colocaron todos?}
    C -->|No| D[Elegir Posición XZ Aleatoria]
    D --> E{¿Muy cerca de otro?}
    E -->|Si| D
    E -->|No| F[Disparar Raycast al Suelo]
    F --> G{¿Hay Suelo?}
    G -->|Si| H[Instanciar Indígena]
    H --> I[Configurar Límites del NPC]
    I --> J[Incrementar Contador]
    J --> C
    G -->|No| D
    C -->|Si| K[Fin]
```

## 6. Hipervinculos
- [[Indigena]]
- [[MapGenerator]]
- [[ProceduralTerrainGenerator]]
- [[RandomPointMovement]]
