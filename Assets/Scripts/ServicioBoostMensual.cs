using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Data.Shop;
using MementoMori.Ortega.Share.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiDeLaTienda = MementoMori.Ortega.Share.Data.ApiInterface.Shop;

public enum EstadoDelBoostMensual
{
    SinBoostActivo,
    YaReclamadoHoy,
    ReclamadoAhora
}

public class ResultadoBoostMensual
{
    public EstadoDelBoostMensual Estado { get; set; }
    public List<UserItem> Objetos { get; set; } = new List<UserItem>();
}

// Reclama el regalo diario del "Monthly Boost" (impulso mensual) comprado en la tienda.
public class ServicioBoostMensual
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioBoostMensual(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<ResultadoBoostMensual> ReclamarRegaloDelDia()
    {
        ApiDeLaTienda.GetListResponse listaDeLaTienda = await clienteDeApi
            .Post<ApiDeLaTienda.GetListRequest, ApiDeLaTienda.GetListResponse>(
                new ApiDeLaTienda.GetListRequest(), urlServidorDelMundo);

        long ahora = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        List<ShopProductInfo> productosDeBoostMensual = (listaDeLaTienda.ShopTabInfoList ?? new List<ShopTabInfo>())
            .SelectMany(pestana => pestana.ShopProductInfoList ?? new List<ShopProductInfo>())
            .Where(producto => producto.ShopProductType == ShopProductType.MonthlyBoost
                && producto.ShopProductMonthlyBoost != null
                && producto.ShopProductMonthlyBoost.ExpirationTimeStamp >= ahora)
            .ToList();

        if (productosDeBoostMensual.Count == 0)
            return new ResultadoBoostMensual { Estado = EstadoDelBoostMensual.SinBoostActivo };

        ShopProductInfo productoPendiente = productosDeBoostMensual
            .FirstOrDefault(producto => !producto.ShopProductMonthlyBoost.IsAlreadyReceive);

        if (productoPendiente == null)
            return new ResultadoBoostMensual { Estado = EstadoDelBoostMensual.YaReclamadoHoy };

        ApiDeLaTienda.ReceiveRewardResponse respuesta = await clienteDeApi
            .Post<ApiDeLaTienda.ReceiveRewardRequest, ApiDeLaTienda.ReceiveRewardResponse>(
                new ApiDeLaTienda.ReceiveRewardRequest
                {
                    MBId = productoPendiente.MbId,
                    ProductId = productoPendiente.ShopProductMonthlyBoost.ProductId,
                    ShopProductType = ShopProductType.MonthlyBoost,
                    RequiredValue = 0,
                    IsBulk = false
                }, urlServidorDelMundo);

        return new ResultadoBoostMensual
        {
            Estado = EstadoDelBoostMensual.ReclamadoAhora,
            Objetos = respuesta.RewardInfo?.ItemList ?? new List<UserItem>()
        };
    }
}
