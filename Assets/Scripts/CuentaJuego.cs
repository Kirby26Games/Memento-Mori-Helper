// Representa una cuenta de la APP (no del mundo/personaje).
// Una sola cuenta de app puede tener varios personajes, uno por mundo.
[System.Serializable]
public class CuentaJuego
{
    public long ID;
    public string ClaveDeCliente;
    public string Nombre;
}
