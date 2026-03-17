using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject pickupEffect;
    
    private bool isMovingToOffset = false;
    private Collider col;
    private Rigidbody rb;

    private void Awake()
    {
        col = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!isMovingToOffset)
        {
            transform.Rotate(0f, 100f * Time.deltaTime, 0f, Space.World);
        }
    }

    public void MoveToOffset(Vector3 targetPos)
    {
        StartCoroutine(MoveRoutine(targetPos));
    }

    private IEnumerator MoveRoutine(Vector3 targetPos)
    {
        isMovingToOffset = true;

        if (col != null) col.enabled = false;
        if (rb != null) rb.isKinematic = true;

        Vector3 startPos = transform.position;
        float duration = 1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            // Smooth step for an ease in/out effect
            t = t * t * (3f - 2f * t);

            transform.position = Vector3.Lerp(startPos, targetPos, t);
            transform.Rotate(0f, 300f * Time.deltaTime, 0f, Space.World); // spin faster while moving

            yield return null;
        }

        transform.position = targetPos;
        isMovingToOffset = false;

        if (col != null) col.enabled = true;
        if (rb != null) rb.isKinematic = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            LevelManager.instance.GetCoin();

            if(pickupEffect != null)
            {
                Instantiate(pickupEffect, transform.position, Quaternion.identity);
            }

            AudioManager.instance.PlaySFXPitched(4);

            Destroy(gameObject);
        }
    }
}
