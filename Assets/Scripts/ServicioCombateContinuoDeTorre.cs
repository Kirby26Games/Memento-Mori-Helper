using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApiTorre = MementoMori.Ortega.Share.Data.ApiInterface.TowerBattle;

public class ResultadoDeCombateDeTorre
{
    public bool Victoria { get; set; }
    public List<UserItem> ObjetosFijos { get; set; } = new List<UserItem>();
    public List<UserItem> ObjetosDeDrop { get; set; } = new List<UserItem>();
}

// Combate continuo contra el piso siguiente al maximo ya superado de la
// Torre de lo Infinito: mismo patron que ServicioCombateContinuoDeJefe, mismo
// towerBattle/start que ya usa Reap Tower of Infinity en
// ServicioReapTorreInfinita. Si pierde reintenta el mismo piso, si gana
// avanza al siguiente, hasta que se cancele el token.
//
// A diferencia del jefe (donde el id de QuestMB ya es el numero de piso
// siguiente), los ids de TowerBattleQuestMB no son necesariamente
// consecutivos entre tipos de torre: hace falta resolver el piso por
// TowerType+Floor en vez de sumar 1 al id directamente.
public class ServicioCombateContinuoDeTorre
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioCombateContinuoDeTorre(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task CombatirHastaCancelar(long maximoPisoDeTorreAlcanzado, Action<string> informarCombateIniciado,
        Action<ResultadoDeCombateDeTorre> alTerminarCombate, CancellationToken tokenDeCancelacion)
    {
        if (!ServicioDatosMaestros.Cargados)
        {
            informarCombateIniciado("no se pudo iniciar, todavia no se cargaron los datos maestros.");
            return;
        }

        long floorActual = (Masters.TowerBattleQuestTable.GetById(maximoPisoDeTorreAlcanzado)?.Floor ?? 0) + 1;

        while (!tokenDeCancelacion.IsCancellationRequested)
        {
            TowerBattleQuestMB piso = Masters.TowerBattleQuestTable.GetByTowerTypeAndFloor(floorActual, TowerType.Infinite);
            if (piso == null)
            {
                informarCombateIniciado($"no hay ningun piso {floorActual}, deteniendo.");
                return;
            }

            informarCombateIniciado($"combatiendo piso {floorActual}");

            ApiTorre.StartResponse respuesta = await clienteDeApi.Post<ApiTorre.StartRequest, ApiTorre.StartResponse>(
                new ApiTorre.StartRequest { TargetTowerType = TowerType.Infinite, TowerBattleQuestId = piso.Id }, urlServidorDelMundo);

            bool victoria = respuesta.BattleResult?.SimulationResult?.BattleEndInfo?.IsWinAttacker() ?? false;

            alTerminarCombate(new ResultadoDeCombateDeTorre
            {
                Victoria = victoria,
                ObjetosFijos = respuesta.BattleRewardResult?.FixedItemList ?? new List<UserItem>(),
                ObjetosDeDrop = respuesta.BattleRewardResult?.DropItemList ?? new List<UserItem>()
            });

            if (victoria)
                floorActual++;
        }
    }
}
