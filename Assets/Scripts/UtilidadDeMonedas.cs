using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Data.TradeShop;
using MementoMori.Ortega.Share.Enums;
using System.Collections.Generic;
using System.Linq;

// Saldo local de monedas (oro, diamantes, etc.) para comprobar antes de
// comprar en vez de dejar que el servidor rechace la compra con una
// excepcion. Se arma una sola vez a partir de UserSyncData.UserItemDtoInfo y
// se va descontando localmente a medida que se compra dentro de una misma
// tarea, sin volver a consultar el servidor entre compra y compra.
public static class UtilidadDeMonedas
{
    public static Dictionary<(ItemType, long), long> ConstruirSaldo(List<UserItemDtoInfo> monedas)
    {
        return (monedas ?? new List<UserItemDtoInfo>())
            .ToDictionary(moneda => (moneda.ItemType, moneda.ItemId), moneda => moneda.ItemCount);
    }

    public static bool AlcanzaElPrecio(TradeShopItem item, Dictionary<(ItemType, long), long> saldo)
    {
        return AlcanzaElSaldo(item.ConsumeItem1, saldo) && AlcanzaElSaldo(item.ConsumeItem2, saldo);
    }

    public static void DescontarPrecio(TradeShopItem item, Dictionary<(ItemType, long), long> saldo)
    {
        DescontarUnCosto(item.ConsumeItem1, saldo);
        DescontarUnCosto(item.ConsumeItem2, saldo);
    }

    public static bool HayAlgoDeSaldo(Dictionary<(ItemType, long), long> saldo)
    {
        return saldo.Values.Any(disponible => disponible > 0);
    }

    private static bool AlcanzaElSaldo(UserItem costo, Dictionary<(ItemType, long), long> saldo)
    {
        if (costo == null)
            return true;

        return saldo.TryGetValue((costo.ItemType, costo.ItemId), out long disponible) && disponible >= costo.ItemCount;
    }

    private static void DescontarUnCosto(UserItem costo, Dictionary<(ItemType, long), long> saldo)
    {
        if (costo == null)
            return;

        (ItemType, long) clave = (costo.ItemType, costo.ItemId);
        if (saldo.TryGetValue(clave, out long disponible))
            saldo[clave] = disponible - costo.ItemCount;
    }
}
