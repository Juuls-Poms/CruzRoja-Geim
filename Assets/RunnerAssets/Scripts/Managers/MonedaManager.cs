using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonedaManager : Singleton<MonedaManager>
{
    public int MonedasTotales { get; private set; }
    private string MONEDAS_KEY = "MIS_MONEDAS";

    protected override void Awake()
    {
        base.Awake();
        // Load the main wallet
        MonedasTotales = PlayerPrefs.GetInt(MONEDAS_KEY, 0);

        // Migrate old 'Coins' key from the runner system if present
        int legacyCoins = PlayerPrefs.GetInt("Coins", 0);
        if (legacyCoins > 0)
        {
            MonedasTotales += legacyCoins;
            PlayerPrefs.SetInt(MONEDAS_KEY, MonedasTotales);
            PlayerPrefs.DeleteKey("Coins"); // Remove old key to avoid double-counting
            PlayerPrefs.Save();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            AñadirMonedas(1);
        }
    }

    public void AñadirMonedas(int cantidad)
    {
        MonedasTotales += cantidad;
        PlayerPrefs.SetInt(MONEDAS_KEY, MonedasTotales);
        PlayerPrefs.Save();
    }

    public void GastarMonedas(int cantidad)
    {
        if (MonedasTotales >= cantidad)
        {
            MonedasTotales -= cantidad;
            PlayerPrefs.SetInt(MONEDAS_KEY, MonedasTotales);
            PlayerPrefs.Save();
        }
    }

    public void ResetearMonedas()
    {
        MonedasTotales = 0;
        PlayerPrefs.SetInt(MONEDAS_KEY, 0);
        PlayerPrefs.Save();
    }
}
