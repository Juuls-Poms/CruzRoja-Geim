using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ─── Runner-specific enum (lane direction input) ─────────────────────────────
public enum DireccionInput
{
    Null,
    Arriba,
    Izquierda,
    Derecha,
    Abajo
}

public class PlayerController : MonoBehaviour
{
    [Header("Game Mode")]
    [Tooltip("Select Platformer for the 3D Platformer scene, Runner for the endless runner scene.")]
    [SerializeField] private GameMode gameMode = GameMode.Platformer;

    // ═══════════════════════════════════════════════════════════════════════
    //  PLATFORMER FIELDS
    // ═══════════════════════════════════════════════════════════════════════
    public static PlayerController instance;

    [Header("Platformer – Movement")]
    public float moveSpeed;
    public float jumpForce;
    public float gravityScale;
    public float rotateSpeed = 10f;
    private float yStore;
    private Vector3 moveAmount;
    private float currentSpeedMultiplier = 1f;

    [Header("Platformer – Sprint")]
    public float sprintWaterCost = 10f;
    private bool isSprinting = false;

    [Header("Platformer – Animations & Particles")]
    public Animator anim;
    public GameObject jumpParticle;
    public GameObject landingParticle;
    private bool lastGrounded;

    [Header("Platformer – Physics")]
    public CharacterController charCon;
    public float bounceForce;
    [HideInInspector] public bool stopMoving;

    [Header("Platformer – Multi Jump")]
    public int maxJumps = 3;
    private int jumpCount = 0;

    // Long Jump
    private float longJumpHoldTime = 0f;
    private bool isChargingLongJump = false;
    private bool longJumpPrepPlayed = false;

    // WaterSpin
    private Collider playerRootTrigger;
    private float waterSpinCooldown = 0f;
    private bool isWaterSpinning = false;
    private bool isSpinRayActive = false;
    [Header("Platformer – Spin Ray")]
    public Transform spinRayStart;
    public Transform spinRayEnd;

    // Water Gun
    [Header("Platformer – Water Gun")]
    public Transform waterGunRaycastOrigin;
    public float waterGunRange = 20f;
    public float waterGunSpeed = 15f;
    public float waterGunPitchSpeed = 60f;
    public LineRenderer waterGunLineRenderer;
    public ParticleSystem waterGunHitParticle;
    public ParticleSystem waterPrtcl;
    [HideInInspector] public bool isWaterGunMode = false;
    private float waterGunVisualLength = 0f;
    private float waterGunTargetLength = 0f;
    private float waterGunPitch = 0f;

    // Water Fly
    [Header("Platformer – Water Fly")]
    public float waterFlySpeed = 3f;
    private float waterFlyCooldown = 0f;
    [HideInInspector] public bool isFlying = false;

    // Propulsors
    [Header("Platformer – Propulsors")]
    public Transform propulsorLeft;
    public Transform propulsorRight;
    public Transform propulsorCenter;
    public LineRenderer propulsorLeftLine;
    public LineRenderer propulsorRightLine;
    public LineRenderer propulsorCenterLine;
    public ParticleSystem propulsorLeftHitParticle;
    public ParticleSystem propulsorRightHitParticle;
    public ParticleSystem propulsorCenterHitParticle;

    [HideInInspector] public bool isProgrammaticSpinning = false;

    private SphereCollider playerSphereCollider;
    private DryPlatform lastDryPlatformHit;
    private CameraController cam;
    
    // Water Ability Restriction
    [HideInInspector] public bool isNearWaterSource = false;

    // ═══════════════════════════════════════════════════════════════════════
    //  RUNNER FIELDS
    // ═══════════════════════════════════════════════════════════════════════
    [Header("Runner – Movement")]
    [SerializeField] private float velocidadMovimiento;
    [SerializeField] private float valorSalto = 15f;
    [SerializeField] private float gravedad = 20f;

