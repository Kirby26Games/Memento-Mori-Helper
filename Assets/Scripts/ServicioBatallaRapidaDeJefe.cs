using MementoMori.Ortega.Share.Data.Item;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApiBattle = MementoMori.Ortega.Share.Data.ApiInterface.Battle;

public class ResultadoDeBatallaRapidaDeJefe
{
    public List<UserItem> ObjetosFijos { get; set; } = new List<UserItem>();
    public List<UserItem> ObjetosDeDrop { get; set; } = new List<UserItem>();
}

// "Reap" de las batallas rapidas del jefe del mundo (quest line principal):
// igual que BattleBossQuick() en el original, siempre intenta hasta 3
// batallas (de una vez con battle/bossQuick si el reap esta desbloqueado por
// VIP o progreso, o una por una con battle/boss si no), y se detiene en
// cuanto una respuesta no trae recompensa. El original no comprueba ningun
// cupo diario antes de intentar: si ya no quedan intentos, el servidor lo
// dice con un error, que atrapa el catch de IntentarReclamar.
public class ServicioBatallaRapidaDeJefe
{
    private const int IntentosPorTanda = 3;

    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioBatallaRapidaDeJefe(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<List<ResultadoDeBatallaRapidaDeJefe>> ReclamarBatallasRapidas(long nivelVip, long maximaQuestIdDeJefeSuperada)
    {
        List<ResultadoDeBatallaRapidaDeJefe> resultados = new List<ResultadoDeBatallaRapidaDeJefe>();
        bool reapDisponible = UtilidadDeReap.EsReapDisponible(nivelVip, maximaQuestIdDeJefeSuperada);

        if (reapDisponible)
        {
            ApiBattle.BossQuickResponse respuesta = await clienteDeApi
                .Post<ApiBattle.BossQuickRequest, ApiBattle.BossQuickResponse>(
                    new ApiBattle.BossQuickRequest { QuestId = maximaQuestIdDeJefeSuperada, QuickCount = IntentosPorTanda },
                    urlServidorDelMundo);

            if (respuesta.BattleRewardResult != null)
                resultados.Add(UtilidadDeReap.ConvertirRecompensa(respuesta.BattleRewardResult));

            return resultados;
        }

        for (int intento = 0; intento < IntentosPorTanda; intento++)
        {
            ApiBattle.BossResponse respuesta = await clienteDeApi
                .Post<ApiBattle.BossRequest, ApiBattle.BossResponse>(
                    new ApiBattle.BossRequest { QuestId = maximaQuestIdDeJefeSuperada }, urlServidorDelMundo);

            if (respuesta.BattleRewardResult == null)
                break;

            resultados.Add(UtilidadDeReap.ConvertirRecompensa(respuesta.BattleRewardResult));
        }

        return resultados;
    }
}
