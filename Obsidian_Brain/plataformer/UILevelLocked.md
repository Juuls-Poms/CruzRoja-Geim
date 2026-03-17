# UILevelLocked

## 1. Planeación
**Descripción Mínima:** Hub Node de selección de Nivel que administra la compra interdependiente (desbloqueo monetario) de fases/niveles usando mecánicas de inflación.
**Explicación Escrita:** Script bastante sofisticado alojado en la Escena del mapa central o selector maestro de niveles. Un objeto físico en el mundo. Comporta la puerta/candado que pide dinero. Si el Player se asoma con Coins suficientes y presiona comprar transfiere el coste a `LevelManager`. Lo notable de este script es su conexión con `UILevelProgress.cs`: si aprueba la transacción, detona un "Traspaso de poderes del Script"; se inyecta muerte a sí mismo (`this.enabled = false`) y exhuma el gameobject subyacente de `uiLevelProgress` que maneja el portón del nivel comprado permitiendo jugar la partida. Así mismo maneja una interpolación de precios (la fase 1 vale BaseCoin, pero si compras cualquier nivel, la del nivel 5 será BaseCoin * `2^(nivelesTotalesComprados)`). Como bonus, si el jugador viene de esa escena y regresa al Selector, este script lo "teletransporta" acomodándolo físicamente delante del nodo sin importar dónde spawnéa.

## 2. Algoritmo
1. **`Start` - Recuerdo De Posición**: Revisa el caché de la app `PlayerPrefs("CurrentLevel")`. Si asienta que estuvimos en su nivel asignado, arrastra al `PlayerController` actual mediante el CharCon frente a sí mismo para que el usuario retome donde jugó y fuerza a la Cámara a mirar.
2. **`Start` - Factoring Local**: Obtiene el booleano duro de si estamos ya comprados en PlayerPrefs. Computa cuántos niveles totales han sido comprados y estira exponencialmente el precio visual del nodo actual.
3. **Pase De Magia Interfaz**: Si averigua que ya fuimos **comprados previamente**, cede el control brutalmente en el mismísimo Frame 0. Incendia variables prendiendo a `uiLevelProgress.SetActive(true)`, activa scripts terceros si hay y comanda un auto-disable (`this.enabled=false`).
4. **`Triggers Enter/Exit`**: Revela en la UI un lienzo indicativo (`levelInfoCanvas`) indicando el costo o nombre si un Player pisa el umbral. No saldrá si fuimos comprados.
5. **Comprar `TryPurchaseLevel()`**: Cuestiona si la tesorería virtual `LevelManager.instance.currentCoins` soporta `actualCost`. Deduzca y aumenta la variable de mercado permanente `TotalLevelsBought`. Empuja un trigger al motor 3D visual "BuildingProcess" (animación del martillo) sobreescribiendo una co-rutina de fundido que cambia la UI de la chapa "Comprar" al lienzo "Misiones del Nivel".

## 3. Pseudocódigo
```pseint
Proceso UILevelLocked
    Definir PrecioBase <- 100
    Definir PrecioInfladoReal
    Definir IdentidadNivelLocal
    Definir EstaComprado, LienzoCompra, ScriptPaseLibre

    Al Arrancar Mundo:
        Si MemoriaReciente("NivelVengo") == IdentidadNivelLocal Entonces
            TeleportarRe-AcomodarJugadorYCamara_FrenteA_Nosotros()
        FinSi
        
        PrecioInfladoReal <- PrecioBase * (2 ^ CantidadNivelesGlobalesDuenos)
        
        Si BaseDeDatosDice(IdentidadNivelLocal + "_Comprada") == Verdadero Entonces
            Despertar(ScriptPaseLibre)
            ApagarmeParaSiempre(YoMismo)
        FinSi
    Fin Al Arrancar Mundo

    EnChoqueFantasma(Player):
        Si No EstaComprado Entonces
            MostrarCartelUI(InfoCompra_Y_Precio)
        FinSi

    Metodo TryPurchaseLevel()
        Si BolsaDelManager > PrecioInfladoReal Entonces
            LevelManager.CobrarMonedas(PrecioInfladoReal)
            
            RegistrarNivelGlobalCompradoMasUno()
            AsegurarMiCompradoLocal()
            EstaComprado <- Verdadero
            
            CorrerAnimacion("ConstruyendoAldea")
            OcultarCartelesDePago()
            ActivarCartelesDeMisionesYNivelLiberado()
            
            Despertar(ScriptPaseLibre)
            ApagarmeParaSiempre(YoMismo)
        Sino
            Consola("Pobre Jugador")
        FinSi
    Fin Metodo
FinProceso
```

## 4. Código
*(Contiene lógica condicional dependiente de PlayerPrefs)*
```csharp
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UILevelLocked : MonoBehaviour
{
    // ... [Headers UI & Cost variables]
    // ... Start() calculates actualCost and positions Player.

    private void OnTriggerEnter(Collider other)
    {
        if (isPurchased) return;
        if (other.CompareTag("Player"))
        {
            if (levelInfoCanvas != null) levelInfoCanvas.gameObject.SetActive(true);
        }
    }

    public void TryPurchaseLevel()
    {
        // ... Logica Try
        if (LevelManager.instance.currentCoins < actualCost) return;

        LevelManager.instance.AddCoins(-actualCost);
        
        int buyCount = PlayerPrefs.GetInt("TotalLevelsBought", 0);
        PlayerPrefs.SetInt("TotalLevelsBought", buyCount + 1);
        PlayerPrefs.SetInt("LevelBought_" + levelName, 1);
        PlayerPrefs.Save();

        isPurchased = true;

        if (levelAnimator != null) levelAnimator.SetTrigger("BuildingProcess");

        StartCoroutine(PurchaseTransitionRoutine());
    }

    private IEnumerator PurchaseTransitionRoutine()
    {
        if (levelInfoCanvas != null) levelInfoCanvas.gameObject.SetActive(false);
        if (uiLevelProgress != null)
        {
            uiLevelProgress.SetActive(true);
            UILevelProgress progressScript = uiLevelProgress.GetComponent<UILevelProgress>();
            if (progressScript != null) progressScript.enabled = true;
            if (scriptToEnable != null) scriptToEnable.enabled = true;
        }

        yield return null; 
        this.enabled = false;
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Start Selector Nivel] --> B{¿Current Level en Disco == Mi Level Name?}
    B -- Sí --> C[Mover Físicamente Al Jugador al Frente Mío]
    B -- No --> D[Set ActualCost Computado Base Cost 2^x]
    
    C & D --> E{¿Previamente Comprado?}
    E -- Sí --> F[Delegar: Apagar mi Canvas, Activar Progress Canvas, Desactivarme/Enabled False]
    E -- No --> G[Esperar Acciones Pasivas]
    
    H[Boton Comprar Action] --> I{¿Monedas Globales Suficientes?}
    I -- Sí --> J[LevelManager Remueve Precio de Tesorería]
    J --> K[Sumar +1 a TotalGlobal Comprado y Set Mi Nivel Comprado PlayerPrefs]
    K --> L[Lanzar Animación Base Construyéndose]
    L --> F
    
    I -- No --> M[Fracasado. Consola Error Silencioso]
```

## 6. Hipervínculos
- [[LevelManager]]
- [[PlayerController]]
- [[CameraController]]
- [[UILevelProgress]]
