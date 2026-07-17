using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.ApiInterface.Auth;
using MementoMori.Ortega.Share.Data.Auth;
using MementoMori.Ortega.Share.Data.Battle.Result;
using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Data.Present;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Punto de entrada de la interfaz: cuentas -> mundos -> botones de
// recompensas del mundo actual. EjecutarSiNoHayOtraTareaEnCurso serializa
// todas las tareas de recompensa (incluidas las que lanza "Hacer todo") y
// deshabilita el resto de botones mientras una esta en curso.
//
// El unico try/catch de todo el archivo es el de IntentarReclamar: un
// manejador de clic (async void) sin ningun catch en su cadena de llamadas
// hace que Unity muestre una excepcion sin capturar y corte la ejecucion del
// boton. Ninguna otra funcion oculta ni reinterpreta errores del servidor.
public class InterfazMenu : MonoBehaviour
{
    [Header("Contenedores (con un Vertical/Horizontal Layout Group)")]
    [FormerlySerializedAs("accountButtonsContainer")] [SerializeField] private Transform contenedorBotonesCuentas;
    [FormerlySerializedAs("worldButtonsContainer")] [SerializeField] private Transform contenedorBotonesMundos;
    [SerializeField] private Transform contenedorBotonesDeFunciones;

    [Header("Prefab de botón (Button + Text como hijo)")]
    [FormerlySerializedAs("buttonPrefab")] [SerializeField] private Button prefabDeBoton;

    [Header("Alta rápida de cuenta (opcional, para pruebas)")]
    [FormerlySerializedAs("newUserIdField")] [SerializeField] private TMP_InputField campoNuevoIdentificadorDeUsuario;
    [FormerlySerializedAs("newClientKeyField")] [SerializeField] private TMP_InputField campoNuevaClaveDeCliente;
    [FormerlySerializedAs("newNicknameField")] [SerializeField] private TMP_InputField campoNuevoApodo;

    private List<CuentaJuego> cuentas;
    private string versionDeLaAplicacion;
    private SesionDeJuego sesionActual;
    private bool hayUnaTareaEnCurso;
    private readonly List<Button> botonesDeFunciones = new List<Button>();
    private CancellationTokenSource cancelacionAutoBoss;
    private CancellationTokenSource cancelacionAutoTorre;

    private async void Start()
    {
        cuentas = RepositorioDeCuentas.CargarCuentas();
        versionDeLaAplicacion = await ApiCliente.ConseguirVersionDelJuego();
        RegistroDeConsolaDelJuego.Info($"Versión de la aplicación detectada: {versionDeLaAplicacion}");

        // En segundo plano, sin esperar: los nombres de objetos son una mejora
        // sobre los mensajes (que igual muestran "Tipo #Id" si esto no
        // termina a tiempo o falla), no algo de lo que dependa poder entrar
        // a una cuenta y jugar. La continuacion solo reporta si termino en
        // error, para que un fallo silencioso no quede invisible.
        ServicioDatosMaestros.AsegurarCargados(new ApiCliente(versionDeLaAplicacion), SesionDeJuego.UrlBaseDeAutenticacion)
            .ContinueWith(tarea => RegistroDeConsolaDelJuego.Advertencia($"No se pudieron cargar los datos maestros: {tarea.Exception.GetBaseException().Message}"),
                TaskContinuationOptions.OnlyOnFaulted);

        ReconstruirBotonesDeCuentas();
    }

    // Llamable desde un botón "Agregar cuenta" en la interfaz.
    public void AlPulsarAgregarCuenta()
    {
        if (campoNuevoIdentificadorDeUsuario == null || campoNuevaClaveDeCliente == null)
            return;

        if (!long.TryParse(campoNuevoIdentificadorDeUsuario.text, out long identificadorDeUsuario))
        {
            RegistroDeConsolaDelJuego.Error("El identificador de usuario no es válido.");
            return;
        }

        CuentaJuego nuevaCuenta = new CuentaJuego
        {
            ID = identificadorDeUsuario,
            ClaveDeCliente = campoNuevaClaveDeCliente.text,
            Nombre = string.IsNullOrEmpty(campoNuevoApodo.text) ? identificadorDeUsuario.ToString() : campoNuevoApodo.text
        };

        cuentas.Add(nuevaCuenta);
        RepositorioDeCuentas.GuardarCuentas(cuentas);
        ReconstruirBotonesDeCuentas();
    }

    private void ReconstruirBotonesDeCuentas()
    {
        LimpiarHijos(contenedorBotonesCuentas);

        foreach (CuentaJuego cuenta in cuentas)
        {
            CuentaJuego cuentaCapturada = cuenta;
            Button boton = Instantiate(prefabDeBoton, contenedorBotonesCuentas);
            EstablecerEtiquetaDelBoton(boton, cuentaCapturada.Nombre);
            boton.onClick.AddListener(() => AlSeleccionarCuenta(cuentaCapturada));
        }
    }

    private async void AlSeleccionarCuenta(CuentaJuego cuenta)
    {
        RegistroDeConsolaDelJuego.Info($"== Iniciando sesión de la aplicación: {cuenta.Nombre} ==");
        sesionActual = new SesionDeJuego(cuenta, versionDeLaAplicacion);

        List<PlayerDataInfo> mundos = await sesionActual.IniciarSesionDeLaAplicacion();
        RegistroDeConsolaDelJuego.Info($"Cuenta con {mundos.Count} personaje(s).");

        LimpiarHijos(contenedorBotonesDeFunciones);
        ReconstruirBotonesDeMundos(mundos);
    }

