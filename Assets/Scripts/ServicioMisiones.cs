using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.ApiInterface.Mission;
using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Data.Mission;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class ResultadoMisiones
{
    public List<UserItem> Objetos { get; set; } = new List<UserItem>();
    public List<UserCharacterDtoInfo> Personajes { get; set; } = new List<UserCharacterDtoInfo>();
}

// Misiones (Daily, Weekly, Main): igual que CompleteMissions() en el
// original, junta los ids de misiones sin reclamar de los tres grupos y los
// reclama de una sola vez. Ademas, igual que RewardMissonActivity() en el
// original, reclama los cofres de puntos acumulados (medallas de actividad)
// de cada grupo: son recompensas aparte de las misiones individuales, se
// desbloquean al completar cierta cantidad de misiones del dia/semana.
public class ServicioMisiones
{
    private static readonly List<MissionGroupType> GruposDeMisiones = new List<MissionGroupType>
    {
        MissionGroupType.Daily, MissionGroupType.Weekly, MissionGroupType.Main
    };

    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioMisiones(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<ResultadoMisiones> ReclamarMisionesPendientes()
    {
        ResultadoMisiones resultado = new ResultadoMisiones();

        GetMissionInfoResponse info = await ConsultarInfo();
        List<long> idsSinReclamar = (info.MissionInfoDict ?? new Dictionary<MissionGroupType, MissionInfo>())
            .Values.SelectMany(mision => mision.GetNotReceivedIdList()).ToList();

        if (idsSinReclamar.Count > 0)
        {
            RewardMissionResponse recompensa = await clienteDeApi.Post<RewardMissionRequest, RewardMissionResponse>(
                new RewardMissionRequest { TargetMissionIdList = idsSinReclamar }, urlServidorDelMundo);

            resultado.Objetos.AddRange(recompensa.RewardInfo?.ItemList ?? new List<UserItem>());
            resultado.Personajes.AddRange(recompensa.RewardInfo?.CharacterList ?? new List<UserCharacterDtoInfo>());

            // Reclamar misiones suma medallas de actividad: hay que volver a
            // consultar el estado de los cofres despues de esto, la foto de
            // antes de reclamar ya no refleja cuantas medallas hay ahora.
            info = await ConsultarInfo();
        }

        await ReclamarCofresDeActividad(info.MissionInfoDict ?? new Dictionary<MissionGroupType, MissionInfo>(), resultado);

        return resultado;
    }

    private Task<GetMissionInfoResponse> ConsultarInfo()
    {
        return clienteDeApi.Post<GetMissionInfoRequest, GetMissionInfoResponse>(
            new GetMissionInfoRequest { TargetMissionGroupList = GruposDeMisiones }, urlServidorDelMundo);
    }

    // Cofres de puntos acumulados (medallas de actividad) de Daily/Weekly/Main:
    // un mismo grupo puede tener varios cofres desbloqueados a la vez (uno
    // por cada hito de puntos alcanzado), cada uno se reclama por separado.
    private async Task ReclamarCofresDeActividad(Dictionary<MissionGroupType, MissionInfo> misionesPorGrupo, ResultadoMisiones resultado)
    {
        foreach (KeyValuePair<MissionGroupType, MissionInfo> grupo in misionesPorGrupo)
        {
            Dictionary<long, MissionActivityRewardStatusType> cofres = grupo.Value.UserMissionActivityDtoInfo?.RewardStatusDict;
            if (cofres == null)
                continue;

            foreach (KeyValuePair<long, MissionActivityRewardStatusType> cofre in cofres)
            {
                if (cofre.Value != MissionActivityRewardStatusType.NotReceived)
                    continue;

                TotalActivityMedalRewardMB datosDelCofre = ServicioDatosMaestros.Cargados ? Masters.TotalActivityMedalRewardTable.GetById(cofre.Key) : null;
                if (datosDelCofre == null)
                    continue;

                RewardMissionActivityResponse recompensa = await clienteDeApi.Post<RewardMissionActivityRequest, RewardMissionActivityResponse>(
                    new RewardMissionActivityRequest { MissionGroupType = grupo.Key, RequiredCount = datosDelCofre.RequiredActivityMedalCount }, urlServidorDelMundo);

                resultado.Objetos.AddRange(recompensa.RewardInfo?.ItemList ?? new List<UserItem>());
                resultado.Personajes.AddRange(recompensa.RewardInfo?.CharacterList ?? new List<UserCharacterDtoInfo>());
            }
        }
    }
}
