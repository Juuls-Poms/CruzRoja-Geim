# UITiendaPersonaje

## 1. Planeacion
Este es el "cerebro" del menú de la tienda de personajes. Se encarga de mostrar cuántos diamantes tienes, mover el fondo de la pantalla para que se vea dinámico y gestionar los botones de "Comprar" y "Seleccionar". Su trabajo es coordinar todas las tarjetas de personajes para que el jugador pueda navegar y elegir su avatar favorito fácilmente.

## 2. Algoritmo
1.  **Carga inicial**: Al abrir la tienda, el script detecta qué personaje tienes equipado y actualiza la cantidad de diamantes que posees para mostrarlos en pantalla.
2.  **Decoración visual**: Realiza un movimiento infinito del fondo de la tienda (scroll) para que el menú se sienta vivo y profesional.
3.  **Gestión de compras**:
    *   Si intentas comprar un personaje, el script verifica si tienes suficientes diamantes según el costo de la tarjeta.
    *   Si tienes fondos suficientes, resta el dinero de tu cuenta y desbloquea el personaje permanentemente.
4.  **Selección de personaje**: Cuando eliges un personaje que ya te pertenece, el script avisa al sistema para que ese sea el que aparezca cuando empieces a jugar.
5.  **Control de botones**: El script cambia automáticamente lo que ves en pantalla: si no posees el personaje, muestra "Comprar"; si ya lo compraste, muestra "Seleccionar"; y si ya lo estás usando, muestra el texto "Seleccionado".

## 3. Pseudocodigo
```pseint
Proceso UITiendaPersonaje
    Definir ListaDeTarjetas, ListaDeModelos3D

    Al Iniciar:
        IndexCargado <- ObtenerUltimoSeleccionadoDeMemoria()
        MostrarPersonajeYBotones(IndexCargado)
    Fin Al Iniciar

    Cada Frame:
        ActualizarTextoDeDiamantes()
        MoverFondoLentamente()
    Fin Cada Frame

    Subproceso IntentarComprar()
        Si MisMonedas >= PrecioDelPersonaje Entonces
            PagarPersonaje()
            ActualizarBotonesA_Seleccionar()
        Sino
            MostrarMensaje("No tienes suficiente dinero")
        FinSi
    Fin Subproceso

    Subproceso AlSeleccionarPersonaje()
        DeseleccionarTodosLosDemás()
        MarcarEsteComoFavoritoEnMemoria()
        MostrarTexto("Seleccionado")
    Fin Subproceso
FinProceso
```

## 4. Codigo
```csharp
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UITiendaPersonaje : MonoBehaviour
{
    [Header("UI Personajes")] 
    [SerializeField] private PersonajeCard[] cards;
    [SerializeField] private GameObject buttonComprar;
    [SerializeField] private GameObject buttonSeleccionar;
    [SerializeField] private GameObject textoSeleccionado;
    [SerializeField] private TextMeshProUGUI costoPersonajeTMP;
    
    [Header("Config")]
    [SerializeField] private GameObject[] personajes;
    [SerializeField] private TextMeshProUGUI textoDiamantesTotales;
    [SerializeField] private RawImage fondoImagen;
    [SerializeField] private float xValor;
    [SerializeField] private float yValor;

    private PersonajeCard cardClickeado;
    private PersonajeCard cardCargado;
    
    private void Start()
    {
        cardCargado = cards[PersonajeManager.Instancia.PersonajeSeleccionadoIndex];
        ActualizarInfo(cardCargado);
    }

    private void Update()
    {
        textoDiamantesTotales.text = MonedaManager.Instancia.MonedasTotales.ToString();
        fondoImagen.uvRect = new Rect(fondoImagen.uvRect.position 
                                      + new Vector2(xValor, yValor) * Time.deltaTime, fondoImagen.uvRect.size);
    }

    public void ComprarPersonaje()
    {
        if (MonedaManager.Instancia.MonedasTotales >= cardClickeado.Costo)
        {
            SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.uiClip);
            cardClickeado.ComprarPersonaje();
            ActualizarInfo(cardClickeado);
            MonedaManager.Instancia.GastarMonedas(cardClickeado.Costo);
        }
    }

    public void SeleccionarPersonaje()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].DeseleccionarPersonaje();
        }
        
        SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.uiClip);
        PersonajeManager.Instancia.SeleccionarPersonaje(cardClickeado);
        cardClickeado.SeleccionarPersonaje();
        ActualizarInfo(cardClickeado);
    }
    
    public void RegresarAlMenu()
    {
        SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.uiClip);
        SceneManager.LoadScene("RunnerScene");
    }

    private void ActualizarInfo(PersonajeCard card)
    {
        MostrarUISegunCondicion(card);
        MostrarPersonajeSeleccionado(card);
    }
    
    private void MostrarUISegunCondicion(PersonajeCard card)
    {
        if (card.Comprado)
        {
            if (card.Seleccionado)
            {
                buttonComprar.SetActive(false);
                buttonSeleccionar.SetActive(false);
                textoSeleccionado.SetActive(true);
            }
            else
            {
                buttonComprar.SetActive(false);
                buttonSeleccionar.SetActive(true);
                textoSeleccionado.SetActive(false);
            }
        }
        else
        {
            costoPersonajeTMP.text = card.Costo.ToString();
            buttonComprar.SetActive(true);
            buttonSeleccionar.SetActive(false);
            textoSeleccionado.SetActive(false);
        }
    }
    
    private void MostrarPersonajeSeleccionado(PersonajeCard card)
    {
        for (int i = 0; i < personajes.Length; i++)
        {
            personajes[i].SetActive(false);
        }
        personajes[card.Index].SetActive(true);
    }
    
    private void RespuestaEventoClickCard(PersonajeCard card)
    {
        cardClickeado = card;
        ActualizarInfo(card);
    }
    
    private void OnEnable() { PersonajeCard.EventoClickCard += RespuestaEventoClickCard; }
    private void OnDisable() { PersonajeCard.EventoClickCard -= RespuestaEventoClickCard; }
}
```

## 5. Flowchart
```mermaid
graph TD
    A["Entrar a la tienda"] --> B["Cargar personaje actual y cantidad de monedas"]
    B --> C["Mover fondo visualmente"]
    
    D["Jugador toca un personaje"] --> E["Mostrar modelo 3D y precio"]
    E --> F{"¿Ya lo tiene?"}
    
    F -- "No" --> G["Botón: Comprar"]
    G --> H{"¿Alcanza el dinero?"}
    H -- "Sí" --> I["Desbloquear personaje y restar monedas"]
    H -- "No" --> J["Desactivar botón de compra"]
    
    F -- "Sí" --> K["Botón: Seleccionar"]
    K --> L["Guardar como personaje favorito"]
    L --> M["Mostrar texto: Seleccionado"]
```

## 6. Hipervinculos
- [[PersonajeCard]]
- [[PersonajeManager]]
- [[MonedaManager]]
- [[SoundManager]]
