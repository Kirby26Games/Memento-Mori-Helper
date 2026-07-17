using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.BountyQuest;
using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiBounty = MementoMori.Ortega.Share.Data.ApiInterface.BountyQuest;

public enum TipoDePasoFuenteDeOraciones
{
    Reclamado,
    TropasEnviadas,
    Refrescado,
    SinDiamantesNiReintentosEnviandoTodo,
    SinMasMisiones
}

public class PasoFuenteDeOraciones
{
    public TipoDePasoFuenteDeOraciones Tipo { get; set; }
    public List<UserItem> Objetos { get; set; } = new List<UserItem>();
}

public class ResultadoFuenteDeOraciones
{
    // En el mismo orden en que ocurrieron, para poder narrar la ejecucion
    // paso a paso tal como la ve el jugador.
    public List<PasoFuenteDeOraciones> Pasos { get; set; } = new List<PasoFuenteDeOraciones>();
}

// Fountain of Prayers (BountyQuest): reclama recompensas pendientes de las
// tres categorias (Solo/Team/Guerrilla), despacha personajes a las misiones
// abiertas, y a partir de Rank 4 hace un refresh extra por rank (Rank4=1,
// Rank5=2... Rank8=5) mientras queden misiones Solo con recompensa de
// diamantes sin despachar.
public class ServicioFuenteDeOraciones
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;
    private readonly TimeSpan diferenciaHorariaDelMundo;

    public ServicioFuenteDeOraciones(ApiCliente clienteDeApi, string urlServidorDelMundo, TimeSpan diferenciaHorariaDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
        this.diferenciaHorariaDelMundo = diferenciaHorariaDelMundo;
    }

    private Task<ApiBounty.GetListResponse> ConsultarLista()
    {
        return clienteDeApi.Post<ApiBounty.GetListRequest, ApiBounty.GetListResponse>(new ApiBounty.GetListRequest(), urlServidorDelMundo);
    }

    // Igual que IsBountyQuestAvailable en el original: sin este desbloqueo de
    // progreso, la lista que devuelve el servidor viene vacia y no hay nada
    // que despachar ni reclamar.
    private static bool EsFuenteDeOracionesDisponible(long maximaQuestIdDeJefeSuperada)
    {
        if (!ServicioDatosMaestros.Cargados)
            return false;

        OpenContentMB desbloqueo = Masters.OpenContentTable.GetByOpenCommandType(OpenCommandType.BountyQuest);
        return desbloqueo != null && maximaQuestIdDeJefeSuperada >= desbloqueo.OpenContentValue;
    }

    public async Task<ResultadoFuenteDeOraciones> ReclamarYDespacharTropas(long maximaQuestIdDeJefeSuperada, List<UserCharacterDtoInfo> personajesDisponibles)
    {
        ResultadoFuenteDeOraciones resultado = new ResultadoFuenteDeOraciones();
        if (!EsFuenteDeOracionesDisponible(maximaQuestIdDeJefeSuperada))
        {
            RegistroDeConsolaDelJuego.Advertencia("Fountain of Prayers: bloqueado por el desbloqueo de progreso (EsFuenteDeOracionesDisponible=false).");
            return resultado;
        }

        ApiBounty.GetListResponse lista = await ConsultarLista();

        // Igual que en el original: "ahora" se calcula con la diferencia
        // horaria del mundo, no con UTC puro, para que una mision que ya
        // vencio segun el reloj del servidor no parezca "todavia en curso".
        long ahora = (DateTimeOffset.UtcNow + diferenciaHorariaDelMundo).ToUnixTimeMilliseconds();
        List<UserBountyQuestDtoInfo> misionesDelJugador = lista.UserBountyQuestDtoInfos ?? new List<UserBountyQuestDtoInfo>();
        List<long> idsListosParaReclamar = misionesDelJugador
            .Where(mision => mision.BountyQuestEndTime > 0 && !mision.IsReward && ahora > mision.BountyQuestEndTime)
            .Select(mision => mision.BountyQuestId)
            .ToList();

        RegistroDeConsolaDelJuego.Info(
            $"Fountain of Prayers: {misionesDelJugador.Count} mision(es) despachadas, {idsListosParaReclamar.Count} lista(s) para reclamar.");

        if (idsListosParaReclamar.Count > 0)
        {
            ApiBounty.RewardResponse recompensa = await clienteDeApi
                .Post<ApiBounty.RewardRequest, ApiBounty.RewardResponse>(
                    new ApiBounty.RewardRequest { BountyQuestIds = idsListosParaReclamar, ConsumeCurrency = 0, IsQuick = false }, urlServidorDelMundo);
            resultado.Pasos.Add(new PasoFuenteDeOraciones { Tipo = TipoDePasoFuenteDeOraciones.Reclamado, Objetos = recompensa.RewardItems ?? new List<UserItem>() });
            lista = await ConsultarLista();
        }

        resultado.Pasos.AddRange(await DespacharFormacion(lista, personajesDisponibles, soloDiamantes: false));

        long rank = lista.UserBoardRank;
        int refrescosRestantes = rank >= 4 ? (int)(rank - 3) : 0;
        int vueltasMaximas = refrescosRestantes + 3;

        for (int vuelta = 0; vuelta < vueltasMaximas; vuelta++)
        {
            lista = await ConsultarLista();

            if (!HayMisionesAbiertas(lista))
            {
                resultado.Pasos.Add(new PasoFuenteDeOraciones { Tipo = TipoDePasoFuenteDeOraciones.SinMasMisiones });
                break;
            }

            if (HayMisionesSoloDeDiamantesSinDespachar(lista))
            {
                // Quedaron misiones de diamantes sin poder despachar en el
                // paso anterior (por ejemplo, sin personajes libres): se
                // reintenta antes de gastar un refresh.
                resultado.Pasos.AddRange(await DespacharFormacion(lista, personajesDisponibles, soloDiamantes: true));
                continue;
            }

            if (refrescosRestantes > 0)
            {
                resultado.Pasos.Add(new PasoFuenteDeOraciones { Tipo = TipoDePasoFuenteDeOraciones.Refrescado });
                await clienteDeApi.Post<ApiBounty.RemakeRequest, ApiBounty.RemakeResponse>(new ApiBounty.RemakeRequest(), urlServidorDelMundo);
                refrescosRestantes--;

                lista = await ConsultarLista();
                resultado.Pasos.AddRange(await DespacharFormacion(lista, personajesDisponibles, soloDiamantes: true));
            }
            else
            {
                resultado.Pasos.Add(new PasoFuenteDeOraciones { Tipo = TipoDePasoFuenteDeOraciones.SinDiamantesNiReintentosEnviandoTodo });
                resultado.Pasos.AddRange(await DespacharFormacion(lista, personajesDisponibles, soloDiamantes: false));
            }
        }

        return resultado;
    }

    private async Task<List<PasoFuenteDeOraciones>> DespacharFormacion(ApiBounty.GetListResponse lista, List<UserCharacterDtoInfo> personajesDisponibles, bool soloDiamantes)
    {
        List<PasoFuenteDeOraciones> pasos = new List<PasoFuenteDeOraciones>();
        if (!ServicioDatosMaestros.Cargados)
            return pasos;

        List<BountyQuestStartInfo> formacion = CalcularFormacionAutomatica(lista, personajesDisponibles, soloDiamantes);
        Dictionary<long, BountyQuestInfo> misionesPorId = (lista.BountyQuestInfos ?? new List<BountyQuestInfo>())
            .ToDictionary(mision => mision.BountyQuestId);

        foreach (BountyQuestStartInfo envio in formacion)
        {
            await clienteDeApi.Post<ApiBounty.StartRequest, ApiBounty.StartResponse>(
                new ApiBounty.StartRequest { BountyQuestStartInfos = new List<BountyQuestStartInfo> { envio }, IsSplit = false }, urlServidorDelMundo);

            List<UserItem> recompensaPrometida = misionesPorId.TryGetValue(envio.BountyQuestId, out BountyQuestInfo mision) ? mision.RewardItems ?? new List<UserItem>() : new List<UserItem>();
            pasos.Add(new PasoFuenteDeOraciones { Tipo = TipoDePasoFuenteDeOraciones.TropasEnviadas, Objetos = recompensaPrometida });
        }

        return pasos;
    }

    private static bool HayMisionesAbiertas(ApiBounty.GetListResponse lista)
    {
        HashSet<long> misionesEnCurso = MisionesEnCurso(lista);
        return (lista.BountyQuestInfos ?? new List<BountyQuestInfo>()).Any(mision => !misionesEnCurso.Contains(mision.BountyQuestId));
    }

    private static bool HayMisionesSoloDeDiamantesSinDespachar(ApiBounty.GetListResponse lista)
    {
        HashSet<long> misionesEnCurso = MisionesEnCurso(lista);
        return (lista.BountyQuestInfos ?? new List<BountyQuestInfo>())
            .Where(mision => !misionesEnCurso.Contains(mision.BountyQuestId))
            .Any(mision => mision.BountyQuestType == BountyQuestType.Solo && (mision.RewardItems ?? new List<UserItem>()).Any(objeto => objeto.IsCurrency()));
    }

    private static HashSet<long> MisionesEnCurso(ApiBounty.GetListResponse lista)
    {
        return (lista.UserBountyQuestDtoInfos ?? new List<UserBountyQuestDtoInfo>())
            .Where(mision => mision.BountyQuestEndTime > 0)
            .Select(mision => mision.BountyQuestId)
            .ToHashSet();
    }

    // Reimplementacion de BountyQuestAutoFormationUtil.CalcAutoFormation del
    // original: agrupa por categoria, respeta los requisitos de rareza y
    // elemento de cada mision, y descarta la mision entera si no se pueden
    // cubrir todos sus requisitos con los personajes libres.
    private static List<BountyQuestStartInfo> CalcularFormacionAutomatica(ApiBounty.GetListResponse lista, List<UserCharacterDtoInfo> personajesDisponibles, bool soloDiamantes)
    {
        List<BountyQuestStartInfo> resultado = new List<BountyQuestStartInfo>();
        HashSet<long> misionesEnCurso = MisionesEnCurso(lista);

        IEnumerable<IGrouping<BountyQuestType, BountyQuestInfo>> gruposPorCategoria = (lista.BountyQuestInfos ?? new List<BountyQuestInfo>())
            .Where(mision => !misionesEnCurso.Contains(mision.BountyQuestId))
            .Where(mision => !soloDiamantes || (mision.BountyQuestType == BountyQuestType.Solo && (mision.RewardItems ?? new List<UserItem>()).Any(objeto => objeto.IsCurrency())))
            .GroupBy(mision => mision.BountyQuestType);

        foreach (IGrouping<BountyQuestType, BountyQuestInfo> grupo in gruposPorCategoria)
        {
            HashSet<string> guidsOcupados = (lista.UserBountyQuestDtoInfos ?? new List<UserBountyQuestDtoInfo>())
                .Where(mision => mision.BountyQuestType == grupo.Key)
                .SelectMany(mision => mision.StartMembers ?? new List<BountyQuestMemberInfo>())
                .Select(miembro => miembro.UserCharacterGuid)
                .ToHashSet();

            List<UserCharacterDtoInfo> candidatos = personajesDisponibles
                .Where(personaje => !guidsOcupados.Contains(personaje.Guid))
                .OrderBy(personaje => personaje.RarityFlags)
                .ToList();

            if (grupo.Key == BountyQuestType.Guerrilla)
                candidatos = OrdenarParaGuerrilla(candidatos);

            List<string> guidsUsadosEnEsteLote = new List<string>();

            foreach (BountyQuestInfo mision in grupo)
            {
                (CharacterRarityFlags rarezaMinima, int cantidadDeRareza, List<ElementType> elementosRequeridos) = InterpretarCondiciones(mision.BountyQuestConditionInfos);
                List<long> idsSeleccionados = new List<long>();
                List<BountyQuestMemberInfo> miembros = new List<BountyQuestMemberInfo>();

                if (mision.BountyQuestType == BountyQuestType.Team)
                {
                    UserBountyQuestMemberDtoInfo soporte = BuscarMiembroDeSoporte(lista, rarezaMinima, cantidadDeRareza, elementosRequeridos);
                    if (soporte == null)
                        continue;

                    CharacterMB personajeDeSoporte = Masters.CharacterTable.GetById(soporte.CharacterId);
                    if (cantidadDeRareza > 0) cantidadDeRareza--;
                    if (personajeDeSoporte != null) elementosRequeridos.Remove(personajeDeSoporte.ElementType);
                    idsSeleccionados.Add(soporte.CharacterId);
                    miembros.Add(new BountyQuestMemberInfo
                    {
                        CharacterId = soporte.CharacterId, CharacterRarityFlags = soporte.RarityFlags,
                        UserCharacterGuid = soporte.UserCharacterGuid, PlayerId = soporte.PlayerId
                    });
                }

                while (elementosRequeridos.Count > 0)
                {
                    CharacterRarityFlags rarezaBuscada = cantidadDeRareza > 0 ? rarezaMinima : CharacterRarityFlags.None;
                    UserCharacterDtoInfo elegido = BuscarPersonajePorRareza(candidatos, guidsUsadosEnEsteLote, idsSeleccionados, rarezaBuscada, elementosRequeridos);
                    if (elegido == null) break;

                    CharacterMB personajeMb = Masters.CharacterTable.GetById(elegido.CharacterId);
                    if (personajeMb != null) elementosRequeridos.Remove(personajeMb.ElementType);
                    if (cantidadDeRareza > 0) cantidadDeRareza--;
                    idsSeleccionados.Add(elegido.CharacterId);
                    miembros.Add(new BountyQuestMemberInfo
                    {
                        CharacterId = elegido.CharacterId, CharacterRarityFlags = elegido.RarityFlags,
                        UserCharacterGuid = elegido.Guid, PlayerId = elegido.PlayerId
                    });
                }

                while (cantidadDeRareza > 0)
                {
                    UserCharacterDtoInfo elegido = BuscarPersonajePorRareza(candidatos, guidsUsadosEnEsteLote, idsSeleccionados, rarezaMinima, null);
                    if (elegido == null) break;

                    idsSeleccionados.Add(elegido.CharacterId);
                    miembros.Add(new BountyQuestMemberInfo
                    {
                        CharacterId = elegido.CharacterId, CharacterRarityFlags = elegido.RarityFlags,
                        UserCharacterGuid = elegido.Guid, PlayerId = elegido.PlayerId
                    });
                    cantidadDeRareza--;
                }

                if (elementosRequeridos.Count > 0 || cantidadDeRareza > 0)
                    continue;

                resultado.Add(new BountyQuestStartInfo { BountyQuestId = mision.BountyQuestId, BountyQuestMemberInfos = miembros });
                guidsUsadosEnEsteLote.AddRange(miembros.Select(miembro => miembro.UserCharacterGuid));
            }
        }

        return resultado;
    }

    private static (CharacterRarityFlags rareza, int cantidad, List<ElementType> elementos) InterpretarCondiciones(List<BountyQuestConditionInfo> condiciones)
    {
        CharacterRarityFlags rareza = CharacterRarityFlags.None;
        int cantidad = 0;
        List<ElementType> elementos = new List<ElementType>();

        foreach (BountyQuestConditionInfo condicion in condiciones ?? new List<BountyQuestConditionInfo>())
        {
            if (condicion.BountyQuestConditionType == BountyQuestConditionType.Rarity)
            {
                rareza = condicion.Rarity;
                cantidad = condicion.RequireCount;
            }
            else
            {
                for (int i = 0; i < condicion.RequireCount; i++)
                    elementos.Add(condicion.ElementType);
            }
        }

        return (rareza, cantidad, elementos);
    }

    private static UserCharacterDtoInfo BuscarPersonajePorRareza(List<UserCharacterDtoInfo> personajes, List<string> guidsUsados, List<long> idsUsados,
        CharacterRarityFlags rarezaMinima, List<ElementType> elementosPermitidos)
    {
        foreach (UserCharacterDtoInfo personaje in personajes)
        {
            if (guidsUsados.Contains(personaje.Guid)) continue;
            if (idsUsados.Contains(personaje.CharacterId)) continue;
            if (rarezaMinima > personaje.RarityFlags) continue;

            if (elementosPermitidos != null)
            {
                CharacterMB personajeMb = Masters.CharacterTable.GetById(personaje.CharacterId);
                if (personajeMb == null || !elementosPermitidos.Contains(personajeMb.ElementType))
                    continue;
            }

            return personaje;
        }

        return null;
    }

    private static UserBountyQuestMemberDtoInfo BuscarMiembroDeSoporte(ApiBounty.GetListResponse lista, CharacterRarityFlags rarezaMinima, int cantidadDeRareza, List<ElementType> elementosRequeridos)
    {
        HashSet<string> guidsEnCurso = (lista.UserBountyQuestDtoInfos ?? new List<UserBountyQuestDtoInfo>())
            .SelectMany(mision => mision.StartMembers ?? new List<BountyQuestMemberInfo>())
            .Select(miembro => miembro.UserCharacterGuid)
            .ToHashSet();

        IEnumerable<UserBountyQuestMemberDtoInfo> candidatos = (lista.FriendAndGuildMemberUserBountyQuestMemberDtoInfos ?? new List<UserBountyQuestMemberDtoInfo>())
            .Where(miembro => !guidsEnCurso.Contains(miembro.UserCharacterGuid));

        foreach (UserBountyQuestMemberDtoInfo candidato in candidatos)
        {
            if (cantidadDeRareza > 0 && candidato.RarityFlags < rarezaMinima) continue;

            CharacterMB personajeMb = Masters.CharacterTable.GetById(candidato.CharacterId);
            if (personajeMb != null && elementosRequeridos.Contains(personajeMb.ElementType))
                return candidato;
        }

        return null;
    }

    private static List<UserCharacterDtoInfo> OrdenarParaGuerrilla(List<UserCharacterDtoInfo> personajes)
    {
        Dictionary<ElementType, int> cantidadPorElementoDeMayorRareza = ContarPorElementoDeMayorRareza(personajes);

        return personajes
            .OrderByDescending(personaje => RarezaClipeada(personaje.RarityFlags))
            .ThenByDescending(personaje => cantidadPorElementoDeMayorRareza.TryGetValue(
                Masters.CharacterTable.GetById(personaje.CharacterId)?.ElementType ?? ElementType.None, out int cantidad) ? cantidad : 0)
            .ThenBy(personaje => Masters.CharacterTable.GetById(personaje.CharacterId)?.ElementType ?? ElementType.None)
            .ThenBy(personaje => personaje.CharacterId)
            .ToList();
    }

    private static Dictionary<ElementType, int> ContarPorElementoDeMayorRareza(List<UserCharacterDtoInfo> personajes)
    {
        Dictionary<ElementType, CharacterRarityFlags> mayorRarezaPorElemento = new Dictionary<ElementType, CharacterRarityFlags>();
        Dictionary<ElementType, int> cantidadPorElemento = new Dictionary<ElementType, int>();

        foreach (UserCharacterDtoInfo personaje in personajes)
        {
            CharacterMB personajeMb = Masters.CharacterTable.GetById(personaje.CharacterId);
            if (personajeMb == null) continue;

            CharacterRarityFlags rarezaClipeada = RarezaClipeada(personaje.RarityFlags);
            if (mayorRarezaPorElemento.TryGetValue(personajeMb.ElementType, out CharacterRarityFlags rarezaActual))
            {
                if (rarezaActual < rarezaClipeada)
                {
                    mayorRarezaPorElemento[personajeMb.ElementType] = rarezaClipeada;
                    cantidadPorElemento[personajeMb.ElementType] = 1;
                }
                else
                    cantidadPorElemento[personajeMb.ElementType]++;
            }
            else
            {
                mayorRarezaPorElemento[personajeMb.ElementType] = rarezaClipeada;
                cantidadPorElemento[personajeMb.ElementType] = 1;
            }
        }

        return cantidadPorElemento;
    }

    private static CharacterRarityFlags RarezaClipeada(CharacterRarityFlags rareza)
    {
        return rareza < CharacterRarityFlags.LR ? rareza : CharacterRarityFlags.LR;
    }
}
