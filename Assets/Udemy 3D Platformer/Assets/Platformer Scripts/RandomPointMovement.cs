using System.Collections;
using UnityEngine;

public class RandomPointMovement : MonoBehaviour
{
    [Header("Movement Points")]
    public Transform[] points;
    public float timeBetweenMoves = 3f;
    public float moveDuration = 1f;

    [Header("Animation")]
    public Animator animator;
    public string jumpTriggerName = "Jump";
    public string idleStateName = "Idle"; // Could just be lack of trigger depending on animator setup

    private void Start()
    {
        if (points.Length > 0)
        {
            StartCoroutine(MoveRoutine());
        }
    }

    private IEnumerator MoveRoutine()
    {
        while (true)
        {
            // Wait before moving
            yield return new WaitForSeconds(timeBetweenMoves);

            if (points.Length == 0) yield break;

            // Pick random destination
            Transform targetPoint = points[Random.Range(0, points.Length)];
            Vector3 startPos = transform.position;
            Vector3 endPos = targetPoint.position;

            // Trigger Jump animation
            if (animator != null && !string.IsNullOrEmpty(jumpTriggerName))
            {
                animator.SetTrigger(jumpTriggerName);
            }

            // Move over duration strictly between start and target point (no arcing outside bounds)
            float elapsed = 0f;
            while (elapsed < moveDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / moveDuration;
                
                // Strictly lerp between the two assigned points, no height offset
                transform.position = Vector3.Lerp(startPos, endPos, t);

                // Face the target
                Vector3 direction = (endPos - startPos).normalized;
                direction.y = 0; // Keep rotation flat on ground
                if (direction != Vector3.zero)
                {
                    Quaternion targetRot = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
                }

                yield return null;
            }

            // Ensure exact snap at end
            transform.position = endPos;

            // Return to idle (animator usually handles this automatically after jump state finishes)
            if (animator != null && !string.IsNullOrEmpty(idleStateName))
            {
                // In Unity, triggering jump usually naturally returns to idle without explicit crossfade
                // But we can force it if needed: animator.Play(idleStateName);
            }
        }
    }
}
