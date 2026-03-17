# CommunityStandSystem

## 1. Planeación
**Descripción Mínima:** Plataforma de micropagos in-game estilo "Please Donate" para comprar muebles o decoraciones.
**Explicación Escrita:** Gestiona un quiosco/mostrador en la escena de La Villa que despliega interfaz de precios a usuarios próximos. Otorga un sistema deflacionario dinámico, donde tras cada compra el precio del mismo artículo aumenta exponencialmente (multiplicándose x2). Si el jugador pulsa botón de compra teniendo fondos suficientes (leídos vía `LevelManager`), los deduce, esconde el letrero y entabla un "Modo Posicionamiento de Avatar". Durante ese lapsus el jugador lleva cargado en sus manos un clon holográfico (`previewMaterial`) de lo comprado. Al presionar `<Enter>`, el sistema efectúa un test espacial físico de Colisión de Cajas `OverlapBox` garantizando que no ocluya terreno u otras mallas y lo materializa devolviendo sus texturas originales y salvando para siempre en disco las coordenadas X/Y/Z donde se posó. Al arrancar el juego de nuevo la clase lee de disco todos los prefabs del historial comprados ahí y los redespliega automáticamente.

## 2. Algoritmo
1. **Puesta y Restauración (`Start` & `RestorePlacedElements`)**: Descifra cuántos historiales de compra ha registrado este stand en particular (`elementID`) con `PlayerPrefs`. Eleva su tarifa inicial multiplicando por base 2 el contador (`currentPrice *= 2^compras`). Ejecuta un Bucle iterativo leyéndolos todos en sus offsets posicionales salvados y los recrea antes del primer fotograma en el mundo de juego.
2. **Sistema de Rango Activo (`OnTrigger`)**: Despierta el cartel (`standCanvas`) y bloquea/desbloquea variables al palpar Player en el Trigger.
3. **`OnBuyButtonPressed`**: Compara la bolsa con el coste, si asume el gasto avanza:
   - Apunta sumas en el `LevelManager.instance.AddCoins(-coste)`.
   - Modifica el archivo del sistema para incrementar permanentemente la racha de compras con inflacción.
   - Paga a la `UI` y apaga interface gráfica llamando a `StartPlacementMode()`. (O pita un bip agudo si eres pobre).
4. **`StartPlacementMode`**: Imanta a un Empty hijo atado al jugador llamado `placementTransform`. Inhabilita la colisión rigida del mobiliario transitoriamente transformándolo en un Phantom (Trigger). Le expropia su vestido estético original preservando sus materiales a un cache privativo de matrices (`originalMaterials`) y los enfunda artificialmente con un `previewMaterial` neón (transparente indicativo).
5. **Colocación Subyacente (`Update` -> `Return Key` -> `TryPlaceElement`)**:
   - Trazador de choques: Levanta un `Physics.OverlapBox` en la anatomía del holograma asintomático. Si choca con lo que no deba (Tierra, otro mueble u obstáculo), fracasa el enter y salta sonido rojo.
   - Si no choca aprueba el bautizo: Libera del padre (`SetParent(null)`) dejándolo varado fíjamente en el entorno mundial, reenciende su rigidez solida, le restituye sus texturas desde la matriz en caché, arranca un chispazo partícula visual de celebración y, lo más preponderante, incrusta duramente sus `Transform.xyz` y rotaciones en los archivos seriales `PlayerPrefs` del dispositivo para su eternidad inmanente e indexa su cuenta incrementada.

## 3. Pseudocódigo
```pseint
Proceso CommunityStandSystem
    Definir PrecioActual, Multiplicador, ArticuloHolografico, HistorialMateriales
    Definir ModoConstructor <- Falso

    Al Iniciar:
        RecuperarInflacionYDificultarPrecio()
        RecuperarTodasConstruccionesViejasYColocarlasEnNivel()
    Fin Al Iniciar

    Funcion BotonComprar():
        Si GestorGeneral.TieneFondoSuficiente(PrecioActual) Entonces
            CobrarMonedas()
            IncrementarInflacionPermanenteLocal()
            ActualizarUI()
            
            EntrarFasePrevisualizacion()
        Sino
            ReproducirAudioFalloTonto()
        FinSi
    Fin Funcion

    Subproceso EntrarFasePrevisualizacion()
        ModoConstructor <- Verdadero
        ArticuloHolografico <- CrearInstanciaAtadaAJugadorFrente(MobiliarioPrefab)
        HistorialMateriales <- CopiarTextura(ArticuloHolografico)
        PintarFantasmaNeónPinturaFalsa(ArticuloHolografico)
        ArticuloHolografico.DesactivarColisionesDuras()
    Fin Subproceso

    Cada Frame Físico:
        Si ModoConstructor Y SePresiona("ENTER") Entonces
            CajaInvasora <- GenerarCuboColisionComprobacionalVolume()
            Si CajaInvasora.DetectaBasura(Obstaculo, Tierra, Jugadores) Entonces
                SalirProcesoYPitarError // No se puede colocar aquí
            FinSi
            
            // Aprobar
            ModoConstructor <- Falso
            ArticuloHolografico.DesamarrarDelJugadorYAnclarloAhi()
            ArticuloHolografico.ActivarColisionesDuras()
            PintarOriginal(ArticuloHolografico, HistorialMateriales)
            
            SalvarAPlayerPrefsPosicion(ArticuloHolografico.X, Y, Z, Rot)
            LanzarParticulas()
        FinSi
    Fin Cada Frame
FinProceso
```

## 4. Código
*(Script mayor semi-completo por sus sistemas de OverlapBox analíticos y PlayerPrefs Caching). Referirse a `CommunityStandSystem.cs` para el cuerpo explícito total.*
```csharp
using System.Collections;
using UnityEngine;
using TMPro;

public class CommunityStandSystem : MonoBehaviour
{
     [Header("Stand Identity (For Saving)")]
     public string elementID;
     // ... Configuración Precio y variables booleanas ...
     // RestorePlacedElements () / UpdateUI() / Start()
     
     public void OnBuyButtonPressed() { /* Lógica de cobro */ }
     private void TryPlaceElement()   { /* Sistema de Físicas Caja Overlap y Liberación */ }
     private void SavePlacedElement(Vector3 pos, Quaternion rot) { /* Dictado PlayerPrefs */ }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Start] --> B[Leer multiplicadores player prefs de elementID]
    B --> C[Restaurar y Recrear todas las coordenadas de items pasados]
    
    D[OnBuyButton Input] --> E{¿LevelManager > CurrentPrice?}
    E -- Sí --> F[Cobrar Monedas al LevelManager]
    F --> G[Multiplicar precio x2 en base datos y UI]
    G --> H[Ocultar Canvas e Instanciar 'activePreviewObject' en manos del Jugador]
    H --> I[Convertir objeto a isTrigger=true, Cachear Textura original, aplicar texturas Holograma]
    
    J[Update: Input Return] --> K{¿Está el Holograma Creado y Colisiona Feo con Physics.OverlapBox?}
    K -- Bloqueado --> L[Rebotar Compra / Alertar]
    K -- Libre --> M[Liberar Pareting del Player]
    M --> N[Regresar Material original y Volverlo Solido]
    N --> O[Grabar Transform en PlayerPrefs]
```

## 6. Hipervínculos
- [[LevelManager]]
- [[PlayerController]]
- [[AudioManager]]
