using Grpc.Core;
using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data;
using MementoMori.Ortega.Share.Data.ApiInterface.Auth;
using MementoMori.Ortega.Share.Data.ApiInterface.User;
using MementoMori.Ortega.Share.Data.Auth;
using MementoMori.Ortega.Share.Master.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Login de la cuenta de la aplicación y entrada a un mundo concreto. Una
// cuenta (CuentaJuego) puede tener varios personajes/mundos (PlayerDataInfo).
// Al entrar a un mundo se instancian los servicios de recompensas de ese mundo.
public class SesionDeJuego
{
    public const string UrlBaseDeAutenticacion = "https://prd1-auth.mememori-boi.com/api/";
    private const string VersionDelSistemaOperativo = "Android OS 13 / API-33 (TKQ1.220829.002/V14.0.12.0.TLACNXM)";
    private const string NombreDelModeloDeDispositivo = "Xiaomi 2203121C";
    private const string TokenDelDispositivo = "";

    private readonly ApiCliente clienteDeApi;
    private readonly CuentaJuego cuenta;
    private readonly string versionDeLaAplicacion;
    private LoginRequest ultimaSolicitudDeLogin;
    private Channel canalMagicOnion;

    public List<PlayerDataInfo> Mundos { get; private set; } = new List<PlayerDataInfo>();
    public UserSyncData DatosDeUsuarioActual { get; private set; }
    public string UrlServidorDelMundoActual { get; private set; }
    public string TokenDeMagicOnion { get; private set; }
    public long IdDeJugadorActual { get; private set; }

    // Diferencia horaria del grupo de servidores del mundo actual respecto a
    // UTC (TimeServerMB.DifferenceDateTimeFromUtc), igual que TimeManager.DiffFromUtc
    // en el original. El dia de calendario que usan cosas como el login diario
    // o el vencimiento de misiones de Fountain of Prayers es el de ESTE reloj,
    // no el UTC puro ni el reloj local del dispositivo.
    public TimeSpan DiferenciaHorariaDelMundo { get; private set; }

    public DateTimeOffset AhoraSegunElServidor() => DateTimeOffset.UtcNow + DiferenciaHorariaDelMundo;

    public ServicioRecompensaLoginDiario RecompensaLoginDiario { get; private set; }
    public ServicioTemasSemanales TemasSemanales { get; private set; }
    public ServicioRecompensaVip RecompensaVip { get; private set; }
    public ServicioBoostMensual BoostMensual { get; private set; }
    public ServicioRecompensaAutoBatalla RecompensaAutoBatalla { get; private set; }
    public ServicioPuntosDeAmigos PuntosDeAmigos { get; private set; }
    public ServicioBuzonDeRegalos BuzonDeRegalos { get; private set; }
    public ServicioGestionDeAmigos GestionDeAmigos { get; private set; }
    public ServicioGuild Guild { get; private set; }
    public ServicioBatallaRapidaDeJefe BatallaRapidaDeJefe { get; private set; }
    public ServicioAutoBatallaGratuita AutoBatallaGratuita { get; private set; }
    public ServicioFuenteDeOraciones FuenteDeOraciones { get; private set; }
    public ServicioCuevaDelEspacioTiempo CuevaDelEspacioTiempo { get; private set; }
    public ServicioReapTorreInfinita ReapTorreInfinita { get; private set; }
    public ServicioBattleLeague BattleLeague { get; private set; }
    public ServicioTempleDeIlusiones TempleDeIlusiones { get; private set; }
    public ServicioAwakenAll AwakenAll { get; private set; }
    public ServicioRankings Rankings { get; private set; }
    public ServicioMemories Memories { get; private set; }
    public ServicioMisiones Misiones { get; private set; }
    public ServicioCombateContinuoDeJefe CombateContinuoDeJefe { get; private set; }
    public ServicioCombateContinuoDeTorre CombateContinuoDeTorre { get; private set; }
    public ServicioSmeltAll SmeltAll { get; private set; }

