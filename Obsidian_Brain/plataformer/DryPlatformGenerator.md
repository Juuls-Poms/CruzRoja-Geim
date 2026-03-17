# DryPlatformGenerator

## 1. Planeación
**Descripción Mínima:** Constructor procedural inteligente de islas montañosas secas `DryPlatform` posadas delicadamente y enclavadas sobre relieves variables topográficos usando sondeos rectilineales de colisiones desde el cielo.
**Explicación Escrita:** Script primo hermano directo a `DirtFloraGenerator`. Funciona estrictamente bajo la idéntica ideología de atrapar la caja envolvente invisible a su anatomía en Scene Editor `BoxCollider.bounds`. Computa una cantidad deseada en N números. Crea posiciones bidimiensionales (coordenadas planas). Las excluye si son demasiada próximas para no fusionar lógicas visuales de islas sobrepuestas (el checking de `minDistance`). Tira un misil de control o radar de rebote `RayCast.down`. Al obtener respuesta de la topología nativa en elevación cruda verdadera abajo suyo `hit.point`, inserta el bloque jugable estribado permanentemente añadiéndole el toque de girarlo radical y aleatoriamente sobre su centro (`Quaternion.Euler Random Y`) para no tener montañas o plataformas repetitivas de forma monótona, sino que adquieran naturalidad visual. Traspasa la herencia de escalas limpiamente sin importar si el objeto papá genérico fue distorsionado.

## 2. Algoritmo
1. **`Start`**: Toma riendas y extrae proporciones. Transmuta propiedades físicas pasivas de la caja de Unity al vector paramétrico numérico crudo en RAM de la clase (`boundsCenter` y `boundsSize`).
2. **`Generate`**: 
   - Detiene colapso si no tiene semillas Array Prefab base.
   - Detona Bucle Limitado a 50 giros baldíos por cada planta exigida de la meta trazada por the user.
   - Empuja el azar un número entre -Size/2 y +Size/2 compensándole al Centro geodésico para no salirse de la caja en ambos ejes (X & Z) y pre-guarda la tupla "PosiciónCandidataPlana".
   - Ejecuta Foreach para filtrar. Extrae regla Pitagórica Vector2. Si violan intimidad (`< Minimum Tolerance`), `continue;` ignorando toda labor restante del bucle reiniciándolo y sumando penalizaciones en `Attempt`.
   - Lanza el proyectil de luz láser vertical (Gravedad) desde arriba (`Techo Del Generador Caja Y + 1f`).
   - Colisión Fuerte Contra Terreno (`hit`): Almacena la baldosa candidata plana al array sagrado de usos, y saca por tómbola (`Random.Range` base largo Array) la meseta específica del catálogo.
   - Pre-fabrica un Quaternión `Quaternion randomRot` torciendo la Y al azar desde 0 a 360 grados exactos para rotar la montaña y que pierda singularidad.
   - Lo plasma duro y en frío en su hijo `Instantiate`. Transfiere el viejo LocalScale para erradicar patógenos dimensionales del motor e iterar a meta `placed++` al saco del loop.

## 3. Pseudocódigo
```pseint
Proceso DryPlatformGenerator
    Definir PlantillasDeNivelesSecas[]
    Definir LimitesPoblacionales = 5
    Definir RestriccionSocietal(10 Metros)

    Al Despertar Nivel Cero:
        DefinirPerimetrosConMallaSubjetivaOcultaLocal()
        AcelerarConstruccionDeMundo()
    Fin Al Despertar Nivel Cero

    Subproceso AcelerarConstruccionDeMundo()
        CiclosIntentosErrantes = 0
        CiclosExitososPlantados = 0
        
        Mientras CiclosExitososPlantados < 5 Islas Y CiclosIntentosErrantes < 250 Hacer
            CiclosIntentosErrantes++
            
            SuertePlana_X = PromedioLargoAleatorioX()
            SuertePlana_Z = PromedioLargoAleatorioZ()
            TestVectorialPlano = Tupla(X, Z)
            
            // Checking De Aislamiento Islas
            MuchaProximidadFallida = Falso
            Para Cada Cimiento En El ArrayDeIsletasColocadas Hacer
                Si DistanciaGlobal(TestVectorialPlano, Cimiento) Es MenorA(10 Metros) Entonces
                     MuchaProximidadFallida = Verdadero
                     RomperYSalirAlProximoBucleIgnorandoEste()
                FinSi
            Fin Para
            
            // Francotirador Orbital
            VectorCenit = Tupla(TestVectorialPlano.X, ElevadorGiganteArriba, TestVectorialPlano.Z)
            
            Si DisparoFisicoInvisibleAtinoTierraBase(VectorCenit, DistanciaAlSueloGigante) Consecuencias(Pegue) Entonces
                RegistrarOcupacionGeofisica(TestVectorialPlano)
                IsletaPref = SortearDelGachapon(PlantillasDeNivelesSecas)
                
                GiroBrutalCambianteAleatorio = CrearCuboDeRotacionesY(AnguloRND 0 - 360) 
                
                NacerMallaEnTierraGeograficaGobernadaRotandoSuCuerpo(GiroBrutalCambianteAleatorio)
                RefijarEscalasHeredablesIntactas1_1_1()
                CiclosExitososPlantados++
            FinSi
        Fin Mientras
    Fin Subproceso
FinProceso
```

