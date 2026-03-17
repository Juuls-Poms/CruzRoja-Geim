using System;
using System.Collections;
using UnityEngine;

public enum EstadosDelJuego
{
    Inicio,
    Jugando,
    GameOver
}

public class GameManager : Singleton<GameManager>
{
    public static event Action EventoImanFinalizado;
    public static event Action<EstadosDelJuego> EventoCambioDeEstado;

    [Header("Personajes")] 
    [SerializeField] private GameObject[] personajes;
    
    [Header("Config")]
    [SerializeField] private int velocidadMundo = 5;
    [SerializeField] private int multiplicadorPuntajePorMoneda = 10;

    public int MejorPuntaje => PlayerPrefs.GetInt(MEJOR_PUNTAJE_KEY);
    public int Puntaje => (int) distanciaRecorrida; // Removed coin addition from distance score
    public float ValorMultiplicador { get; set; }
    public EstadosDelJuego EstadoActual { get; set; }
    public int MonedasObtenidasEnEsteNivel { get; set; }

    [Header("Runner Missions & Camera")]
    public int DogsRescuedThisRun { get; private set; }
    public int MigrantsHelpedThisRun { get; private set; }
    public Transform gameOverCameraTarget; // 2.5 Camera target on death
    
    public Transform PersonajeActivo { get; private set; }
    
    private string MEJOR_PUNTAJE_KEY = "MI_MEJOR_PUNTAJE";
    private int mejorPuntajeCheck;
    public float DistanciaRecorrida => distanciaRecorrida; // Exposed for UIRunnerMissions
    private float distanciaRecorrida;

    protected override void Awake()
    {
        base.Awake();
        ActivarPersonajeSeleccionado();
    }

    private void Start()
    {
        ValorMultiplicador = 1f;
        mejorPuntajeCheck = MejorPuntaje;
    }

    private void Update()
    {
        if (EstadoActual == EstadosDelJuego.Inicio || EstadoActual == EstadosDelJuego.GameOver)
        {
            return;
        }
        
        distanciaRecorrida += Time.deltaTime * velocidadMundo * ValorMultiplicador;
    }

    public void CambiarEstado(EstadosDelJuego nuevoEstado)
    {
        if (EstadoActual != nuevoEstado)
        {
            EstadoActual = nuevoEstado;
            EventoCambioDeEstado?.Invoke(EstadoActual);
            
            // 2.5 Camera switch on game over
            if (nuevoEstado == EstadosDelJuego.GameOver && gameOverCameraTarget != null)
            {
                CameraController cam = FindObjectOfType<CameraController>();
                if (cam != null)
                {
                    cam.SetTarget(gameOverCameraTarget);
                }
            }
        }
    }

    private void ActivarPersonajeSeleccionado()
    {
        for (int i = 0; i < personajes.Length; i++)
        {
            personajes[i].SetActive(false);
        }

        PersonajeActivo = personajes[PersonajeManager.Instancia.PersonajeSeleccionadoIndex].transform;
        PersonajeActivo.gameObject.SetActive(true);
    }
    
    private void ActualizarMejorPuntaje()
    {
        if (Puntaje > mejorPuntajeCheck)
        {
            PlayerPrefs.SetInt(MEJOR_PUNTAJE_KEY, Puntaje);
        }
        
        // 2.1 Max Distance tracking
        float maxDist = PlayerPrefs.GetFloat("Runner_MaxDistance", 0f);
        if (distanciaRecorrida > maxDist)
        {
            PlayerPrefs.SetFloat("Runner_MaxDistance", distanciaRecorrida);
        }
    }
    
    public void IniciarConteoMultiplicador(float tiempo)
    {
        StartCoroutine(COMultiplicadorConteo(tiempo));
    }
    
    private IEnumerator COMultiplicadorConteo(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        ValorMultiplicador = 1;
    }

    private IEnumerator COImanConteo(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        EventoImanFinalizado?.Invoke();
    }
    
    private void RespuestaEventoIman(float duracion)
    {
        StartCoroutine(COImanConteo(duracion));
    }

    private void RespuestaEventoCambioEstado(EstadosDelJuego nuevoEstado)
    {
        if (nuevoEstado == EstadosDelJuego.GameOver)
        {
            ActualizarMejorPuntaje();
            
            // Add coins earned this run into the persistent MonedaManager wallet
            if (MonedaManager.Instancia != null)
            {
                MonedaManager.Instancia.AñadirMonedas(MonedasObtenidasEnEsteNivel);
            }
            else
            {
                // Fallback: old Coins key
                int globalCoins = PlayerPrefs.GetInt("Coins", 0);
                globalCoins += MonedasObtenidasEnEsteNivel;
                PlayerPrefs.SetInt("Coins", globalCoins);
            }

            // 2.2 / 2.3 Save Mission Max Records instead of Totals
            int maxDogs = PlayerPrefs.GetInt("Runner_MaxDogs", 0);
            if (DogsRescuedThisRun > maxDogs)
            {
                PlayerPrefs.SetInt("Runner_MaxDogs", DogsRescuedThisRun);
            }

            int maxMigrants = PlayerPrefs.GetInt("Runner_MaxMigrants", 0);
            if (MigrantsHelpedThisRun > maxMigrants)
            {
                PlayerPrefs.SetInt("Runner_MaxMigrants", MigrantsHelpedThisRun);
            }

            PlayerPrefs.Save();
        }
    }

    public void AddCollectible(RunnerCollectible.CollectibleType type, int amount)
    {
        if (type == RunnerCollectible.CollectibleType.Dog)
        {
            DogsRescuedThisRun += amount;
        }
        else if (type == RunnerCollectible.CollectibleType.Migrant)
        {
            MigrantsHelpedThisRun += amount;
        }
    }
    
    private void OnEnable()
    {
        PotenciadorIman.EventoIman += RespuestaEventoIman;
        EventoCambioDeEstado += RespuestaEventoCambioEstado;
    }

    private void OnDisable()
    {
        PotenciadorIman.EventoIman -= RespuestaEventoIman;
        EventoCambioDeEstado -= RespuestaEventoCambioEstado;
    }
}
