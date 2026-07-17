using Grpc.Core;
using MagicOnion.Client;
using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.LocalRaid;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.MagicOnionShare.Interfaces.Receiver;
using MementoMori.Ortega.Share.MagicOnionShare.Interfaces.Sender;
using MementoMori.Ortega.Share.MagicOnionShare.Request;
using MementoMori.Ortega.Share.MagicOnionShare.Response;
using System;
using System.Threading.Tasks;

// Igual que HubClientState en el original: el estado de la conexion de
// StreamingHub, para poder esperar a "Listo" en vez de adivinar con banderas
// sueltas.
public enum EstadoDeClienteHub
{
    Inactivo,
    Conectando,
    Autenticando,
    Listo,
    AutenticacionFallida,
    Desconectado
}

// Conexion en tiempo real (MagicOnion, gRPC por streaming) acotada a lo que
// necesita Temple of Illusions (Phantom Temple / LocalRaid): autenticar,
// crear una sala propia y forzar el inicio de la batalla. Usa Grpc.Core (no
// Grpc.Net.Client): decompilando el juego real se confirmo que es lo que
// usa MagicOnionManager/GrpcChannelx (paquete MagicOnion.Unity) para esta
// misma conexion, y que primero espera a Channel.ConnectAsync() antes de
// abrir el StreamingHub, cosa que Grpc.Net.Client no necesita pero Grpc.Core
// si. El resto de los callbacks de IOrtegaReceiver (chat, GVG en tiempo
// real) quedan sin usar porque ninguna otra funcion de este proyecto los
// necesita.
public class ClienteMagicOnion : IOrtegaReceiver
{
    private const int SegundosLimiteDeConexionDelCanal = 20;

    private readonly Channel canal;
    private readonly long idDeJugador;
    private readonly string tokenDeAutenticacion;
    private IOrtegaSender emisor;

    public EstadoDeClienteHub Estado { get; private set; } = EstadoDeClienteHub.Inactivo;
    public bool SalaLista { get; private set; }
    public bool BatallaIniciada { get; private set; }
    public LocalRaidPartyInfo InfoDeSala { get; private set; }
    public ErrorCode? UltimoError { get; private set; }

    public ClienteMagicOnion(Channel canal, long idDeJugador, string tokenDeAutenticacion)
    {
        this.canal = canal;
        this.idDeJugador = idDeJugador;
        this.tokenDeAutenticacion = tokenDeAutenticacion;
    }

    // Igual que BaseMagicOnionClient.Connect() en el original: conecta y
    // autentica, avanzando el estado en cada paso para que quien llama pueda
    // esperar a EstadoDeClienteHub.Listo en vez de sondear banderas sueltas.
    public async Task Conectar()
    {
        if (Estado == EstadoDeClienteHub.Listo)
            return;

        Estado = EstadoDeClienteHub.Conectando;

        // A diferencia de Grpc.Net.Client, Grpc.Core no conecta el canal de
        // forma perezosa en la primera llamada: hay que esperar
        // explicitamente a que llegue a Ready, igual que hace el juego real.
        await canal.ConnectAsync(DateTime.UtcNow.AddSeconds(SegundosLimiteDeConexionDelCanal));

        emisor = await StreamingHubClient.ConnectAsync<IOrtegaSender, IOrtegaReceiver>(canal, this);

        Estado = EstadoDeClienteHub.Autenticando;
        await emisor.AuthenticateAsync(new AuthenticateRequest { PlayerId = idDeJugador, AuthToken = tokenDeAutenticacion, DeviceType = DeviceType.Android });
    }

    public Task AbrirSalaAsync(long questId)
    {
        return emisor.OpenRoomAsync(new OpenRoomRequest { ConditionsType = LocalRaidRoomConditionsType.None, QuestId = questId, RequiredBattlePower = 0, Password = 0, IsAutoStart = true });
    }