    private void ReconstruirBotonesDeMundos(List<PlayerDataInfo> mundos)
    {
        LimpiarHijos(contenedorBotonesMundos);

        foreach (PlayerDataInfo mundo in mundos)
        {
            PlayerDataInfo mundoCapturado = mundo;
            Button boton = Instantiate(prefabDeBoton, contenedorBotonesMundos);
            EstablecerEtiquetaDelBoton(boton, $"{mundo.Name} (Mundo {mundo.WorldId}, Rango {mundo.PlayerRank})");
            boton.onClick.AddListener(() => AlSeleccionarMundo(mundoCapturado));
        }
    }

    private async void AlSeleccionarMundo(PlayerDataInfo mundo)
    {
        RegistroDeConsolaDelJuego.Info($"== Entrando en el mundo {mundo.WorldId} ==");
        await sesionActual.EntrarAlMundo(mundo);
        ImprimirDatosDeLaCuenta();

        ReconstruirBotonesDeFunciones();
    }

    // Un boton por cada recompensa del mundo actual, mas uno de "Hacer todo".
    private void ReconstruirBotonesDeFunciones()
    {
        LimpiarHijos(contenedorBotonesDeFunciones);
        botonesDeFunciones.Clear();

        AgregarBotonDeFuncion("Login Bonus", ReclamarRecompensaDeLoginDiario);
        AgregarBotonDeFuncion("Weekly Topics", ReclamarTemasSemanales);
        AgregarBotonDeFuncion("Regalo VIP diario", ReclamarRegaloVipDiario);
        AgregarBotonDeFuncion("Boost mensual", ReclamarBoostMensual);
        AgregarBotonDeFuncion("Recompensas de auto batalla", ReclamarRecompensasDeAutoBatalla);
        AgregarBotonDeFuncion("Puntos de amigos", ReclamarPuntosDeAmigos);
        AgregarBotonDeFuncion("Buzón de regalos", ReclamarBuzonDeRegalos);
        AgregarBotonDeFuncion("Guild", ReclamarGuild);
        AgregarBotonDeFuncion("Reap Quest", ReclamarBatallasRapidasDeJefe);
        AgregarBotonDeFuncion("Free Quick Battle", ReclamarAutoBatallaGratuita);
        AgregarBotonDeFuncion("Cave of Space-Time", JugarCuevaDelEspacioTiempo);
        AgregarBotonDeFuncion("Fountain of Prayers", ReclamarFuenteDeOraciones);
        AgregarBotonDeFuncion("Reap Tower of Infinity", ReclamarReapTorreInfinita);
        AgregarBotonDeFuncion("Battle League", PelearBattleLeague);
        AgregarBotonDeFuncion("Temple of Illusions", JugarTempleDeIlusiones);
        AgregarBotonDeFuncion("Awaken All", SubirDeRangoTodosLosPersonajes);
        AgregarBotonDeFuncion("Rankings", ReclamarRecompensasDeRanking);
        AgregarBotonDeFuncion("Memories", ReclamarRecuerdos);
        AgregarBotonDeFuncion("Smelt All", ReclamarSmeltAll);
        AgregarBotonDeFuncion("Missions", ReclamarMisiones);
        AgregarBotonDeFuncion("Hacer todo", ReclamarTodasLasRecompensas);
    }

    private void AgregarBotonDeFuncion(string etiqueta, Func<Task> tarea)
    {
        Button boton = Instantiate(prefabDeBoton, contenedorBotonesDeFunciones);
        EstablecerEtiquetaDelBoton(boton, etiqueta);
        boton.onClick.AddListener(() => EjecutarSiNoHayOtraTareaEnCurso(() => IntentarReclamar(etiqueta, tarea)));
        botonesDeFunciones.Add(boton);
    }

    // Serializa las tareas de recompensa: si ya hay una en marcha, la nueva se
    // ignora, y todos los botones de tareas quedan deshabilitados mientras dura.
    private async void EjecutarSiNoHayOtraTareaEnCurso(Func<Task> tarea)
    {
        if (hayUnaTareaEnCurso)
        {
            RegistroDeConsolaDelJuego.Advertencia("Espera a que termine la tarea actual antes de iniciar otra.");
            return;
        }

        hayUnaTareaEnCurso = true;
        HabilitarBotonesDeFunciones(false);
        await tarea();
        HabilitarBotonesDeFunciones(true);
        hayUnaTareaEnCurso = false;
    }

    private void HabilitarBotonesDeFunciones(bool habilitados)
    {
        foreach (Button boton in botonesDeFunciones)
            boton.interactable = habilitados;
    }

