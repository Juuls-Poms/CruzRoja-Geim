# DirtGenerator3

## 1. Planeacion
Este script es un generador especializado para superficies planas y elevadas, como techos o plataformas flotantes. Su misión es colocar objetos decorativos (plantas, manchas de barro) de forma equilibrada, asegurándose de que estén a la altura correcta del "techo" y que mantengan una distancia prudente entre ellos para que la estética del juego se vea profesional y limpia.

## 2. Algoritmo
1.  **Enfoque de superficie**: Al iniciar, el script escanea los límites de la plataforma sobre la que está colocado (normalmente el "techo").
2.  **Cálculo de densidad**: Decide cuántos objetos crear basándose en un rango aleatorio (ej. entre 1 y 5).
3.  **Búsqueda de ubicación**:
    *   **Intento de posición**: Elige un punto aleatorio en la superficie superior.
    *   **Validación de distancia**: Compara el punto elegido con los objetos ya colocados. Si el espacio es muy reducido, busca un nuevo lugar.
4.  **Colocación final**: Una vez encontrado un sitio libre, crea el objeto, ajusta su escala para que sea consistente y lo posiciona exactamente en la parte superior de la plataforma.
5.  **Control de fallos**: Si tras muchos intentos no encuentra un lugar libre, salta al siguiente objeto para no ralentizar el juego.

## 3. Pseudocodigo
```pseint
Proceso DirtGenerator3
    Definir ModelosDisponibles[], AreaTecho, DistanciaSegura

    Al Iniciar:
        DibujarLimitesDelTecho()
        Objetivos = Aleatorio(Min, Max)
        
        Mientras Creados < Objetivos Hacer
            Modelo = ElegirModeloAlAzar()
            Intentos = 0
            Exito = Falso
            
            Mientras No Exito Y Intentos < 50 Hacer
                Posicion = PuntoAlAzarEnTecho()
                Si No HayColisionConOtros(Posicion) Entonces
                    PonerObjetoEnTecho(Modelo, Posicion)
                    Exito = Verdadero
                    Creados = Creados + 1
                FinSi
                Intentos = Intentos + 1
            Fin Mientras
            
            Si Intentos = 50 Entonces Creados = Creados + 1 // Evitar bucle infinito
        Fin Mientras
    Fin Al Iniciar
FinProceso
```

## 4. Codigo

#### #Funcion_Start
#### #Logica_Distribucion_Aleatoria
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirtGenerator3 : MonoBehaviour
{
    public GameObject[] prefabsToSpawn;
    public float minDistance = 0.5f;
    public int minElements = 1;
    public int maxElements = 5;

    private void Start()
    {
        if (prefabsToSpawn == null || prefabsToSpawn.Length == 0) return;
        Collider col = GetComponent<Collider>();
        if (col == null) return;

        Bounds bounds = col.bounds;
        List<Vector2> usedPositions = new List<Vector2>();
        int countToSpawn = Random.Range(minElements, maxElements + 1);
        int spawnedCount = 0;

        while (spawnedCount < countToSpawn)
        {
            GameObject prefab = prefabsToSpawn[Random.Range(0, prefabsToSpawn.Length)];
            bool spawned = false;
            int attempts = 0;

            while (!spawned && attempts < 50)
            {
                attempts++;
                float randomX = Random.Range(bounds.min.x, bounds.max.x);
                float randomZ = Random.Range(bounds.min.z, bounds.max.z);
                Vector2 tentativePos = new Vector2(randomX, randomZ);

                bool tooClose = false;
                foreach (Vector2 p in usedPositions)
                {
                    if (Vector2.Distance(p, tentativePos) < minDistance) { tooClose = true; break; }
                }

                if (!tooClose)
                {
                    usedPositions.Add(tentativePos);
                    Vector3 spawnPos = new Vector3(randomX, bounds.max.y, randomZ);
                    GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity, transform);
                    obj.transform.localScale = Vector3.one;
                    spawned = true;
                    spawnedCount++;
                }
            }
            if (attempts >= 50 && !spawned) spawnedCount++;
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Detectar superficie superior (Techo)"] --> B["Calcular cuántos items crear"]
    B --> C{"¿Quedan items por colocar?"}
    C -- "No" --> D["Generación exitosa"]
    C -- "Sí" --> E["Generar coordenadas X y Z"]
    E --> F{"¿Está libre de otros objetos?"}
    F -- "No (Intentos < 50)" --> E
    F -- "No (Intentos = 50)" --> G["Saltar item actual"]
    F -- "Sí" --> H["Instanciar item en la superficie"]
    H --> I["Actualizar lista de posiciones"]
    I --> C
    G --> C
```

## 6. Hipervinculos
- [[Dirt]]
- [[FloraAndTree]]
- [[MapGenerator]]
