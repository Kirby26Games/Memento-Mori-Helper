using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Data.DungeonBattle;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Data.TradeShop;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiCueva = MementoMori.Ortega.Share.Data.ApiInterface.DungeonBattle;

public class ResultadoCuevaDelEspacioTiempo
{
    public int SalasDeBatallaCompletadas { get; set; }
    public int CapasCompletadas { get; set; }
    public bool ArbolDeLaVidaComprado { get; set; }
    // Ya estaba en la ultima capa con la recompensa final ya reclamada antes
    // de empezar esta corrida: no hay nada nuevo que hacer hasta que se
    // reinicie el contenido.
    public bool YaCompletado { get; set; }
}

// Cave of Space-Time (DungeonBattle): recorre el tablero en forma de rombo
// (filas de 1,2,3,2,3,2,3,2,3,2,1 salas) calculando, para cada capa, todos
// los caminos posibles desde la sala actual hasta la ultima fila (misma
// regla de adyacencia que el original: al angostar la fila siguiente, la
// sala vecina es X o X-1; al ensanchar o mantener, es X o X+1), y elige el
// camino que mas recompensa acumula. Evita las salas de reclutar personaje
// de soporte (para progresar solo) salvo que sea la unica opcion posible, y
// compra el Tree of Life's Dew en las tiendas si esta disponible y alcanzan
// las monedas. Solo usa Hard Mode al pasar de la capa 2 a la 3 (igual que el
// original), nunca de la 1 a la 2. El elegido de la recompensa de relica al
// terminar una sala de batalla es siempre la de mayor rareza disponible.
//
// "informar" reporta cada sala en el momento en que se resuelve (a que se
// enfrenta, si gana o pierde, que reliquia elige, si compra en la tienda...)
// en vez de acumular todo para mostrarlo junto al final.
public class ServicioCuevaDelEspacioTiempo
{
    // Limite de vueltas del bucle principal: cada sala tarda pocas vueltas en
    // resolverse, este tope solo evita quedar atascado en un tipo de sala sin
    // manejar en vez de encadenar llamadas indefinidamente.
    private const int LimiteDeVueltasDeSeguridad = 400;
    private const string NombreDelArbolDeLaVida = "Tree of Life's Dew";

    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioCuevaDelEspacioTiempo(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<ResultadoCuevaDelEspacioTiempo> JugarAutomaticamente(long maximaQuestIdDeJefeSuperada, List<UserItemDtoInfo> saldoDeMonedas, Action<string> informar)
    {
        ResultadoCuevaDelEspacioTiempo resultado = new ResultadoCuevaDelEspacioTiempo();
        (ItemType Tipo, long Id)? arbolDeLaVida = EncontrarArbolDeLaVida();
        Dictionary<(ItemType, long), long> saldoLocal = UtilidadDeMonedas.ConstruirSaldo(saldoDeMonedas);
        bool puedeComprarAlgo = arbolDeLaVida != null && UtilidadDeMonedas.HayAlgoDeSaldo(saldoLocal);

        Dictionary<string, ApiCueva.GetBattleGridDataResponse> datosDeSala = new Dictionary<string, ApiCueva.GetBattleGridDataResponse>();
        Dictionary<int, List<DungeonBattleGrid>> mejoresCaminos = new Dictionary<int, List<DungeonBattleGrid>>();

        for (int vuelta = 0; vuelta < LimiteDeVueltasDeSeguridad; vuelta++)
        {
            ApiCueva.GetDungeonBattleInfoResponse info = await clienteDeApi
                .Post<ApiCueva.GetDungeonBattleInfoRequest, ApiCueva.GetDungeonBattleInfoResponse>(new ApiCueva.GetDungeonBattleInfoRequest(), urlServidorDelMundo);

            DungeonBattleLayer capa = info.CurrentDungeonBattleLayer;
            UserDungeonBattleDtoInfo estado = info.UserDungeonDtoInfo;
            DungeonBattleGrid actual = capa.GetGridByDungeonGridGuid(estado.CurrentGridGuid);

            if (estado.CurrentGridState == DungeonBattleGridState.Reward)
            {
                string mejora = await ElegirRecompensaDeRelica(info, actual);
                if (mejora != null)
                    informar($"Reliquia elegida: {mejora}");
                continue;
            }

            if (estado.CurrentGridState == DungeonBattleGridState.Done)
            {
                DungeonBattleGrid siguiente = await ObtenerSiguienteGrid(info, capa, actual, datosDeSala, mejoresCaminos, puedeComprarAlgo);
                if (siguiente != null)
                {
                    await clienteDeApi.Post<ApiCueva.SelectGridRequest, ApiCueva.SelectGridResponse>(
                        new ApiCueva.SelectGridRequest { DungeonGridGuid = siguiente.DungeonGridGuid, CurrentTermId = info.CurrentTermId }, urlServidorDelMundo);
                    continue;
                }

                // No se usa UserDungeonBattleDtoInfo.IsDoneRewardClearLayer: revienta con
                // NullReferenceException cuando DoneRewardClearLayers todavia es null (nada
                // reclamado en la corrida), que es exactamente lo que impedia pasar de la capa 1.
                bool yaReclamada = (estado.DoneRewardClearLayers ?? new List<long>()).Contains(capa.LayerCount);
                if (!yaReclamada)
                {
                    ApiCueva.RewardClearLayerResponse recompensaDeCapa = await clienteDeApi
                        .Post<ApiCueva.RewardClearLayerRequest, ApiCueva.RewardClearLayerResponse>(
                            new ApiCueva.RewardClearLayerRequest { ClearedLayer = capa.LayerCount, DungeonBattleDifficultyType = capa.DungeonDifficultyType, CurrentTermId = info.CurrentTermId },
                            urlServidorDelMundo);
                    informar($"Capa {capa.LayerCount} completada:");
                    InformarObjetos(informar, recompensaDeCapa.RewardItems);
                    resultado.CapasCompletadas++;
                }

                if (capa.LayerCount >= 3)
                {
                    // Si en la primerisima vuelta ya estabamos en la ultima
                    // capa con su recompensa ya reclamada, no habia nada que
                    // hacer desde el principio.
                    resultado.YaCompletado = vuelta == 0 && yaReclamada;
                    break;
                }

                // Igual que el original: Hard Mode solo se pide al pasar de la
                // capa 2 a la 3 (y solo si esta desbloqueado). De la 1 a la 2
                // siempre es Normal; pedir Hard ahi es lo que causaba
                // DungeonBattleNextLayerNotFound.
                DungeonBattleDifficultyType dificultad = capa.LayerCount == 2 && EsHardModeDisponible(maximaQuestIdDeJefeSuperada)
                    ? DungeonBattleDifficultyType.Hard
                    : DungeonBattleDifficultyType.Normal;
                await clienteDeApi.Post<ApiCueva.ProceedLayerRequest, ApiCueva.ProceedLayerResponse>(
                    new ApiCueva.ProceedLayerRequest { DungeonDifficultyType = dificultad, CurrentTermId = info.CurrentTermId }, urlServidorDelMundo);

                datosDeSala.Clear();
                mejoresCaminos.Clear();
                continue;
            }

            // Selected o SkipShop: hay que actuar sobre la sala actual segun su tipo.
            DungeonBattleGridMB tipoDeSala = ServicioDatosMaestros.Cargados ? Masters.DungeonBattleGridTable.GetById(actual.DungeonGridId) : null;
            if (tipoDeSala == null)
                break;

            if (tipoDeSala.IsBattleType())
            {
                await PelearEnSala(info, capa, actual, resultado, informar);
                continue;
            }

            switch (tipoDeSala.DungeonGridType)
            {
                case DungeonBattleGridType.Shop:
                    informar($"Tienda en {DescribirUbicacion(capa, actual)}");
                    bool comprado = await ComprarEnTienda(info, actual, arbolDeLaVida, saldoLocal);
                    resultado.ArbolDeLaVidaComprado |= comprado;
                    informar(comprado ? "Tree of Life's Dew comprado." : "Nada que comprar.");
                    break;

                case DungeonBattleGridType.JoinCharacter:
                    informar($"Reclutando invitado en {DescribirUbicacion(capa, actual)}");
                    await ReclutarSoporteForzado(info, actual);
                    break;

                case DungeonBattleGridType.Recovery:
                    informar($"Recuperando en {DescribirUbicacion(capa, actual)}");
                    await clienteDeApi.Post<ApiCueva.ExecRecoveryRequest, ApiCueva.ExecRecoveryResponse>(
                        new ApiCueva.ExecRecoveryRequest { DungeonGridGuid = actual.DungeonGridGuid, IsHealed = true, CurrentTermId = info.CurrentTermId }, urlServidorDelMundo);
                    break;

                case DungeonBattleGridType.Revival:
                    informar($"Reviviendo en {DescribirUbicacion(capa, actual)}");
                    await clienteDeApi.Post<ApiCueva.ExecReviveRequest, ApiCueva.ExecReviveResponse>(
                        new ApiCueva.ExecReviveRequest { DungeonGridGuid = actual.DungeonGridGuid, IsRevived = true, CurrentTermId = info.CurrentTermId }, urlServidorDelMundo);
                    break;

                case DungeonBattleGridType.RelicReinforce:
                    informar($"Reforzando reliquia en {DescribirUbicacion(capa, actual)}");
                    await clienteDeApi.Post<ApiCueva.ExecReinforceRelicRequest, ApiCueva.ExecReinforceRelicResponse>(
                        new ApiCueva.ExecReinforceRelicRequest { DungeonGridGuid = actual.DungeonGridGuid, CurrentTermId = info.CurrentTermId }, urlServidorDelMundo);
                    break;

                default:
                    // Salas pasivas (punto de partida, cofre del tesoro): no
                    // requieren accion, se completan solas al seleccionarlas.
                    // Simplemente se vuelve a consultar el estado en la
                    // siguiente vuelta hasta que pase a "Done"; el limite de
                    // vueltas del bucle principal ya protege contra un tipo
                    // realmente no reconocido que nunca avance.
                    break;
            }
        }

        return resultado;
    }

    private static string DescribirUbicacion(DungeonBattleLayer capa, DungeonBattleGrid grid)
    {
        return $"Nivel {capa.LayerCount}, fila {grid.Y + 1}, columna {grid.X + 1}";
    }

    private static void InformarObjetos(Action<string> informar, List<UserItem> objetos)
    {
        foreach (UserItem objeto in objetos ?? new List<UserItem>())
            informar($"  - {UtilidadDeItems.ObtenerNombre(objeto.ItemType, objeto.ItemId)}({objeto.ItemId}) : {objeto.ItemCount}");
    }

    private async Task PelearEnSala(ApiCueva.GetDungeonBattleInfoResponse info, DungeonBattleLayer capa, DungeonBattleGrid grid, ResultadoCuevaDelEspacioTiempo resultado, Action<string> informar)
    {
        informar($"Combatiendo en {DescribirUbicacion(capa, grid)}");

        List<string> guidsDisponibles = (info.UserDungeonBattleCharacterDtoInfos ?? new List<UserDungeonBattleCharacterDtoInfo>())
            .Where(personaje => personaje.CurrentHpPerMill > 0 && !personaje.IsGuest())
            .Select(personaje => personaje.Guid)
            .ToList();

        ApiCueva.ExecBattleResponse batalla = await clienteDeApi.Post<ApiCueva.ExecBattleRequest, ApiCueva.ExecBattleResponse>(
            new ApiCueva.ExecBattleRequest { DungeonGridGuid = grid.DungeonGridGuid, CharacterGuids = guidsDisponibles, CurrentTermId = info.CurrentTermId },
            urlServidorDelMundo);

        resultado.SalasDeBatallaCompletadas++;
        bool victoria = batalla.BattleSimulationResult?.BattleEndInfo?.IsWinAttacker() ?? false;
        informar(victoria ? "Victoria" : "Derrota");
        InformarObjetos(informar, batalla.BattleRewardResult?.FixedItemList);
        InformarObjetos(informar, batalla.BattleRewardResult?.DropItemList);

        await clienteDeApi.Post<ApiCueva.FinishBattleRequest, ApiCueva.FinishBattleResponse>(
            new ApiCueva.FinishBattleRequest { DungeonGridGuid = grid.DungeonGridGuid, VisitDungeonCount = 1, CurrentTermId = info.CurrentTermId }, urlServidorDelMundo);

        // La recompensa de relica (si la sala la da) aparece de inmediato como
        // estado "Reward" al reconsultar; se resuelve aca mismo para que el
        // aviso de la batalla y el de la mejora elegida salgan seguidos.
        ApiCueva.GetDungeonBattleInfoResponse infoActualizada = await clienteDeApi
            .Post<ApiCueva.GetDungeonBattleInfoRequest, ApiCueva.GetDungeonBattleInfoResponse>(new ApiCueva.GetDungeonBattleInfoRequest(), urlServidorDelMundo);

        if (infoActualizada.UserDungeonDtoInfo.CurrentGridState == DungeonBattleGridState.Reward)
        {
            string mejora = await ElegirRecompensaDeRelica(infoActualizada, grid);
            if (mejora != null)
                informar($"Reliquia elegida: {mejora}");
        }
    }

    // Compra el Tree of Life's Dew si la tienda de esta sala lo ofrece y hay
    // saldo suficiente de la moneda que pide; en cualquier caso, sale de la
    // tienda para poder seguir avanzando.
    private async Task<bool> ComprarEnTienda(ApiCueva.GetDungeonBattleInfoResponse info, DungeonBattleGrid grid,
        (ItemType Tipo, long Id)? arbolDeLaVida, Dictionary<(ItemType, long), long> saldoLocal)
    {
        TradeShopItem itemDeArbol = BuscarArbolDeLaVidaEnTienda(info, grid, arbolDeLaVida);
        bool comprado = itemDeArbol != null && UtilidadDeMonedas.AlcanzaElPrecio(itemDeArbol, saldoLocal);

        if (comprado)
        {
            await clienteDeApi.Post<ApiCueva.ExecShopRequest, ApiCueva.ExecShopResponse>(
                new ApiCueva.ExecShopRequest { DungeonGridGuid = grid.DungeonGridGuid, TradeShopItemId = itemDeArbol.TradeShopItemId, CurrentTermId = info.CurrentTermId },
                urlServidorDelMundo);
            UtilidadDeMonedas.DescontarPrecio(itemDeArbol, saldoLocal);
        }

        await clienteDeApi.Post<ApiCueva.LeaveShopRequest, ApiCueva.LeaveShopResponse>(
            new ApiCueva.LeaveShopRequest { DungeonGridGuid = grid.DungeonGridGuid, CurrentTermId = info.CurrentTermId }, urlServidorDelMundo);

        return comprado;
    }

    private static TradeShopItem BuscarArbolDeLaVidaEnTienda(ApiCueva.GetDungeonBattleInfoResponse info, DungeonBattleGrid grid, (ItemType Tipo, long Id)? arbolDeLaVida)
    {
        if (arbolDeLaVida == null)
            return null;

        UserDungeonBattleShopDtoInfo tienda = (info.UserDungeonBattleShopDtoInfos ?? new List<UserDungeonBattleShopDtoInfo>())
            .FirstOrDefault(t => t.GridGuid == grid.DungeonGridGuid);
        if (tienda == null)
            return null;

        return (tienda.TradeShopItemList ?? new List<TradeShopItem>())
            .FirstOrDefault(item => !item.IsSoldOut() && item.GiveItem.ItemType == arbolDeLaVida.Value.Tipo && item.GiveItem.ItemId == arbolDeLaVida.Value.Id);
    }

    // Recluta al invitado de menor poder de combate disponible: evitar estas
    // salas ya se resuelve priorizando otros caminos; si de todas formas es
    // la unica opcion, se minimiza cuanto se invierte en el personaje de soporte.
    private async Task ReclutarSoporteForzado(ApiCueva.GetDungeonBattleInfoResponse info, DungeonBattleGrid grid)
    {
        if (info.UserDungeonDtoInfo.GuestCharacterMap == null
            || !info.UserDungeonDtoInfo.GuestCharacterMap.TryGetValue(grid.DungeonGridGuid, out List<long> idsDeGuia))
            return;

        List<long> idsDePersonaje = ServicioDatosMaestros.Cargados
            ? idsDeGuia.Select(id => Masters.DungeonBattleGuestTable.GetById(id)?.CharacterId ?? 0).Where(id => id > 0).ToList()
            : new List<long>();

        UserDungeonBattleGuestCharacterDtoInfo candidato = (info.UserDungeonBattleGuestCharacterDtoInfos ?? new List<UserDungeonBattleGuestCharacterDtoInfo>())
            .Where(invitado => idsDePersonaje.Contains(invitado.CharacterId))
            .OrderBy(invitado => invitado.BattlePower)
            .FirstOrDefault();

        if (candidato == null)
            return;

        await clienteDeApi.Post<ApiCueva.ExecGuestRequest, ApiCueva.ExecGuestResponse>(
            new ApiCueva.ExecGuestRequest { DungeonGridGuid = grid.DungeonGridGuid, GuestMBId = candidato.CharacterId, CurrentTermId = info.CurrentTermId }, urlServidorDelMundo);
    }

    // Prioridad: 1) mejoras que hagan daño en porcentaje de vida (detectadas
    // por texto en la descripcion, no hay un campo de datos maestros que las
    // marque como tales); 2) mejoras del elemento del personaje vivo con mas
    // poder de combate del equipo (no hay un stat de Ataque puro disponible
    // sin recalcular toda la formula de stats; el poder de combate ya lo pesa
    // con el coeficiente mas alto); 3) al azar.
    private async Task<string> ElegirRecompensaDeRelica(ApiCueva.GetDungeonBattleInfoResponse info, DungeonBattleGrid grid)
    {
        List<long> opciones = info.RewardRelicIds ?? new List<long>();
        if (opciones.Count == 0)
            return null;

        long elegido = ServicioDatosMaestros.Cargados ? ElegirMejorRelica(opciones, info) : opciones.First();

        await clienteDeApi.Post<ApiCueva.RewardBattleReceiveRelicRequest, ApiCueva.RewardBattleReceiveRelicResponse>(
            new ApiCueva.RewardBattleReceiveRelicRequest { DungeonGridGuid = grid?.DungeonGridGuid, SelectedRelicId = elegido, CurrentTermId = info.CurrentTermId },
            urlServidorDelMundo);

        if (!ServicioDatosMaestros.Cargados)
            return null;

        DungeonBattleRelicMB relicaElegida = Masters.DungeonBattleRelicTable.GetById(elegido);
        return relicaElegida != null ? Masters.TextResourceTable.Get(relicaElegida.NameKey) : null;
    }

    private static long ElegirMejorRelica(List<long> opciones, ApiCueva.GetDungeonBattleInfoResponse info)
    {
        long candidataPorcentual = opciones.FirstOrDefault(EsMejoraDeDanioPorcentual);
        if (candidataPorcentual != 0)
            return candidataPorcentual;

        ElementType? elementoPrincipal = ElementoDelPersonajeConMasPoder(info);
        if (elementoPrincipal != null)
        {
            DungeonBattleRelicBattlePowerBonusTargetType tipoBuscado = MapearElementoATipoDeRelica(elementoPrincipal.Value);
            long candidataPorElemento = opciones.FirstOrDefault(id =>
            {
                DungeonBattleRelicMB relica = Masters.DungeonBattleRelicTable.GetById(id);
                return relica != null && (relica.BattlePowerBonusTargetType == tipoBuscado || relica.BattlePowerBonusTargetType == DungeonBattleRelicBattlePowerBonusTargetType.All);
            });
            if (candidataPorElemento != 0)
                return candidataPorElemento;
        }

        return opciones[new Random().Next(opciones.Count)];
    }

    private static bool EsMejoraDeDanioPorcentual(long id)
    {
        DungeonBattleRelicMB relica = Masters.DungeonBattleRelicTable.GetById(id);
        if (relica == null)
            return false;

        string descripcion = Masters.TextResourceTable.Get(relica.DescriptionKey) ?? "";
        return descripcion.Contains("%")
            && descripcion.IndexOf("HP", StringComparison.OrdinalIgnoreCase) >= 0
            && (descripcion.IndexOf("damage", StringComparison.OrdinalIgnoreCase) >= 0 || descripcion.IndexOf("dmg", StringComparison.OrdinalIgnoreCase) >= 0);
    }

    private static ElementType? ElementoDelPersonajeConMasPoder(ApiCueva.GetDungeonBattleInfoResponse info)
    {
        UserDungeonBattleCharacterDtoInfo mejor = (info.UserDungeonBattleCharacterDtoInfos ?? new List<UserDungeonBattleCharacterDtoInfo>())
            .Where(personaje => personaje.CurrentHpPerMill > 0 && !personaje.IsGuest())
            .OrderByDescending(personaje => info.GetBattlePower(personaje.Guid))
            .FirstOrDefault();

        if (mejor == null)
            return null;

        return Masters.CharacterTable.GetById(mejor.CharacterId)?.ElementType;
    }

    private static DungeonBattleRelicBattlePowerBonusTargetType MapearElementoATipoDeRelica(ElementType elemento)
    {
        switch (elemento)
        {
            case ElementType.Blue: return DungeonBattleRelicBattlePowerBonusTargetType.ElementBlue;
            case ElementType.Red: return DungeonBattleRelicBattlePowerBonusTargetType.ElementRed;
            case ElementType.Green: return DungeonBattleRelicBattlePowerBonusTargetType.ElementGreen;
            case ElementType.Yellow: return DungeonBattleRelicBattlePowerBonusTargetType.ElementYellow;
            default: return DungeonBattleRelicBattlePowerBonusTargetType.All;
        }
    }

    private static bool EsHardModeDisponible(long maximaQuestIdDeJefeSuperada)
    {
        if (!ServicioDatosMaestros.Cargados)
            return false;

        OpenContentMB desbloqueo = Masters.OpenContentTable.GetByOpenCommandType(OpenCommandType.DungeonBattleHardMode);
        return desbloqueo != null && maximaQuestIdDeJefeSuperada >= desbloqueo.OpenContentValue;
    }

    // Enumera las paginas de datos maestros de items buscando el nombre en
    // ingles exacto: es la unica forma de identificar el objeto sin
    // depender de un Id fijo (puede variar entre versiones del juego).
    private static (ItemType Tipo, long Id)? EncontrarArbolDeLaVida()
    {
        if (!ServicioDatosMaestros.Cargados)
            return null;

        ItemMB objeto = (Masters.ItemTable.GetArray() ?? Array.Empty<ItemMB>())
            .FirstOrDefault(item => string.Equals(Masters.TextResourceTable.Get(item.NameKey), NombreDelArbolDeLaVida, StringComparison.OrdinalIgnoreCase));

        return objeto != null ? (objeto.ItemType, objeto.Id) : null;
    }

    // Calcula, para la capa actual, todos los caminos posibles desde la sala
    // actual hasta la ultima fila y se queda con el de mayor recompensa
    // acumulada. Se recalcula solo si no hay un camino cacheado para esta
    // capa, o si la sala actual ya no pertenece al camino cacheado (por
    // ejemplo, al entrar a una capa nueva).
    private async Task<DungeonBattleGrid> ObtenerSiguienteGrid(ApiCueva.GetDungeonBattleInfoResponse info, DungeonBattleLayer capa, DungeonBattleGrid actual,
        Dictionary<string, ApiCueva.GetBattleGridDataResponse> datosDeSala, Dictionary<int, List<DungeonBattleGrid>> mejoresCaminos, bool puedeComprarAlgo)
    {
        if (!mejoresCaminos.TryGetValue(capa.LayerCount, out List<DungeonBattleGrid> mejorCamino)
            || mejorCamino.All(grid => grid.DungeonGridGuid != actual.DungeonGridGuid))
        {
            DungeonBattleGrid[][] filas = capa.DungeonGrids
                .GroupBy(grid => grid.Y)
                .OrderBy(grupo => grupo.Key)
                .Select(grupo => grupo.OrderBy(grid => grid.X).ToArray())
                .ToArray();

            if (ServicioDatosMaestros.Cargados)
            {
                foreach (DungeonBattleGrid grid in capa.DungeonGrids)
                {
                    if (datosDeSala.ContainsKey(grid.DungeonGridGuid))
                        continue;

                    DungeonBattleGridMB tipoDeSala = Masters.DungeonBattleGridTable.GetById(grid.DungeonGridId);
                    if (tipoDeSala == null || !tipoDeSala.IsBattleType())
                        continue;

                    datosDeSala[grid.DungeonGridGuid] = await clienteDeApi
                        .Post<ApiCueva.GetBattleGridDataRequest, ApiCueva.GetBattleGridDataResponse>(
                            new ApiCueva.GetBattleGridDataRequest { DungeonGridGuid = grid.DungeonGridGuid, CurrentTermId = info.CurrentTermId }, urlServidorDelMundo);
                }
            }

            List<List<DungeonBattleGrid>> todosLosCaminos = new List<List<DungeonBattleGrid>>();
            CalcularCaminos(actual, new List<DungeonBattleGrid>(), todosLosCaminos, filas);

            mejorCamino = todosLosCaminos.OrderByDescending(camino => PuntuarCamino(camino, datosDeSala, puedeComprarAlgo)).First();
            mejoresCaminos[capa.LayerCount] = mejorCamino;
        }

        int indiceActual = mejorCamino.FindIndex(grid => grid.DungeonGridGuid == actual.DungeonGridGuid);
        return indiceActual == mejorCamino.Count - 1 ? null : mejorCamino[indiceActual + 1];
    }

    private static void CalcularCaminos(DungeonBattleGrid actual, List<DungeonBattleGrid> caminoActual, List<List<DungeonBattleGrid>> todosLosCaminos, DungeonBattleGrid[][] filas)
    {
        caminoActual.Add(actual);

        if (actual.Y == filas.Length - 1)
        {
            todosLosCaminos.Add(new List<DungeonBattleGrid>(caminoActual));
        }
        else
        {
            foreach (DungeonBattleGrid siguiente in filas[actual.Y + 1])
            {
                if (SonAdyacentes(actual, siguiente, filas))
                    CalcularCaminos(siguiente, caminoActual, todosLosCaminos, filas);
            }
        }

        caminoActual.RemoveAt(caminoActual.Count - 1);
    }

    // Misma regla que el original: al pasar a una fila con menos salas, la
    // vecina es X o X-1; al pasar a una fila con igual o mas salas, es X o X+1.
    private static bool SonAdyacentes(DungeonBattleGrid actual, DungeonBattleGrid siguiente, DungeonBattleGrid[][] filas)
    {
        if (filas[actual.Y].Length > filas[siguiente.Y].Length)
            return siguiente.X == actual.X || siguiente.X == actual.X - 1;
        return siguiente.X == actual.X || siguiente.X == actual.X + 1;
    }

    // Puntuacion simple y transparente: suma la cantidad de recompensa de
    // cada sala de batalla del camino (las especiales pesan el doble),
    // bonifica cofres del tesoro y tiendas, y penaliza fuertemente las salas
    // de reclutar personaje de soporte para evitarlas salvo que sea la unica
    // via posible.
    private static double PuntuarCamino(List<DungeonBattleGrid> camino, Dictionary<string, ApiCueva.GetBattleGridDataResponse> datosDeSala, bool puedeComprarAlgo)
    {
        double puntuacion = 0;

        foreach (DungeonBattleGrid grid in camino)
        {
            DungeonBattleGridMB tipoDeSala = ServicioDatosMaestros.Cargados ? Masters.DungeonBattleGridTable.GetById(grid.DungeonGridId) : null;
            if (tipoDeSala == null)
                continue;

            if (tipoDeSala.IsBattleType())
            {
                puntuacion += PuntuarSalaDeBatalla(grid, datosDeSala);
                continue;
            }

            switch (tipoDeSala.DungeonGridType)
            {
                case DungeonBattleGridType.JoinCharacter: puntuacion -= 1000; break;
                case DungeonBattleGridType.TreasureChest: puntuacion += 50; break;
                // Sin gemas para comprar el Tree of Life's Dew no hay razon
                // para preferir entrar en una tienda: queda neutra.
                case DungeonBattleGridType.Shop when puedeComprarAlgo: puntuacion += 5; break;
            }
        }

        return puntuacion;
    }

    private static double PuntuarSalaDeBatalla(DungeonBattleGrid grid, Dictionary<string, ApiCueva.GetBattleGridDataResponse> datosDeSala)
    {
        if (!datosDeSala.TryGetValue(grid.DungeonGridGuid, out ApiCueva.GetBattleGridDataResponse datos))
            return 10;

        return (datos.NormalRewardItemList ?? new List<UserItem>()).Sum(objeto => objeto.ItemCount)
            + (datos.SpecialRewardItemList ?? new List<UserItem>()).Sum(objeto => objeto.ItemCount) * 2;
    }
}
