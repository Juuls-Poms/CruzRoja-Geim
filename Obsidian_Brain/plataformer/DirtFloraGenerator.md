# DirtFloraGenerator

## 1. Planeacion
Este script es un "decorador de mundos". Su trabajo es poblar el escenario con plantas, flores o manchas de barro de forma automática. De esta manera, el mapa nunca se siente vacío y cada partida puede tener una distribución de objetos ligeramente diferente, haciendo que el entorno se vea más natural y orgánico sin necesidad de colocar cada objeto a mano.

## 2. Algoritmo
1.  **Reconocimiento del terreno**: Al iniciar, el script define los límites del área que debe llenar (normalmente un cuadrado invisible en el mapa).
2.  **Cálculo de población**: Decide cuántos objetos crear basándose en un número promedio, asegurando que haya variedad en la cantidad para cada zona.
3.  **Siembra inteligente**:
    *   **Búsqueda de espacio**: Escoge un punto al azar dentro del área y verifica que no esté demasiado cerca de otro objeto ya colocado (así evita que se amontonen).
    *   **Detección de altura**: Lanza un haz de luz invisible hacia el suelo para encontrar la altura exacta del terreno.
    *   **Colocación**: Si encuentra suelo firme, crea una copia de una planta o mancha de barro aleatoria justo en ese punto.
4.  **Confirmación**: Repite este proceso hasta que el área esté debidamente decorada o se agoten los intentos de búsqueda segura.

## 3. Pseudocodigo
```pseint
Proceso DirtFloraGenerator
    Definir CatalogoPrefabs[], ZonaDeSiembra, DistanciaMinima

    Al Iniciar:
        ConseguirDimensionesDeLaZona()
        IniciarDecoracion()
    Fin Al Iniciar

    Subproceso IniciarDecoracion()
        TotalACrear = Aleatorio(N - 3, N + 3)
        Creados = 0
        
        Mientras Creados < TotalACrear Hacer
            Intento = ElegirPuntoAlAzar()
            Si No HayObjetosCerca(Intento, DistanciaMinima) Entonces
                AlturaSuelo = DetectarSueloConRayo(Intento)
                Si SueloEncontrado Entonces
                    Instanciar(ElegirAlAzar(CatalogoPrefabs), Intento, AlturaSuelo)
                    RegistrarPosicionOcupada(Intento)
                    Creados = Creados + 1
                FinSi
            FinSi
        Fin Mientras
    Fin Subproceso
FinProceso
```

## 4. Código

#### #Funcion_Start
#### #Funcion_Generate
```csharp
using System.Collections.Generic;
using UnityEngine;

public class DirtFloraGenerator : MonoBehaviour
{
    public GameObject[] prefabs;
    public int averageCount = 10;
    public float minDistance = 1f;

    private Vector3 boundsCenter;
    private Vector3 boundsSize;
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
        if (prefabs == null || prefabs.Length == 0) return;

        int count = Random.Range(Mathf.Max(1, averageCount - 3), averageCount + 4);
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
                GameObject selected = prefabs[Random.Range(0, prefabs.Length)];
                if (selected != null) Instantiate(selected, hit.point, Quaternion.identity, transform);
                placed++;
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Definir límites del área de generación"] --> B["Calcular número de objetos (Random)"]
    B --> C{"¿Faltan objetos por colocar?"}
    C -- "No" --> D["Generación finalizada"]
    C -- "Sí" --> E["Generar coordenadas X y Z al azar"]
    E --> F{"¿Está lejos de otros objetos?"}
    F -- "No" --> E
    F -- "Sí" --> G["Lanzar Raycast hacia abajo"]
    G --> H{"¿Impactó contra el suelo?"}
    H -- "No" --> E
    H -- "Sí" --> I["Instanciar Prefab en el punto de impacto"]
    I --> J["Guardar posición y aumentar contador"]
    J --> C
```

## 6. Hipervínculos
- [[Dirt]]
- [[FloraAndTree]]
