using Grpc.Core;
using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Data.LocalRaid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiLocalRaid = MementoMori.Ortega.Share.Data.ApiInterface.LocalRaid;
using ApiRanking = MementoMori.Ortega.Share.Data.ApiInterface.Ranking;

public class ResultadoTempleDeIlusiones
{
    public bool BatallaIniciada { get; set; }
    public bool Victoria { get; set; }
    public List<UserItem> Objetos { get; set; } = new List<UserItem>();
    public string MensajeDeError { get; set; }
    public bool SinIntentosRestantes { get; set; }
}

// Temple of Illusions (Phantom Temple / LocalRaid): a diferencia del resto
// de funciones, este contenido usa una conexion en tiempo real (MagicOnion,
// gRPC por streaming) en vez de HTTP simple. Se crea una sala propia (sin
// unirse a la de otro jugador), se espera unos segundos a que el servidor la
// confirme, y se fuerza el inicio de la batalla en solitario, igual que hace
// el "create room" del original.
//
// El canal gRPC (Grpc.Core.Channel) lo crea y mantiene SesionDeJuego una
// unica vez por entrada al mundo, igual que SetServerHost() en el original:
// esta clase solo lo recibe y lo usa. El original tambien reintenta la
// conexion varias veces antes de rendirse (ver AutoLocalRaid en el
// original), porque el primer intento puede fallar o tardar; aca se replica
// ese mismo reintento.
public class ServicioTempleDeIlusiones
{
    // Mismo tiempo de espera que usa el original antes de forzar el inicio.
    private const int SegundosDeEsperaAntesDeForzarInicio = 2;
    private const int LimiteDeSegundosDeSondeo = 30;
    // Con el canal ya funcionando, una conexion sana tarda segundos, no
    // decenas de segundos: estos limites eran deliberadamente generosos
    // mientras la conexion en si no funcionaba, ahora sobra margen de sobra
    // con bastante menos.
    private const int MaximoIntentosDeConexion = 3;
    private const int LimiteDeSegundosPorIntentoDeConexion = 10;
    // Techo absoluto de toda la operacion (una sala): ni siquiera hace falta
    // acertar donde exactamente se puede colgar la conexion en tiempo real,
    // esto garantiza que el boton se libera si o si.
    private const int LimiteTotalDeSegundos = 90;
    // Igual que LimiteDeVueltasDeSeguridad en ServicioBattleLeague: cota
    // dura para no repetir indefinidamente si el servidor tuviera un fallo
    // que siempre deja BatallaIniciada en true sin gastar intentos reales.
    private const int LimiteDeSalasDeSeguridad = 20;

    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;
    private readonly Channel canal;
    private readonly long idDeJugador;
    private readonly string tokenDeMagicOnion;

