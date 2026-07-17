using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.ApiInterface.LoginBonus;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Data.LoginBonus;
using MementoMori.Ortega.Share.Master.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Recompensa de un hito de dias acumulados (3/7/15/25 segun datos maestros)
// reclamado en esta misma pasada, junto con lo que dio.
public class HitoDeLoginReclamado
{
    public int CantidadDeDiasRequerida { get; set; }
    public List<UserItem> Objetos { get; set; } = new List<UserItem>();
}

// Resultado de intentar reclamar la recompensa de login diario del calendario
// y los hitos de dias acumulados, junto con el estado completo del mes.
public class ResultadoLoginDiario
{
    public bool RecompensaDeCalendarioReclamada { get; set; }
    public List<UserItem> ObjetosDeCalendario { get; set; } = new List<UserItem>();

    public List<int> DiasDeCalendarioYaReclamados { get; set; } = new List<int>();
    public List<int> HitosDeDiasAcumuladosYaReclamados { get; set; } = new List<int>();
    public List<HitoDeLoginReclamado> HitosReclamadosAhora { get; set; } = new List<HitoDeLoginReclamado>();
}

// Recompensa de login por dia de calendario, y por dias acumulados en el mes.
public class ServicioRecompensaLoginDiario
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;
    private readonly TimeSpan diferenciaHorariaDelMundo;

    public ServicioRecompensaLoginDiario(ApiCliente clienteDeApi, string urlServidorDelMundo, TimeSpan diferenciaHorariaDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
        this.diferenciaHorariaDelMundo = diferenciaHorariaDelMundo;
    }

    public Task<GetMonthlyLoginBonusInfoResponse> ConsultarEstadoDelMes()
    {
        return clienteDeApi.Post<GetMonthlyLoginBonusInfoRequest, GetMonthlyLoginBonusInfoResponse>(
            new GetMonthlyLoginBonusInfoRequest(), urlServidorDelMundo);
    }

    // El dia de calendario UTC no siempre coincide con el dia que usa el
    // servidor para el login diario: el juego calcula "hoy" con la diferencia
    // horaria propia del grupo de servidores del mundo (TimeManager.ServerNow
    // en el original), no con UTC puro ni con el reloj local del dispositivo.
    private int DiaDeHoySegunElServidor()
    {
        return (DateTimeOffset.UtcNow + diferenciaHorariaDelMundo).Day;
    }

    public async Task<ResultadoLoginDiario> ReclamarTodoLoDisponibleHoy()
    {
        GetMonthlyLoginBonusInfoResponse estadoDelMes = await ConsultarEstadoDelMes();
        ResultadoLoginDiario resultado = new ResultadoLoginDiario
        {
            DiasDeCalendarioYaReclamados = new List<int>(estadoDelMes.ReceivedDailyRewardDayList ?? new List<int>()),
            HitosDeDiasAcumuladosYaReclamados = new List<int>(estadoDelMes.ReceivedLoginCountRewardDayList ?? new List<int>())
        };

        int diaDeHoy = DiaDeHoySegunElServidor();
        if (!estadoDelMes.ReceivedDailyRewardDayList.Contains(diaDeHoy))
        {
            ReceiveDailyLoginBonusResponse respuestaDeCalendario = await clienteDeApi
                .Post<ReceiveDailyLoginBonusRequest, ReceiveDailyLoginBonusResponse>(
                    new ReceiveDailyLoginBonusRequest { ReceiveDay = diaDeHoy }, urlServidorDelMundo);

            resultado.RecompensaDeCalendarioReclamada = true;
            resultado.ObjetosDeCalendario = respuestaDeCalendario.RewardItemList ?? new List<UserItem>();
            resultado.DiasDeCalendarioYaReclamados.Add(diaDeHoy);

            // Reclamar el calendario de hoy puede haber sumado un dia mas al
            // conteo mensual, justo lo que hace falta para desbloquear un
            // hito (3/7/15/25) en esta misma pasada: hay que refrescar antes
            // de mirar los hitos, o se compararia contra el conteo viejo.
            estadoDelMes = await ConsultarEstadoDelMes();
        }

        resultado.HitosReclamadosAhora = await ReclamarHitosDeDiasAcumulados(estadoDelMes);
        resultado.HitosDeDiasAcumuladosYaReclamados.AddRange(resultado.HitosReclamadosAhora.Select(hito => hito.CantidadDeDiasRequerida));

        return resultado;
    }

    // Igual que el foreach de GetLoginBonus() en el original: recorre todos
    // los hitos de dias acumulados configurados en datos maestros (normalmente
    // 3/7/15/25) y reclama los que ya se alcanzaron (dias de calendario
    // reclamados este mes >= el hito) y todavia no se habian reclamado.
    private async Task<List<HitoDeLoginReclamado>> ReclamarHitosDeDiasAcumulados(GetMonthlyLoginBonusInfoResponse estadoDelMes)
    {
        List<HitoDeLoginReclamado> hitosReclamados = new List<HitoDeLoginReclamado>();
        if (!ServicioDatosMaestros.Cargados)
            return hitosReclamados;

        MonthlyLoginBonusMB mesActual = Masters.MonthlyLoginBonusTable.GetById(estadoDelMes.MonthlyLoginBonusId);
        MonthlyLoginBonusRewardListMB listaDeRecompensas = mesActual != null ? Masters.MonthlyLoginBonusRewardListTable.GetById(mesActual.RewardListId) : null;
        int diasDeCalendarioReclamados = estadoDelMes.ReceivedDailyRewardDayList?.Count ?? 0;

        foreach (LoginCountRewardInfo hito in listaDeRecompensas?.LoginCountRewardList ?? new List<LoginCountRewardInfo>())
        {
            bool yaAlcanzado = hito.DayCount <= diasDeCalendarioReclamados;
            bool yaReclamado = estadoDelMes.ReceivedLoginCountRewardDayList?.Contains(hito.DayCount) ?? false;
            if (!yaAlcanzado || yaReclamado)
                continue;

            ReceiveLoginCountBonusResponse respuesta = await clienteDeApi
                .Post<ReceiveLoginCountBonusRequest, ReceiveLoginCountBonusResponse>(
                    new ReceiveLoginCountBonusRequest { ReceiveDayCount = hito.DayCount }, urlServidorDelMundo);

            hitosReclamados.Add(new HitoDeLoginReclamado { CantidadDeDiasRequerida = hito.DayCount, Objetos = respuesta.RewardItemList ?? new List<UserItem>() });
        }

        return hitosReclamados;
    }
}