    [Header("Runner – Lanes")]
    [SerializeField] private float posicionCarrilIzquierdo = -3.1f;
    [SerializeField] private float posicionCarrilDerecho   =  3.1f;

    public bool EstaSaltando   { get; private set; }
    public bool EstaDeslizando { get; private set; }

    private DireccionInput direccionInput;
    private Coroutine coroutineDeslizar;
    private CharacterController characterController;  // Runner's CC (separate reference)
    private PlayerAnimaciones playerAnimaciones;
    private float posicionVertical;
    private int carrilActual;
    private Vector3 direccionDeseada;

    private float controllerRadio;
    private float controllerAltura;
    private float controllerPosicionY;
    private float speedScaleTimer = 0f;

    // ═══════════════════════════════════════════════════════════════════════
    //  UNITY CALLBACKS
    // ═══════════════════════════════════════════════════════════════════════
    private void Awake()
    {
        instance = this;

        if (gameMode == GameMode.Runner)
        {
            characterController = GetComponent<CharacterController>();
            playerAnimaciones   = GetComponent<PlayerAnimaciones>();
        }
    }

    void Start()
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

    private void FixedUpdate()
    {
        // Only the Platformer uses FixedUpdate for gravity accumulation
        if (gameMode != GameMode.Platformer) return;

        if (!charCon.isGrounded)
        {
            moveAmount.y = moveAmount.y + (Physics.gravity.y * gravityScale * Time.fixedDeltaTime);
        }
        else
        {
            moveAmount.y = Physics.gravity.y * gravityScale * Time.deltaTime;
        }
    }

    void Update()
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
        cam         = FindObjectOfType<CameraController>();
        lastGrounded = true;
        charCon.Move(new Vector3(0f, Physics.gravity.y * gravityScale * Time.deltaTime, 0f));

        charCon = GetComponent<CharacterController>();
        anim    = GetComponentInChildren<Animator>();

        Collider[] colliders = GetComponents<Collider>();
        foreach (Collider c in colliders)
        {
            if (c.isTrigger) { playerRootTrigger = c; break; }
        }
        if (playerRootTrigger != null) playerRootTrigger.enabled = false;

        playerSphereCollider = GetComponent<SphereCollider>();
        if (playerSphereCollider != null) playerSphereCollider.enabled = false;

