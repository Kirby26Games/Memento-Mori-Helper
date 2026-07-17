using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Data.Present;
using MementoMori.Ortega.Share.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApiDelBuzonDeRegalos = MementoMori.Ortega.Share.Data.ApiInterface.Present;

// Lista y reclama los regalos pendientes en el buzón de la cuenta (Presents Box).
// esMX hace que el servidor devuelva un error interno propio
// (ErrorCode.UncaughtException) e invalide la sesion; el juego solo tiene
// datos en ingles y japones.
public class ServicioBuzonDeRegalos
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioBuzonDeRegalos(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    // Lista los regalos pendientes en el buzón.
    public async Task<List<UserPresentDtoInfo>> ListarRegalosPendientes()
    {
        ApiDelBuzonDeRegalos.GetListResponse respuesta = await clienteDeApi
            .Post<ApiDelBuzonDeRegalos.GetListRequest, ApiDelBuzonDeRegalos.GetListResponse>(
                new ApiDelBuzonDeRegalos.GetListRequest { LanguageType = LanguageType.enUS }, urlServidorDelMundo);

        return respuesta.userPresentDtoInfos ?? new List<UserPresentDtoInfo>();
    }

    // Reclama un único regalo por su Guid.
    public async Task<List<PresentItem>> ReclamarUnRegalo(string presentGuid)
    {
        ApiDelBuzonDeRegalos.ReceiveItemResponse respuesta = await clienteDeApi
            .Post<ApiDelBuzonDeRegalos.ReceiveItemRequest, ApiDelBuzonDeRegalos.ReceiveItemResponse>(
                new ApiDelBuzonDeRegalos.ReceiveItemRequest { PresentGuid = presentGuid, LanguageType = LanguageType.enUS },
                urlServidorDelMundo);

        return respuesta.ResultItems ?? new List<PresentItem>();
    }
}