    public ServicioTempleDeIlusiones(ApiCliente clienteDeApi, string urlServidorDelMundo, Channel canal, long idDeJugador, string tokenDeMagicOnion)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
        this.canal = canal;
        this.idDeJugador = idDeJugador;
        this.tokenDeMagicOnion = tokenDeMagicOnion;
    }

    // Juega salas seguidas mientras el intento anterior haya llegado a
    // iniciar la batalla (victoria o derrota): en cuanto un intento no
    // arranca batalla (sin intentos restantes, sala rechazada, fallo de
    // conexion) se detiene, igual que el resto de secciones de "reap" se
    // detienen al primer intento sin recompensa.
    //
    // "informar" reporta el avance de la sala en curso (Creando sala,
    // Iniciando combate) y "alTerminarSala" se llama justo al terminar cada
    // sala, antes de empezar la siguiente: asi quien llama puede mostrar
    // cada sala completa (incluidas sus recompensas) en el momento en que
    // ocurre, en vez de recibir todo junto al final.
    public async Task JugarHastaAgotarIntentos(Action<string> informar, Action<ResultadoTempleDeIlusiones> alTerminarSala)
    {
        ResultadoTempleDeIlusiones resultado;
        int salasJugadas = 0;

        do
        {
            resultado = await JugarUnaSala(informar);
            alTerminarSala(resultado);
            salasJugadas++;
        }
        while (resultado.BatallaIniciada && salasJugadas < LimiteDeSalasDeSeguridad);
    }

    // Envoltorio de seguridad: sin importar en que paso interno se cuelgue la
    // conexion en tiempo real, este limite total garantiza que el metodo
    // devuelve el control y libera los botones de la interfaz de todas formas.
    private async Task<ResultadoTempleDeIlusiones> JugarUnaSala(Action<string> informar)
    {
        Task<ResultadoTempleDeIlusiones> operacion = JugarUnaSalaInterno(informar);
        Task finalizada = await Task.WhenAny(operacion, Task.Delay(TimeSpan.FromSeconds(LimiteTotalDeSegundos)));

        if (finalizada == operacion)
            return await operacion;

        return new ResultadoTempleDeIlusiones { MensajeDeError = "La operación tardó demasiado y se abandonó." };
    }

    private async Task<ResultadoTempleDeIlusiones> JugarUnaSalaInterno(Action<string> informar)
    {
        informar("Creando sala...");

        long? questId = await ElegirSalaMasAltaDentroDelLimite();
        if (questId == null)
            return new ResultadoTempleDeIlusiones { MensajeDeError = "No hay ninguna sala dentro del límite de poder de combate (BP x 1.5)." };

        ClienteMagicOnion cliente = await ConectarConReintentos();
        if (cliente == null)
            return new ResultadoTempleDeIlusiones { MensajeDeError = "No se pudo conectar al servidor en tiempo real." };

        await cliente.AbrirSalaAsync(questId.Value);

        if (!await EsperarHasta(() => cliente.SalaLista))
        {
            ResultadoTempleDeIlusiones resultadoDeSalaRechazada = ResultadoPorSalaNoConfirmada(cliente);
            await DesconectarConLimite(cliente);
            return resultadoDeSalaRechazada;
        }

        informar("Iniciando combate...");

        await Task.Delay(TimeSpan.FromSeconds(SegundosDeEsperaAntesDeForzarInicio));
        await ForzarInicioDeBatallaHastaConfirmar(cliente);
        await DesconectarConLimite(cliente);

        if (!cliente.BatallaIniciada)
        {
            return new ResultadoTempleDeIlusiones
            {
                MensajeDeError = cliente.UltimoError != null ? $"No se pudo iniciar la batalla: {cliente.UltimoError}." : "No se pudo iniciar la batalla a tiempo."
            };
        }

        return await ObtenerResultadoDeLaBatalla();
    }

    // Igual que el bucle de reintento de AutoLocalRaid en el original: llama
    // a Connect() y luego sondea el estado una vez por segundo hasta Ready
    // (o hasta agotar el tiempo del intento), en vez de esperar un resultado
    // directo de la conexion. El primer intento puede fallar o tardar, asi
    // que se reintenta varias veces (con un cliente nuevo cada vez,
    // reutilizando siempre el mismo canal) antes de rendirse.
    private async Task<ClienteMagicOnion> ConectarConReintentos()
    {
        for (int intento = 1; intento <= MaximoIntentosDeConexion; intento++)
        {
            ClienteMagicOnion cliente = new ClienteMagicOnion(canal, idDeJugador, tokenDeMagicOnion);
            Task conexion = cliente.Conectar();

            // Conectar() puede fallar (no solo colgarse): si la tarea termina
            // en fallo y nadie mira su excepcion, .NET la reporta luego como
            // "unobserved" en el finalizador. Este mismo patron (ContinueWith
            // en vez de try/catch) ya se usa en la carga de datos maestros
            // del arranque.
            int numeroDeIntento = intento;
            conexion.ContinueWith(
                tareaFallida => RegistroDeConsolaDelJuego.Error($"Temple of Illusions: intento de conexión {numeroDeIntento}/{MaximoIntentosDeConexion} falló: {tareaFallida.Exception.GetBaseException().Message}"),
                TaskContinuationOptions.OnlyOnFaulted);

            DateTime limiteDelIntento = DateTime.UtcNow.AddSeconds(LimiteDeSegundosPorIntentoDeConexion);
            while (cliente.Estado != EstadoDeClienteHub.Listo && !conexion.IsFaulted && DateTime.UtcNow < limiteDelIntento)
                await Task.Delay(1000);

            if (cliente.Estado == EstadoDeClienteHub.Listo)
                return cliente;

            await DesconectarConLimite(cliente);
        }

        return null;
    }

    // La sala mas alta (mas dificil) cuyo poder de combate recomendado no
    // supere el propio multiplicado por 1.5.
    private async Task<long?> ElegirSalaMasAltaDentroDelLimite()
    {
        ApiRanking.GetPlayerRankingResponse ranking = await clienteDeApi
            .Post<ApiRanking.GetPlayerRankingRequest, ApiRanking.GetPlayerRankingResponse>(new ApiRanking.GetPlayerRankingRequest(), urlServidorDelMundo);

        ApiLocalRaid.GetLocalRaidInfoResponse info = await clienteDeApi
            .Post<ApiLocalRaid.GetLocalRaidInfoRequest, ApiLocalRaid.GetLocalRaidInfoResponse>(new ApiLocalRaid.GetLocalRaidInfoRequest(), urlServidorDelMundo);

        long limiteDePotencia = (long)(ranking.BattlePower * 1.5);

        LocalRaidQuestInfo mision = (info.LocalRaidQuestInfos ?? new List<LocalRaidQuestInfo>())
            .Where(candidata => candidata.RecommendedBattlePower <= limiteDePotencia)
            .OrderByDescending(candidata => candidata.Level)
            .FirstOrDefault();

        return mision?.Id;
    }

    private static ResultadoTempleDeIlusiones ResultadoPorSalaNoConfirmada(ClienteMagicOnion cliente)
    {
        bool sinIntentos = cliente.UltimoError == ErrorCode.MagicOnionLocalRaidOpenRoomNoRemainingChallenges;
        if (sinIntentos)
            return new ResultadoTempleDeIlusiones { SinIntentosRestantes = true, MensajeDeError = "No hay más intentos." };

        string mensaje = cliente.UltimoError != null ? $"El servidor rechazó la sala: {cliente.UltimoError}." : "El servidor no confirmó la sala a tiempo.";
        return new ResultadoTempleDeIlusiones { MensajeDeError = mensaje };
    }

    // Reintenta forzar el inicio una vez por segundo (igual que el original)
    // hasta que el servidor confirme que la batalla arrancó o se agote el tiempo.
    private static async Task ForzarInicioDeBatallaHastaConfirmar(ClienteMagicOnion cliente)
    {
        DateTime limite = DateTime.UtcNow.AddSeconds(LimiteDeSegundosDeSondeo);
        while (!cliente.BatallaIniciada && DateTime.UtcNow < limite)
        {
            if (cliente.InfoDeSala?.IsReady ?? true)
                await cliente.ForzarInicioDeBatallaAsync();

            await Task.Delay(1000);
        }
    }

    private async Task<ResultadoTempleDeIlusiones> ObtenerResultadoDeLaBatalla()
    {
        await Task.Delay(2000);

        ApiLocalRaid.GetLocalRaidBattleResultResponse batalla = await clienteDeApi
            .Post<ApiLocalRaid.GetLocalRaidBattleResultRequest, ApiLocalRaid.GetLocalRaidBattleResultResponse>(new ApiLocalRaid.GetLocalRaidBattleResultRequest(), urlServidorDelMundo);

        return new ResultadoTempleDeIlusiones
        {
            BatallaIniciada = true,
            Victoria = batalla.BattleResult?.SimulationResult?.BattleEndInfo?.IsWinAttacker() ?? false,
            Objetos = (batalla.BattleRewardResult?.FixedItemList ?? new List<UserItem>())
                .Concat(batalla.BattleRewardResult?.DropItemList ?? new List<UserItem>())
                .ToList()
        };
    }

    private static async Task<bool> EsperarHasta(Func<bool> condicionCumplida)
    {
        DateTime limite = DateTime.UtcNow.AddSeconds(LimiteDeSegundosDeSondeo);
        while (!condicionCumplida() && DateTime.UtcNow < limite)
            await Task.Delay(1000);

        return condicionCumplida();
    }

    // Espera un cierre prolijo del cliente (no del canal, que es propiedad de
    // SesionDeJuego y vive durante toda la sesion), pero sin quedar atrapado
    // si la conexion quedo en un estado colgado (por ejemplo, autenticacion
    // que nunca recibio respuesta): fuerza a seguir adelante de todas formas
    // en vez de esperar indefinidamente.
    private static async Task DesconectarConLimite(ClienteMagicOnion cliente)
    {
        Task desconexion = cliente.DesconectarAsync();
        await Task.WhenAny(desconexion, Task.Delay(TimeSpan.FromSeconds(5)));
    }
}
