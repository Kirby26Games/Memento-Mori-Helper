using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.Battle.Result;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;
using System.Collections.Generic;

// El juego comparte un unico desbloqueo de VIP/progreso (QuickBossAndTowerBattleAvailable,
// OpenCommandType.BossBattleQuick) entre el "reap" del jefe del mundo (Free
// Quick Battle) y el de la Torre de lo Infinito: ambos servicios consultan
// exactamente la misma condicion.
public static class UtilidadDeReap
{
    public static bool EsReapDisponible(long nivelVip, long maximaQuestIdDeJefeSuperada)
    {
        if (!ServicioDatosMaestros.Cargados)
            return false;

        VipMB vip = Masters.VipTable.GetByLevel(nivelVip);
        if (vip?.IsQuickBossBattleAvailable ?? false)
            return true;

        OpenContentMB desbloqueoDeReap = Masters.OpenContentTable.GetByOpenCommandType(OpenCommandType.BossBattleQuick);
        return desbloqueoDeReap != null && maximaQuestIdDeJefeSuperada >= desbloqueoDeReap.OpenContentValue;
    }

    public static ResultadoDeBatallaRapidaDeJefe ConvertirRecompensa(BattleRewardResult recompensa)
    {
        return new ResultadoDeBatallaRapidaDeJefe
        {
            ObjetosFijos = recompensa.FixedItemList ?? new List<UserItem>(),
            ObjetosDeDrop = recompensa.DropItemList ?? new List<UserItem>()
        };
    }
}
