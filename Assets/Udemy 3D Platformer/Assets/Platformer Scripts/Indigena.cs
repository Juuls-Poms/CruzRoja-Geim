using System.Collections;
using UnityEngine;

/// <summary>
/// INDIGENA MOVEMENT V4
/// - 4 seconds quiet (idle animation)
/// - 4 seconds moving to a random point within the bounds defined by the boundaryTransforms array
/// - Cannot exit more than 5 cm from the boundary box edges
/// - If movement takes more than 10 seconds, a new target is assigned
/// - moveSpeed is public and adjustable in the Inspector
/// </summary>
public class Indigena : MonoBehaviour
{
    [Header("Animation")]
    public Animator anim;

    [Header("Movement")]
    public float moveSpeed = 1.5f;

    [Header("Boundary Transforms (define the XZ area)")]
    [Tooltip("Assign Transforms to define the movement boundary. " +
             "The script calculates the min/max X and Z from all transforms. " +
             "The Indigena cannot go beyond 5 cm outside this box.")]
    public Transform[] boundaryTransforms;

    // How close to the edge the Indigena is allowed to get (5 cm = 0.05 m)
    private const float EdgePadding = 0.05f;

    // Timing
    private const float IdleDuration  = 4f;
    private const float MoveDuration  = 4f;
    private const float MoveTimeout   = 10f;

    private Vector3 targetPosition;

    // ──────────────────────────────────────────────────────────────────────────
    private void Start()
    {
        if (anim == null) anim = GetComponentInChildren<Animator>();
        targetPosition = transform.position;
        StartCoroutine(BehaviourLoop());
    }

    // ──────────────────────────────────────────────────────────────────────────
    private IEnumerator BehaviourLoop()
    {
        while (true)
        {
            // ── QUIET PHASE (4 seconds) ───────────────────────────────────────
            SetAnimationIdle();
            yield return new WaitForSeconds(IdleDuration);

            // ── MOVE PHASE (up to 4 seconds, timeout at 10 s) ────────────────
            targetPosition = GetRandomBoundedPoint();
            SetAnimationMove();

            float elapsed    = 0f;
            float moveTimer  = 0f;   // tracks total time spent on this movement attempt

            while (elapsed < MoveDuration)
            {
                elapsed   += Time.deltaTime;
                moveTimer += Time.deltaTime;

                // Timeout: assign a new direction if stuck for more than 10 s
                if (moveTimer >= MoveTimeout)
                {
                    targetPosition = GetRandomBoundedPoint();
                    moveTimer      = 0f;
                }

                Vector3 dir = targetPosition - transform.position;
                dir.y = 0f;

                if (dir.magnitude > 0.05f)
                {
                    transform.rotation = Quaternion.LookRotation(dir.normalized);
                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        targetPosition,
                        moveSpeed * Time.deltaTime
                    );
                }
                else
                {
                    // Arrived at target – wait out the remaining move time in place
                    // but pick a new point in case there is still time left
                    if (elapsed < MoveDuration - 0.1f)
                    {
                        targetPosition = GetRandomBoundedPoint();
                    }
                }

                yield return null;
            }
            // Loop repeats: next iteration starts the idle phase again
        }
    }

    // ──────────────────────────────────────────────────────────────────────────
    /// <summary>
    /// Picks a random XZ position inside the bounding box formed by the
    /// boundaryTransforms array, clamped to EdgePadding inside the edges.
    /// Y is kept via a downward raycast so the Indigena stays on the ground.
    /// </summary>
    private Vector3 GetRandomBoundedPoint()
    {
        if (boundaryTransforms == null || boundaryTransforms.Length == 0)
        {
            // Fallback: small wander around current position
            return transform.position + new Vector3(
                Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
        }

        // Calculate min/max X and Z from all boundary transforms
        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;

        foreach (Transform t in boundaryTransforms)
        {
            if (t == null) continue;
            if (t.position.x < minX) minX = t.position.x;
            if (t.position.x > maxX) maxX = t.position.x;
            if (t.position.z < minZ) minZ = t.position.z;
            if (t.position.z > maxZ) maxZ = t.position.z;
        }

        // Apply 5 cm padding from edges
        float safeMinX = minX + EdgePadding;
        float safeMaxX = maxX - EdgePadding;
        float safeMinZ = minZ + EdgePadding;
        float safeMaxZ = maxZ - EdgePadding;

        // Ensure min < max (safety when bounds are very small)
        if (safeMinX > safeMaxX) safeMinX = safeMaxX = (minX + maxX) / 2f;
        if (safeMinZ > safeMaxZ) safeMinZ = safeMaxZ = (minZ + maxZ) / 2f;

        float randX = Random.Range(safeMinX, safeMaxX);
        float randZ = Random.Range(safeMinZ, safeMaxZ);

        Vector3 candidate = new Vector3(randX, transform.position.y + 5f, randZ);

        // Raycast down to find the ground Y
        if (Physics.Raycast(candidate, Vector3.down, out RaycastHit hit, 10f))
            candidate.y = hit.point.y;
        else
            candidate.y = transform.position.y;

        return candidate;
    }

    // ──────────────────────────────────────────────────────────────────────────
    private void SetAnimationIdle()
    {
        if (anim == null) return;
        anim.SetTrigger("indigenaidle");
    }

    private void SetAnimationMove()
    {
        if (anim == null) return;
        anim.SetTrigger("indigenamoves");
    }

    // ──────────────────────────────────────────────────────────────────────────
    /// <summary>Draws the boundary box and current target in the editor.</summary>
    private void OnDrawGizmosSelected()
    {
        if (boundaryTransforms == null || boundaryTransforms.Length == 0) return;

        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;

        foreach (Transform t in boundaryTransforms)
        {
            if (t == null) continue;
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(t.position, 0.15f);
            if (t.position.x < minX) minX = t.position.x;
            if (t.position.x > maxX) maxX = t.position.x;
            if (t.position.z < minZ) minZ = t.position.z;
            if (t.position.z > maxZ) maxZ = t.position.z;
        }

        // Draw bounding box at the Indigena's Y
        float y = transform.position.y;
        Gizmos.color = Color.green;
        Vector3 a = new Vector3(minX, y, minZ);
        Vector3 b = new Vector3(maxX, y, minZ);
        Vector3 c = new Vector3(maxX, y, maxZ);
        Vector3 d = new Vector3(minX, y, maxZ);
        Gizmos.DrawLine(a, b);
        Gizmos.DrawLine(b, c);
        Gizmos.DrawLine(c, d);
        Gizmos.DrawLine(d, a);

        // Draw target
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(targetPosition, 0.2f);
    }
}
