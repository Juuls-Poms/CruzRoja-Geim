# PlayerController

## 1. Planeación
Este es uno de los componentes más complejos del proyecto (`GameMode` compartido). Funciona gestionando dos lógicas abismalmente distintas según el juego en uso interactuando con una enumeración (`Platformer` o `Runner`):
- **Modo Platformer (3D)**: Gestiona movimiento 3D, múltiples saltos (doble/triple, largo cargado), interacción de raycasts (propulsores, pistola de agua, y escáner de spin), rotación por inercias y gastos de estamina (agua).
- **Modo Runner (Endless)**: Gestiona interpolación estricta entre 3 carriles de movimiento (`X`), esquivas hacia abajo (Sliding) y saltos prefijados de gran altura, bloqueándose de entradas espaciales libres.

## 2. Algoritmo
1. **Verificación de Entorno (`Awake` / `Start`)**:
   - Define un patrón Singleton local (`instance`) e identifica en la bandera inicial si juega como `Runner` o `Platformer`.
   - Inicializa el CharacterController, el Collider y detectores si es de Platformer. Desactiva ciertas variables.
2. **Ciclo Platformer (`FixedUpdate` y `Update`)**:
   - Computa fuerza de Gravedad continua por fotograma fijo que aumenta el estado de caída.
   - Aplica rotación a Raycast para pistola de agua (`WaterGunMode`) drenando el agua y comprobando `RaycastHit` sobre `Dirt`, `DryPlatform` y `FloraAndTree`.
   - Si salta, realiza comprobación de estamina (gasta `5` puntos) o carga de salgo largo (`Ctrl + Salto`) acumulando tiempo de `longJumpHoldTime`.
   - Comandos de vuelo (`Q` para propulsores de agua), activando `TrailRenderers` hacia el piso para simular daño de las plantas.
   - Habilidad de Spin (`E` interactuando cerca a un recolector), aplicando corrutinas de rotación forzada que desactiva inputs y limpia de área alrededor.
3. **Ciclo Runner (`Update`)**:
   - Inhabilita la actualización si hubo "GameOver" o "Inicio" (usando referencias de `GameManager`).
   - Escucha entradas (`DetectarInput()`) para `Derecha/Izquierda/Arriba/Abajo`.
   - `ControlarCarriles()` revisa la variable entera y hace un `Lerp` de arrastre para ir instantaneamente a `X` (-3.1, 0, o 3.1).
   - Calcula variables en Y (`posicionVertical`) si se desliza (ajusta Collider del corredor y reinicia animaciones).

## 3. Pseudocódigo (PSeInt)
```pseint
Algoritmo PlayerController_Complejo
    Definir modoJuego Como Cadena // "Platformer" o "Runner"
    
    // Arranque
    Si modoJuego = "Platformer" Entonces
        AjustesLibres()
    Sino
        AjustesCarriles()
    FinSi

    Mientras JuegoCorriendo Hacer
        Si modoJuego = "Platformer" Entonces
            ManejarArmasDeAgua()
            ManejarSaltosYVuelo()
            Si TeclaMovimiento() Y NO estaRestringido Entonces
                MoverOrientadoALaCamara()
                AplicarGravedadCalculada()
            FinSi
        Sino
            // MODO RUNNER
            direccionDestino <- EntradasDelUsuario()
            carrilActual <- EvaluarGiroYTransicion(direccionDestino)
            InterpolarMovimiento(carrilActual * 3.1)
            Si entradaDestino = Salto Entonces
                posicionY <- saltoForzado
            Si entradaDestino = Deslizar Entonces
                CambiarHitboxPosicion()
            FinSi
        FinSi
    FinMientras
FinAlgoritmo
```

## 4. Código (Chunks Resumidos)
```csharp
using UnityEngine;
// ... (Using statements omitidos por brevedad)

public class PlayerController : MonoBehaviour
{
    // === CHUNK 1: Configuración de Modos de Juego y Enums ===
    public enum GameMode { Platformer, Runner }
    [SerializeField] private GameMode gameMode = GameMode.Platformer;
    public static PlayerController instance;

    // Campos Platformer
    [Header("Platformer – Movement")]
    public float moveSpeed, jumpForce, gravityScale;
    public Animator anim;
    public CharacterController charCon;
    // ... Multiples variables omitidas de sistema de particulas e items ...

    // Campos Runner
    [Header("Runner")]
    [SerializeField] private float velocidadMovimiento;
    [SerializeField] private float posicionCarrilIzquierdo = -3.1f;
    private int carrilActual;
    private DireccionInput direccionInput;

    // === CHUNK 2: Arranque Dual ===
    private void Awake()
    {
        instance = this;
        if (gameMode == GameMode.Runner)
        {
            // Inicializar animaciones de Runner
        }
    }

    void Start()
    {
        if (gameMode == GameMode.Platformer) PlatformerStart();
        else RunnerStart();
    }

    // === CHUNK 3: Loops Divididos ===
    private void FixedUpdate()
    {
        if (gameMode != GameMode.Platformer) return;
        // ... Aplicación intensiva de gravedad ...
    }

    void Update()
    {
        if (gameMode == GameMode.Platformer) PlatformerUpdate();
        else RunnerUpdate();
    }

    // === CHUNK 4: Lógica Exclusiva de PLATFORMER ===
    private void PlatformerUpdate()
    {
        // 1. Rayo de giro interacción con entorno
        // 2. Costo de agua en SPRINT
        // 3. Mecánica WATER GUN con RaycastHit y colisión
        // 4. Mecánica FLY / PROPULSOR (Eleva al personaje)
        // 5. Múltiples Saltos y Long Jump Math
    }

    private IEnumerator WaterSpinRoutine() { /* Gira y afecta con Raycast en radio */ yield return null; }
    private IEnumerator SpinRoutine() { /* Corrutina para animar giro */ yield return null; }

    // === CHUNK 5: Lógica Exclusiva de RUNNER ===
    private void RunnerUpdate()
    {
        // Ignorar si GameManager está en Menú o Muerte
        DetectarInput();
        ControlarCarriles();
        CalcularMovimientoVertical();
        MoverPersonaje();
    }

    private void ControlarCarriles()
    {
        // Interpola a Posiciones Mágicas: -1 , 0 , 1  [Izquierdo, Medio, Derecho]
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A[Inicio Update] --> B{¿Es GameMode?}
    B -- Platformer --> C[PlatformerUpdate]
    B -- Runner --> D[RunnerUpdate]
    
    C --> E[Control Caída y Gravedad]
    C --> F{Pistola de agua activa?}
    F -- Sí --> G[Dispara Raycast consumiendo agua]
    F -- No --> H[Chequeo de saltos multiples / Sprint normal]
    
    D --> I{GameManager en Default?}
    I -- Sí --> J[Abortar Movimiento]
    I -- No --> K[DetectarInput]
    K --> L[Cambiar Carril Actual -1, 0, 1]
    L --> M[CalcularMovimientoVertical: Salto/Deslizar]
    M --> N[CharacterController Move hacia nueva Posición de Carril X]
```

## 6. Hipervínculos
* [[LevelManager]]
* [[WaterStat]]
* [[Dirt]]
* [[DryPlatform]]
* [[FloraAndTree]]
* [[CameraController]]
* [[AudioManager]]
* [[GameManager]] (Solo Runner)
* [[SoundManager]] (Solo Runner)
* [[PlayerAnimaciones]] (Solo Runner)
