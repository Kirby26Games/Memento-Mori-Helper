using MementoMori.Ortega.Share;
using System;

// Lleva el codigo de error tipado (no solo el texto) para que quien
// atrape la excepcion (unicamente IntentarReclamar en InterfazMenu) pueda
// reconocer casos conocidos como "sin intentos hoy" o "saldo insuficiente" y
// mostrar un aviso legible en vez del codigo crudo del servidor.
public class ExcepcionDeErrorDelServidor : Exception
{
    public ErrorCode Codigo { get; }

    public ExcepcionDeErrorDelServidor(ErrorCode codigo) : base($"Error del servidor. Código: {codigo}")
    {
        Codigo = codigo;
    }
}