    public SesionDeJuego(CuentaJuego cuenta, string versionDeLaAplicacion)
    {
        this.cuenta = cuenta;
        this.versionDeLaAplicacion = versionDeLaAplicacion;
        clienteDeApi = new ApiCliente(versionDeLaAplicacion);
    }

    // Paso 1: login de la cuenta de la aplicación. Devuelve la lista de
    // mundos/personajes disponibles para esa cuenta.
    public async Task<List<PlayerDataInfo>> IniciarSesionDeLaAplicacion()
    {
        ultimaSolicitudDeLogin = new LoginRequest
        {
            ClientKey = cuenta.ClaveDeCliente,
            DeviceToken = TokenDelDispositivo,
            AppVersion = versionDeLaAplicacion,
            OSVersion = VersionDelSistemaOperativo,
            ModelName = NombreDelModeloDeDispositivo,
            AdverisementId = Guid.NewGuid().ToString("D"),
            UserId = cuenta.ID
        };
        Mundos = await ActualizarMundos();
        return Mundos;
    }

    private async Task<List<PlayerDataInfo>> ActualizarMundos()
    {
        LoginResponse respuesta = await clienteDeApi.Post<LoginRequest, LoginResponse>(ultimaSolicitudDeLogin, UrlBaseDeAutenticacion);
        return respuesta.PlayerDataInfoList.OrderByDescending(mundo => mundo.LastLoginTime).ToList();
    }

