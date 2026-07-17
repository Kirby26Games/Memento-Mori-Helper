using UnityEngine;
using System;

// Punto central de mensajes de consola del juego. Info/Advertencia/Error
// llaman a Debug.Log/LogWarning/LogError, y ademas este archivo se suscribe
// a Application.logMessageReceived para reenviar CUALQUIER Debug.Log del
// proyecto (no solo los propios) al evento MensajeRegistrado, sin duplicar
// mensajes. Se reenvian tambien los LogType.Exception: una excepcion que se
// escapa sin capturar en algun punto de la cadena aparece con ese tipo, y
// ocultarla del panel del juego escondia errores reales, no solo ruido del motor.
public static class RegistroDeConsolaDelJuego
{
    public static event Action<string> MensajeRegistrado;

    public static void Info(string mensaje)
    {
        Debug.Log(mensaje);
    }

    public static void Advertencia(string mensaje)
    {
        Debug.LogWarning(mensaje);
    }

    public static void Error(string mensaje)
    {
        Debug.LogError(mensaje);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void SuscribirseALaConsolaDeUnity()
    {
        Application.logMessageReceived -= AlRecibirMensajeDeLaConsolaDeUnity;
        Application.logMessageReceived += AlRecibirMensajeDeLaConsolaDeUnity;
    }

    private static void AlRecibirMensajeDeLaConsolaDeUnity(string mensaje, string rastroDePila, LogType tipo)
    {
        string prefijo = tipo switch
        {
            LogType.Warning => "[Advertencia] ",
            LogType.Error => "[Error] ",
            LogType.Assert => "[Aserto] ",
            LogType.Exception => "[Excepcion] ",
            _ => ""
        };

        MensajeRegistrado?.Invoke(prefijo + mensaje);
    }
}
