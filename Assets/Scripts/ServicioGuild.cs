using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.Battle.Result;
using MementoMori.Ortega.Share.Data.GuildRaid;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiGuild = MementoMori.Ortega.Share.Data.ApiInterface.Guild;
using ApiGuildRaid = MementoMori.Ortega.Share.Data.ApiInterface.GuildRaid;
using ApiLocalGvg = MementoMori.Ortega.Share.Data.ApiInterface.LocalGvg;
using ApiGlobalGvg = MementoMori.Ortega.Share.Data.ApiInterface.GlobalGvg;

public class ResultadoRecompensasDeGuerraDeGremio
{
    public List<UserItem> ObjetosDeGuildWars { get; set; } = new List<UserItem>();
    public List<UserItem> ObjetosDeWorldWars { get; set; } = new List<UserItem>();
}

public class ResultadoDeBatallaDeGuildRaid
{
    public GuildRaidBossType TipoDeJefe { get; set; }
    public bool Victoria { get; set; }
    public List<UserItem> Objetos { get; set; } = new List<UserItem>();
}

// Reclama las recompensas de guerra de gremio (Guild Wars y World Wars) y
// pelea contra todos los Guild Raid Boss abiertos. El limite de 2 desafios
// por jefe es una regla fija del juego (no viene en los datos maestros).
public class ServicioGuild
{
    // Tope real del juego cuando no hay datos maestros cargados para
    // consultar el bono de VIP (VipMB.MaxGuildRaidChallengeCount).
    private const int DesafiosMaximosPorJefePorDefecto = 2;

    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioGuild(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    private async Task<long> ConsultarIdDeGremio()
    {
        ApiGuild.GetGuildIdResponse respuesta = await clienteDeApi
            .Post<ApiGuild.GetGuildIdRequest, ApiGuild.GetGuildIdResponse>(new ApiGuild.GetGuildIdRequest(), urlServidorDelMundo);
        return respuesta.GuildId;
    }

    // Reclama las recompensas pendientes de Guild Wars (Local Gvg) y World
    // Wars (Global Gvg), cada una solo si hay algun castillo con recompensa disponible.
    public async Task<ResultadoRecompensasDeGuerraDeGremio> ReclamarRecompensasDeGuerra()
    {
        ResultadoRecompensasDeGuerraDeGremio resultado = new ResultadoRecompensasDeGuerraDeGremio();

        long idDeGremio = await ConsultarIdDeGremio();
        if (idDeGremio <= 0)
            return resultado;

        ApiGuild.GetGuildBaseInfoResponse infoDelGremio = await clienteDeApi
            .Post<ApiGuild.GetGuildBaseInfoRequest, ApiGuild.GetGuildBaseInfoResponse>(
                new ApiGuild.GetGuildBaseInfoRequest { BelongGuildId = idDeGremio }, urlServidorDelMundo);

        List<long> castillosDeGuildWars = infoDelGremio.LocalGuildGvgInfo?.CanGetCastleRewardInfoList?
            .Select(castillo => castillo.CastleId).ToList();
        if (castillosDeGuildWars != null && castillosDeGuildWars.Count > 0)
        {
            ApiLocalGvg.ReceiveLocalGvgRewardResponse respuesta = await clienteDeApi
                .Post<ApiLocalGvg.ReceiveLocalGvgRewardRequest, ApiLocalGvg.ReceiveLocalGvgRewardResponse>(
                    new ApiLocalGvg.ReceiveLocalGvgRewardRequest { CastleIdList = castillosDeGuildWars }, urlServidorDelMundo);
            resultado.ObjetosDeGuildWars = respuesta.RewardItems ?? new List<UserItem>();
        }

        List<long> castillosDeWorldWars = infoDelGremio.GlobalGuildGvgInfo?.CanGetCastleRewardInfoList?
            .Select(castillo => castillo.CastleId).ToList();
        if (castillosDeWorldWars != null && castillosDeWorldWars.Count > 0)
        {
            ApiGlobalGvg.ReceiveGlobalGvgRewardResponse respuesta = await clienteDeApi
                .Post<ApiGlobalGvg.ReceiveGlobalGvgRewardRequest, ApiGlobalGvg.ReceiveGlobalGvgRewardResponse>(
                    new ApiGlobalGvg.ReceiveGlobalGvgRewardRequest { CastleIdList = castillosDeWorldWars }, urlServidorDelMundo);
            resultado.ObjetosDeWorldWars = respuesta.RewardItems ?? new List<UserItem>();
        }

        return resultado;
    }

    // Pelea contra todos los Guild Raid Boss abiertos con desafios libres,
    // repitiendo mientras se haya peleado alguno en la vuelta anterior (una
    // pelea puede abrir/actualizar el estado de otro jefe). Usa el "reap"
    // (QuickStartGuildRaidRequest) cuando esta disponible por VIP o progreso
    // de historia y ya hay una pelea previa contra ese jefe que simular; si
    // no, hace la batalla completa (StartGuildRaidRequest). El maximo de
    // desafios por jefe tambien depende del nivel de VIP.
    public async Task<List<ResultadoDeBatallaDeGuildRaid>> PelearTodosLosGuildRaidAbiertos(long nivelVip, long maximaQuestIdDeJefeSuperada)
    {
        List<ResultadoDeBatallaDeGuildRaid> resultados = new List<ResultadoDeBatallaDeGuildRaid>();

        long idDeGremio = await ConsultarIdDeGremio();
        if (idDeGremio <= 0)
            return resultados;

        VipMB vip = ServicioDatosMaestros.Cargados ? Masters.VipTable.GetByLevel(nivelVip) : null;
        int maximoDesafiosPorJefe = vip != null ? (int)vip.MaxGuildRaidChallengeCount : DesafiosMaximosPorJefePorDefecto;

        bool reapDisponible = vip?.IsQuickStartGuildRaidAvailable ?? false;
        if (!reapDisponible && ServicioDatosMaestros.Cargados)
        {
            OpenContentMB desbloqueoDeReap = Masters.OpenContentTable.GetByOpenCommandType(OpenCommandType.GuildRaidQuick);
            reapDisponible = desbloqueoDeReap != null && maximaQuestIdDeJefeSuperada >= desbloqueoDeReap.OpenContentValue;
        }

        bool sePeleoEnEstaVuelta;
        do
        {
            sePeleoEnEstaVuelta = false;

            ApiGuildRaid.GetGuildRaidInfoResponse infoDeGuildRaid = await clienteDeApi
                .Post<ApiGuildRaid.GetGuildRaidInfoRequest, ApiGuildRaid.GetGuildRaidInfoResponse>(
                    new ApiGuildRaid.GetGuildRaidInfoRequest { BelongGuildId = idDeGremio }, urlServidorDelMundo);

            foreach (GuildRaidInfo jefe in infoDeGuildRaid.GuildRaidInfos ?? new List<GuildRaidInfo>())
            {
                int desafiosUsados = jefe.UserGuildRaidDtoInfo?.ChallengeCount ?? 0;
                if (!jefe.IsOpen || desafiosUsados >= maximoDesafiosPorJefe)
                    continue;

                List<UserItem> objetos = new List<UserItem>();
                bool victoria;

                if (reapDisponible && jefe.UserGuildRaidPreviousDtoInfo != null)
                {
                    ApiGuildRaid.QuickStartGuildRaidResponse respuesta = await clienteDeApi
                        .Post<ApiGuildRaid.QuickStartGuildRaidRequest, ApiGuildRaid.QuickStartGuildRaidResponse>(
                            new ApiGuildRaid.QuickStartGuildRaidRequest { BelongGuildId = idDeGremio, GuildRaidBossType = jefe.GuildRaidDtoInfo.BossType },
                            urlServidorDelMundo);

                    objetos.AddRange(respuesta.BattleRewardResult?.FixedItemList ?? new List<UserItem>());
                    objetos.AddRange(respuesta.BattleRewardResult?.DropItemList ?? new List<UserItem>());
                    victoria = respuesta.BattleSimulationResult.BattleEndInfo.IsWinAttacker();
                }
                else
                {
                    ApiGuildRaid.StartGuildRaidResponse respuesta = await clienteDeApi
                        .Post<ApiGuildRaid.StartGuildRaidRequest, ApiGuildRaid.StartGuildRaidResponse>(
                            new ApiGuildRaid.StartGuildRaidRequest { BelongGuildId = idDeGremio, GuildRaidBossType = jefe.GuildRaidDtoInfo.BossType },
                            urlServidorDelMundo);

                    objetos.AddRange(respuesta.BattleRewardResult?.FixedItemList ?? new List<UserItem>());
                    objetos.AddRange(respuesta.BattleRewardResult?.DropItemList ?? new List<UserItem>());
                    victoria = respuesta.BattleResult.SimulationResult.BattleEndInfo.IsWinAttacker();
                }

                resultados.Add(new ResultadoDeBatallaDeGuildRaid
                {
                    TipoDeJefe = jefe.GuildRaidDtoInfo.BossType,
                    Victoria = victoria,
                    Objetos = objetos
                });

                sePeleoEnEstaVuelta = true;
            }
        } while (sePeleoEnEstaVuelta);

        return resultados;
    }
}