    // Paso 2: entra en el mundo elegido, trae los datos del personaje, y arma
    // los servicios de recompensas para ese mundo.
    //
    // PlayerDataInfo.Password es una credencial de un solo uso que se renueva
    // en cada auth/login: por eso aca se repite el login antes de entrar, en
    // vez de reutilizar la contraseña ya usada en un login/mundo anterior de
    // esta misma sesion (eso es lo que causaba "UserFailedAuthentication" al
    // reentrar a un mundo ya visitado).
    public async Task<UserSyncData> EntrarAlMundo(PlayerDataInfo mundo)
    {
        Mundos = await ActualizarMundos();
        PlayerDataInfo mundoConCredencialVigente = Mundos.First(m => m.WorldId == mundo.WorldId);

        GetServerHostResponse respuestaDelServidor = await clienteDeApi.Post<GetServerHostRequest, GetServerHostResponse>(
            new GetServerHostRequest { WorldId = mundoConCredencialVigente.WorldId }, UrlBaseDeAutenticacion);
        UrlServidorDelMundoActual = respuestaDelServidor.ApiHost;

        // Igual que SetTimeServerMb() en el original: el id del grupo horario
        // es WorldId / 1000. Sin datos maestros cargados no hay forma de
        // saberlo, y UTC puro es la mejor aproximacion disponible en ese caso.
        long idDeGrupoHorario = mundoConCredencialVigente.WorldId / 1000;
        TimeServerMB grupoHorario = ServicioDatosMaestros.Cargados ? Masters.TimeServerTable.GetById(idDeGrupoHorario) : null;
        DiferenciaHorariaDelMundo = grupoHorario != null ? TimeSpan.Parse(grupoHorario.DifferenceDateTimeFromUtc) : TimeSpan.Zero;

        // Igual que SetServerHost() en el original: el canal de MagicOnion se
        // crea una unica vez por entrada al mundo y se reutiliza durante toda
        // la sesion, en vez de crear uno nuevo (y destruirlo) en cada intento
        // de Temple of Illusions.
        //
        // Se usa Grpc.Core (Channel + SslCredentials), no Grpc.Net.Client: al
        // decompilar el juego real se confirmo que es la libreria que
        // realmente usa (MagicOnionManager/GrpcChannelx del paquete
        // MagicOnion.Unity), no la gestionada.
        if (canalMagicOnion != null)
            _ = canalMagicOnion.ShutdownAsync();
        canalMagicOnion = new Channel(respuestaDelServidor.MagicOnionHost, respuestaDelServidor.MagicOnionPort, new SslCredentials());

        clienteDeApi.OlvidarTokenDelServidor(UrlServidorDelMundoActual);

        LoginPlayerResponse respuestaDeLoginDeJugador = await clienteDeApi.Post<LoginPlayerRequest, LoginPlayerResponse>(
            new LoginPlayerRequest { PlayerId = mundoConCredencialVigente.PlayerId, Password = mundoConCredencialVigente.Password },
            UrlServidorDelMundoActual);
        TokenDeMagicOnion = respuestaDeLoginDeJugador.AuthTokenOfMagicOnion;
        IdDeJugadorActual = mundoConCredencialVigente.PlayerId;

        GetUserDataResponse respuestaDeDatos = await clienteDeApi.Post<GetUserDataRequest, GetUserDataResponse>(
            new GetUserDataRequest(), UrlServidorDelMundoActual);
        DatosDeUsuarioActual = respuestaDeDatos.UserSyncData;

        RecompensaLoginDiario = new ServicioRecompensaLoginDiario(clienteDeApi, UrlServidorDelMundoActual, DiferenciaHorariaDelMundo);
        TemasSemanales = new ServicioTemasSemanales(clienteDeApi, UrlServidorDelMundoActual);
        RecompensaVip = new ServicioRecompensaVip(clienteDeApi, UrlServidorDelMundoActual);
        BoostMensual = new ServicioBoostMensual(clienteDeApi, UrlServidorDelMundoActual);
        RecompensaAutoBatalla = new ServicioRecompensaAutoBatalla(clienteDeApi, UrlServidorDelMundoActual);
        PuntosDeAmigos = new ServicioPuntosDeAmigos(clienteDeApi, UrlServidorDelMundoActual);
        BuzonDeRegalos = new ServicioBuzonDeRegalos(clienteDeApi, UrlServidorDelMundoActual);
        GestionDeAmigos = new ServicioGestionDeAmigos(clienteDeApi, UrlServidorDelMundoActual);
        Guild = new ServicioGuild(clienteDeApi, UrlServidorDelMundoActual);
        BatallaRapidaDeJefe = new ServicioBatallaRapidaDeJefe(clienteDeApi, UrlServidorDelMundoActual);
        AutoBatallaGratuita = new ServicioAutoBatallaGratuita(clienteDeApi, UrlServidorDelMundoActual);
        FuenteDeOraciones = new ServicioFuenteDeOraciones(clienteDeApi, UrlServidorDelMundoActual, DiferenciaHorariaDelMundo);
        CuevaDelEspacioTiempo = new ServicioCuevaDelEspacioTiempo(clienteDeApi, UrlServidorDelMundoActual);
        ReapTorreInfinita = new ServicioReapTorreInfinita(clienteDeApi, UrlServidorDelMundoActual);
        BattleLeague = new ServicioBattleLeague(clienteDeApi, UrlServidorDelMundoActual);
        TempleDeIlusiones = new ServicioTempleDeIlusiones(clienteDeApi, UrlServidorDelMundoActual, canalMagicOnion, IdDeJugadorActual, TokenDeMagicOnion);
        AwakenAll = new ServicioAwakenAll(clienteDeApi, UrlServidorDelMundoActual);
        Rankings = new ServicioRankings(clienteDeApi, UrlServidorDelMundoActual);
        Memories = new ServicioMemories(clienteDeApi, UrlServidorDelMundoActual);
        Misiones = new ServicioMisiones(clienteDeApi, UrlServidorDelMundoActual);
        CombateContinuoDeJefe = new ServicioCombateContinuoDeJefe(clienteDeApi, UrlServidorDelMundoActual);
        CombateContinuoDeTorre = new ServicioCombateContinuoDeTorre(clienteDeApi, UrlServidorDelMundoActual);
        SmeltAll = new ServicioSmeltAll(clienteDeApi, UrlServidorDelMundoActual);

        return DatosDeUsuarioActual;
    }
}
