using MementoMori.Ortega.Share.Data.ApiInterface.Vip;
using MementoMori.Ortega.Share.Data.Item;
using System.Collections.Generic;
using System.Threading.Tasks;

// Reclama el regalo diario que otorga el nivel VIP de la cuenta.
public class ServicioRecompensaVip
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioRecompensaVip(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<List<UserItem>> ReclamarRegaloDelDia()
    {
        GetDailyGiftResponse respuesta = await clienteDeApi
            .Post<GetDailyGiftRequest, GetDailyGiftResponse>(new GetDailyGiftRequest(), urlServidorDelMundo);
        return respuesta.ItemList;
    }
}
