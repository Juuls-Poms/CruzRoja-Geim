# DirtGenerator

## 1. Planeación
**Descripción Mínima:** Primer prototipo sencillo generador de barro lineal plano, anterior al Flora generator.
**Explicación Escrita:** Sembrador de geometría extremadamente rudimentario. Sin raycasting ni chequeos complejos. Un GameObject invisible porta este script que escanea su propio contorno físico (`Collider` local), se adueña de las métricas (`Bounds`) y despliega indiscriminadamente una copia exacta de un prefab singular `dirtPrefab` seleccionando coordenadas pseudoaleatorias dentro de su espectro rectangular en un rango plano inmutable e impuesto forzosamente por encima de todas las cosas en techo Y (`bounds.max.y`).

## 2. Algoritmo
1. **`Start`**: Chequeo de nulos para no petar consola. Pide y extrae colisionador adjunto que moldea su frontera (`Bounds bounds = col.bounds`).
2. Tira los dados por un número de iteraciones usando `Random.Range` para spawnear desde 1 individuo a la saturación total paramétrica (`maxDirt` incrustado).
3. Entabla Bucle `for` basista. Extrae X cruda y Z cruda limitadas estrictamente entre los márgenes .min y .max que ofrece la topología nativa de su Caja Atributiva de la escena.
4. Dicta la variable dimensional abstracta universal para que todo descanse sobre la cota más alta local Y: `bounds.max.y`.
5. Materializa clones en `Instantiate` perdiéndolos como hijos suyos. Reinicia su `localScale` a la unidad para que fallos de herencia transformacional de padre con escalas rotas no afecte negativamente los "barros generados" achicharrándolos o engordándolos deformemente.

## 3. Pseudocódigo
```pseint
Proceso DirtGenerator
    Definir BasureroPrefabUnico
    Definir LimitePoblarCosasMax

    Al Formarse Universo Mundo Cero:
        ZonaExcluyenteTolerada = ComponentesGemetriaDuraArea(MiPropioFisico).FronterasReales
        CantidadAleatoriaDecididaX = DadoRandom(1, LimitePoblarCosasMax)
        
        Para Ciclo_1 Hasta CantidadAleatoriaDecididaX Hacer
             CoordenadaCaoticaPlana_X = SuerteDentroMargenes(Caja.SurX, Caja.NorteX)
             CoodenadaCaoticaPlana_Z = SuerteDentroMargenes(Caja.OccZ, Caja.OriE)
             CoordenadaDuraDictatorialElevadaY = Caja.TopeCieloY
             
             TierraSpawneadaLocalMio = ClonaObjeto(BasureroPrefabUnico, V3(CorX, CorY, CorZ))
             TierraSpawneadaLocalMio.RedimensionForzosa1_1_1()
             SiguienteCicloDeCosas
        Fin Para
    Fin Al Formarse Universo Mundo Cero
FinProceso
```

## 4. Código
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirtGenerator : MonoBehaviour
{
    [Header("Generation Settings")]
    public GameObject dirtPrefab;
    public int maxDirt = 10;
    
    void Start()
    {
        if (dirtPrefab == null) return;

        Collider col = GetComponent<Collider>();
        if (col == null) return;

        Bounds bounds = col.bounds;
        
        int numToSpawn = Random.Range(1, maxDirt + 1);

        for (int i = 0; i < numToSpawn; i++)
        {
            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomZ = Random.Range(bounds.min.z, bounds.max.z);

            Vector3 spawnPos = new Vector3(randomX, bounds.max.y, randomZ);

            GameObject obj = Instantiate(dirtPrefab, spawnPos, Quaternion.identity, transform);
            obj.transform.localScale = Vector3.one;
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Arrancar CPU Start] --> B{¿Null Check dirtPrefab y myLocalCollider == Fallo?}
    B -- Sí/Hay Error --> C[Imprimir Retorno Advertencia Silenciosa]
    B -- No / Todo Bien --> D[Bounds Limit = Collider Bounds Nativo de Caja o Recuadro]
    
    D --> E[Sorteo Loop Int NumToSpawn de 1 al MaximoDirt]
    E --> F[Inicia Loop For Creciente i=0..NumToSpawn]
    
    F --> G[RND_Float Sobre Eje Min/Max X Local]
    G --> H[RND_Float Sobre Eje Min/Max Z Local]
    H --> I[Vector Creado sobre RNDX, RNDZ y Y impuesto rígidamente al MAX.Y del techo]
    
    I --> J[Ejecutar Función Instanciar Objeto usando Prefab Único]
    J --> K[Re-Encuadre Escalar: Set LocalScale a Vector3.One Forzado Desvinculando Relieves]
```

## 6. Hipervínculos
- *(Precursor legado de generadores procedimentales posteriores como `DirtFloraGenerator` o `ZonePrefabGenerator`)*