    // Cada recompensa se protege por separado: una fallida no interrumpe a las demas.
    private async Task ReclamarTodasLasRecompensas()
    {
        await IntentarReclamar("Login Bonus", ReclamarRecompensaDeLoginDiario);
        await IntentarReclamar("Weekly Topics", ReclamarTemasSemanales);
        await IntentarReclamar("Regalo VIP diario", ReclamarRegaloVipDiario);
        await IntentarReclamar("Boost mensual", ReclamarBoostMensual);
        await IntentarReclamar("Recompensas de auto batalla", ReclamarRecompensasDeAutoBatalla);
        await IntentarReclamar("Puntos de amigos", ReclamarPuntosDeAmigos);
        await IntentarReclamar("Buzón de regalos", ReclamarBuzonDeRegalos);
        await IntentarReclamar("Guild", ReclamarGuild);
        await IntentarReclamar("Reap Quest", ReclamarBatallasRapidasDeJefe);
        await IntentarReclamar("Free Quick Battle", ReclamarAutoBatallaGratuita);
        await IntentarReclamar("Cave of Space-Time", JugarCuevaDelEspacioTiempo);
        await IntentarReclamar("Fountain of Prayers", ReclamarFuenteDeOraciones);
        await IntentarReclamar("Reap Tower of Infinity", ReclamarReapTorreInfinita);
        await IntentarReclamar("Battle League", PelearBattleLeague);
        await IntentarReclamar("Temple of Illusions", JugarTempleDeIlusiones);
        await IntentarReclamar("Rankings", ReclamarRecompensasDeRanking);
        await IntentarReclamar("Memories", ReclamarRecuerdos);
        await IntentarReclamar("Smelt All", ReclamarSmeltAll);
        await IntentarReclamar("Missions", ReclamarMisiones);
        // Awaken All queda fuera de "Hacer todo" a proposito: a diferencia
        // del resto, consume personajes de forma irreversible. Solo se
        // ejecuta si se pulsa su boton explicitamente.
    }

    // Unico catch del archivo: limite necesario para que un error de servidor
    // se muestre como aviso en el registro en vez de tirar la excepcion sin
    // capturar hasta la consola de Unity. Para los codigos de error conocidos
    // (sin intentos hoy, saldo insuficiente) muestra un aviso legible en vez
    // del codigo crudo: es la red de seguridad para los casos donde no hay
    // forma de consultar el limite antes de intentar.
    private static async Task IntentarReclamar(string nombreDeLaRecompensa, Func<Task> accion)
    {
        try
        {
            RegistroDeConsolaDelJuego.Info($"== Reclamando: {nombreDeLaRecompensa} ==");
            await accion();
        }
        catch (Exception excepcion)
        {
            RegistroDeConsolaDelJuego.Advertencia($"No se pudo reclamar '{nombreDeLaRecompensa}': {DescribirError(excepcion)}");
        }
    }

    private static string DescribirError(Exception excepcion)
    {
        if (excepcion is not ExcepcionDeErrorDelServidor errorDelServidor)
            return excepcion.Message;

        switch (errorDelServidor.Codigo)
        {
            case ErrorCode.BattleBossNotEnoughBossChallengeCount:
            case ErrorCode.TowerBattleNotEnoughChallengeCount:
            case ErrorCode.BattlePvpOverPvpChallengeMaxCount:
            case ErrorCode.BattlePvpOverLegendLeagueChallengeMaxCount:
                return "no quedan intentos hoy.";
            case ErrorCode.ItemEditorNotEnoughCurrency:
                return "no hay saldo suficiente.";
            case ErrorCode.BattleBossNotEnoughVipLevelOrMaxQuestIdBossQuick:
                return "el reap rápido todavía no está desbloqueado (falta VIP o progreso).";
            default:
                return errorDelServidor.Message;
        }
    }

    // ===================== Una tarea por sistema, con su propio mensaje =====================

    private async Task ReclamarRecompensaDeLoginDiario()
    {
        ResultadoLoginDiario resultado = await sesionActual.RecompensaLoginDiario.ReclamarTodoLoDisponibleHoy();

        if (!resultado.RecompensaDeCalendarioReclamada)
        {
            RegistroDeConsolaDelJuego.Info("Login Bonus: ya estaba reclamada hoy.");
        }
        else
        {
            RegistroDeConsolaDelJuego.Info("Login Bonus reclamada:");
            ImprimirObjetos(resultado.ObjetosDeCalendario);
        }

        foreach (HitoDeLoginReclamado hito in resultado.HitosReclamadosAhora)
        {
            RegistroDeConsolaDelJuego.Info($"Login Bonus: hito de {hito.CantidadDeDiasRequerida} dias acumulados reclamado:");
            ImprimirObjetos(hito.Objetos);
        }

        RegistroDeConsolaDelJuego.Info($"Dias de calendario ya reclamados este mes: {string.Join(", ", resultado.DiasDeCalendarioYaReclamados)}");
        RegistroDeConsolaDelJuego.Info($"Hitos de dias acumulados ya reclamados: {string.Join(", ", resultado.HitosDeDiasAcumuladosYaReclamados)}");
    }

    // Diamantes semanales gratis, objetos comprables con oro (no diamantes) y
    // Tree of Life's Dew, estos dos ultimos solo si estan en descuento.
    private async Task ReclamarTemasSemanales()
    {
        List<IUserItem> objetos = await sesionActual.TemasSemanales.ReclamarOfertasDisponibles(sesionActual.DatosDeUsuarioActual.UserItemDtoInfo);

        if (objetos.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Weekly Topics: no hay ofertas disponibles para reclamar.");
            return;
        }

        RegistroDeConsolaDelJuego.Info("Weekly Topics reclamado:");
        ImprimirObjetos(objetos);
    }

    // UserSyncData.ExistVipDailyGift ya llega con los datos del mundo (viaja
    // en la sincronizacion completa de GetUserData): no hace falta llamar a
    // vip/getDailyGift para saber si ya se reclamo hoy.
    private async Task ReclamarRegaloVipDiario()
    {
        if (sesionActual.DatosDeUsuarioActual.ExistVipDailyGift != true)
        {
            RegistroDeConsolaDelJuego.Info("Regalo VIP diario: ya reclamado hoy.");
            return;
        }

        List<UserItem> objetos = await sesionActual.RecompensaVip.ReclamarRegaloDelDia();
        sesionActual.DatosDeUsuarioActual.ExistVipDailyGift = false;

        RegistroDeConsolaDelJuego.Info("Regalo VIP diario reclamado:");
        ImprimirObjetos(objetos);
    }

