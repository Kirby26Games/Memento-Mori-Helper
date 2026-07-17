using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEquipment = MementoMori.Ortega.Share.Data.ApiInterface.Equipment;

// Smelt All: igual que el boton "Bulk Casting" del Item Box del juego (la
// misma llamada, equipment/castMany, que usa AutoEquipmentMatchlessInheritance()
// en el original), funde de una sola vez todo el equipo sin equipar de
// rareza C, B, A o S. D queda fuera porque se usa como material de herencia,
// R o superior porque son Sacred Treasures (equipo valioso).
public class ServicioSmeltAll
{
    private const EquipmentRarityFlags RarezasAFundir =
        EquipmentRarityFlags.C | EquipmentRarityFlags.B | EquipmentRarityFlags.A | EquipmentRarityFlags.S;

    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioSmeltAll(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<List<IUserItem>> FundirTodoLoPosible(List<UserEquipmentDtoInfo> equipos)
    {
        List<IUserItem> resultado = new List<IUserItem>();
        if (!ServicioDatosMaestros.Cargados)
            return resultado;

        bool hayAlgoQueFundir = equipos.Any(equipo =>
        {
            if (!string.IsNullOrEmpty(equipo.CharacterGuid))
                return false;

            EquipmentMB datos = Masters.EquipmentTable.GetById(equipo.EquipmentId);
            return datos != null && (datos.RarityFlags & RarezasAFundir) != 0;
        });

        if (!hayAlgoQueFundir)
            return resultado;

        ApiEquipment.CastManyResponse recompensa = await clienteDeApi.Post<ApiEquipment.CastManyRequest, ApiEquipment.CastManyResponse>(
            new ApiEquipment.CastManyRequest { RarityFlags = RarezasAFundir }, urlServidorDelMundo);

        resultado.AddRange(recompensa.ResultItemList ?? new List<UserItem>());
        resultado.AddRange(recompensa.ResultEquipmentList ?? new List<MementoMori.Ortega.Share.Data.Item.Model.UserEquipment>());
        return resultado;
    }
}
