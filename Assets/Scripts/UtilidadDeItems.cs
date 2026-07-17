using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;

// Resuelve el nombre legible de un objeto a partir de su tipo e identificador,
// usando las tablas de datos maestros cargadas por ServicioDatosMaestros.
public static class UtilidadDeItems
{
    public static string ObtenerNombre(ItemType tipo, long id)
    {
        if (!ServicioDatosMaestros.Cargados)
            return $"{tipo} #{id}";

        if (tipo == ItemType.Equipment)
        {
            EquipmentMB equipo = Masters.EquipmentTable.GetById(id);
            return equipo != null ? Masters.TextResourceTable.Get(equipo.NameKey) : $"Equipo #{id}";
        }

        ItemMB objeto = Masters.ItemTable.GetByItemTypeAndItemId(tipo, id);
        return objeto != null ? Masters.TextResourceTable.Get(objeto.NameKey) : $"{tipo} #{id}";
    }
}