    private async Task ReclamarBoostMensual()
    {
        ResultadoBoostMensual resultado = await sesionActual.BoostMensual.ReclamarRegaloDelDia();

        switch (resultado.Estado)
        {
            case EstadoDelBoostMensual.SinBoostActivo:
                RegistroDeConsolaDelJuego.Info("Boost mensual: no tienes ningun Monthly Boost activo.");
                break;
            case EstadoDelBoostMensual.YaReclamadoHoy:
                RegistroDeConsolaDelJuego.Info("Boost mensual: ya reclamado hoy.");
                break;
            case EstadoDelBoostMensual.ReclamadoAhora:
                RegistroDeConsolaDelJuego.Info("Boost mensual reclamado:");
                ImprimirObjetos(resultado.Objetos);
                break;
        }
    }

    // La auto batalla siempre acumula ingresos de poblacion (oro/gemas), asi
    // que battle/rewardAutoBattle siempre tiene algo que devolver.
    private async Task ReclamarRecompensasDeAutoBatalla()
    {
        AutoBattleRewardResult resultado = await sesionActual.RecompensaAutoBatalla.ReclamarRecompensasAcumuladas();

        int derrotas = resultado.BattleCountAll - resultado.BattleCountWin;
        RegistroDeConsolaDelJuego.Info($"Auto batalla: {resultado.BattleCountWin} victorias, {derrotas} derrotas.");
        RegistroDeConsolaDelJuego.Info($"Ingresos de poblacion: Oro={resultado.GoldByPopulation} Gemas={resultado.PotentialJewelByPopulation}");

        RegistroDeConsolaDelJuego.Info("Recompensas de batalla:");
        ImprimirObjetos(resultado.BattleRewardResult.FixedItemList);
        ImprimirObjetos(resultado.BattleRewardResult.DropItemList);
    }

    private async Task ReclamarPuntosDeAmigos()
    {
        ResultadoPuntosDeAmigos resultado = await sesionActual.PuntosDeAmigos.RecolectarPuntosPendientes();

        switch (resultado.Estado)
        {
            case EstadoDePuntosDeAmigos.SinAmigos:
                RegistroDeConsolaDelJuego.Info("Puntos de amigos: no tienes amigos agregados.");
                break;
            case EstadoDePuntosDeAmigos.SinPuntosPendientes:
                RegistroDeConsolaDelJuego.Info("Puntos de amigos: no quedan puntos pendientes de reclamar.");
                break;
            case EstadoDePuntosDeAmigos.MaximoDiarioAlcanzado:
                RegistroDeConsolaDelJuego.Info($"Puntos de amigos: ya alcanzaste el maximo diario ({resultado.PuntosRecibidosHoy}/{resultado.MaximoDiario}).");
                break;
            case EstadoDePuntosDeAmigos.Recolectados:
                RegistroDeConsolaDelJuego.Info($"Puntos de amigos recolectados de {resultado.CantidadDeAmigosConPuntosPendientes} amigo(s).");
                break;
        }

        await GestionarAmigos();
    }

    // Cada regalo se reclama por separado (present/receiveItem sin PresentGuid
    // reclama todos de golpe, pero el servidor lo rechaza si hay demasiados
    // pendientes a la vez), mostrando lo que trae cada uno.
    private async Task ReclamarBuzonDeRegalos()
    {
        List<UserPresentDtoInfo> pendientes = (await sesionActual.BuzonDeRegalos.ListarRegalosPendientes())
            .Where(regalo => !regalo.IsReceived)
            .ToList();

        if (pendientes.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Buzón de regalos: no hay nada que reclamar.");
            return;
        }

        foreach (UserPresentDtoInfo regalo in pendientes)
        {
            List<PresentItem> objetos = await sesionActual.BuzonDeRegalos.ReclamarUnRegalo(regalo.Guid);
            RegistroDeConsolaDelJuego.Info($"Regalo '{regalo.Title}' reclamado:");
            ImprimirObjetos(objetos.Select(objeto => objeto.Item));
        }
    }

    // Guild Wars (Local Gvg) y World Wars (Global Gvg) solo si hay castillos
    // con recompensa pendiente; despues, todas las peleas de Guild Raid Boss
    // que aun tengan desafios libres.
    private async Task ReclamarGuild()
    {
        ResultadoRecompensasDeGuerraDeGremio recompensasDeGuerra = await sesionActual.Guild.ReclamarRecompensasDeGuerra();

        if (recompensasDeGuerra.ObjetosDeGuildWars.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Guild Wars: no hay recompensas pendientes.");
        }
        else
        {
            RegistroDeConsolaDelJuego.Info("Guild Wars reclamado:");
            ImprimirObjetos(recompensasDeGuerra.ObjetosDeGuildWars);
        }

        if (recompensasDeGuerra.ObjetosDeWorldWars.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("World Wars: no hay recompensas pendientes.");
        }
        else
        {
            RegistroDeConsolaDelJuego.Info("World Wars reclamado:");
            ImprimirObjetos(recompensasDeGuerra.ObjetosDeWorldWars);
        }

        long nivelVip = sesionActual.DatosDeUsuarioActual.UserStatusDtoInfo?.Vip ?? 0;
        long maximaQuestIdDeJefeSuperada = sesionActual.DatosDeUsuarioActual.UserBattleBossDtoInfo?.BossClearMaxQuestId ?? 0;
        List<ResultadoDeBatallaDeGuildRaid> batallas = await sesionActual.Guild.PelearTodosLosGuildRaidAbiertos(nivelVip, maximaQuestIdDeJefeSuperada);

        if (batallas.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Guild Raid: no hay ningun jefe abierto con desafios libres.");
            return;
        }

        foreach (ResultadoDeBatallaDeGuildRaid batalla in batallas)
        {
            RegistroDeConsolaDelJuego.Info($"Guild Raid vs {batalla.TipoDeJefe}: {(batalla.Victoria ? "victoria" : "derrota")}");
            ImprimirObjetos(batalla.Objetos);
        }
    }