    public Task ForzarInicioDeBatallaAsync()
    {
        return emisor.StartBattleAsync();
    }

    public async Task DesconectarAsync()
    {
        Estado = EstadoDeClienteHub.Desconectado;
        if (emisor == null)
            return;

        await emisor.DisposeAsync();
        await emisor.WaitForDisconnect();
    }

    void IOrtegaReceiver.OnAuthenticateSuccess() => Estado = EstadoDeClienteHub.Listo;

    void IOrtegaReceiver.OnError(ErrorCode errorCode) => UltimoError = errorCode;

    void IOrtegaReceiver.OnJoinRoom(OnJoinRoomResponse response)
    {
        InfoDeSala = response.LocalRaidPartyInfo;
        SalaLista = true;
    }

    void IOrtegaReceiver.OnUpdateRoom(OnUpdateRoomResponse response)
    {
        InfoDeSala = response.LocalRaidPartyInfo;
        SalaLista = true;
    }

    void IOrtegaReceiver.OnStartBattle() => BatallaIniciada = true;

    // Resto de callbacks de chat/GVG en tiempo real: ninguna otra funcion de
    // este proyecto los necesita, pero la interfaz obliga a implementarlos.
    void IOrtegaReceiver.OnDisbandRoom() { }
    void IOrtegaReceiver.OnGetRoomList(OnGetRoomListResponse response) { }
    void IOrtegaReceiver.OnInvite(OnInviteResponse response) { }
    void IOrtegaReceiver.OnLeaveRoom() { }
    void IOrtegaReceiver.OnLockRoom() { }
    void IOrtegaReceiver.OnRefuse() { }
    void IOrtegaReceiver.OnUpdatePartyCount(OnUpdatePartyCountResponse response) { }
    void IOrtegaReceiver.OnNoticePrivateMessage(OnNoticePrivateMessageResponse response) { }
    void IOrtegaReceiver.OnRemovedFromGuild() { }
    void IOrtegaReceiver.OnReceiveGuildChatLog(OnReceiveGuildChatLogResponse response) { }
    void IOrtegaReceiver.OnReceiveSvSChatLog(OnReceiveSvSChatLogResponse response) { }
    void IOrtegaReceiver.OnReceiveWorldChatLog(OnReceiveWorldChatLogResponse response) { }
    void IOrtegaReceiver.OnReceiveMessage(OnReceiveMessageResponse response) { }
    void IOrtegaReceiver.OnLocalGvgOpenBattleDialog(OnOpenBattleDialogResponse response) { }
    void IOrtegaReceiver.OnLocalGvgUpdateCastleParty(OnUpdateCastlePartyResponse response) { }
    void IOrtegaReceiver.OnLocalGvgEndCastleBattle(OnEndCastleBattleResponse response) { }
    void IOrtegaReceiver.OnLocalGvgUpdateMap(OnUpdateMapResponse response) { }
    void IOrtegaReceiver.OnLocalGvgUpdateDeployCharacter(OnUpdateDeployCharacterResponse response) { }
    void IOrtegaReceiver.OnLocalGvgAddOnlyReceiverParty(OnAddOnlyReceiverPartyResponse response) { }
    void IOrtegaReceiver.OnGlobalGvgOpenBattleDialog(OnOpenBattleDialogResponse response) { }
    void IOrtegaReceiver.OnGlobalGvgUpdateCastleParty(OnUpdateCastlePartyResponse response) { }
    void IOrtegaReceiver.OnGlobalGvgEndCastleBattle(OnEndCastleBattleResponse response) { }
    void IOrtegaReceiver.OnGlobalGvgUpdateMap(OnUpdateMapResponse response) { }
    void IOrtegaReceiver.OnGlobalGvgUpdateDeployCharacter(OnUpdateDeployCharacterResponse response) { }
    void IOrtegaReceiver.OnGlobalGvgAddOnlyReceiverParty(OnAddOnlyReceiverPartyResponse response) { }
}
