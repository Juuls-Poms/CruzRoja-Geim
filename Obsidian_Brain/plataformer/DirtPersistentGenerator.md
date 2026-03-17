# DirtPersistentGenerator

## 1. Planeación
**Descripción Mínima:** Plantador de manchas de barro (`Dirt`) determinista (Ubicaciones fijas) y persistentes apoyado en guardados de sesión central `PlayerPrefs`.
**Explicación Escrita:** Sirve para mundos controlados que requieren misiones explícitas inamovibles (Por ejemplo limpiar exactamente 3 charcos frente a la base tutorial). El programador traza manualidad vacía en Unity usando Transforms esparcidos (`spawnPoints`). Al correr la etapa, el script cicla cada nodo propuesto. Arma una llave Criptográfica serial (`"Dirt_" + generatorID + "_Point_" + i`). Exclama ante la base de datos de Unity si esa llave tiene palomita. Si el charco no fue limpiado en otra sesión pasada del usuario, crea un Prefab `Dirt` en dicha coordenada inyectándole un parásito de software C# recién horneado llamado `DirtPersistenceHelper`. Este ayudante se auto-monitorea a sí mismo: Si el componente principal Dirt se autodestruye en combate (Es decir, el Player limpió la zona extinguiendo el objeto de memoria), el parásito capta su evento póstumo de la defunción `OnDestroy()` y graba raudamente en disco la palabra victoriosa prohibiendo que vuelva a germinar nunca más. 

## 2. Algoritmo
1. **`Start` / `SpawnPersistentDirt`**: Bucle For estándar para rodear la lista de Array inyectada en Editor (Las clavijas o puntos base elegidos).
2. Construcción Criptográfica dinámica en String: Formatos llave valor con `PlayerPrefs`.
3. Sentencia Lógica: `bool isCleaned = PlayerPrefs.GetInt()`. Si dice `0` significa intacto. Resulta negativo, entonces lo planta mediante `Instantiate` tomando prestadas las Posiciones/Rodaciones exactas del vector maestro.
4. **Acoplamiento Parasitario**: Para no manchar u omitir rediseñar el genérico ancestral de `.cs / Dirt`, se le inyecta por codificación al vuelo (En RunTime) una prótesis comportamental `dirtObj.AddComponent<DirtPersistenceHelper>()`. Y se le susurra la Llave criptográfica específica al nuevo inquilino.
5. **Compuerta Mágica (`DirtPersistenceHelper / OnDestroy`)**: La sub-clase anidada descansa. Es gatillada violentamente por Unity al recibir su deceso orgánico en RAM (Sea porque limpiaron a Dirt y ordenó su tumba o por cerrar el juego). Analiza si `gameObject.scene.isLoaded` avala que la partida sigue viva (Diferenciar entre "Morí por Player" o "Morí porque apretaron ALT+F4"). Valida firmando en `PlayerPrefs` que a partir de ahora, la llave tendrá `1` inquebrantable.  

## 3. Pseudocódigo
```pseint
Proceso DirtPersistentGenerator
    Definir BasureroBase
    Definir ClavijasVectoresDelUsuario[N]
    Definir IDUnicoDeEsteCuadro = "TutorialAreaBarro"

    Al Despertar Nivel:
        Para I=0 Hasta NumeroDeClavijas Hacer
             EtiquetaCifra = "Dirt_" + IDUnicoDeEsteCuadro + "_Punto_" + I
             
             Si DiscoGlobalTiene(EtiquetaCifra) Igual A Cero (No se ha limpido aún) Entonces
                  MallaNueva = CrearClonFisicamenteEn(BasureroBase, ClavijasVectoresDelUsuario[I])
                  
                  // Inyectar Vigilante
                  Vigilante = MallaNueva.AñadirNuevoSoftwareAlVuelo(ProtocoloDeLaDefuncionAuxiliar.cs)
                  Vigilante.AtarA(EtiquetaCifra)
             FinSi
        Fin Para
    Fin Al Despertar Nivel
FinProceso

Subproceso Parásito Inyectado (DirtPersistenceHelper)
    Definir MiSelloRegistrado
    
    // Unity Grita esto Cúando Alguien te mata por software // (Dirt.CleanRoutine() - L.123 Destroy)
    Evento AlMorirEminentemente():
        Si EscenaAunSigueRespirando Entonces
             DiscoGlobalSobrescribir(MiSelloRegistrado, 1) // Marcar 100% Limpio
             DiscoGlobalForzarSalvar()
        FinSi
    Fin Evento
Fin Subproceso
```

## 4. Código
```csharp
using UnityEngine;
using System.Collections.Generic;

public class DirtPersistentGenerator : MonoBehaviour
{
    public string generatorID;

    public GameObject dirtPrefab;
    public Transform[] spawnPoints;

    private void Start()
    {
        if (string.IsNullOrEmpty(generatorID)) return;
        SpawnPersistentDirt();
    }

    private void SpawnPersistentDirt()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] == null) continue;

            string key = "Dirt_" + generatorID + "_Point_" + i;
            bool isCleaned = PlayerPrefs.GetInt(key, 0) == 1;

            if (!isCleaned)
            {
                GameObject dirtObj = Instantiate(dirtPrefab, spawnPoints[i].position, spawnPoints[i].rotation, transform);
                
                DirtPersistenceHelper helper = dirtObj.AddComponent<DirtPersistenceHelper>();
                helper.persistenceKey = key;
            }
        }
    }
}

public class DirtPersistenceHelper : MonoBehaviour
{
    public string persistenceKey;

    private void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;

        if (!string.IsNullOrEmpty(persistenceKey))
        {
            PlayerPrefs.SetInt(persistenceKey, 1);
            PlayerPrefs.Save();
        }
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Start Generator Semilla] --> B{¿Tiene ID Único String Asignado?}
    B -- Sí, Validado --> C[Loop I Hasta Limite de SpawnPoints Estaticos Trazados]
    
    C --> D[Ensamblar String Criptografico Prefs Key Iterativa]
    D --> E{¿PlayerPrefs Valida = 1?}
    E -- Sí Ya Se Pasó Esto Antes --> F[Omitir Generacion y Dejar en la Basura]
    
    E -- No Es Virgen --> G[Instanciar Dirt Físico Ordinario En Mundo 3D]
    G --> H[Mutar el Dirt agregando Ad Component Auxiliar Helper Class]
    H --> I[Escribirle en su memoria su String Key Propia]
    
    J[Vida Del Juego Corre Pasan Segundos...] -. Dirt Original Llama Destroy() .-> K[Helper Alza la Mano Triggering OnDestroy Callback]
    K --> L{¿Unity Game Scene Está Cargada a Plenitud/No es cierre programático?}
    L -- Fallo Apagado PC --> M[Evitar Sobre Inyectar basura de memoria corrupta]
    L -- Todo Funciona Limpieza Veridica --> N[Sobreescribir PlayerPrefs String a Boolean 1 y Save]
```

## 6. Hipervínculos
- [[Dirt]]