    // Intenta hasta 3 batallas rapidas del jefe del mundo (de una vez si el
    // reap esta desbloqueado, si no una por una), igual que el original: sin
    // consultar antes ningun cupo diario, deteniendose en cuanto una batalla
    // no trae recompensa.
    private async Task ReclamarBatallasRapidasDeJefe()
    {
        long nivelVip = sesionActual.DatosDeUsuarioActual.UserStatusDtoInfo?.Vip ?? 0;
        long maximaQuestIdDeJefeSuperada = sesionActual.DatosDeUsuarioActual.UserBattleBossDtoInfo?.BossClearMaxQuestId ?? 0;
        List<ResultadoDeBatallaRapidaDeJefe> batallas = await sesionActual.BatallaRapidaDeJefe.ReclamarBatallasRapidas(nivelVip, maximaQuestIdDeJefeSuperada);

        if (batallas.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Reap Quest: no hay nada que reclamar.");
            return;
        }

        foreach (ResultadoDeBatallaRapidaDeJefe batalla in batallas)
        {
            RegistroDeConsolaDelJuego.Info("Reap Quest reclamada:");
            ImprimirObjetos(batalla.ObjetosFijos);
            ImprimirObjetos(batalla.ObjetosDeDrop);
        }
    }

    // Adelanto rapido gratuito de la auto batalla: uno por dia, mas los
    // adelantos extra que da el Monthly Boost si esta activo.
    private async Task ReclamarAutoBatallaGratuita()
    {
        ResultadoAutoBatallaGratuita resultado = await sesionActual.AutoBatallaGratuita.ReclamarAdelantoGratuitoDelDia();

        foreach (AutoBattleRewardResult recompensa in resultado.RecompensasPorBoostMensual)
        {
            RegistroDeConsolaDelJuego.Info("Adelanto por Monthly Boost reclamado:");
            ImprimirObjetos(recompensa.BattleRewardResult.FixedItemList);
            ImprimirObjetos(recompensa.BattleRewardResult.DropItemList);
        }

        if (resultado.YaUsadaHoy)
        {
            RegistroDeConsolaDelJuego.Info("Free Quick Battle: ya usado hoy.");
        }
        else
        {
            RegistroDeConsolaDelJuego.Info("Free Quick Battle reclamada:");
            ImprimirObjetos(resultado.RecompensaGratuita.BattleRewardResult.FixedItemList);
            ImprimirObjetos(resultado.RecompensaGratuita.BattleRewardResult.DropItemList);
        }
    }

    // Fountain of Prayers: reclama lo pendiente en Solo/Team/Guerrilla,
    // despacha personajes a todas las misiones abiertas, y a partir de Rank 4
    // hace refrescos extra (uno mas por cada rank) mientras queden misiones
    // Solo de diamantes sin despachar.
    private async Task ReclamarFuenteDeOraciones()
    {
        long maximaQuestIdDeJefeSuperada = sesionActual.DatosDeUsuarioActual.UserBattleBossDtoInfo?.BossClearMaxQuestId ?? 0;
        List<UserCharacterDtoInfo> personajes = sesionActual.DatosDeUsuarioActual.UserCharacterDtoInfos ?? new List<UserCharacterDtoInfo>();
        ResultadoFuenteDeOraciones resultado = await sesionActual.FuenteDeOraciones.ReclamarYDespacharTropas(maximaQuestIdDeJefeSuperada, personajes);

        foreach (PasoFuenteDeOraciones paso in resultado.Pasos)
        {
            switch (paso.Tipo)
            {
                case TipoDePasoFuenteDeOraciones.Reclamado:
                    if (paso.Objetos.Count == 0)
                    {
                        RegistroDeConsolaDelJuego.Info("No hay nada que reclamar.");
                    }
                    else
                    {
                        RegistroDeConsolaDelJuego.Info("Se ha reclamado:");
                        ImprimirObjetos(paso.Objetos);
                    }
                    break;
                case TipoDePasoFuenteDeOraciones.TropasEnviadas:
                    RegistroDeConsolaDelJuego.Info("Se han enviado tropas a:");
                    ImprimirObjetos(paso.Objetos);
                    break;
                case TipoDePasoFuenteDeOraciones.Refrescado:
                    RegistroDeConsolaDelJuego.Info("Se ha reiniciado una vez porque no hay más diamantes.");
                    break;
                case TipoDePasoFuenteDeOraciones.SinDiamantesNiReintentosEnviandoTodo:
                    RegistroDeConsolaDelJuego.Info("No hay más diamantes ni reintentos, enviando todo.");
                    break;
                case TipoDePasoFuenteDeOraciones.SinMasMisiones:
                    RegistroDeConsolaDelJuego.Info("No hay más misiones.");
                    break;
            }
        }
    }