## 4. Código
```csharp
using System.Collections.Generic;
using UnityEngine;

public class DryPlatformGenerator : MonoBehaviour
{
    public GameObject[] dryPlatformPrefabs;
    public int numberOfGenerations = 5;
    public float minDistance = 5f;

    public Vector3 boundsCenter;
    public Vector3 boundsSize = new Vector3(50f, 10f, 50f);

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
        if (dryPlatformPrefabs == null || dryPlatformPrefabs.Length == 0) return;

        int attempts = 0;
        int placed = 0;
        int maxAttempts = numberOfGenerations * 50;

        while (placed < numberOfGenerations && attempts < maxAttempts)
        {
            attempts++;

            float randX = boundsCenter.x + Random.Range(-boundsSize.x / 2f, boundsSize.x / 2f);
            float randZ = boundsCenter.z + Random.Range(-boundsSize.z / 2f, boundsSize.z / 2f);
            Vector2 flatPos = new Vector2(randX, randZ);

            bool tooClose = false;
            foreach (var p in usedPositions)
            {
                if (Vector2.Distance(p, flatPos) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose) continue;

            Vector3 rayOrigin = new Vector3(randX, boundsCenter.y + boundsSize.y / 2f + 1f, randZ);
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, boundsSize.y + 5f))
            {
                usedPositions.Add(flatPos);
                GameObject selectedPrefab = dryPlatformPrefabs[Random.Range(0, dryPlatformPrefabs.Length)];
                
                Quaternion randomRot = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                
                GameObject newPlatform = Instantiate(selectedPrefab, hit.point, randomRot, transform);
                
                newPlatform.transform.localScale = selectedPrefab.transform.localScale;
                
                placed++;
            }
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[BoxCollider Component Transfer Metrics to Script] --> B[Activar Metodo Central de Fuerza Bruta Generation While loop]
    B --> C[Forjar Coordenada Plana Flat Vector2 de Base a RND Local]
    
    C --> D[Evaluar Limites Distanciamiento Foreach V2 Vs Cache]
    D --> E{¿Excedido Tolerancia Cerca?}
    E -- Verdadero Proximo --> F[Continue Loop While sin Afectar nada y botando basuras]
    
    E -- Falso Espacio Libre Despoblado --> G[Cargar Arma Vector RayCast_Down Y Cima Techo a Abajo]
    G --> H{¿Impactó en Objeto Solido Geométrico en Eje Vertical Descendiendo?}
    H -- Fallo En Limbo Vacio Del Mapa --> F
    
    H -- Exitoso Concremento Sólido Pisar Terreno --> I[Agarrar tu Vector Plancha en Memoria]
    I --> J[Torniquete a la Y Rotation. Euler Y = 0 to 360 Azaroso]
    J --> K[Soltar y Acoplar Objeto Instantiate hit.Point Vector Rotado Randomly]
    K --> L[Corregir Error Engine Unity Deform Scale. Scale=Original]
    L --> M[Acomular Counter Placed++]
```

## 6. Hipervínculos
- (Extención modular similar a `DirtFloraGenerator` de acoplamiento estricto topológico no dependiente).
