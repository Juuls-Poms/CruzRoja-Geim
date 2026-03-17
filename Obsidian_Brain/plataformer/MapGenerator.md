# MapGenerator

## 1. Planeacion
Este script se utiliza para crear la forma básica del terreno de una isla. Su función principal es deformar la tierra para que el relieve sea irregular (con colinas y valles) y asegurar que los bordes de la isla caigan suavemente hacia el agua, evitando cortes rectos que se vean artificiales.

## 2. Algoritmo
1.  **Generar relieve**: Utiliza fórmulas matemáticas de "ruido" aleatorio para crear elevaciones naturales en toda la superficie del mapa.
2.  **Efecto de isla**:
    *   El script calcula la distancia de cada punto del mapa con respecto al centro de la isla.
    *   Aplica un filtro especial que aplana el terreno progresivamente a medida que se acerca a las orillas.
3.  **Resultado final**: El terreno resultante tiene una zona central habitable e irregular, mientras que los bordes se hunden suavemente en el mar, creando una isla con un aspecto orgánico y realista.

## 3. Pseudocodigo
```pseint
Proceso MapGenerator
    Definir Terreno

    Al Iniciar:
        DeformarTierra()
    Fin Al Iniciar

    Subproceso DeformarTierra()
        Dimension = Terreno.Resolucion
        Definir MapaAlturas[Dimension, Dimension]
        
        Para y Desde 0 Hasta Dimension:
             Para x Desde 0 Hasta Dimension:
                  AlturaBase = CalcularRuidoAleatorio(x, y)
                  
                  DistanciaAlCentro = CalcularLejania(x, y)
                  
                  Si DistanciaAlCentro EstaCercaDelBorde Entonces
                      AlturaBase = SuavizarHaciaAbajo(AlturaBase)
                  FinSi

                  MapaAlturas[x, y] = AlturaBase
             FinPara
        FinPara
        
        AplicarMapaAlTerrenoFisico(MapaAlturas)
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public Terrain targetTerrain;
    public float scale = 20f;
    public float heightMultiplier = 0.2f;
    public float edgePadding = 20f; 

    void Start()
    {
        if (targetTerrain == null) targetTerrain = GetComponent<Terrain>();
        if (targetTerrain != null) GenerateTerrain();
    }

    public void GenerateTerrain()
    {
        TerrainData tData = targetTerrain.terrainData;
        int resolution = tData.heightmapResolution;
        float[,] heights = new float[resolution, resolution];

        float offsetX = Random.Range(0f, 9999f);
        float offsetY = Random.Range(0f, 9999f);

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float xCoord = (float)x / resolution;
                float yCoord = (float)y / resolution;

                float perlinValue = Mathf.PerlinNoise(xCoord * scale + offsetX, yCoord * scale + offsetY);

                float distX = Mathf.Abs(xCoord - 0.5f) * 2f;
                float distY = Mathf.Abs(yCoord - 0.5f) * 2f;
                float dist = Mathf.Max(distX, distY); 

                float falloffMultiplier = 1f;
                float innerSafeRadius = 1f - (edgePadding / 100f); 
                
                if (dist > innerSafeRadius)
                {
                    float dropoffT = (dist - innerSafeRadius) / (1f - innerSafeRadius);
                    falloffMultiplier = Mathf.Lerp(1f, 0f, dropoffT);
                    falloffMultiplier = falloffMultiplier * falloffMultiplier * (3f - 2f * falloffMultiplier);
                }

                heights[y, x] = perlinValue * heightMultiplier * falloffMultiplier;
            }
        }
        tData.SetHeights(0, 0, heights);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio (Generar Terreno)"] --> B["Crear mapa de alturas vacío"]
    B --> C["Calcular elevación irregular para cada punto"]
    C --> D["Medir distancia del punto al centro de la isla"]
    D --> E{"¿Está cerca del borde?"}
    E -- "No" --> F["Mantener altura normal"]
    E -- "Sí" --> G["Aplanar altura gradualmente"]
    F & G --> H["Guardar dato en el mapa"]
    H --> I["¿Faltan puntos?"]
    I -- "Sí" --> C
    I -- "No" --> J["Aplicar mapa final al terreno de Unity"]
```

## 6. Hipervinculos
- [[ProceduralTerrainGenerator]]
- [[LevelManager]]
