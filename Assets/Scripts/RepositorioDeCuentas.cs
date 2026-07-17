using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Guarda y carga la lista de cuentas de la aplicación en un archivo JSON local.
// JsonUtility no serializa listas en la raíz, por eso se envuelve en EstructuraDeCuentas.
public static class RepositorioDeCuentas
{
    private const string NombreDeArchivo = "Accounts.json";
    private static string RutaJuego;
    private static string RutaGuardado;

    public static void ActualizarRutas()
    {
        RutaJuego = Directory.GetCurrentDirectory();
        RutaGuardado = RutaJuego + "/Accounts/";
        CreacionDirectorios();
    }

    public static void CreacionDirectorios()
    {
        CrearDirectorio(RutaJuego);
        CrearDirectorio(RutaGuardado);
    }
    public static void CrearDirectorio(string nombre)
    {
        if (!Directory.Exists(nombre))
        {
            Directory.CreateDirectory(nombre);
        }
    }
    [Serializable]
    private class EstructuraDeCuentas
    {
        public List<CuentaJuego> Cuentas = new List<CuentaJuego>();
    }

    private static string RutaCuentas()
    {
        ActualizarRutas();
        return RutaGuardado + "AccountsFile"; ;
    }

    public static List<CuentaJuego> CargarCuentas()
    {
        if (!File.Exists(RutaCuentas()))
            return new List<CuentaJuego>();

        string json = File.ReadAllText(RutaCuentas());
        EstructuraDeCuentas estructura = JsonUtility.FromJson<EstructuraDeCuentas>(json);
        return estructura != null && estructura.Cuentas != null ? estructura.Cuentas : new List<CuentaJuego>();
    }

    public static void GuardarCuentas(List<CuentaJuego> cuentas)
    {
        EstructuraDeCuentas estructura = new EstructuraDeCuentas { Cuentas = cuentas };
        string json = JsonUtility.ToJson(estructura, true);
        File.WriteAllText(RutaCuentas(), json);
    }
}