    // Cave of Space-Time: recorre el tablero priorizando siempre las salas
    // con mas recompensa, evita las de reclutar soporte para progresar solo,
    // compra el Tree of Life's Dew si hay gemas para pagarlo, y usa Hard
    // Mode en cuanto esta disponible.
    private async Task JugarCuevaDelEspacioTiempo()
    {
        long maximaQuestIdDeJefeSuperada = sesionActual.DatosDeUsuarioActual.UserBattleBossDtoInfo?.BossClearMaxQuestId ?? 0;
        List<UserItemDtoInfo> saldoDeMonedas = sesionActual.DatosDeUsuarioActual.UserItemDtoInfo ?? new List<UserItemDtoInfo>();

        ResultadoCuevaDelEspacioTiempo resultado = await sesionActual.CuevaDelEspacioTiempo.JugarAutomaticamente(
            maximaQuestIdDeJefeSuperada, saldoDeMonedas,
            mensaje => RegistroDeConsolaDelJuego.Info($"Cave of Space-Time: {mensaje}"));

        if (resultado.YaCompletado)
        {
            RegistroDeConsolaDelJuego.Info("Cave of Space-Time: ya has llegado al final.");
            return;
        }

        RegistroDeConsolaDelJuego.Info($"Cave of Space-Time: {resultado.SalasDeBatallaCompletadas} sala(s) de batalla, {resultado.CapasCompletadas} capa(s) completada(s).");
    }

    // Reap de la Torre de lo Infinito: misma mecanica de reap/fallback que
    // Reap Quest. El juego no expone un cupo diario consultable para
    // esta seccion; si ya no quedan intentos, el aviso lo muestra el catch
    // de IntentarReclamar en vez de un numero adivinado.
    private async Task ReclamarReapTorreInfinita()
    {
        long nivelVip = sesionActual.DatosDeUsuarioActual.UserStatusDtoInfo?.Vip ?? 0;
        long maximaQuestIdDeJefeSuperada = sesionActual.DatosDeUsuarioActual.UserBattleBossDtoInfo?.BossClearMaxQuestId ?? 0;
        long maximoPisoDeTorreAlcanzado = sesionActual.DatosDeUsuarioActual.UserTowerBattleDtoInfos?
            .FirstOrDefault(torre => torre.TowerType == TowerType.Infinite)?.MaxTowerBattleId ?? 0;

        List<ResultadoDeBatallaRapidaDeJefe> batallas = await sesionActual.ReapTorreInfinita
            .ReclamarBatallasDeTorre(nivelVip, maximaQuestIdDeJefeSuperada, maximoPisoDeTorreAlcanzado);

        if (batallas.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Reap Tower of Infinity: no hay nada que reclamar.");
            return;
        }

        foreach (ResultadoDeBatallaRapidaDeJefe batalla in batallas)
        {
            RegistroDeConsolaDelJuego.Info("Reap Tower of Infinity reclamada:");
            ImprimirObjetos(batalla.ObjetosFijos);
            ImprimirObjetos(batalla.ObjetosDeDrop);
        }
    }

    // Battle League: pelea siempre contra el rival de rango mas bajo
    // disponible hasta agotar los intentos gratuitos del dia.
    private async Task PelearBattleLeague()
    {
        long intentosUsadosHoy = sesionActual.DatosDeUsuarioActual.UserBattlePvpDtoInfo?.PvpTodayCount ?? 0;
        ResultadoBattleLeague resultado = await sesionActual.BattleLeague.PelearContraLosMasBajosHastaAgotarIntentos(intentosUsadosHoy);

        foreach (ResultadoDeBatallaDePvp batalla in resultado.Batallas)
        {
            RegistroDeConsolaDelJuego.Info($"Battle League vs {batalla.NombreDelRival}: {(batalla.Victoria ? "victoria" : "derrota")}");
            ImprimirObjetos(batalla.Objetos);
        }

        int intentosRestantes = resultado.MaximoDiario - resultado.UsosHoy;
        RegistroDeConsolaDelJuego.Info($"Battle League: {intentosRestantes}/{resultado.MaximoDiario} intentos restantes.");
    }

    // Temple of Illusions: crea una sala propia (sin esperar a otros
    // jugadores), espera unos segundos y fuerza el inicio de la batalla en
    // solitario, en la sala mas alta que no supere el propio poder de
    // combate multiplicado por 1.5. Repite salas seguidas hasta agotar los
    // intentos del dia.
    private async Task JugarTempleDeIlusiones()
    {
        await sesionActual.TempleDeIlusiones.JugarHastaAgotarIntentos(
            etapa => RegistroDeConsolaDelJuego.Info($"Temple of Illusions: {etapa}"),
            resultado =>
            {
                if (resultado.BatallaIniciada)
                {
                    RegistroDeConsolaDelJuego.Info($"Temple of Illusions: {(resultado.Victoria ? "victoria" : "derrota")}");
                    ImprimirObjetos(resultado.Objetos);
                }
                else if (resultado.SinIntentosRestantes)
                {
                    RegistroDeConsolaDelJuego.Info("Temple of Illusions: no hay más intentos.");
                }
                else
                {
                    RegistroDeConsolaDelJuego.Info($"Temple of Illusions: {resultado.MensajeDeError}");
                }
            });
    }

