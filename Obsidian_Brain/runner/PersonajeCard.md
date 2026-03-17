# PersonajeCard

## 1. Planeacion
Este script representa a cada personaje individual dentro de la tienda. Guarda información importante como cuánto cuesta el personaje y si ya lo has comprado anteriormente. Se encarga de que los personajes gratuitos estén disponibles desde el primer momento y gestiona qué sucede cuando el jugador hace clic sobre la tarjeta para verlo o adquirirlo.

## 2. Algoritmo
1.  **Configuración inicial**: Al entrar a la tienda, el script revisa si este personaje es gratuito ("libre"). Si es la primera vez que se ve, lo marca automáticamente como comprado y seleccionado para que el jugador tenga al menos un avatar disponible.
2.  **Detección de clics**: Cuando el jugador toca la tarjeta del personaje:
    *   Reproduce un sonido de interfaz para dar respuesta táctil.
    *   Envía un aviso al menú de la tienda informando que este personaje ha sido el elegido para ser examinado o comprado.
3.  **Estado del personaje**: El script consulta constantemente la memoria de la partida para saber si el personaje ya es propiedad del jugador ("Comprado") o si es el que está usando actualmente ("Seleccionado").

## 3. Pseudocodigo
```pseint
Proceso PersonajeCard
    Definir Precio, NumeroDePersonaje, EsGratuito

    Al Iniciar:
        Si EsGratuito Entonces
            Si No Lo He Comprado Antes Entonces
                MarcarComoComprado()
                MarcarComoSeleccionado()
            FinSi
        FinSi
    Fin Al Iniciar

    Subproceso AlHacerClic()
        ReproducirSonido("Clic")
        AvisarALaTienda("Este personaje fue tocado")
    Fin Subproceso

    Subproceso Comprar()
        GuardarEnMemoria("COMPRADO_" + NumeroDePersonaje, Verdadero)
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using System;
using UnityEngine;

public class PersonajeCard : MonoBehaviour
{
    public static event Action<PersonajeCard> EventoClickCard;
    
    [SerializeField] private bool libre;
    [SerializeField] private int index;
    [SerializeField] private int costo;

    public int Costo => costo;
    public int Index => index;
    public bool Comprado => PlayerPrefs.GetInt(CARD_COMPRADO_KEY + index) == 1;
    public bool Seleccionado => PlayerPrefs.GetInt(CARD_SELECCIONADO_KEY + index) == 1;
    
    private string CARD_COMPRADO_KEY = "COMPRADO";
    private string CARD_SELECCIONADO_KEY = "SELECCIONADO";
    private string CARD_LIBRE_KEY = "LIBRE";

    private void Awake()
    {
        if (libre)
        {
            if (PlayerPrefs.GetInt(CARD_LIBRE_KEY + index) == 0)
            {
                ComprarPersonaje();
                SeleccionarPersonaje();
                PlayerPrefs.SetInt(CARD_LIBRE_KEY + index, 1);
            }
        }
    }

    public void ClickCard()
    {
        SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.uiClip);
        EventoClickCard?.Invoke(this);
    }

    public void ComprarPersonaje()
    {
        PlayerPrefs.SetInt(CARD_COMPRADO_KEY + index, 1);
    }

    public void SeleccionarPersonaje()
    {
        PlayerPrefs.SetInt(CARD_SELECCIONADO_KEY + index, 1);
    }
    
    public void DeseleccionarPersonaje()
    {
        PlayerPrefs.SetInt(CARD_SELECCIONADO_KEY + index, 0);
    }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Tarjeta de personaje en tienda"] --> B{"¿Es un personaje gratuito?"}
    B -- "Sí" --> C["Desbloquear automáticamente al inicio"]
    B -- "No" --> D["Esperar a que el jugador la toque"]
    
    E["Jugador toca la tarjeta"] --> F["Reproducir sonido de clic"]
    F --> G["Mostrar detalles del personaje en la pantalla principal"]
    G --> H["Permitir compra o selección según el caso"]
```

## 6. Hipervinculos
- [[UITiendaPersonaje]]
- [[PersonajeManager]]
- [[SoundManager]]
