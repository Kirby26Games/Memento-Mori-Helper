using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.ApiInterface.Friend;
using MementoMori.Ortega.Share.Data.Player;
using MementoMori.Ortega.Share.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class ResultadoGestionDeAmigos
{
    public List<string> AmigosEliminadosPorInactividad { get; set; } = new List<string>();
    public int SolicitudesEnviadas { get; set; }
    public int SolicitudesAceptadas { get; set; }
}

// Mantenimiento de la lista de amigos: elimina a los inactivos, acepta
// solicitudes entrantes y envia solicitudes nuevas, respetando el limite de
// amigos del juego (OrtegaConst.Friend.MaxFriendNum).
public class ServicioGestionDeAmigos
{
    private static readonly TimeSpan TiempoMaximoSinEntrar = TimeSpan.FromDays(7);

    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioGestionDeAmigos(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    private Task<GetPlayerInfoListResponse> ConsultarAmigos(FriendInfoType tipo)
    {
        return clienteDeApi.Post<GetPlayerInfoListRequest, GetPlayerInfoListResponse>(
            new GetPlayerInfoListRequest { FriendInfoType = tipo, LanguageType = LanguageType.enUS }, urlServidorDelMundo);
    }

    public async Task<ResultadoGestionDeAmigos> GestionarAmigos()
    {
        ResultadoGestionDeAmigos resultado = new ResultadoGestionDeAmigos();

        GetPlayerInfoListResponse listaDeAmigos = await ConsultarAmigos(FriendInfoType.Friend);
        List<PlayerInfo> amigosInactivos = (listaDeAmigos.PlayerInfoList ?? new List<PlayerInfo>())
            .Where(amigo => amigo.LastLoginTime > TiempoMaximoSinEntrar)
            .ToList();

        foreach (PlayerInfo amigo in amigosInactivos)
        {
            await clienteDeApi.Post<RemoveFriendRequest, RemoveFriendResponse>(
                new RemoveFriendRequest { TargetPlayerId = amigo.PlayerId }, urlServidorDelMundo);
            resultado.AmigosEliminadosPorInactividad.Add(amigo.PlayerName);
        }

        int cantidadDeAmigosActual = listaDeAmigos.FriendNum - amigosInactivos.Count;
        bool hayHuecosLibres = cantidadDeAmigosActual < OrtegaConst.Friend.MaxFriendNum;

        if (hayHuecosLibres)
        {
            GetPlayerInfoListResponse recomendados = await ConsultarAmigos(FriendInfoType.Recommend);
            List<long> candidatos = (recomendados.PlayerInfoList ?? new List<PlayerInfo>())
                .Select(jugador => jugador.PlayerId)
                .ToList();

            if (candidatos.Count > 0)
            {
                BulkApplyFriendsResponse respuestaDeSolicitudes = await clienteDeApi
                    .Post<BulkApplyFriendsRequest, BulkApplyFriendsResponse>(
                        new BulkApplyFriendsRequest { TargetPlayerIdList = candidatos }, urlServidorDelMundo);

                resultado.SolicitudesEnviadas = respuestaDeSolicitudes.AppliedPlayerIdList?.Count ?? 0;
            }
        }

        if (hayHuecosLibres)
        {
            GetPlayerInfoListResponse pendientes = await ConsultarAmigos(FriendInfoType.ApprovalPending);
            int cantidadPendientes = pendientes.PlayerInfoList?.Count ?? 0;

            if (cantidadPendientes > 0)
            {
                ReplyAllFriendResponse respuestaDeAceptacion = await clienteDeApi
                    .Post<ReplyAllFriendRequest, ReplyAllFriendResponse>(
                        new ReplyAllFriendRequest { IsApproval = true }, urlServidorDelMundo);

                resultado.SolicitudesAceptadas = respuestaDeAceptacion.ProcessedNum;
            }
        }

        return resultado;
    }
}
