using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.Battle;
using MementoMori.Ortega.Share.Data.Item;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiBattle = MementoMori.Ortega.Share.Data.ApiInterface.Battle;

public class ResultadoDeBatallaDePvp
{
    public string NombreDelRival { get; set; }
    public bool Victoria { get; set; }
    public List<UserItem> Objetos { get; set; } = new List<UserItem>();
}

public class ResultadoBattleLeague
{
    public List<ResultadoDeBatallaDePvp> Batallas { get; set; } = new List<ResultadoDeBatallaDePvp>();
    public int UsosHoy { get; set; }
    public int MaximoDiario { get; set; }
}

// Battle League (PvP local): pelea contra el rival con el rango mas bajo
// disponible en cada lista de emparejamiento, repitiendo hasta agotar los
// intentos gratuitos diarios (OrtegaConst.BattlePvp.MaxPvpBattleFreeCount).
// El conteo de usos se vuelve a leer de cada respuesta de la lista de
// rivales (UserSyncData.UserBattlePvpDtoInfo.PvpTodayCount): el valor pasado
// al entrar puede haber quedado desactualizado si ya se jugaron partidas hoy
// en otra sesion, y confiar solo en el conteo local es lo que provocaba el
// error del servidor en vez de detenerse a tiempo.
public class ServicioBattleLeague
{
    private const int LimiteDeVueltasDeSeguridad = 100;

    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioBattleLeague(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<ResultadoBattleLeague> PelearContraLosMasBajosHastaAgotarIntentos(long intentosUsadosHoy)
    {
        ResultadoBattleLeague resultado = new ResultadoBattleLeague
        {
            MaximoDiario = (int)OrtegaConst.BattlePvp.MaxPvpBattleFreeCount,
            UsosHoy = (int)intentosUsadosHoy
        };

        for (int vuelta = 0; vuelta < LimiteDeVueltasDeSeguridad; vuelta++)
        {
            if (resultado.UsosHoy >= resultado.MaximoDiario)
                return resultado;

            ApiBattle.GetPvpInfoResponse info = await clienteDeApi
                .Post<ApiBattle.GetPvpInfoRequest, ApiBattle.GetPvpInfoResponse>(new ApiBattle.GetPvpInfoRequest { IsRankingTab = false }, urlServidorDelMundo);

            long usosSegunServidor = info.UserSyncData?.UserBattlePvpDtoInfo?.PvpTodayCount ?? resultado.UsosHoy;
            if (usosSegunServidor > resultado.UsosHoy)
                resultado.UsosHoy = (int)usosSegunServidor;
            if (resultado.UsosHoy >= resultado.MaximoDiario)
                return resultado;

            PvpRankingPlayerInfo rival = (info.MatchingRivalList ?? new List<PvpRankingPlayerInfo>())
                .OrderBy(candidato => candidato.CurrentRank)
                .FirstOrDefault();

            if (rival == null)
                return resultado;

            ApiBattle.PvpStartResponse batalla = await clienteDeApi
                .Post<ApiBattle.PvpStartRequest, ApiBattle.PvpStartResponse>(
                    new ApiBattle.PvpStartRequest { RivalPlayerId = rival.PlayerInfo.PlayerId, RivalPlayerRank = rival.CurrentRank }, urlServidorDelMundo);

            resultado.UsosHoy++;

            List<UserItem> objetos = new List<UserItem>();
            objetos.AddRange(batalla.BattleRewardResult?.FixedItemList ?? new List<UserItem>());
            objetos.AddRange(batalla.BattleRewardResult?.DropItemList ?? new List<UserItem>());

            resultado.Batallas.Add(new ResultadoDeBatallaDePvp
            {
                NombreDelRival = rival.PlayerInfo?.PlayerName,
                Victoria = batalla.BattleResult?.SimulationResult?.BattleEndInfo?.IsWinAttacker() ?? false,
                Objetos = objetos
            });
        }

        return resultado;
    }
}
