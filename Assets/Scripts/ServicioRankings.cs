using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.ApiInterface.User;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApiRanking = MementoMori.Ortega.Share.Data.ApiInterface.Ranking;

public class RecompensaDeRanking
{
    public string Descripcion { get; set; }
    public List<UserItem> Objetos { get; set; } = new List<UserItem>();
}

// Rankings: reclama las recompensas de hitos de clasificacion (Player Rank,
// Battle Power, Auto Ranking, Tower Battle...) ya alcanzados y todavia sin
// reclamar, igual que ReceiveAchievementReward() en el original.
public class ServicioRankings
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioRankings(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<List<RecompensaDeRanking>> ReclamarRecompensasDeRanking()
    {
        List<RecompensaDeRanking> resultado = new List<RecompensaDeRanking>();
        if (!ServicioDatosMaestros.Cargados)
            return resultado;

        ApiRanking.GetPlayerRankingResponse ranking = await clienteDeApi
            .Post<ApiRanking.GetPlayerRankingRequest, ApiRanking.GetPlayerRankingResponse>(new ApiRanking.GetPlayerRankingRequest(), urlServidorDelMundo);
        Dictionary<RankingDataType, long> hitosAlcanzados = ranking.UserSyncData?.ReceivableAchieveRankingRewardIdMap ?? new Dictionary<RankingDataType, long>();

        foreach (KeyValuePair<RankingDataType, long> hitoAlcanzado in hitosAlcanzados)
        {
            foreach (AchieveRankingRewardMB hito in Masters.AchieveRankingRewardTable.GetByRankingDataType(hitoAlcanzado.Key))
            {
                if (hito.Id > hitoAlcanzado.Value)
                    continue;

                // GetPlayerRankingResponse no siempre trae completa la lista
                // de hitos ya reclamados: se confirma con una sincronizacion
                // completa (la misma que se usa al entrar al mundo) justo
                // antes de reclamar cada uno, en vez de fiarse de una lista
                // que puede quedar desactualizada.
                GetUserDataResponse datosActuales = await clienteDeApi.Post<GetUserDataRequest, GetUserDataResponse>(new GetUserDataRequest(), urlServidorDelMundo);
                List<long> yaReclamados = datosActuales.UserSyncData?.ReceivedAchieveRankingRewardIdList ?? new List<long>();
                if (yaReclamados.Contains(hito.Id))
                    continue;

                ApiRanking.ReceiveAchieveRankingRewardResponse recompensa = await clienteDeApi
                    .Post<ApiRanking.ReceiveAchieveRankingRewardRequest, ApiRanking.ReceiveAchieveRankingRewardResponse>(
                        new ApiRanking.ReceiveAchieveRankingRewardRequest { AchieveRankingRewardMBId = hito.Id }, urlServidorDelMundo);

                resultado.Add(new RecompensaDeRanking
                {
                    Descripcion = Masters.TextResourceTable.Get(hito.AchieveTargetDescriptionKey),
                    Objetos = recompensa.RewardItemList ?? new List<UserItem>()
                });
            }
        }

        return resultado;
    }
}
