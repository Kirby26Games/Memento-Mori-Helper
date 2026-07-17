using MementoMori.Ortega.Share.Data.ApiInterface.Battle;
using MementoMori.Ortega.Share.Data.ApiInterface.Quest;
using MementoMori.Ortega.Share.Data.Battle.Result;
using System.Threading.Tasks;

// Reclama las recompensas acumuladas por la auto batalla en curso. El
// servidor necesita quest/mapInfo y battle/auto antes de battle/rewardAutoBattle
// para calcular el resultado; sin esos dos pasos previos no hay nada que reclamar.
public class ServicioRecompensaAutoBatalla
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioRecompensaAutoBatalla(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<AutoBattleRewardResult> ReclamarRecompensasAcumuladas()
    {
        await clienteDeApi.Post<MapInfoRequest, MapInfoResponse>(
            new MapInfoRequest { IsUpdateOtherPlayerInfo = true }, urlServidorDelMundo);

        await clienteDeApi.Post<AutoRequest, AutoResponse>(new AutoRequest(), urlServidorDelMundo);

        RewardAutoBattleResponse respuesta = await clienteDeApi
            .Post<RewardAutoBattleRequest, RewardAutoBattleResponse>(new RewardAutoBattleRequest(), urlServidorDelMundo);
        return respuesta.AutoBattleRewardResult;
    }
}
