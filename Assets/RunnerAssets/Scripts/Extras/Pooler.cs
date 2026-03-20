using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pooler : MonoBehaviour
{
    [SerializeField] private string nombreDelPooler;
    [SerializeField] private GameObject[] objsPorCrear;
    [SerializeField] private int cantidadPorObjeto;

    private List<GameObject> instanciasCreadas = new List<GameObject>();
    private GameObject contenedorPooler;

    private void Awake()
    {
        contenedorPooler = new GameObject($"Pooler - {nombreDelPooler}");
        CrearPooler();
    }

    private void CrearPooler()
    {
        // USER REQUEST: Do not preload instances. We will instantiate them on the fly.
    }

    private GameObject AñadirInstancia(GameObject obj)
    {
        GameObject nuevoObj = Instantiate(obj, contenedorPooler.transform);
        nuevoObj.name = obj.name;
        nuevoObj.SetActive(false);
        return nuevoObj;
    }

    public GameObject ObtenerInstanciaDelPooler(string nombre)
    {
        // USER REQUEST: Do not pool/recycle anymore.
        // Always instantiate a brand new block from the prefab list.
        for (int i = 0; i < objsPorCrear.Length; i++)
        {
            if (objsPorCrear[i].name == nombre)
            {
                GameObject nuevoObj = AñadirInstancia(objsPorCrear[i]);
                return nuevoObj;
            }
        }

        return null;
    }

    public GameObject ObtenerInstanciaDelPooler()
    {
        // Fallback (rarely used randomly without name)
        if (objsPorCrear.Length > 0)
        {
            return AñadirInstancia(objsPorCrear[UnityEngine.Random.Range(0, objsPorCrear.Length)]);
        }
        return null;
    }
}