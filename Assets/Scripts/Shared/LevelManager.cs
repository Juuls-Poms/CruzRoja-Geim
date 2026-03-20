using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

// ─── Shared enum: selects which game mode this LevelManager runs ───────────
public enum GameMode
{
    Platformer,
    Runner
}

public class LevelManager : MonoBehaviour
{
    [Header("Game Mode")]
    [Tooltip("Select Platformer for the 3D Platformer scene, Runner for the endless runner scene.")]
    [SerializeField] private GameMode gameMode = GameMode.Platformer;

    // ═══════════════════════════════════════════════════════════════════════
    //  PLATFORMER FIELDS
    // ═══════════════════════════════════════════════════════════════════════
    public static LevelManager instance;

    [Header("Platformer – Respawn")]
    public float waitBeforeRespawning;
    [HideInInspector] public bool respawning;
    [HideInInspector] public Vector3 respawnPoint;
    public bool reloadOnRespawn;

    [Header("Platformer – Level")]
    public float waitToEndLevel = 1f;
    [HideInInspector] public bool levelComplete;

    [Header("Platformer – Coins & Crystals")]
    public int currentCoins;
    public int coinThreshold = 100;
    public int currentCrystals;
    [HideInInspector] public float levelTimer;

    // Private references for Platformer
    private PlayerController platformerPlayer;
    private CameraController cam;

    // ═══════════════════════════════════════════════════════════════════════
    //  RUNNER FIELDS
    // ═══════════════════════════════════════════════════════════════════════
    [Header("Runner – Config")]
    [SerializeField] private int bloquesAlInicio = 5;
    [SerializeField] private int maxBloquesParaFullVagones = 5;
    [SerializeField] private int maxBloquesParaTrenes = 10;
    [SerializeField] private int maxBloquesTrenesParaReset = 2;

    [Header("Runner – Blocks")]
    [SerializeField] private Bloque bloqueInicial;
    [SerializeField] private int longitudBloqueNormal = 40;
    [SerializeField] private int longitudBloqueTrenes = 80;
    [SerializeField] private Bloque[] bloquesPrefab;

    private List<Bloque> listaBloquesNormales    = new List<Bloque>();
    private List<Bloque> listaBloquesFullVagones  = new List<Bloque>();
    private List<Bloque> listaBloquesTrenes       = new List<Bloque>();
    private List<Bloque> listaBloquesConRampa     = new List<Bloque>();

    private Pooler pooler;
    private Bloque ultimoBloque;
    private int bloquesCreados;

    // ═══════════════════════════════════════════════════════════════════════
    //  UNITY CALLBACKS
    // ═══════════════════════════════════════════════════════════════════════
    private void Awake()
    {
        instance = this;

        if (gameMode == GameMode.Platformer)
        {
            currentCrystals = PlayerPrefs.GetInt("Crystals");
            currentCoins    = PlayerPrefs.GetInt("Coins");
        }
        else // Runner
        {
            // Load persisted coin total from MonedaManager's key
            currentCoins = PlayerPrefs.GetInt("MIS_MONEDAS", 0);
            pooler = GetComponent<Pooler>();
        }
    }

    private void Start()
    {
        if (gameMode == GameMode.Platformer)
        {
            PlatformerStart();
        }
        else
        {
            RunnerStart();
        }
    }

    private void Update()
    {
        if (gameMode == GameMode.Platformer)
        {
            PlatformerUpdate();
        }
        else
        {
            RunnerUpdate();
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  PLATFORMER LOGIC
    // ═══════════════════════════════════════════════════════════════════════
    private void PlatformerStart()
    {
        platformerPlayer = FindObjectOfType<PlayerController>();
        respawnPoint     = platformerPlayer.transform.position;
        cam              = FindObjectOfType<CameraController>();

        UIController.instance.coinText.text    = currentCoins.ToString();
        UIController.instance.crystalText.text = currentCrystals.ToString();
    }

    private void PlatformerUpdate()
    {
        if (!levelComplete)
        {
            levelTimer += Time.deltaTime;
            UIController.instance.timeText.text = levelTimer.ToString("0");
        }
        else
        {
            platformerPlayer.transform.rotation = Quaternion.Slerp(
                platformerPlayer.transform.rotation,
                Quaternion.Euler(0f, 180f, 0f),
                10f * Time.deltaTime
            );
        }

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.C))
        {
            PlayerPrefs.DeleteAll();
        }
#endif
    }

