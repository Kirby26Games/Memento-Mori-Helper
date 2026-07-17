using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Muestra el historial de mensajes de RegistroDeConsolaDelJuego, pegado
// abajo (como un chat): con pocos mensajes quedan al fondo del contenedor,
// no arriba con hueco vacio debajo. Cada mensaje nuevo instancia una fila
// mientras no se alcanzo el maximo; a partir de ahi, la fila mas antigua se
// recicla y se manda al final con SetAsLastSibling, en vez de instanciar o
// destruir mas.
public class PanelDeRegistroDeConsola : MonoBehaviour
{
    [Header("Referencias de la interfaz")]
    [SerializeField] private Transform contenedorDeLineas;
    [SerializeField] private TMP_Text prefabDeLinea;
    [SerializeField] private ScrollRect scrollDeRegistro;

    [Header("Configuración")]
    [SerializeField] private int cantidadMaximaDeLineas = 100;
    [SerializeField] private bool incluirMarcaDeTiempo = true;

    // De la mas antigua a la mas nueva.
    private readonly Queue<TMP_Text> filas = new Queue<TMP_Text>();

    private void Awake()
    {
        if (contenedorDeLineas == null || prefabDeLinea == null)
        {
            Debug.LogError("PanelDeRegistroDeConsola necesita 'contenedorDeLineas' y 'prefabDeLinea' asignados en el inspector.");
            return;
        }

        VerticalLayoutGroup layout = contenedorDeLineas.GetComponent<VerticalLayoutGroup>();
        if (layout != null)
            layout.childAlignment = TextAnchor.LowerLeft;
    }

    private void OnEnable()
    {
        RegistroDeConsolaDelJuego.MensajeRegistrado += MostrarMensaje;
    }

    private void OnDisable()
    {
        RegistroDeConsolaDelJuego.MensajeRegistrado -= MostrarMensaje;
    }

    private void MostrarMensaje(string mensaje)
    {
        TMP_Text fila = ObtenerFilaParaElMensajeNuevo();
        fila.text = incluirMarcaDeTiempo ? $"[{System.DateTime.Now:HH:mm:ss}] {mensaje}" : mensaje;
        fila.transform.SetAsLastSibling();
        filas.Enqueue(fila);

        DesplazarAlFinal();
    }

    private TMP_Text ObtenerFilaParaElMensajeNuevo()
    {
        if (filas.Count < cantidadMaximaDeLineas)
        {
            TMP_Text nueva = Instantiate(prefabDeLinea, contenedorDeLineas);
            nueva.enableWordWrapping = false;
            nueva.overflowMode = TextOverflowModes.Overflow;
            nueva.alignment = TextAlignmentOptions.TopLeft;
            return nueva;
        }

        return filas.Dequeue();
    }

    private void DesplazarAlFinal()
    {
        if (scrollDeRegistro == null)
            return;

        Canvas.ForceUpdateCanvases();
        scrollDeRegistro.verticalNormalizedPosition = 0f;
    }

    public void Limpiar()
    {
        foreach (TMP_Text fila in filas)
            Destroy(fila.gameObject);

        filas.Clear();
    }
}
