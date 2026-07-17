using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.ApiInterface;
using MessagePack;

// Cliente HTTP para la API del juego: cabeceras fijas, rotación de token de
// acceso por servidor, y serialización en MessagePack.
public class ApiCliente
{
    private readonly HttpClient clienteDeHttp;

    // El auth-host y cada servidor de mundo mantienen sesiones independientes,
    // por eso el token se guarda por servidor en vez de en una sola cabecera.
    private readonly Dictionary<string, string> tokenDeAccesoPorServidor = new Dictionary<string, string>();

    // Version de los datos maestros (tablas de items, equipo, textos), la
    // reporta el servidor en cada respuesta. Hace falta para descargar el
    // archivo correcto de cada tabla maestra.
    public string VersionDeDatosMaestros { get; private set; }

    // Cabecera HTTP estandar "Date" de la ultima respuesta: dia de calendario
    // real del servidor. El reloj local del dispositivo (o UTC sin mas) puede
    // no coincidir con el dia que el servidor usa para el login diario,
    // reportando "ya reclamado" cuando en realidad todavia no se reclamo el
    // dia de hoy segun el servidor.
    public DateTimeOffset? FechaDelServidor { get; private set; }

    public ApiCliente(string versionDeLaAplicacion)
    {
        clienteDeHttp = new HttpClient();
        clienteDeHttp.DefaultRequestHeaders.Add("ortegaappversion", versionDeLaAplicacion);
        clienteDeHttp.DefaultRequestHeaders.Add("ortegadevicetype", "2");
        clienteDeHttp.DefaultRequestHeaders.Add("ortegauuid", Guid.NewGuid().ToString("N"));
        clienteDeHttp.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
        clienteDeHttp.DefaultRequestHeaders.UserAgent.ParseAdd("BestHTTP/2 v2.3.0");
    }

    public async Task<TRespuesta> Post<TSolicitud, TRespuesta>(TSolicitud solicitud, string urlBaseDelServidor)
        where TSolicitud : ApiRequestBase
        where TRespuesta : ApiResponseBase
    {
        OrtegaAuthAttribute atributoDeAutenticacion = (OrtegaAuthAttribute)typeof(TSolicitud)
            .GetCustomAttributes(typeof(OrtegaAuthAttribute), false)
            .FirstOrDefault();
        OrtegaApiAttribute atributoDeApi = (OrtegaApiAttribute)typeof(TSolicitud)
            .GetCustomAttributes(typeof(OrtegaApiAttribute), false)
            .FirstOrDefault();
        string ruta = atributoDeAutenticacion?.Uri ?? atributoDeApi?.Uri
            ?? throw new InvalidOperationException("La solicitud no tiene un atributo de ruta.");

        string identificadorDelServidor = ObtenerIdentificadorDelServidor(urlBaseDelServidor);
        Uri direccionCompleta = new Uri(new Uri(urlBaseDelServidor), ruta);
        byte[] cuerpoSerializado = MessagePackSerializer.Serialize(solicitud);

        using HttpRequestMessage mensajeDeSolicitud = new HttpRequestMessage(HttpMethod.Post, direccionCompleta);
        mensajeDeSolicitud.Content = new ByteArrayContent(cuerpoSerializado);
        mensajeDeSolicitud.Content.Headers.Add("content-type", "application/json; charset=UTF-8");

        string tokenActual = tokenDeAccesoPorServidor.TryGetValue(identificadorDelServidor, out string valorGuardado)
            ? valorGuardado
            : "";
        mensajeDeSolicitud.Headers.Add("ortegaaccesstoken", tokenActual);

        using HttpResponseMessage mensajeDeRespuesta = await clienteDeHttp.SendAsync(mensajeDeSolicitud);

        if (mensajeDeRespuesta.Headers.Date.HasValue)
            FechaDelServidor = mensajeDeRespuesta.Headers.Date.Value;

        if (mensajeDeRespuesta.Headers.TryGetValues("orteganextaccesstoken", out IEnumerable<string> cabecerasDeToken))
        {
            string tokenNuevo = cabecerasDeToken.FirstOrDefault();
            if (!string.IsNullOrEmpty(tokenNuevo))
                tokenDeAccesoPorServidor[identificadorDelServidor] = tokenNuevo;
        }

        if (mensajeDeRespuesta.Headers.TryGetValues("ortegamasterversion", out IEnumerable<string> cabecerasDeVersion))
        {
            string versionNueva = cabecerasDeVersion.FirstOrDefault();
            if (!string.IsNullOrEmpty(versionNueva))
                VersionDeDatosMaestros = versionNueva;
        }

        if (!mensajeDeRespuesta.IsSuccessStatusCode)
            throw new InvalidOperationException($"HTTP {(int)mensajeDeRespuesta.StatusCode}: {mensajeDeRespuesta.ReasonPhrase}");

        await using Stream flujoDeRespuesta = await mensajeDeRespuesta.Content.ReadAsStreamAsync();

        if (mensajeDeRespuesta.Headers.TryGetValues("ortegastatuscode", out IEnumerable<string> cabecerasDeEstado))
        {
            string codigoDeEstado = cabecerasDeEstado.FirstOrDefault() ?? "";
            if (codigoDeEstado != "0")
            {
                ApiErrorResponse error = MessagePackSerializer.Deserialize<ApiErrorResponse>(flujoDeRespuesta);
                throw new ExcepcionDeErrorDelServidor(error.ErrorCode);
            }
        }

        return MessagePackSerializer.Deserialize<TRespuesta>(flujoDeRespuesta);
    }

    // Debe llamarse antes de un login de entrada a un servidor (por ejemplo
    // user/loginPlayer): un token viejo de ese mismo servidor invalida el login.
    public void OlvidarTokenDelServidor(string urlBaseDelServidor)
    {
        tokenDeAccesoPorServidor.Remove(ObtenerIdentificadorDelServidor(urlBaseDelServidor));
    }

    private static string ObtenerIdentificadorDelServidor(string urlBaseDelServidor)
    {
        return new Uri(urlBaseDelServidor).GetLeftPart(UriPartial.Authority);
    }

    public static async Task<string> ConseguirVersionDelJuego()
    {
        using HttpClient clienteParaLaVersion = new HttpClient();
        string html = await clienteParaLaVersion.GetStringAsync("https://mememori-game.com/apps/vars.js");
        System.Text.RegularExpressions.Match coincidencia = System.Text.RegularExpressions.Regex.Match(
            html, @"/apps/mementomori_(?<version>\d+\.\d+\.\d+)\.apk");
        if (!coincidencia.Success)
            throw new InvalidOperationException("No se pudo determinar la versión actual del juego.");
        return coincidencia.Groups["version"].Value;
    }
}
