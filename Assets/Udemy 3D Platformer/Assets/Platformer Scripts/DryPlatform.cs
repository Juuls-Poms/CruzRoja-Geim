using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DryPlatform : MonoBehaviour
{
    public float currentWater = 10f;
    public float maxWater = 100f;
    public bool isCompleted = false;

    public Animator anim;
    public UIDryPlatform uiDryPlatform;

    [Header("Material Settings")]
    public Renderer platformRenderer;
    public Material completedMaterial;
    public ParticleSystem completedParticle;
    private Material originalMaterial;

    private void Start()
    {
        if (platformRenderer != null)
        {
            originalMaterial = platformRenderer.material;
        }

        if (uiDryPlatform != null)
        {
            uiDryPlatform.gameObject.SetActive(false); // Hide until player arrives
            uiDryPlatform.UpdateUI(currentWater, maxWater);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isCompleted)
        {
            if (uiDryPlatform != null)
                uiDryPlatform.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (uiDryPlatform != null)
                uiDryPlatform.gameObject.SetActive(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && other.isTrigger)
        {
            ReceiveWater(20f * Time.deltaTime);
        }
    }

    public void ShowUI()
    {
        if (uiDryPlatform != null && !isCompleted)
        {
            uiDryPlatform.gameObject.SetActive(true);
        }
    }

    public void HideUI()
    {
        if (uiDryPlatform != null)
        {
            uiDryPlatform.gameObject.SetActive(false);
        }
    }

    public void ReceiveWater(float amount)
    {
        if (isCompleted) return;

        currentWater += amount;
        
        if (uiDryPlatform != null)
        {
            uiDryPlatform.UpdateUI(currentWater, maxWater);
        }

        if (currentWater >= maxWater)
        {
            currentWater = maxWater;
            CompletePlatform();
        }
    }

    private void CompletePlatform()
    {
        isCompleted = true;
        
        if (anim != null)
        {
            anim.SetTrigger("Completed");
        }

        if (UIMissions.instance != null)
            UIMissions.instance.OnPlatformCompleted();

        if (uiDryPlatform != null)
        {
            uiDryPlatform.gameObject.SetActive(false);
        }

        if (platformRenderer != null && completedMaterial != null && originalMaterial != null)
        {
            platformRenderer.material = completedMaterial;
            
            if (completedParticle != null)
            {
                ParticleSystem p = Instantiate(completedParticle, transform.position, Quaternion.Euler(-90, 0, 0));
                p.Play();
            }
        }
    }
}
