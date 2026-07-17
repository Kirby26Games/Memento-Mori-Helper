using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.ApiInterface.Friend;
using MementoMori.Ortega.Share.Enums;
using System.Threading.Tasks;

public enum EstadoDePuntosDeAmigos
{
    SinAmigos,
    SinPuntosPendientes,
    MaximoDiarioAlcanzado,
    Recolectados
}

public class ResultadoPuntosDeAmigos
{
    public EstadoDePuntosDeAmigos Estado { get; set; }
    public int CantidadDeAmigosConPuntosPendientes { get; set; }
    public int PuntosRecibidosHoy { get; set; }
    public int MaximoDiario { get; set; }
}

// Recolecta los puntos de amistad pendientes de los amigos. El limite diario
// (MaxDailyReceiveFriendPoint) y los puntos por amigo (AcquisitionFriendPointPerFriend)
// son constantes reales del juego, definidas en OrtegaConst.Friend.
public class ServicioPuntosDeAmigos
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioPuntosDeAmigos(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<ResultadoPuntosDeAmigos> RecolectarPuntosPendientes()
    {
        GetPlayerInfoListResponse estado = await clienteDeApi
            .Post<GetPlayerInfoListRequest, GetPlayerInfoListResponse>(
                new GetPlayerInfoListRequest { FriendInfoType = FriendInfoType.Friend, LanguageType = LanguageType.enUS },
                urlServidorDelMundo);

        if (estado.FriendNum == 0)
            return new ResultadoPuntosDeAmigos { Estado = EstadoDePuntosDeAmigos.SinAmigos };

        if (estado.ReceivedFriendPointCount >= OrtegaConst.Friend.MaxDailyReceiveFriendPoint)
        {
            return new ResultadoPuntosDeAmigos
            {
                Estado = EstadoDePuntosDeAmigos.MaximoDiarioAlcanzado,
                PuntosRecibidosHoy = estado.ReceivedFriendPointCount,
                MaximoDiario = OrtegaConst.Friend.MaxDailyReceiveFriendPoint
            };
        }

        int cantidadConPuntosPendientes = estado.CanReceiveFriendPointPlayerIdList?.Count ?? 0;
        if (cantidadConPuntosPendientes == 0)
            return new ResultadoPuntosDeAmigos { Estado = EstadoDePuntosDeAmigos.SinPuntosPendientes };

        await clienteDeApi.Post<BulkTransferFriendPointRequest, BulkTransferFriendPointResponse>(
            new BulkTransferFriendPointRequest(), urlServidorDelMundo);

        return new ResultadoPuntosDeAmigos
        {
            Estado = EstadoDePuntosDeAmigos.Recolectados,
            CantidadDeAmigosConPuntosPendientes = cantidadConPuntosPendientes
        };
    }
}
