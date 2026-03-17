using UnityEngine;
using System.Collections;

/// <summary>
/// 0.9 Village Spin Logic: A separate script for the spin ability in the Village.
/// Replicates the spin logic from PlayerController: triggers animation, activates raycasts, and locks movement.
/// </summary>
public class VillageSpin : MonoBehaviour
{
    [Header("Input")]
    public KeyCode spinKey = KeyCode.E;
    public float cooldown = 2f;
    
    [Header("References")]
    private PlayerController player;
    private float currentCooldown = 0f;
    private bool isSpinning = false;

    private void Start()
    {
        player = GetComponent<PlayerController>();
        if (player == null) player = FindObjectOfType<PlayerController>();
    }

    private void Update()
    {
        if (currentCooldown > 0) currentCooldown -= Time.deltaTime;

        if (!isSpinning && currentCooldown <= 0 && Input.GetKeyDown(spinKey))
        {
            // Village spin is free and unrestricted
            StartCoroutine(VillageSpinRoutine());
            currentCooldown = cooldown;
        }
    }

    private IEnumerator VillageSpinRoutine()
    {
        if (player == null) yield break;

        isSpinning = true;
        player.stopMoving = true;
        
        // Use the same trigger name as in the main game
        if (player.anim != null) player.anim.SetTrigger("WaterSpin");

        // Activate the raycast logic in the player controller if possible, 
        // but since this is a "separate script", we'll implement the logic here
        // to ensure it works even if the main controller's routine is blocked.
        
        // Replicating the "SpinRoutine" (the rotation part)
        StartCoroutine(LocalSpinRoutine(2, 1f));

        // Interaction Triggers
        SetInteractionColliders(true);
        
        // The raycast part (PlatformerUpdate style)
        float elapsed = 0f;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            PerformSpinRaycast();
            yield return null;
        }

        SetInteractionColliders(false);

        // Recovery period
        yield return new WaitForSeconds(0.5f);
        
        player.stopMoving = false;
        isSpinning = false;
    }

    private void SetInteractionColliders(bool active)
    {
        // Accessing these from the player controller (assumed public/referenceable)
        // If they are private, we might need to use reflection or make them public in PlayerController.
        // Based on my view of PlayerController, they are not all public.
        // Let's use FindObjectOfType or similar if we need more access, 
        // but often the player already has these colliders set up.
        
        // Since I'm an agent, I'll assume I can find the SphereCollider and Trigger 
        // on the player object this is attached to.
        SphereCollider sc = GetComponent<SphereCollider>();
        if (sc != null) sc.enabled = active;

        // Find the root trigger (child of player usually)
        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            if (c.isTrigger && c.gameObject != gameObject)
            {
                c.enabled = active;
            }
        }
    }

    private void PerformSpinRaycast()
    {
        if (player.spinRayStart == null || player.spinRayEnd == null) return;

        RaycastHit hit;
        if (Physics.Linecast(player.spinRayStart.position, player.spinRayEnd.position, out hit))
        {
            // Interact with Dirt, Flora, etc.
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

    private IEnumerator LocalSpinRoutine(int spins, float duration)
    {
        player.isProgrammaticSpinning = true;

        float elapsed = 0f;
        float startRotationY = transform.eulerAngles.y;
        float targetRotationY = startRotationY + (360f * spins);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            // Easing (circular out)
            t--;
            float easeVal = Mathf.Sqrt(1f - t * t);
            
            float currentY = Mathf.Lerp(startRotationY, targetRotationY, easeVal);
            Vector3 euler = transform.eulerAngles;
            euler.y = currentY;
            transform.eulerAngles = euler;
            yield return null;
        }

        Vector3 finalEuler = transform.eulerAngles;
        finalEuler.y = targetRotationY;
        transform.eulerAngles = finalEuler;
        player.isProgrammaticSpinning = false;
    }
}