        // 1.1 Water Ability Restrictor - Only active near Water Source
        isNearWaterSource = false;
    }

    private void PlatformerUpdate()
    {
        // ── Spin Raycast Interaction ──
        if (isSpinRayActive && spinRayStart != null && spinRayEnd != null)
        {
            RaycastHit hit;
            if (Physics.Linecast(spinRayStart.position, spinRayEnd.position, out hit))
            {
                Dirt dirt = hit.collider.GetComponent<Dirt>();
                if (dirt != null) dirt.CleanDirt();

                FloraAndTree flora = hit.collider.GetComponent<FloraAndTree>();
                if (flora != null) flora.Clean();

                DryPlatform platform = hit.collider.GetComponent<DryPlatform>();
                if (platform != null)
                {
                    platform.ShowUI();
                    platform.ReceiveWater(20f * Time.deltaTime);
                }
            }
        }

        // ── Sprint ──
        bool wantSprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool isMovingH  = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).magnitude > 0.1f;

        if (wantSprint && isMovingH && WaterStat.instance != null && WaterStat.instance.currentWater > 0)
        {
            isSprinting = true;
            WaterStat.instance.SpendWater(sprintWaterCost * Time.deltaTime);
            currentSpeedMultiplier = 3f;
            if (cam != null) cam.manualYOffset = Mathf.MoveTowards(cam.manualYOffset, -2f, 5f * Time.deltaTime);
        }
        else
        {
            isSprinting = false;
            currentSpeedMultiplier = 1f;
            if (cam != null && !isWaterGunMode)
                cam.manualYOffset = Mathf.MoveTowards(cam.manualYOffset, 0f, 5f * Time.deltaTime);
        }

        if (Time.timeScale > 0f && !LevelManager.instance.levelComplete)
        {
            // ── WaterSpin Cooldown ──
            if (waterSpinCooldown > 0f) waterSpinCooldown -= Time.deltaTime;

            if (isNearWaterSource && !isWaterSpinning && !isWaterGunMode && waterSpinCooldown <= 0f && Input.GetKeyDown(KeyCode.E))
            {
                if (WaterStat.instance != null && WaterStat.instance.SpendWater(20f))
                {
                    StartCoroutine(WaterSpinRoutine());
                    waterSpinCooldown = 2f;
                }
            }

            // ── Water Gun ──
            if (!isWaterSpinning)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    if (!isWaterGunMode)
                    {
                        if (WaterStat.instance != null && WaterStat.instance.currentWater >= 5f && isNearWaterSource)
                        {
                            isWaterGunMode = true;
                            stopMoving     = true;
                        }
                    }
                    else
                    {
                        isWaterGunMode = false;
                        stopMoving     = false;
                    }

                    if (!isWaterGunMode)
                    {
                        if (waterGunLineRenderer  != null) waterGunLineRenderer.enabled = false;
                        if (waterGunHitParticle   != null) waterGunHitParticle.Stop();
                        if (waterPrtcl != null && waterPrtcl.isPlaying) waterPrtcl.Stop();
                        waterGunVisualLength = 0f;
                        waterGunPitch = 0f;
                        if (cam != null) cam.manualYOffset = 0f;

                        Vector3 exitEuler = transform.localEulerAngles;
                        exitEuler.x = 0f;
                        transform.localEulerAngles = exitEuler;
                    }
                }

                if (isWaterGunMode && waterGunRaycastOrigin != null)
                {
                    // No progressive water cost required here as per 1.1 request
                    bool canAfford = WaterStat.instance != null && WaterStat.instance.currentWater > 0f;

                    if (!canAfford || !isNearWaterSource)
                    {
                        isWaterGunMode = false;
                        stopMoving     = false;
                        if (waterGunLineRenderer  != null) waterGunLineRenderer.enabled = false;
                        if (waterGunHitParticle   != null) waterGunHitParticle.Stop();
                        if (waterPrtcl != null && waterPrtcl.isPlaying) waterPrtcl.Stop();
                        waterGunVisualLength = 0f;
                        waterGunPitch = 0f;
                        if (cam != null) cam.manualYOffset = 0f;

                        Vector3 exitEuler = transform.localEulerAngles;
                        exitEuler.x = 0f;
                        transform.localEulerAngles = exitEuler;
                    }
                    else
                    {
                        float h = Input.GetAxisRaw("Horizontal");
                        transform.Rotate(Vector3.up, h * rotateSpeed * 2f * Time.deltaTime);

                        float v = Input.GetAxisRaw("Vertical");
                        waterGunPitch -= v * waterGunPitchSpeed * Time.deltaTime;
                        waterGunPitch  = Mathf.Clamp(waterGunPitch, -60f, 60f);

                        if (cam != null) cam.manualYOffset -= v * 5f * Time.deltaTime;

                        Vector3 currentEuler = transform.localEulerAngles;
                        currentEuler.x = waterGunPitch;
                        transform.localEulerAngles = currentEuler;

                        Vector3 origin    = waterGunRaycastOrigin.position;
                        Vector3 direction = transform.forward;

                        RaycastHit hit;
                        bool didHit = Physics.Raycast(origin, direction, out hit, waterGunRange);
                        waterGunTargetLength = didHit ? hit.distance : waterGunRange;

                        if (didHit)
                        {
                            Dirt dirt = hit.collider.GetComponent<Dirt>();
                            if (dirt != null) dirt.CleanDirt();

                            DryPlatform dryPlatform = hit.collider.GetComponent<DryPlatform>();
                            if (dryPlatform != null)
                            {
                                dryPlatform.ShowUI();
                                
                                // Instant Water Drain mechanic
                                if (!dryPlatform.isCompleted && WaterStat.instance != null)
                                {
                                    float amountNeeded = dryPlatform.maxWater - dryPlatform.currentWater;
                                    if (amountNeeded > 0)
                                    {
                                        float amountToGive = Mathf.Min(amountNeeded, WaterStat.instance.currentWater);
                                        WaterStat.instance.SpendWater(amountToGive);
                                        dryPlatform.ReceiveWater(amountToGive);
                                    }
                                }

                                if (lastDryPlatformHit != null && lastDryPlatformHit != dryPlatform)
                                    lastDryPlatformHit.HideUI();
                                lastDryPlatformHit = dryPlatform;
                            }
                            else
                            {
                                if (lastDryPlatformHit != null) { lastDryPlatformHit.HideUI(); lastDryPlatformHit = null; }
                            }

                            FloraAndTree floraTree = hit.collider.GetComponent<FloraAndTree>();
                            if (floraTree != null) floraTree.Clean();
                        }
                        else
                        {
                            if (lastDryPlatformHit != null) { lastDryPlatformHit.HideUI(); lastDryPlatformHit = null; }
                        }

                        waterGunVisualLength = Mathf.MoveTowards(waterGunVisualLength, waterGunTargetLength, waterGunSpeed * Time.deltaTime);

                        if (waterGunLineRenderer != null)
                        {
                            waterGunLineRenderer.enabled = true;
                            waterGunLineRenderer.SetPosition(0, origin);
                            Vector3 currentRayEnd = origin + direction * waterGunVisualLength;
                            waterGunLineRenderer.SetPosition(1, currentRayEnd);

                            if (waterPrtcl != null)
                            {
                                waterPrtcl.transform.position = currentRayEnd;
                                if (!waterPrtcl.isPlaying) waterPrtcl.Play();
                            }
                        }

                        if (waterGunHitParticle != null)
                        {
                            if (didHit)
                            {
                                waterGunHitParticle.transform.position = hit.point;
                                waterGunHitParticle.transform.rotation = Quaternion.LookRotation(hit.normal);
                                if (!waterGunHitParticle.isPlaying) waterGunHitParticle.Play();
                            }
                            else
                            {
                                if (waterGunHitParticle.isPlaying) waterGunHitParticle.Stop();
                            }
                        }

                        charCon.Move(new Vector3(0f, moveAmount.y, 0f) * Time.deltaTime);
                    }
                }
            }

            // ── Water Fly (Q) ──
            if (waterFlyCooldown > 0f) waterFlyCooldown -= Time.deltaTime;

            if (isNearWaterSource && !isWaterSpinning && !isWaterGunMode)
            {
                if (Input.GetKey(KeyCode.Q) && waterFlyCooldown <= 0f)
                {
                    float cost = 20f * Time.deltaTime;
                    if (WaterStat.instance != null && WaterStat.instance.SpendWater(cost))
                    {
                        isFlying = true;
                        moveAmount.y = waterFlySpeed;
                        charCon.Move(Vector3.up * waterFlySpeed * Time.deltaTime);
                        UpdatePropulsors(true);
                        if (cam != null) cam.flyZoomOffset = Mathf.MoveTowards(cam.flyZoomOffset, 2f, Time.deltaTime);
                    }
                    else
                    {
                        if (isFlying) { isFlying = false; waterFlyCooldown = 1f; UpdatePropulsors(false); }
                    }
                }

                if (Input.GetKeyUp(KeyCode.Q) && isFlying)
                {
                    isFlying = false;
                    waterFlyCooldown = 1f;
                    UpdatePropulsors(false);
                    if (cam != null) cam.flyZoomOffset = 0f;
                }
            }
            else
            {
                if (isFlying) { isFlying = false; waterFlyCooldown = 1f; UpdatePropulsors(false); if (cam != null) cam.flyZoomOffset = 0f; }
            }

            if (!stopMoving)
            {
                yStore = moveAmount.y;

                moveAmount   = (cam.transform.forward * Input.GetAxisRaw("Vertical"))
                             + (cam.transform.right   * Input.GetAxisRaw("Horizontal"));
                moveAmount.y = 0f;
                moveAmount   = moveAmount.normalized;

                if (moveAmount.magnitude > .1f)
                {
                    if (moveAmount != Vector3.zero && !isProgrammaticSpinning)
                    {
                        Quaternion newRot = Quaternion.LookRotation(moveAmount);
                        transform.rotation = Quaternion.Slerp(transform.rotation, newRot, rotateSpeed * Time.deltaTime);
                    }
                }

                moveAmount.y = yStore;

                if (charCon.isGrounded)
                {
                    jumpParticle.SetActive(false);
                    jumpCount = 0;

                    if (!lastGrounded)
                    {
                        longJumpHoldTime      = 0f;
                        isChargingLongJump    = false;
                        longJumpPrepPlayed    = false;
                        landingParticle.SetActive(true);
                    }

                    bool ctrlHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

                    if (ctrlHeld && Input.GetButton("Jump"))
                    {
                        isChargingLongJump = true;
                        longJumpHoldTime  += Time.deltaTime;
                        if (longJumpHoldTime >= 1f && !longJumpPrepPlayed)
                        {
                            anim.SetTrigger("LongJumpPrepare");
                            longJumpPrepPlayed = true;
                        }
                    }

                    if (isChargingLongJump && Input.GetButtonUp("Jump"))
                    {
                        if (longJumpHoldTime >= 1f)
                        {
                            moveAmount.y = jumpForce * 2f;
                            jumpCount    = 1;
                            jumpParticle.SetActive(true);
                            anim.SetTrigger("LongJump");
                            AudioManager.instance.PlaySFXPitched(11);
                            StartCoroutine(SpinRoutine(3, 1.5f));
                        }
                        else
                        {
                            moveAmount.y = jumpForce;
                            jumpCount    = 1;
                            jumpParticle.SetActive(true);
                            AudioManager.instance.PlaySFXPitched(11);
                        }
                        longJumpHoldTime   = 0f;
                        isChargingLongJump = false;
                        longJumpPrepPlayed = false;
                    }

                    if (!isChargingLongJump && Input.GetButtonDown("Jump"))
                    {
                        moveAmount.y = jumpForce;
                        jumpCount    = 1;
                        jumpParticle.SetActive(true);
                        AudioManager.instance.PlaySFXPitched(11);
                    }
                }
                else
                {
                    bool ctrlHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
                    if (isChargingLongJump && (!ctrlHeld || !Input.GetButton("Jump")))
                    {
                        longJumpHoldTime   = 0f;
                        isChargingLongJump = false;
                        longJumpPrepPlayed = false;
                    }

                    if (Input.GetButtonDown("Jump") && jumpCount < maxJumps)
                    {
                        jumpCount++;
                        if (jumpCount == 2)
                        {
                            moveAmount.y = jumpForce;
                            anim.SetTrigger("DoubleJump");
                            AudioManager.instance.PlaySFXPitched(11);
                            if (WaterStat.instance != null)
                                WaterStat.instance.currentWater = Mathf.Max(0f, WaterStat.instance.currentWater - 5f);
                        }
                        else if (jumpCount == 3)
                        {
                            moveAmount.y = jumpForce;
                            anim.SetTrigger("ThirdJump");
                            AudioManager.instance.PlaySFXPitched(11);
                            if (WaterStat.instance != null)
                                WaterStat.instance.currentWater = Mathf.Max(0f, WaterStat.instance.currentWater - 5f);
                        }
                    }
                }

                lastGrounded = charCon.isGrounded;

                charCon.Move(new Vector3(
                    moveAmount.x * moveSpeed * currentSpeedMultiplier,
                    moveAmount.y,
                    moveAmount.z * moveSpeed * currentSpeedMultiplier
                ) * Time.deltaTime);

                float moveVel = new Vector3(moveAmount.x, 0f, moveAmount.z).magnitude * moveSpeed * currentSpeedMultiplier;
                anim.SetFloat("speed",      moveVel);
                anim.SetBool("isGrounded",  charCon.isGrounded);
                anim.SetFloat("yVel",       moveAmount.y);
            }
        }
    }

    private IEnumerator WaterSpinRoutine()
    {
        isWaterSpinning = true;
        stopMoving      = true;
        anim.SetTrigger("WaterSpin");
        StartCoroutine(SpinRoutine(2, 1f));

        if (playerRootTrigger   != null) playerRootTrigger.enabled   = true;
        if (playerSphereCollider != null) playerSphereCollider.enabled = true;

        isSpinRayActive = true;
        yield return new WaitForSeconds(1f);
        isSpinRayActive = false;

        if (playerRootTrigger   != null) playerRootTrigger.enabled   = false;
        if (playerSphereCollider != null) playerSphereCollider.enabled = false;

        yield return new WaitForSeconds(0.5f);
        isWaterSpinning = false;
        stopMoving      = false;
        moveAmount.y    = 0f;
    }

    private IEnumerator SpinRoutine(int spins, float duration)
    {
        isProgrammaticSpinning = true;
        if (playerSphereCollider != null) playerSphereCollider.enabled = true;

        // Reset any X/Z pitch (e.g. leftover from water-gun mode) before spinning
        Vector3 preSpinEuler = transform.localEulerAngles;
        preSpinEuler.x = 0f;
        preSpinEuler.z = 0f;
        transform.localEulerAngles = preSpinEuler;

        float elapsed        = 0f;
        float startRotationY = transform.eulerAngles.y;
        float targetRotationY = startRotationY + (360f * spins);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t--;
            float easeVal  = Mathf.Sqrt(1f - t * t);
            float currentY = Mathf.Lerp(startRotationY, targetRotationY, easeVal);
            Vector3 euler  = transform.eulerAngles;
            euler.y        = currentY;
            transform.eulerAngles = euler;
            yield return null;
        }

        Vector3 finalEuler = transform.eulerAngles;
        finalEuler.y       = targetRotationY;
        transform.eulerAngles = finalEuler;
        isProgrammaticSpinning = false;
        if (playerSphereCollider != null) playerSphereCollider.enabled = false;
    }

    private void UpdatePropulsors(bool active)
    {
        if (active)
        {
            CastPropulsor(propulsorLeft,   propulsorLeftLine,   propulsorLeftHitParticle);
            CastPropulsor(propulsorRight,  propulsorRightLine,  propulsorRightHitParticle);
            CastPropulsor(propulsorCenter, propulsorCenterLine, propulsorCenterHitParticle);
        }
        else
        {
            if (propulsorLeftLine   != null) propulsorLeftLine.enabled   = false;
            if (propulsorRightLine  != null) propulsorRightLine.enabled  = false;
            if (propulsorCenterLine != null) propulsorCenterLine.enabled = false;
            if (propulsorLeftHitParticle   != null && propulsorLeftHitParticle.isPlaying)   propulsorLeftHitParticle.Stop();
            if (propulsorRightHitParticle  != null && propulsorRightHitParticle.isPlaying)  propulsorRightHitParticle.Stop();
            if (propulsorCenterHitParticle != null && propulsorCenterHitParticle.isPlaying) propulsorCenterHitParticle.Stop();
        }
    }

    private void CastPropulsor(Transform origin, LineRenderer lr, ParticleSystem ps)
    {
        if (origin == null || lr == null) return;
        lr.enabled = true;
        RaycastHit hit;
        bool didHit = Physics.Raycast(origin.position, Vector3.down, out hit, 10f);
        Vector3 endPos = didHit ? hit.point : origin.position + Vector3.down * 10f;
        lr.SetPosition(0, origin.position);
        lr.SetPosition(1, endPos);

        if (ps != null)
        {
            if (didHit)
            {
                Vector3 pPos = origin.position;
                pPos.y = hit.point.y;
                ps.transform.position = pPos;
                ps.transform.rotation = Quaternion.LookRotation(hit.normal);
                if (!ps.isPlaying) ps.Play();

                Dirt dirt = hit.collider.GetComponent<Dirt>();
                if (dirt != null) dirt.CleanDirt();
                FloraAndTree flora = hit.collider.GetComponent<FloraAndTree>();
                if (flora != null) flora.Clean();
                DryPlatform dry = hit.collider.GetComponent<DryPlatform>();
                if (dry != null) { dry.ShowUI(); dry.ReceiveWater(10f * Time.deltaTime); }
            }
            else if (ps.isPlaying) ps.Stop();
        }
    }

    public void Bounce()
    {
        moveAmount.y = bounceForce;
        charCon.Move(Vector3.up * bounceForce * Time.deltaTime);
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  RUNNER LOGIC
    // ═══════════════════════════════════════════════════════════════════════
    private void RunnerStart()
    {
        controllerRadio    = characterController.radius;
        controllerAltura   = characterController.height;
        controllerPosicionY = characterController.center.y;
    }

    private void RunnerUpdate()
    {
        if (GameManager.Instancia.EstadoActual == EstadosDelJuego.Inicio ||
            GameManager.Instancia.EstadoActual == EstadosDelJuego.GameOver)
        {
            return;
        }

        // USER REQUEST: Increase speed by 1 every 20 seconds
        speedScaleTimer += Time.deltaTime;
        if (speedScaleTimer >= 20f)
        {
            velocidadMovimiento += 1f;
            speedScaleTimer -= 20f;
        }

        DetectarInput();
        ControlarCarriles();
        CalcularMovimientoVertical();
        MoverPersonaje();

        // Lock rotation entirely in Runner mode to prevent animation root-motion drift
        transform.rotation = Quaternion.identity;
    }

    private void MoverPersonaje()
    {
        Vector3 nuevaPos = new Vector3(direccionDeseada.x, posicionVertical, velocidadMovimiento);
        characterController.Move(nuevaPos * Time.deltaTime);
    }

    private void CalcularMovimientoVertical()
    {
        if (characterController.isGrounded)
        {
            // Only land if we are not in an active jump this frame.
            // This prevents the jump from being consumed and immediately reset
            // (which caused the "must press twice" bug).
            if (!EstaSaltando)
            {
                // Stick to the floor with a small negative velocity to avoid micro-bounces.
                posicionVertical = -2f;

                if (!EstaDeslizando)
                    playerAnimaciones.MostrarAnimacionCorrer();
            }

            // Jump: only allowed while grounded AND not already jumping
            if (!EstaSaltando && direccionInput == DireccionInput.Arriba)
            {
                SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.saltoClip);
                posicionVertical = valorSalto;
                EstaSaltando     = true;
                playerAnimaciones.MostrarAnimacionSaltar();
                if (coroutineDeslizar != null)
                {
                    StopCoroutine(coroutineDeslizar);
                    EstaDeslizando = false;
                    ModificarColliderDeslizar(false);
                }
            }

            // Slide: only allowed while grounded and not already jumping
            if (!EstaSaltando && direccionInput == DireccionInput.Abajo)
            {
                if (EstaDeslizando) return;
                if (coroutineDeslizar != null) StopCoroutine(coroutineDeslizar);
                DeslizarPersonaje();
            }

            // Clear the jump flag once we've landed (vertical velocity back to floor-stick)
            if (EstaSaltando && posicionVertical <= 0f)
                EstaSaltando = false;
        }
        else
        {
            // In the air: cannot jump again (single jump only in runner)
            if (direccionInput == DireccionInput.Abajo)
            {
                posicionVertical -= valorSalto;
                DeslizarPersonaje();
            }
        }

        posicionVertical -= gravedad * Time.deltaTime;
    }

    private void ControlarCarriles()
    {
        switch (carrilActual)
        {
            case -1: LogicaCarrilIzquierdo(); break;
            case  0: LogicaCarrilCentral();   break;
            case  1: LogicaCarrilDerecho();   break;
        }
    }

    private void LogicaCarrilCentral()
    {
        if      (transform.position.x >  0.1f) MoverHorizontal(0f, Vector3.left);
        else if (transform.position.x < -0.1f) MoverHorizontal(0f, Vector3.right);
        else                                     direccionDeseada = Vector3.zero;
    }

    private void LogicaCarrilIzquierdo()
    {
        Vector3 dir = (transform.position.x > posicionCarrilIzquierdo) ? Vector3.left : Vector3.right;
        MoverHorizontal(posicionCarrilIzquierdo, dir);
    }

    private void LogicaCarrilDerecho()
    {
        Vector3 dir = (transform.position.x < posicionCarrilDerecho) ? Vector3.right : Vector3.left;
        MoverHorizontal(posicionCarrilDerecho, dir);
    }

    private void MoverHorizontal(float posicionX, Vector3 dirMovimiento)
    {
        float posH = Mathf.Abs(transform.position.x - posicionX);
        if (posH > 0.1f)
        {
            direccionDeseada = Vector3.Lerp(direccionDeseada, dirMovimiento * 20f, Time.deltaTime * 500f);
        }
        else
        {
            float deltaX = posicionX - transform.position.x;
            if (Mathf.Abs(deltaX) > 0.001f)
                characterController.Move(new Vector3(deltaX, 0f, 0f));
            direccionDeseada = Vector3.zero;
        }
    }

    private void DeslizarPersonaje()
    {
        coroutineDeslizar = StartCoroutine(CODeslizarPersonaje());
    }

    private IEnumerator CODeslizarPersonaje()
    {
        SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.deslizarClip);
        EstaDeslizando = true;
        playerAnimaciones.MostrarAnimacionDeslizar();
        ModificarColliderDeslizar(true);
        yield return new WaitForSeconds(2f);
        EstaDeslizando = false;
        ModificarColliderDeslizar(false);
    }

    private void ModificarColliderDeslizar(bool modificar)
    {
        if (modificar)
        {
            characterController.radius   = 0.3f;
            characterController.height   = 0.6f;
            characterController.center   = new Vector3(0f, 0.35f, 0f);
        }
        else
        {
            characterController.radius   = controllerRadio;
            characterController.height   = controllerAltura;
            characterController.center   = new Vector3(0f, controllerPosicionY, 0f);
        }
    }

    private void DetectarInput()
    {
        direccionInput = DireccionInput.Null;

        if      (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))  { direccionInput = DireccionInput.Izquierda; carrilActual--; }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) { direccionInput = DireccionInput.Derecha;   carrilActual++; }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))  { direccionInput = DireccionInput.Abajo; }
        else if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))    { direccionInput = DireccionInput.Arriba; }

        carrilActual = Mathf.Clamp(carrilActual, -1, 1);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (gameMode != GameMode.Runner) return;

        if (hit.collider.CompareTag("Obstaculo"))
        {
            if (GameManager.Instancia.EstadoActual == EstadosDelJuego.GameOver) return;
            SoundManager.Instancia.ReproducirSonidoFX(SoundManager.Instancia.colisionClip);
            playerAnimaciones.MostrarAnimacionColision();
            GameManager.Instancia.CambiarEstado(EstadosDelJuego.GameOver);
        }
    }
}
