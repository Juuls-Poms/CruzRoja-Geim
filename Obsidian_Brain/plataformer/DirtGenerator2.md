# DirtGenerator2

## 1. Planeación
**Descripción Mínima:** Sembrador de componentes en malla de Terreno Nativo de Unity `Terrain`, evaluando límites matemáticos y de altura sin necesidad de componentes de colisión (BoxCollider).
**Explicación Escrita:** Evolución algorítmica de `DirtGenerator`. En lugar de requerir que el desarrollador acople manualmente un cubo invisible al script para indicarle "dónde sembrar", demanda un `Terrain` nativo y utiliza un área restringida hardcodeada (10 a 190) pensada para un mundo de 200x200m. Implementa dos instancias posibles (PrefabA / PrefabB) para dar variedad visual. Lo crucial de este componente es su interrogación a la topología: Usa la función `SampleHeight` del terreno para preguntarle "A qué altura está la montaña en esta coordenada X/Y exacta", sumerge o eleva el prefab en consecuente, limitando que no crezca bajo el agua (`minHeight = 5f`) o muy alto en la estratósfera (`maxHeight = 800f`), y bloquea superposiciones con un dictamen de radio de esparcimiento (`minDistance`).

## 2. Algoritmo
1. **`Start`**: Autoasigna el objeto Terreno con `FindObjectOfType<Terrain>()` en el árbol general del juego si no se le especificó a mano.
2. Comprueba nulos tripartitos (Terrain, PrefabA, PrefabB).
3. **`Generate`**: 
   - Abre un ciclo While limitado (`maxAttempts` para evitar softlocks de bucles si la cuota poblacional `numberOfGenerations` pedida es excesiva o imposible para el área).
   - Fabrica una tupla vectorial (`tentativePos`) con `Random.Range` dentro del corral numérico seguro provisto por las constantes `minCoord` y `maxCoord`.
   - Bucle evaluativo `foreach`: Traza la distancia contra todo brote previo guardado en la memoria en RAM `usedPositions`. Si no cumple el protocolo de distanciamiento social (`minDistance`), claudica intento silenciado (`continue`).
   - Sondaje Topográfico `y`: Perfila el Y mundial indagando al `SampleHeight`. *(Suma el offset absoluto de la tierra en sí porque TerrainData devuelve alturas relativas Locales a sí mismo e instanciar en jerarquía vacía puede hundir prefabs si la tierra entera fue movida de la coordenada 0,0)*.
   - Purgatorio de Altura `Restricciones Y`: Obliga a descartar si es sumergible (`< minHeight`) o está en el pico montañoso (`> maxHeight`).
   - Instanciación de Exito: Se salva el registro, avienta una moneda al aire (RND > 0.5f para 50/50 de Chance) y planta Prefab A o B.
   - Envía advertencia terminal `LogWarning` si el corral se abarrotó demasiado y fracasó la cuota predispuesta del loop While.

## 3. Pseudocódigo
```pseint
Proceso DirtGenerator2
    Definir PlantillaA, PlantillaB, MundoTerrain
    Definir LimitesCuadradosX(10, 190)
    Definir LimitesAlturaY(5, 800)
    Definir EvitarAmontonamiento(Radio=0.2f)
    
    Variables HistorialPosiciones = []

    Al Inicializar:
        MundoTerrain = BuscarElTerrenoMatrizEnMotor()
        ComenzarGeneracionSuperficial()
    Fin Al Inicializar

    Subproceso ComenzarGeneracionSuperficial()
        PuestosColocados = 0
        IntentosGastados = 0
        
        Mientras PuestosColocados < NumeroMeta Y IntentosGastados < NumeroMeta*50 Hacer
            IntentosGastados++
            
            PruebaX = Suerte(10, 190)
            PruebaZ = Suerte(10, 190)
            Pos_Test = (PruebaX , PruebaZ)
            
            Si DistanciaContraLasAnterioresEsValida(Pos_Test, EvitarAmontonamiento) Falla Entonces 
                SiguienteVueltaAlBucleMientras()
            FinSi
            
            AlturaTerrenoReal_Y = PreguntarAlMotorLaAlturaGeofísica(MundoTerrain, PruebaX, PruebaZ)
            
            Si AlturaTerrenoReal_Y < 5 O AlturaTerrenoReal_Y > 800 Entonces
                SiguienteVueltaAlBucleMientras() // Descartar por estar en zonas no jugables
            FinSi
            
            HistorialPosiciones.Agregar(Pos_Test)
            PrefabElegido = MonedaAlAire(50/50 % PlantillaA, PlantillaB)
            InstanciarElemento(PrefabElegido, V3(PruebaX, AlturaTerrenoReal_Y, PruebaZ))
            PuestosColocados++
            
        Fin Mientras
    Fin Subproceso
FinProceso
```

## 4. Código
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirtGenerator2 : MonoBehaviour
{
    // ... [Headers: PrefabA, PrefabB, Terrains y Límites métricos]

    private List<Vector2> usedPositions = new List<Vector2>();

    private void Start()
    {
        if (targetTerrain == null) targetTerrain = FindObjectOfType<Terrain>();

        if (targetTerrain != null && prefabA != null && prefabB != null)
        {
            Generate();
        }
    }

    public void Generate()
    {
        int spawnAttempts = 0;
        int successfulSpawns = 0;
        int maxAttempts = numberOfGenerations * 50;

        while (successfulSpawns < numberOfGenerations && spawnAttempts < maxAttempts)
        {
            spawnAttempts++;

            float randX = Random.Range(minCoord, maxCoord);
            float randZ = Random.Range(minCoord, maxCoord);
            Vector2 tentativePos = new Vector2(randX, randZ);

            bool tooClose = false;
            foreach (Vector2 existingPos in usedPositions)
            {
                if (Vector2.Distance(tentativePos, existingPos) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose) continue;

            float worldY = targetTerrain.SampleHeight(new Vector3(randX, 0, randZ));
            worldY += targetTerrain.transform.position.y;

            if (worldY < minHeight || worldY > maxHeight) continue; 

            usedPositions.Add(tentativePos);
            Vector3 finalSpawnVector = new Vector3(randX, worldY, randZ);
            
            GameObject selectedPrefab = (Random.value > 0.5f) ? prefabA : prefabB;
            Instantiate(selectedPrefab, finalSpawnVector, Quaternion.identity, transform);
            successfulSpawns++;
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Start Generator 2] --> B[Traer Comp Terrain Matriz]
    B --> C[Lanzar Generación Loop Attempts < Max Y Spawns < Total]
    
    C --> D[Obtener Flat Coord PseudoAleatoria dentro de margenes cerrados Min/MaxCoord]
    D --> E[Check Foreach Iterativo Distance vs Usados]
    
    E --> F{¿Distancia Menor a Tolerance?}
    F -- Sí --> G[Abortar Loop Temprano]
    F -- No --> H[Lanzar función Unity nativa TargetTerrain.SampleHeight y Sumar offset Y Absoluta]
    
    H --> I{¿Altura entre el Bajo Rango y el Alto Rango Exigido?}
    I -- Falló (Muy Alta o Bajo el mar) --> G
    I -- Sí Paso Todo --> J[Añadir Vector2 Flat a Lista de Historicos Cache]
    
    J --> K[Sorteo Random.Value Mayoria 0.5f para Elección Array A o B]
    K --> L[Instantiate Cíclico en Coordenadas Truncadas Exitosas]
```

## 6. Hipervínculos
- (No tiene ligaduras a sub-sistemas directos).
