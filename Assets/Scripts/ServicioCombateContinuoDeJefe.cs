using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Master.Data;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApiBattle = MementoMori.Ortega.Share.Data.ApiInterface.Battle;

public class ResultadoDeCombateDeJefe
{
    public bool Victoria { get; set; }
    public List<UserItem> ObjetosFijos { get; set; } = new List<UserItem>();
    public List<UserItem> ObjetosDeDrop { get; set; } = new List<UserItem>();
}

// Combate continuo contra el jefe de la quest line principal: igual que
// AutoBossRequest() en el original, pelea una y otra vez con battle/boss (el
// mismo que ya usa Reap Quest en ServicioBatallaRapidaDeJefe), avanzando a la
// siguiente quest solo si gana; si pierde, reintenta la misma. Sigue asi
// hasta que se cancele el token.
public class ServicioCombateContinuoDeJefe
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioCombateContinuoDeJefe(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task CombatirHastaCancelar(long maximaQuestIdDeJefeSuperada, Action<string> informarCombateIniciado,
        Action<ResultadoDeCombateDeJefe> alTerminarCombate, CancellationToken tokenDeCancelacion)
    {
        long questIdActual = maximaQuestIdDeJefeSuperada + 1;

        while (!tokenDeCancelacion.IsCancellationRequested)
        {
            QuestMB quest = ServicioDatosMaestros.Cargados ? Masters.QuestTable.GetById(questIdActual) : null;
            string etiqueta = quest?.Memo ?? questIdActual.ToString();
            informarCombateIniciado($"combatiendo {etiqueta}");

            ApiBattle.BossResponse respuesta = await clienteDeApi.Post<ApiBattle.BossRequest, ApiBattle.BossResponse>(
                new ApiBattle.BossRequest { QuestId = questIdActual }, urlServidorDelMundo);

            bool victoria = respuesta.BattleResult?.SimulationResult?.BattleEndInfo?.IsWinAttacker() ?? false;

            alTerminarCombate(new ResultadoDeCombateDeJefe
            {
                Victoria = victoria,
                ObjetosFijos = respuesta.BattleRewardResult?.FixedItemList ?? new List<UserItem>(),
                ObjetosDeDrop = respuesta.BattleRewardResult?.DropItemList ?? new List<UserItem>()
            });

            if (victoria)
                questIdActual++;
        }
    }
}
