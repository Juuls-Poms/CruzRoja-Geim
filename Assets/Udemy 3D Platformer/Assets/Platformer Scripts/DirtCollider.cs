using UnityEngine;

public class DirtCollider : MonoBehaviour
{
    [Tooltip("Assign the specific player collider to detect (e.g. the SphereCollider). If left empty, any SphereCollider will trigger.")]
    public Collider targetCollider;

    private void OnTriggerEnter(Collider other)
    {
        bool matches = targetCollider != null ? (other == targetCollider) : (other is BoxCollider);
        if (matches)
        {
            Dirt dirt = GetComponentInParent<Dirt>();
            if (dirt != null) dirt.CleanDirt();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        bool matches = targetCollider != null ? (collision.collider == targetCollider) : (collision.collider is BoxCollider);
        if (matches)
        {
            Dirt dirt = GetComponentInParent<Dirt>();
            if (dirt != null) dirt.CleanDirt();
        }
    }
}
