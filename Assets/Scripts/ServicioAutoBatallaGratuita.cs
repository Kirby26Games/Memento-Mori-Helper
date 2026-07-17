using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.Battle.Result;
using MementoMori.Ortega.Share.Data.Shop;
using MementoMori.Ortega.Share.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiBattle = MementoMori.Ortega.Share.Data.ApiInterface.Battle;
using ApiDeLaTienda = MementoMori.Ortega.Share.Data.ApiInterface.Shop;

public class ResultadoAutoBatallaGratuita
{
    public bool YaUsadaHoy { get; set; }
    public AutoBattleRewardResult RecompensaGratuita { get; set; }
    public List<AutoBattleRewardResult> RecompensasPorBoostMensual { get; set; } = new List<AutoBattleRewardResult>();
}

// Adelanto rapido (battle/quick) gratuito de la auto batalla: uno por dia sin
// costo (QuestQuickExecuteType.Currency), mas los adelantos extra que da el
// Monthly Boost activo (QuestQuickExecuteType.Privilege), segun
// OrtegaConst.Shop.MonthlyBoostBattleQuickBonus.
public class ServicioAutoBatallaGratuita
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioAutoBatallaGratuita(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<ResultadoAutoBatallaGratuita> ReclamarAdelantoGratuitoDelDia()
    {
        ResultadoAutoBatallaGratuita resultado = new ResultadoAutoBatallaGratuita();

        ApiBattle.AutoResponse estadoDeAuto = await clienteDeApi
            .Post<ApiBattle.AutoRequest, ApiBattle.AutoResponse>(new ApiBattle.AutoRequest(), urlServidorDelMundo);

        bool boostMensualActivo = await HayBoostMensualActivo();
        if (boostMensualActivo)
        {
            long intentosDePrivilegioDisponibles = OrtegaConst.Shop.MonthlyBoostBattleQuickBonus - estadoDeAuto.UserBattleAuto.QuickTodayUsePrivilegeCount;
            if (intentosDePrivilegioDisponibles > 0)
            {
                ApiBattle.QuickResponse respuestaDePrivilegio = await clienteDeApi
                    .Post<ApiBattle.QuickRequest, ApiBattle.QuickResponse>(
                        new ApiBattle.QuickRequest { QuestQuickExecuteType = QuestQuickExecuteType.Privilege, QuickCount = (int)intentosDePrivilegioDisponibles },
                        urlServidorDelMundo);
                resultado.RecompensasPorBoostMensual.Add(respuestaDePrivilegio.AutoBattleRewardResult);
            }
        }

        resultado.YaUsadaHoy = estadoDeAuto.UserBattleAuto.QuickTodayUseCurrencyCount >= 1;
        if (!resultado.YaUsadaHoy)
        {
            ApiBattle.QuickResponse respuestaGratuita = await clienteDeApi
                .Post<ApiBattle.QuickRequest, ApiBattle.QuickResponse>(
                    new ApiBattle.QuickRequest { QuestQuickExecuteType = QuestQuickExecuteType.Currency, QuickCount = 1 },
                    urlServidorDelMundo);
            resultado.RecompensaGratuita = respuestaGratuita.AutoBattleRewardResult;
        }

        return resultado;
    }

    private async Task<bool> HayBoostMensualActivo()
    {
        ApiDeLaTienda.GetListResponse listaDeLaTienda = await clienteDeApi
            .Post<ApiDeLaTienda.GetListRequest, ApiDeLaTienda.GetListResponse>(
                new ApiDeLaTienda.GetListRequest(), urlServidorDelMundo);

        long ahora = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        return (listaDeLaTienda.ShopTabInfoList ?? new List<ShopTabInfo>())
            .SelectMany(pestana => pestana.ShopProductInfoList ?? new List<ShopProductInfo>())
            .Any(producto => producto.ShopProductType == ShopProductType.MonthlyBoost
                && producto.ShopProductMonthlyBoost != null
                && producto.ShopProductMonthlyBoost.ExpirationTimeStamp >= ahora);
    }
}
