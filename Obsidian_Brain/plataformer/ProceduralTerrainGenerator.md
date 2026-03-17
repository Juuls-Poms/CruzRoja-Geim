# ProceduralTerrainGenerator

## 1. Planeacion
Este es un sistema avanzado capaz de construir todo un mundo tridimensional desde cero utilizando matemáticas. A diferencia del generador de mapas básico, este script no solo crea el relieve del suelo (montañas y valles), sino que también distribuye automáticamente elementos decorativos (como plantas, piedras o plataformas flotantes) en los lugares adecuados según la altura y forma del terreno.

## 2. Algoritmo
1.  **Crear el relieve**: Calcula la altura de cada parte del mundo usando capas de ruido matemático. Esto permite que las montañas y colinas parezcan reales y naturales.
2.  **Construir la malla**: Une miles de puntos invisibles para crear el suelo físico sobre el que el jugador puede caminar y saltar.
3.  **Ubicar puntos clave**:
    *   **Jugador**: Sitúa automáticamente al personaje en un punto de inicio seguro sobre el suelo.
    *   **Meta**: Coloca el objetivo del nivel en el extremo opuesto para asegurar que el jugador deba recorrer el mapa.
4.  **Repartir vegetación y objetos**:
    *   **Objetos de suelo**: Utiliza "rayos invisibles" para detectar la inclinación del terreno y colocar árboles o flores que sigan la pendiente de forma realista.
    *   **Plataformas flotantes**: Coloca plataformas en el aire solo en ciertas alturas permitidas, agrupándolas para crear retos de salto interesantes.

## 3. Pseudocodigo
```pseint
Proceso ProceduralTerrainGenerator
    Definir MundoTridimensional

    Al Empezar:
        CalcularFormaDeMontañas()
        UnirPuntosParaCrearSuelo()
        ColocarJugadorEnInicio()
        ColocarMetaAlFinal()
        RepartirArbolesYFlores()
        CrearPlataformasAereas()
    Fin Al Empezar

    Subproceso CalcularFormaDeMontañas()
        Para Cada Coordenada X, Z:
            Altura = CalcularMatematicaPerlin(FiltrosFractales)
            CrearVerticeEn(X, Altura, Z)
        FinPara
        GenerarMallaFisica()
    Fin Subproceso

    Subproceso RepartirArbolesYFlores()
        Repetir N veces:
            Punto = ElegirPosicionAlAzar()
            Si TerrenoDetectado() Entonces
                AlinearObjetoConInclinacion()
                InstanciarDecoracion()
            FinSi
    Fin Subproceso
FinProceso
```

## 4. Codigo
*(Dada su complejidad matemática, se muestra la esencia del motor de generación. Consulte el archivo original para ver el código completo).*
```csharp
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class ProceduralTerrainGenerator : MonoBehaviour
{
    // ... Parámetros de ruido y escalas
    
    float FBM(int x, int z)
    {
        float value = 0f;
        float amplitude = 1f;
        float frequency = 1f;
        float maxValue = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (x + noiseOffsetX) * noiseScale * frequency;
            float sampleZ = (z + noiseOffsetZ) * noiseScale * frequency;
            value += Mathf.PerlinNoise(sampleX, sampleZ) * amplitude;
            maxValue += amplitude;
            amplitude *= persistence;
            frequency *= lacunarity;
        }
        return (value / maxValue) * heightScale;
    }
    //... BuildMesh() ... PlaceLevelEnd() ...
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Inicio (Crear mundo)"] --> B["Calcular alturas de montañas"]
    B --> C["Generar malla física del suelo"]
    C --> D["Posicionar al jugador y la meta"]
    D --> E["Detectar inclinación del suelo con rayos"]
    E --> F["Colocar árboles y vegetación alineada"]
    F --> G["Generar plataformas flotantes en el aire"]
    G --> H["Mundo listo para jugar"]
```

## 6. Hipervinculos
- [[MapGenerator]]
- [[ZonePrefabGenerator]]
- [[LevelManager]]
