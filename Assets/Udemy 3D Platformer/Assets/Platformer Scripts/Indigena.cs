using System.Collections;
using UnityEngine;

/// <summary>
/// Indigena NPC - alternates between idle and walking states.
/// Every 3-5 seconds randomly decides to walk or stand still.
/// Stays within assigned movementBounds.
/// </summary>
public class Indigena : MonoBehaviour
{
    [Header("Animation")]
    public Animator anim;

    [Header("Movement")]
    public float moveSpeed = 1.5f;
    public float maxMoveDistance = 5f;  // max XZ offset per move

    [Header("Bounds (assigned by generator or manually)")]
    public Vector3 movementBoundsCenter;
    public Vector3 movementBoundsSize = new Vector3(20f, 5f, 20f);

    private bool isMoving = false;
    private Vector3 targetPosition;

    private void Start()
    {
        if (anim == null) anim = GetComponentInChildren<Animator>();
        targetPosition = transform.position;
        StartCoroutine(BehaviourLoop());
    }

    private IEnumerator BehaviourLoop()
    {
        while (true)
        {
            // Wait randomly 3–5 seconds
            float waitTime = Random.Range(3f, 5.5f);
            // Stand still
            isMoving = false;
            if (anim != null) anim.SetBool("Walk", false);
            if (anim != null) anim.SetBool("Idle", true);

            yield return new WaitForSeconds(waitTime);

            // Decide: move or stay? (70% move, 30% stay again)
            if (Random.value <= 0.7f)
            {
                // Pick a random direction offset
                float offsetX = Random.Range(-maxMoveDistance, maxMoveDistance);
                float offsetZ = Random.Range(-maxMoveDistance, maxMoveDistance);

                Vector3 candidate = transform.position + new Vector3(offsetX, 0f, offsetZ);

                // Clamp to bounds
                float halfX = movementBoundsSize.x / 2f;
                float halfZ = movementBoundsSize.z / 2f;
                candidate.x = Mathf.Clamp(candidate.x, movementBoundsCenter.x - halfX, movementBoundsCenter.x + halfX);
                candidate.z = Mathf.Clamp(candidate.z, movementBoundsCenter.z - halfZ, movementBoundsCenter.z + halfZ);

                // Keep on surface using raycast
                if (Physics.Raycast(candidate + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 10f))
                    candidate.y = hit.point.y;

                targetPosition = candidate;

                isMoving = true;
                if (anim != null) anim.SetBool("Idle", false);
                if (anim != null) anim.SetBool("Walk", true);

                // Walk towards target
                float moveWait = Random.Range(3f, 5.5f);
                float elapsed = 0f;
                while (elapsed < moveWait && isMoving)
                {
                    elapsed += Time.deltaTime;
                    Vector3 dir = (targetPosition - transform.position);
                    dir.y = 0f;

                    if (dir.magnitude > 0.1f)
                    {
                        transform.rotation = Quaternion.LookRotation(dir.normalized);
                        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
                    }
                    yield return null;
                }
            }
        }
    }
}
