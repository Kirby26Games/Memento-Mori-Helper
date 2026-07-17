using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.ApiInterface.Auth;
using MementoMori.Ortega.Share.Enums;
using System.Net.Http;
using System.Threading.Tasks;

// Descarga y carga en memoria las tablas de datos maestros necesarias para
// resolver nombres de objetos (ItemMB, EquipmentMB, y el texto localizado).
// Los datos maestros no dependen de la cuenta ni del mundo: hace falta
// cargarlos una sola vez por ejecucion.
public static class ServicioDatosMaestros
{
    // "CN" tal cual, sin depender del idioma del jugador: es el valor que usa
    // el cliente original para esta llamada especifica (auth/getDataUri).
    private const string CodigoDePais = "CN";
    private static bool cargados;

    // ItemTable.GetByItemTypeAndItemId (codigo del juego original) no
    // comprueba null antes de leer sus datos: hay que evitar llamarlo hasta
    // que la carga haya terminado, en vez de dejar que explote.
    public static bool Cargados => cargados;

    public static async Task AsegurarCargados(ApiCliente clienteDeApi, string urlBaseDeAutenticacion)
    {
        if (cargados)
            return;

        GetDataUriResponse datosDeUri = await clienteDeApi.Post<GetDataUriRequest, GetDataUriResponse>(
            new GetDataUriRequest { CountryCode = CodigoDePais, UserId = 0 }, urlBaseDeAutenticacion);

        string version = clienteDeApi.VersionDeDatosMaestros;

        // Sin la version de datos maestros la URL queda mal formada. En vez de
        // intentar la descarga igual (y recibir un error del CDN), se
        // comprueba antes: si no llego, se deja para el proximo intento.
        if (string.IsNullOrEmpty(version))
            return;

        RegistroDeConsolaDelJuego.Info($"Datos maestros: version={version}, formato={datosDeUri.MasterUriFormat}");

        // El CDN de datos maestros exige las cabeceras del descargador de
        // assets real del juego (UnityWebRequest); un HttpClient sin estas
        // cabeceras recibe 403 Forbidden.
        using HttpClient clienteDeDescarga = new HttpClient();
        clienteDeDescarga.DefaultRequestHeaders.Add("User-Agent", "UnityPlayer/2021.3.10f1 (UnityWebRequest/1.0, libcurl/7.80.0-DEV)");
        clienteDeDescarga.DefaultRequestHeaders.Add("X-Unity-Version", "2021.3.10f1");

        Masters.ItemTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "ItemMB"));
        Masters.EquipmentTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "EquipmentMB"));
        Masters.VipTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "VipMB"));
        Masters.OpenContentTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "OpenContentMB"));
        Masters.CharacterTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "CharacterMB"));
        Masters.DungeonBattleGridTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "DungeonBattleGridMB"));
        Masters.DungeonBattleGuestTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "DungeonBattleGuestMB"));
        Masters.DungeonBattleRelicTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "DungeonBattleRelicMB"));
        Masters.MonthlyLoginBonusTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "MonthlyLoginBonusMB"));
        Masters.MonthlyLoginBonusRewardListTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "MonthlyLoginBonusRewardListMB"));
        Masters.TimeServerTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "TimeServerMB"));
        Masters.TotalActivityMedalRewardTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "TotalActivityMedalRewardMB"));
        Masters.AchieveRankingRewardTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "AchieveRankingRewardMB"));
        Masters.CharacterStoryTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "CharacterStoryMB"));
        Masters.QuestTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "QuestMB"));
        Masters.TowerBattleQuestTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "TowerBattleQuestMB"));

        // El juego solo tiene datos en ingles y japones; no existe esMX.
        Masters.TextResourceTable.SetLanguageType(LanguageType.enUS);
        Masters.TextResourceTable.Load(await DescargarTabla(clienteDeDescarga, datosDeUri.MasterUriFormat, version, "TextResourceEnUsMB"));

        cargados = true;
    }

    private static Task<byte[]> DescargarTabla(HttpClient cliente, string formatoDeUrl, string version, string nombreDeTabla)
    {
        string url = string.Format(formatoDeUrl, version, nombreDeTabla);
        return cliente.GetByteArrayAsync(url);
    }
}