    // Awaken All: sube de rango todos los personajes que se pueda, usando
    // otros personajes como material. Nunca toca personajes bloqueados ni de
    // rareza SR+ o superior (ni como objetivo ni como material): la subida
    // mas alta que hace es de SR a SR+.
    private async Task SubirDeRangoTodosLosPersonajes()
    {
        List<UserCharacterDtoInfo> personajes = sesionActual.DatosDeUsuarioActual.UserCharacterDtoInfos ?? new List<UserCharacterDtoInfo>();
        int totalDeSubidas = await sesionActual.AwakenAll.SubirDeRangoTodoLoPosible(
            personajes, mensaje => RegistroDeConsolaDelJuego.Info($"Awaken All: {mensaje}"));

        RegistroDeConsolaDelJuego.Info(totalDeSubidas > 0
            ? $"Awaken All: {totalDeSubidas} personaje(s) subido(s) de rango."
            : "Awaken All: no hay ninguna subida de rango posible.");
    }

    // Missions: reclama las misiones Daily, Weekly y Main pendientes.
    private async Task ReclamarMisiones()
    {
        ResultadoMisiones resultado = await sesionActual.Misiones.ReclamarMisionesPendientes();

        if (resultado.Objetos.Count == 0 && resultado.Personajes.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Missions: no hay misiones pendientes de reclamar.");
            return;
        }

        RegistroDeConsolaDelJuego.Info("Missions reclamadas:");
        ImprimirObjetos(resultado.Objetos);
        ImprimirPersonajes(resultado.Personajes);
    }

    // Rankings: reclama las recompensas de hitos de clasificacion (Player
    // Rank, Battle Power, Auto Ranking...) ya alcanzados y sin reclamar.
    private async Task ReclamarRecompensasDeRanking()
    {
        List<RecompensaDeRanking> recompensas = await sesionActual.Rankings.ReclamarRecompensasDeRanking();

        if (recompensas.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Rankings: no hay recompensas pendientes de reclamar.");
            return;
        }

        foreach (RecompensaDeRanking recompensa in recompensas)
        {
            RegistroDeConsolaDelJuego.Info($"Rankings: {recompensa.Descripcion}");
            ImprimirObjetos(recompensa.Objetos);
        }
    }

    // Memories: reclama las recompensas de los recuerdos de todos los
    // personajes (incluidos los que ya no se tienen) que el nivel maximo
    // alcanzado desbloqueo y todavia no se leyeron.
    private async Task ReclamarRecuerdos()
    {
        List<UserCharacterBookDtoInfo> libroDePersonajes = sesionActual.DatosDeUsuarioActual.UserCharacterBookDtoInfos ?? new List<UserCharacterBookDtoInfo>();
        List<UserItem> objetos = await sesionActual.Memories.ReclamarRecuerdosPendientes(libroDePersonajes);

        if (objetos.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Memories: no hay recuerdos pendientes de reclamar.");
            return;
        }

        RegistroDeConsolaDelJuego.Info("Memories reclamadas:");
        ImprimirObjetos(objetos);
    }

    // Smelt All: funde de una vez todo el equipo sin equipar de rareza C/B/A/S.
    private async Task ReclamarSmeltAll()
    {
        List<UserEquipmentDtoInfo> equipos = sesionActual.DatosDeUsuarioActual.UserEquipmentDtoInfos ?? new List<UserEquipmentDtoInfo>();
        List<IUserItem> objetos = await sesionActual.SmeltAll.FundirTodoLoPosible(equipos);

        if (objetos.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Smelt All: no hay nada que fundir.");
            return;
        }

        RegistroDeConsolaDelJuego.Info("Smelt All reclamado:");
        ImprimirObjetos(objetos);
    }

    // ===================== Auto Boss (no forma parte de la lista de botones: se conecta a mano) =====================

    // Este boton no se agrega con AgregarBotonDeFuncion: se conecta a mano en
    // el editor a este metodo. Alterna en vez de tener un boton de Start y
    // otro de Stop: un click inicia el combate continuo contra el jefe
    // actual, el siguiente click lo detiene (despues del combate en curso,
    // ya que el token solo se comprueba entre un combate y el siguiente).
    public void AlternarAutoBoss()
    {
        if (cancelacionAutoBoss != null)
        {
            cancelacionAutoBoss.Cancel();
            RegistroDeConsolaDelJuego.Info("Auto Boss: deteniendo despues del combate actual.");
            return;
        }

        CancellationTokenSource cancelacionDeEstaEjecucion = new CancellationTokenSource();
        cancelacionAutoBoss = cancelacionDeEstaEjecucion;

        // IntentarReclamar atrapa cualquier error de servidor y termina el
        // bucle sin propagar la excepcion: la limpieza de cancelacionAutoBoss
        // va en un ContinueWith (no en un finally de este metodo) para que
        // tambien se ejecute en ese caso, y no solo cuando se cancela a mano.
        IntentarReclamar("Auto Boss", () => EjecutarAutoBoss(cancelacionDeEstaEjecucion.Token))
            .ContinueWith(_ =>
            {
                if (cancelacionAutoBoss == cancelacionDeEstaEjecucion)
                    cancelacionAutoBoss = null;
            });
    }

    private async Task EjecutarAutoBoss(CancellationToken tokenDeCancelacion)
    {
        long maximaQuestIdDeJefeSuperada = sesionActual.DatosDeUsuarioActual.UserBattleBossDtoInfo?.BossClearMaxQuestId ?? 0;

        await sesionActual.CombateContinuoDeJefe.CombatirHastaCancelar(maximaQuestIdDeJefeSuperada,
            etapa => RegistroDeConsolaDelJuego.Info($"Auto Boss: {etapa}"),
            combate =>
            {
                RegistroDeConsolaDelJuego.Info($"Auto Boss: {(combate.Victoria ? "Victoria" : "Derrota")}");
                if (combate.Victoria)
                {
                    ImprimirObjetos(combate.ObjetosFijos);
                    ImprimirObjetos(combate.ObjetosDeDrop);
                }
            },
            tokenDeCancelacion);
    }

