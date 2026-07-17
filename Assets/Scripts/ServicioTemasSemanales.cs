using MementoMori.Ortega.Share.Data.ApiInterface.TradeShop;
using MementoMori.Ortega.Share.Data.ApiInterface.WeeklyTopics;
using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Data.TradeShop;
using MementoMori.Ortega.Share.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Reclama las ofertas semanales (weeklyTopics/getWeeklyTopicsInfo): las
// gratuitas (diamantes semanales), las que se compran con oro (no diamantes),
// y el Tree of Life's Dew (ItemType.EquipmentRarityCrystal), estas dos
// ultimas solo si estan en descuento (TradeShopItem.SalePercent > 0) y si
// alcanza el saldo (si no, el servidor rechaza la compra con
// ItemEditorNotEnoughCurrency en vez de devolver un item).
public class ServicioTemasSemanales
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioTemasSemanales(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<List<IUserItem>> ReclamarOfertasDisponibles(List<UserItemDtoInfo> saldoDeMonedas)
    {
        GetWeeklyTopicsInfoResponse info = await clienteDeApi
            .Post<GetWeeklyTopicsInfoRequest, GetWeeklyTopicsInfoResponse>(new GetWeeklyTopicsInfoRequest(), urlServidorDelMundo);

        List<TradeShopItem> ofertas = info.ShopData?.TradeShopItemList ?? new List<TradeShopItem>();
        Dictionary<(ItemType, long), long> saldo = UtilidadDeMonedas.ConstruirSaldo(saldoDeMonedas);
        List<IUserItem> objetosObtenidos = new List<IUserItem>();

        foreach (TradeShopItem oferta in ofertas.Where(oferta => DebeComprarse(oferta, saldo)))
        {
            BuyItemResponse respuesta = await clienteDeApi.Post<BuyItemRequest, BuyItemResponse>(
                new BuyItemRequest
                {
                    TradeShopTabId = oferta.TradeShopItemId / 10000,
                    TradeShopItemInfos = new List<TradeShopItemInfo>
                    {
                        new TradeShopItemInfo { TradeShopItemId = oferta.TradeShopItemId, TradeCount = 1 }
                    }
                }, urlServidorDelMundo);

            UtilidadDeMonedas.DescontarPrecio(oferta, saldo);
            if (respuesta.UserSyncData?.GivenItemCountInfoList != null)
                objetosObtenidos.AddRange(respuesta.UserSyncData.GivenItemCountInfoList);
        }

        return objetosObtenidos;
    }

    private static bool DebeComprarse(TradeShopItem oferta, Dictionary<(ItemType, long), long> saldo)
    {
        if (oferta.IsSoldOut())
            return false;

        if (oferta.IsFree())
            return true;

        bool esConOro = oferta.ConsumeItem1?.ItemType == ItemType.Gold;
        bool esTreeOfLifeDew = oferta.GiveItem?.ItemType == ItemType.EquipmentRarityCrystal;
        bool estaEnDescuento = oferta.SalePercent > 0;

        return (esConOro || esTreeOfLifeDew) && estaEnDescuento && UtilidadDeMonedas.AlcanzaElPrecio(oferta, saldo);
    }
}