    public void Respawn()
    {
        if (!respawning)
        {
            respawning = true;
            StartCoroutine(RespawnCo());
        }
    }

    public IEnumerator RespawnCo()
    {
        platformerPlayer.gameObject.SetActive(false);
        UIController.instance.FadeToBlack();
        AudioManager.instance.PlaySFX(10);

        yield return new WaitForSeconds(waitBeforeRespawning);

        if (reloadOnRespawn)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            platformerPlayer.transform.position = respawnPoint;
            cam.SnapToTarget();
            platformerPlayer.gameObject.SetActive(true);
            respawning = false;
            UIController.instance.FadeFromBlack();
            PlayerHealthController.instance.FillHealth();
        }
    }

    public void GetCoin()
    {
        currentCoins++;

        if (gameMode == GameMode.Platformer)
        {
            UIController.instance.coinText.text = currentCoins.ToString();
            PlayerPrefs.SetInt("Coins", currentCoins);
        }
        else // Runner
        {
            // Update the live in-run UI counter shown by UIManager
            if (GameManager.Instancia != null)
                GameManager.Instancia.MonedasObtenidasEnEsteNivel++;

            // Route through MonedaManager so coins persist across scenes
            if (MonedaManager.Instancia != null)
                MonedaManager.Instancia.AñadirMonedas(1);
            else
            {
                PlayerPrefs.SetInt("MIS_MONEDAS", currentCoins);
                PlayerPrefs.Save();
            }
        }
    }

    public void AddCoins(int amount)
    {
        currentCoins += amount;

        if (gameMode == GameMode.Platformer)
        {
            UIController.instance.coinText.text = currentCoins.ToString();
            PlayerPrefs.SetInt("Coins", currentCoins);
            PlayerPrefs.Save();
        }
        else // Runner
        {
            // Update the live in-run UI counter shown by UIManager
            if (GameManager.Instancia != null)
                GameManager.Instancia.MonedasObtenidasEnEsteNivel += amount;

            if (MonedaManager.Instancia != null)
                MonedaManager.Instancia.AñadirMonedas(amount);
            else
            {
                PlayerPrefs.SetInt("MIS_MONEDAS", currentCoins);
                PlayerPrefs.Save();
            }
        }
    }

    public void GetCrystal()
    {
        currentCrystals++;
        UIController.instance.crystalText.text = currentCrystals.ToString();
        PlayerPrefs.SetInt("Crystals", currentCrystals);
    }

    public void EndLevel(string nextLevel)
    {
        StartCoroutine(EndLevelCo(nextLevel));
    }

    private IEnumerator EndLevelCo(string nextLevel)
    {
        levelComplete = true;
        platformerPlayer.anim.SetTrigger("endLevel");

        yield return new WaitForSeconds(waitToEndLevel - 1f);

        UIController.instance.FadeToBlack();

        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene(nextLevel);
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  RUNNER LOGIC
    // ═══════════════════════════════════════════════════════════════════════
    private void RunnerStart()
    {
        LlenarBloquesSegunTipo();
        ultimoBloque = bloqueInicial;

        for (int i = 0; i < bloquesAlInicio; i++)
        {
            CrearBloque();
        }
    }

    private void RunnerUpdate()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            CrearBloque();
        }
    }

    private void CrearBloque()
    {
        if (bloquesCreados >= maxBloquesParaTrenes)
        {
            if (bloquesCreados < maxBloquesParaTrenes + 1)
            {
                AñadirBloque(TipoBloque.Trenes, longitudBloqueNormal);
            }
            else
            {
                AñadirBloque(TipoBloque.Trenes, longitudBloqueTrenes);
            }

            if (bloquesCreados == maxBloquesParaTrenes + maxBloquesTrenesParaReset)
            {
                bloquesCreados = 0;
            }
        }
        else if (bloquesCreados >= maxBloquesParaFullVagones)
        {
            AñadirBloque(TipoBloque.FullVagones, longitudBloqueNormal);
        }
        else
        {
            if (bloquesCreados == maxBloquesParaFullVagones - 1)
            {
                AñadirBloque(TipoBloque.Normal, longitudBloqueNormal, true);
            }
            else
            {
                if (ultimoBloque.TipoDeBloque == TipoBloque.Trenes)
                    AñadirBloque(TipoBloque.Normal, longitudBloqueTrenes);
                else
                    AñadirBloque(TipoBloque.Normal, longitudBloqueNormal);
            }
        }
    }

    private void AñadirBloque(TipoBloque tipo, float longitud, bool conRampa = false)
    {
        Bloque nuevoBloque = ObtenerBloqueSegunTipo(tipo, conRampa);
        nuevoBloque.transform.position = EstablecerPosNuevoBloque(longitud);
        ultimoBloque = nuevoBloque;
        bloquesCreados++;
    }

    private Bloque ObtenerBloqueSegunTipo(TipoBloque tipo, bool conRampa = false)
    {
        Bloque nuevoBloque = null;

        if (conRampa)
        {
            nuevoBloque = ObtenerInstanciaDelPooler(listaBloquesConRampa);
        }
        else
        {
            switch (tipo)
            {
                case TipoBloque.Normal:
                    nuevoBloque = ObtenerInstanciaDelPooler(listaBloquesNormales);
                    break;
                case TipoBloque.FullVagones:
                    nuevoBloque = ObtenerInstanciaDelPooler(listaBloquesFullVagones);
                    break;
                case TipoBloque.Trenes:
                    nuevoBloque = ObtenerInstanciaDelPooler(listaBloquesTrenes);
                    break;
            }
        }

        if (nuevoBloque != null)
            nuevoBloque.InicializarBloque();

        return nuevoBloque;
    }

    private Bloque ObtenerInstanciaDelPooler(List<Bloque> lista)
    {
        // --- SAFETY CHECK ---
        if (lista == null || lista.Count == 0)
        {
            Debug.LogError("[LevelManager] Error: La lista de bloques solicitada está vacía. Asegúrate de asignar prefabs de todos los tipos (Normal, FullVagones, Trenes) en el array 'bloquesPrefab' del Inspector. Usando normales como repuesto...");
            
            if (lista != listaBloquesNormales && listaBloquesNormales.Count > 0)
            {
                lista = listaBloquesNormales;
            }
            else
            {
                Debug.LogError("[LevelManager] ¡No hay ni siquiera bloques normales! El juego se detendrá.");
                return null;
            }
        }

        int bloqueRandom = Random.Range(0, lista.Count);
        string nombreDelBloque = lista[bloqueRandom].name;
        GameObject instancia = pooler.ObtenerInstanciaDelPooler(nombreDelBloque);
        
        if (instancia != null)
        {
            instancia.SetActive(true);
            return instancia.GetComponent<Bloque>();
        }

        return null;
    }

    private Vector3 EstablecerPosNuevoBloque(float longitud)
    {
        return ultimoBloque.transform.position + Vector3.forward * longitud;
    }

    private void LlenarBloquesSegunTipo()
    {
        foreach (Bloque bloque in bloquesPrefab)
        {
            switch (bloque.TipoDeBloque)
            {
                case TipoBloque.Normal:
                    listaBloquesNormales.Add(bloque);
                    if (bloque.TieneRampa)
                        listaBloquesConRampa.Add(bloque);
                    break;
                case TipoBloque.FullVagones:
                    listaBloquesFullVagones.Add(bloque);
                    break;
                case TipoBloque.Trenes:
                    listaBloquesTrenes.Add(bloque);
                    break;
            }
        }
    }

    private void RespuestaSolicitudNuevoBloque()
    {
        CrearBloque();
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  EVENTS (Runner)
    // ═══════════════════════════════════════════════════════════════════════
    private void OnEnable()
    {
        if (gameMode == GameMode.Runner)
            Limite.EventoSolicitudNuevoBloque += RespuestaSolicitudNuevoBloque;
    }

    private void OnDisable()
    {
        if (gameMode == GameMode.Runner)
            Limite.EventoSolicitudNuevoBloque -= RespuestaSolicitudNuevoBloque;
    }
}
