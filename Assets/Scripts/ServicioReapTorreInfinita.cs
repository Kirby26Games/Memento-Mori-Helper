using MementoMori.Ortega.Share.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApiTorre = MementoMori.Ortega.Share.Data.ApiInterface.TowerBattle;

// "Reap" de la Torre de lo Infinito: igual que InfiniteTowerQuick() en el
// original, siempre intenta hasta 3 batallas contra el piso mas alto ya
// alcanzado (de una vez con tower/quick si el reap esta desbloqueado, o una
// por una con tower/start si no). A diferencia de Free Quick Battle, el
// original NO se detiene si una batalla individual no trae recompensa: sigue
// hasta agotar las 3. Si ya no quedan intentos, el servidor lo dice con un
// error, que atrapa el catch de IntentarReclamar.
public class ServicioReapTorreInfinita
{
    private const int IntentosPorTanda = 3;

    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioReapTorreInfinita(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<List<ResultadoDeBatallaRapidaDeJefe>> ReclamarBatallasDeTorre(long nivelVip, long maximaQuestIdDeJefeSuperada, long maximoPisoDeTorreAlcanzado)
    {
        List<ResultadoDeBatallaRapidaDeJefe> resultados = new List<ResultadoDeBatallaRapidaDeJefe>();
        bool reapDisponible = UtilidadDeReap.EsReapDisponible(nivelVip, maximaQuestIdDeJefeSuperada);

        if (reapDisponible)
        {
            ApiTorre.TowerBattleQuickResponse respuesta = await clienteDeApi
                .Post<ApiTorre.TowerBattleQuickRequest, ApiTorre.TowerBattleQuickResponse>(
                    new ApiTorre.TowerBattleQuickRequest { TargetTowerType = TowerType.Infinite, TowerBattleQuestId = maximoPisoDeTorreAlcanzado, QuickCount = IntentosPorTanda },
                    urlServidorDelMundo);

            if (respuesta.BattleRewardResult != null)
                resultados.Add(UtilidadDeReap.ConvertirRecompensa(respuesta.BattleRewardResult));

            return resultados;
        }

        for (int intento = 0; intento < IntentosPorTanda; intento++)
        {
            ApiTorre.StartResponse respuesta = await clienteDeApi.Post<ApiTorre.StartRequest, ApiTorre.StartResponse>(
                new ApiTorre.StartRequest { TargetTowerType = TowerType.Infinite, TowerBattleQuestId = maximoPisoDeTorreAlcanzado }, urlServidorDelMundo);

            if (respuesta.BattleRewardResult != null)
                resultados.Add(UtilidadDeReap.ConvertirRecompensa(respuesta.BattleRewardResult));
        }

        return resultados;
    }
}
