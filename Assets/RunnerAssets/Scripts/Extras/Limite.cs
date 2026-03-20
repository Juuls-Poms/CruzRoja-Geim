using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Limite : MonoBehaviour
{
    public static event Action EventoSolicitudNuevoBloque;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bloque"))
        {
            EventoSolicitudNuevoBloque?.Invoke();
            // USER REQUEST: Since we are not pooling anymore, destroy the block to free memory.
            Destroy(other.gameObject);
        }
    }
}