    // ===================== Auto Torre (no forma parte de la lista de botones: se conecta a mano) =====================

    // Mismo patron de alternado que AlternarAutoBoss, pero contra el piso
    // siguiente al maximo ya superado de la Torre de lo Infinito.
    public void AlternarAutoTorre()
    {
        if (cancelacionAutoTorre != null)
        {
            cancelacionAutoTorre.Cancel();
            RegistroDeConsolaDelJuego.Info("Auto Torre: deteniendo despues del combate actual.");
            return;
        }

        CancellationTokenSource cancelacionDeEstaEjecucion = new CancellationTokenSource();
        cancelacionAutoTorre = cancelacionDeEstaEjecucion;

        IntentarReclamar("Auto Torre", () => EjecutarAutoTorre(cancelacionDeEstaEjecucion.Token))
            .ContinueWith(_ =>
            {
                if (cancelacionAutoTorre == cancelacionDeEstaEjecucion)
                    cancelacionAutoTorre = null;
            });
    }

    private async Task EjecutarAutoTorre(CancellationToken tokenDeCancelacion)
    {
        long maximoPisoDeTorreAlcanzado = sesionActual.DatosDeUsuarioActual.UserTowerBattleDtoInfos?
            .FirstOrDefault(torre => torre.TowerType == TowerType.Infinite)?.MaxTowerBattleId ?? 0;

        await sesionActual.CombateContinuoDeTorre.CombatirHastaCancelar(maximoPisoDeTorreAlcanzado,
            etapa => RegistroDeConsolaDelJuego.Info($"Auto Torre: {etapa}"),
            combate =>
            {
                RegistroDeConsolaDelJuego.Info($"Auto Torre: {(combate.Victoria ? "Victoria" : "Derrota")}");
                if (combate.Victoria)
                {
                    ImprimirObjetos(combate.ObjetosFijos);
                    ImprimirObjetos(combate.ObjetosDeDrop);
                }
            },
            tokenDeCancelacion);
    }

    private async Task GestionarAmigos()
    {
        ResultadoGestionDeAmigos resultado = await sesionActual.GestionDeAmigos.GestionarAmigos();

        if (resultado.AmigosEliminadosPorInactividad.Count == 0)
        {
            RegistroDeConsolaDelJuego.Info("Sin amigos inactivos (mas de 7 dias sin entrar).");
        }
        else
        {
            foreach (string nombre in resultado.AmigosEliminadosPorInactividad)
                RegistroDeConsolaDelJuego.Info($"Eliminado por inactividad: {nombre}");
        }

        RegistroDeConsolaDelJuego.Info($"Solicitudes de amistad enviadas: {resultado.SolicitudesEnviadas}");
        RegistroDeConsolaDelJuego.Info($"Solicitudes de amistad aceptadas: {resultado.SolicitudesAceptadas}");
    }

    // ===================== Utilidades comunes =====================

    private void ImprimirDatosDeLaCuenta()
    {
        MementoMori.Ortega.Share.Data.UserSyncData datosSincronizados = sesionActual.DatosDeUsuarioActual;

        RegistroDeConsolaDelJuego.Info("===== DATOS DE LA CUENTA =====");
        RegistroDeConsolaDelJuego.Info($"Nombre: {datosSincronizados.UserStatusDtoInfo?.Name}");
        RegistroDeConsolaDelJuego.Info($"Rango: {datosSincronizados.UserStatusDtoInfo?.Rank}");
        RegistroDeConsolaDelJuego.Info($"Experiencia: {datosSincronizados.UserStatusDtoInfo?.Exp}");
        RegistroDeConsolaDelJuego.Info($"Nivel VIP: {datosSincronizados.UserStatusDtoInfo?.Vip} (Experiencia VIP: {datosSincronizados.UserStatusDtoInfo?.VipExp})");
        RegistroDeConsolaDelJuego.Info($"Personajes en el equipo: {datosSincronizados.UserCharacterDtoInfos?.Count}");
    }

    private static void ImprimirObjetos(IEnumerable<IUserItem> objetos)
    {
        if (objetos == null)
            return;

        foreach (IUserItem objeto in objetos)
            RegistroDeConsolaDelJuego.Info($"  - {UtilidadDeItems.ObtenerNombre(objeto.ItemType, objeto.ItemId)}({objeto.ItemId}) : {objeto.ItemCount}");
    }

    private static void ImprimirPersonajes(IEnumerable<UserCharacterDtoInfo> personajes)
    {
        if (personajes == null)
            return;

        foreach (UserCharacterDtoInfo personaje in personajes)
        {
            CharacterMB datosDePersonaje = ServicioDatosMaestros.Cargados ? Masters.CharacterTable.GetById(personaje.CharacterId) : null;
            string nombre = datosDePersonaje != null ? Masters.TextResourceTable.Get(datosDePersonaje.NameKey) : $"Personaje #{personaje.CharacterId}";
            RegistroDeConsolaDelJuego.Info($"  - {nombre} ({personaje.RarityFlags})");
        }
    }

    private static void EstablecerEtiquetaDelBoton(Button boton, string etiqueta)
    {
        TMP_Text texto = boton.GetComponentInChildren<TMP_Text>();
        if (texto != null)
            texto.text = etiqueta;
    }

    private static void LimpiarHijos(Transform padre)
    {
        if (padre == null)
            return;

        for (int i = padre.childCount - 1; i >= 0; i--)
            Destroy(padre.GetChild(i).gameObject);
    }
}
