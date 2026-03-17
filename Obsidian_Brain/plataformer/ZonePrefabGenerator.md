# ZonePrefabGenerator

## 1. Planeacion
Herramienta de generación procedural avanzada que permite poblar un área poligonal (definida por múltiples puntos) con una selección aleatoria de prefabs. Es ideal para crear bosques, zonas de escombros o áreas de recolección de forma orgánica, asegurando que los objetos sigan la topografía del terreno y respeten una distancia mínima entre ellos.

## 2. Algoritmo
1.  **Triangulación de Zona**: Divide el polígono definido por `zonePoints` en un abanico de triángulos. Calcula el área de cada triángulo para permitir una selección ponderada (las áreas más grandes tienen más probabilidad de recibir objetos).
2.  **Ciclo de Generación (Generate)**: Determinada por un rango aleatorio entre `minCount` y `maxCount`.
3.  **Posicionamiento Aleatorio**:
    *   Selecciona un triángulo del polígono.
    *   Genera un punto aleatorio dentro de ese triángulo usando coordenadas baricéntricas.
4.  **Validación de Espacio**: Verifica que el nuevo punto no esté a una distancia menor de `minDistance` respecto a los objetos ya colocados (`usedPositions`).
5.  **Ajuste al Terreno**: Lanza un Raycast desde el `raycastHeight` hacia abajo. Si impacta el suelo:
    *   Instancia un prefab aleatorio.
    *   Aplica una rotación aleatoria en el eje Y.
    *   **Alineación de Base**: Si `alignFromBottom` está activo, ajusta la posición Y del objeto basándose en los límites de su `MeshRenderer` para asegurar que la base toque exactamente el suelo.

## 3. Pseudocodigo
```text
Clase ZonePrefabGenerator
    Variables prefabsToSpawn (Arreglo)
    Variables zonePoints (Puntos del poligono)
    Variable spawnOffset

    Inicio Metodo Generate
        Calcular AreaTotal del poligono (Suma de triangulos)
        Generar cantidadAleatoria de objetos
        
        Mientras (colocados < cantidad Y deseos < maxIntentos)
            Punto = EscogerPuntoAleatorioEnPoligono() ponderado por area
            
            Si Punto esta LejosDeOcupados() Entonces
                Rayo = LanzarRaycastDesdeArriba(Punto)
                
                Si Rayo ImpactaSuelo Entonces
                    Mover Punto a Rayo.hitPos + spawnOffset
                    Si alignFromBottom Entonces AjustarYAlMesh()
                    Instanciar(PrefabAleatorio, Punto)
                    colocados++
                Fin Si
            Fin Si
        Fin Mientras
    Fin Metodo
Fin Clase
```

## 4. Codigo
```csharp
using System.Collections.Generic;
using UnityEngine;

public class ZonePrefabGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] prefabsToSpawn;

    [Header("Count Range")]
    public int minCount = 5, maxCount = 10;

    [Header("Zone Boundaries")]
    public Transform[] zonePoints;

    [Header("Settings")]
    public Vector3 spawnOffset;
    public bool alignFromBottom = true;
    public float minDistance = 2f, raycastHeight = 50f;
    public LayerMask groundLayer = -1;

    private List<Vector2> usedPositions = new List<Vector2>();

    private void Start() { Generate(); }

    public void Generate()
    {
        if (prefabsToSpawn == null || prefabsToSpawn.Length == 0 || zonePoints.Length < 3) return;

        usedPositions.Clear();
        float[] cumulativeAreas = new float[zonePoints.Length - 2];
        float totalArea = 0f;
        for (int i = 0; i < zonePoints.Length - 2; i++)
        {
            float area = GetTriangleArea(zonePoints[0].position, zonePoints[i + 1].position, zonePoints[i + 2].position);
            totalArea += area;
            cumulativeAreas[i] = totalArea;
        }

        int spawnCount = Random.Range(minCount, maxCount + 1);
        int placed = 0, attempts = 0, maxAttempts = spawnCount * 100;

        while (placed < spawnCount && attempts < maxAttempts)
        {
            attempts++;
            float randomVal = Random.Range(0f, totalArea);
            int triIndex = 0;
            for (int i = 0; i < cumulativeAreas.Length; i++) { if (randomVal <= cumulativeAreas[i]) { triIndex = i; break; } }

            Vector3 spawnPoint = GetRandomPointInTriangle(zonePoints[0].position, zonePoints[triIndex + 1].position, zonePoints[triIndex + 2].position);
            Vector2 flatPos = new Vector2(spawnPoint.x, spawnPoint.z);

            bool tooClose = false;
            foreach (var pos in usedPositions) { if (Vector2.Distance(pos, flatPos) < minDistance) { tooClose = true; break; } }
            if (tooClose) continue;

            Vector3 rayOrigin = spawnPoint + Vector3.up * raycastHeight;
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, raycastHeight * 2f, groundLayer))
            {
                usedPositions.Add(flatPos);
                GameObject prefab = prefabsToSpawn[Random.Range(0, prefabsToSpawn.Length)];
                Vector3 finalPos = hit.point + spawnOffset;
                GameObject instance = Instantiate(prefab, finalPos, Quaternion.Euler(0, Random.Range(0, 360f), 0), transform);
                
                if (alignFromBottom)
                {
                    MeshRenderer renderer = instance.GetComponentInChildren<MeshRenderer>();
                    if (renderer != null) { float yOffset = instance.transform.position.y - renderer.bounds.min.y; instance.transform.position += new Vector3(0, yOffset, 0); }
                }
                placed++;
            }
        }
    }

    private float GetTriangleArea(Vector3 a, Vector3 b, Vector3 c) { return Vector3.Cross(b - a, c - a).magnitude * 0.5f; }
    private Vector3 GetRandomPointInTriangle(Vector3 a, Vector3 b, Vector3 c) { float r1 = Random.value, r2 = Random.value; if (r1 + r2 > 1) { r1 = 1 - r1; r2 = 1 - r2; } return a + r1 * (b - a) + r2 * (c - a); }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Inicio Generación Zona] --> B[Calcular Áreas de Triángulos en Polígono]
    B --> C[Elegir Cantidad de Objetos]
    C --> D[Punto Aleatorio en Triángulo Aleatorio]
    D --> E{¿Lejos de otros y Suelo detectado?}
    E -->|Si| F[Instanciar Prefab con Rotación Random]
    F --> G{¿Alinear al Fondo?}
    G -->|Si| H[Ajustar Y segun Renderer Bounds]
    G -->|No| I[Incrementar Contador]
    H --> I
    I --> J{¿Terminó?}
    J -->|No| D
    J -->|Si| K[Fin]
```

## 6. Hipervinculos
- [[ProceduralTerrainGenerator]]
- [[MapGenerator]]
- [[DirtPersistentGenerator]]
- [[IndigenasGenerator]]
