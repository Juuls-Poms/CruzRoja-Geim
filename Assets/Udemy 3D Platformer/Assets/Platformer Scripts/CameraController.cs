using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Transform target;

    private Vector3 localOffset;   // camera offset relative to player in local space

    public float moveSpeed = 15f;

    [Header("Settings")]
    public bool followPlayer = true;      // if false, camera stops moving/looking at player
    public bool manualRotation = false;  // if true, player rotation doesn't force camera orbit
    public float rotationSensitivity = 2f;

    [Header("Y Rotation Follow")]
    public float rotateFollowSpeed = 5f; // how fast the camera orbits the player's Y rotation
    private float currentYAngle;         // current smoothed Y angle
    public bool followPlayerY = false;   // if false, camera height won't snap to player jumps
    public float manualYOffset = 0f;    // adjust camera height externally (e.g. WaterGun mode)
    public Vector3 additionalOffset;    // manual adjustment for X, Y, Z
    public Vector3 additionalRotation;  // 2.2 manual adjustment for rotation (X, Y, Z)

    [Header("Camera Look")]
    public float lookAtHeightOffset = 1f;  // how far above player pivot the camera aims (increase to tilt camera up)
    public float verticalLookOffset = 0f; // additional vertical look adjustment

    [Header("WaterGun Zoom")]
    public float aimZoomFactor = 0.6f;     // how much to zoom in when WaterGun is active (0=fully in, 1=normal)
    public float zoomSpeed = 5f;           // lerp speed for zoom
    private float currentZoomFactor = 1f;  // runtime zoom value
    public float flyZoomOffset = 0f;       // additional Z offset for flying zoom

    [Header("Runner Camera Tilt")]
    public bool useRunnerTilt = false;
    public float maxTiltAngle = 15f;
    public float tiltSpeed = 5f;
    private float currentTilt = 0f;

    [HideInInspector]
    public Transform endCamPos;

    // Start is called before the first frame update
    void Start()
    {
        AssignTarget();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (endCamPos != null)
        {
            transform.position = Vector3.Lerp(transform.position, endCamPos.position, moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, endCamPos.rotation, moveSpeed * Time.deltaTime);
        }
        else if (followPlayer && target != null)
        {
            // ── Rotation Logic ──
            if (manualRotation)
            {
                // Orbit based on Mouse X / Right Stick
                float h = Input.GetAxisRaw("Mouse X");
                // If you use a Gamepad, you might want a second entry like "Mouse X" or "Joystick Axis 4"
                currentYAngle += h * rotationSensitivity * 50f * Time.deltaTime;
            }
            else
            {
                // Auto-follow player's back
                if (PlayerController.instance != null && !PlayerController.instance.isProgrammaticSpinning && !PlayerController.instance.isFlying)
                {
                    float targetYAngle = target.eulerAngles.y;
                    currentYAngle = Mathf.LerpAngle(currentYAngle, targetYAngle, rotateFollowSpeed * Time.deltaTime);
                }
            }

            // ── WaterGun zoom ──
            bool isAiming = PlayerController.instance != null && PlayerController.instance.isWaterGunMode;
            float targetZoom = isAiming ? aimZoomFactor : 1f;
            currentZoomFactor = Mathf.Lerp(currentZoomFactor, targetZoom, zoomSpeed * Time.deltaTime);

            // Rotate the local offset by the smoothed Y angle, then apply zoom
            Vector3 rotatedOffset = Quaternion.Euler(0f, currentYAngle, 0f) * localOffset;
            rotatedOffset = new Vector3(rotatedOffset.x * currentZoomFactor,
                                        rotatedOffset.y,
                                        rotatedOffset.z * currentZoomFactor);
            
            // Apply fly zoom offset (moving backwards along the camera's forward-ish vector or just adding Z)
            Vector3 targetPos = target.position + rotatedOffset + additionalOffset - (transform.forward * flyZoomOffset);

            // ── Fixed Position Camera Height logic ──
            if (!followPlayerY)
            {
                // We keep the Y position relative to a "base" height or just smooth it less aggressively
                // For a truly "fixed" feel during jumps, we can use the player's Y but smoothed, or a grounded baseline.
                // Request says: "he descends or ascends the camera follows the player without moving, i need it to be on that exact position, moving with the player"
                // This implies the camera follows XZ but stays at a fixed "horizon" Y.
                
                // We'll use the camera's initial localOffset.y relative to the player's STARTING height or current GROUNDED height.
                // But simpler: just use a fixed Y relative to the world or a smoothed target Y.
                // Let's use target.position.x/z but keep targetPos.y more stable.
                
                float baseHeight = target.position.y + localOffset.y;
                targetPos.y = baseHeight + manualYOffset;
            }
            else
            {
                targetPos.y += manualYOffset;
            }

            // Clamp below a minimum height (optional, keeping it for safety)
            // if (targetPos.y < localOffset.y)
            //    targetPos.y = localOffset.y;

            transform.position = Vector3.Lerp(transform.position, targetPos, moveSpeed * Time.deltaTime);

            // Smoothly look at the player (offset upward to reduce steep downward tilt)
            Vector3 lookTarget = target.position + Vector3.up * (lookAtHeightOffset + verticalLookOffset);
            Quaternion lookRot = Quaternion.LookRotation(lookTarget - transform.position);
            
            // Apply additional rotation offset
            lookRot *= Quaternion.Euler(additionalRotation);
            
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, moveSpeed * Time.deltaTime);

            // ── Runner Tilt ──
            if (useRunnerTilt && PlayerController.instance != null && PlayerController.instance.charCon != null)
            {
                float velX = PlayerController.instance.charCon.velocity.x;
                float targetTilt = 0f;
                if (velX < -1f) targetTilt = maxTiltAngle;
                else if (velX > 1f) targetTilt = -maxTiltAngle;

                currentTilt = Mathf.Lerp(currentTilt, targetTilt, tiltSpeed * Time.deltaTime);

                Vector3 euler = transform.rotation.eulerAngles;
                euler.z = currentTilt; // Apply Z-axis roll
                transform.rotation = Quaternion.Euler(euler);
            }
        }
    }

    private void AssignTarget()
    {
        if (target == null)
        {
            target = FindObjectOfType<PlayerController>().transform;

            // Store offset in local space (relative to player at startup)
            localOffset = transform.position - target.position;

            // Initialise the smoothed angle to the player's current Y so there's no snap
            currentYAngle = target.eulerAngles.y;
        }
    }

    public void SnapToTarget()
    {
        AssignTarget();

        Vector3 rotatedOffset = Quaternion.Euler(0f, target.eulerAngles.y, 0f) * localOffset;
        transform.position = target.position + rotatedOffset;
        currentYAngle = target.eulerAngles.y;
    }

    // 2.5 Allow passing a new Transform target (e.g. for game over)
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        localOffset = transform.position - target.position;
        currentYAngle = target.eulerAngles.y;
    }
}
