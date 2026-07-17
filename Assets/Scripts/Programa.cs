// Prototipo: Login + impresión de datos de cuenta.
// Reutiliza MementoMori.Ortega (DTOs del protocolo) como referencia de proyecto.
// No usa gRPC/MagicOnion: el login es HTTP simple con cuerpos MessagePack.

using MementoMori.Ortega.Share.Data;
using MementoMori.Ortega.Share.Data.ApiInterface;
using MementoMori.Ortega.Share.Data.ApiInterface.Auth;
using MementoMori.Ortega.Share.Data.ApiInterface.User;
using MementoMori.Ortega.Share.Data.Auth;
using MementoMori.Ortega.Share.Master.Data;
using MessagePack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;
public class Programa : MonoBehaviour
{
    // ---- Configuración (equivalente a appsettings.json -> AuthOption) ----
    private const string AuthBaseUrl = "https://prd1-auth.mememori-boi.com/api/";
    private const string VersionCheckUrl = "https://mememori-game.com/apps/vars.js";
    private const string OsVersion = "Android OS 13 / API-33 (TKQ1.220829.002/V14.0.12.0.TLACNXM)";
    private const string ModelName = "Xiaomi 2203121C";
    private const string DeviceToken = "";
    //

    // ---- Datos de la cuenta a loguear ----
    // TODO: sustituye por tus valores reales. UserId y ClientKey se obtienen
    // la primera vez con el flujo de "recuperación de cuenta" (GetClientKey en
    // el proyecto original), que aún no está portado aquí.
    [Header("Credenciales de la cuenta")]
    [SerializeField]   long userId = 735943527222; // <-- pon tu UserId real
    [SerializeField]  string clientKey = "cca17108140844c698d59a1b7fb5a58b"; // <-- pon tu ClientKey real
    private HttpClient httpClient;
    private string appVersion;

    private async void Start()
    {
        if (userId == 0 || string.IsNullOrEmpty(clientKey))
        {
            Debug.LogError("Configura UserId y ClientKey en el Inspector antes de darle a Play.");
            return;
        }

        httpClient = new HttpClient();
        appVersion = await FetchLatestAppVersion();
        Debug.Log($"Versión de app detectada: {appVersion}");

        httpClient.DefaultRequestHeaders.Add("ortegaappversion", appVersion);
        httpClient.DefaultRequestHeaders.Add("ortegadevicetype", "2");
        httpClient.DefaultRequestHeaders.Add("ortegauuid", Guid.NewGuid().ToString("N"));
        httpClient.DefaultRequestHeaders.Add("ortegaaccesstoken", "");
        httpClient.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("BestHTTP/2 v2.3.0");

        await RunLogin();
    }

    private async Task<string> FetchLatestAppVersion()
    {
        using HttpClient versionClient = new HttpClient();
        string html = await versionClient.GetStringAsync(VersionCheckUrl);
        // El archivo contiene algo como: '/apps/mementomori_3.2.3.apk'
        Match match = Regex.Match(html, @"/apps/mementomori_(?<version>\d+\.\d+\.\d+)\.apk");
        if (!match.Success)
            throw new InvalidOperationException("No se pudo determinar la versión actual del juego.");
        return match.Groups["version"].Value;
    }

    private async Task RunLogin()
    {
        Debug.Log("== Paso 1: auth/login ==");
        LoginRequest loginReq = new LoginRequest
        {
            ClientKey = clientKey,
            DeviceToken = DeviceToken,
            AppVersion = appVersion,
            OSVersion = OsVersion,
            ModelName = ModelName,
            AdverisementId = Guid.NewGuid().ToString("D"),
            UserId = userId
        };
        LoginResponse loginResp = await CallApi<LoginRequest, LoginResponse>(loginReq, AuthBaseUrl);

        Debug.Log($"Cuenta con {loginResp.PlayerDataInfoList.Count} personaje(s):");
        foreach (PlayerDataInfo p in loginResp.PlayerDataInfoList)
            Debug.Log($"  - WorldId={p.WorldId} Name={p.Name} Rank={p.PlayerRank} LastLogin={p.LastLoginTime}");

        if (loginResp.PlayerDataInfoList.Count == 0)
        {
            Debug.LogWarning("No hay personajes en esta cuenta.");
            return;
        }

        PlayerDataInfo playerDataInfo = loginResp.PlayerDataInfoList.OrderByDescending(d => d.LastLoginTime).First();

        Debug.Log($"== Paso 2: auth/getServerHost (WorldId={playerDataInfo.WorldId}) ==");
        GetServerHostResponse serverHostResp = await CallApi<GetServerHostRequest, GetServerHostResponse>(
            new GetServerHostRequest { WorldId = playerDataInfo.WorldId }, AuthBaseUrl);
        string apiHost = serverHostResp.ApiHost;
        Debug.Log($"Servidor de juego: {apiHost}");

        Debug.Log("== Paso 3: user/loginPlayer ==");
        LoginPlayerResponse loginPlayerResp = await CallApi<LoginPlayerRequest, LoginPlayerResponse>(
            new LoginPlayerRequest { PlayerId = playerDataInfo.PlayerId, Password = playerDataInfo.Password },
            apiHost);
        Debug.Log("Login en servidor de juego OK.");

        Debug.Log("== Paso 4: user/getUserData ==");
        GetUserDataResponse userDataResp = await CallApi<GetUserDataRequest, GetUserDataResponse>(
            new GetUserDataRequest(), apiHost);

        PrintAccountData(userDataResp);
    }

    private async Task<TResp> CallApi<TReq, TResp>(TReq req, string baseUrl)
        where TReq : ApiRequestBase
        where TResp : ApiResponseBase
    {
        OrtegaAuthAttribute authAttr = (OrtegaAuthAttribute)typeof(TReq)
            .GetCustomAttributes(typeof(OrtegaAuthAttribute), false)
            .FirstOrDefault();
        OrtegaApiAttribute apiAttr = (OrtegaApiAttribute)typeof(TReq)
            .GetCustomAttributes(typeof(OrtegaApiAttribute), false)
            .FirstOrDefault();
        string path = authAttr?.Uri ?? apiAttr?.Uri ?? throw new InvalidOperationException("Request sin atributo de ruta");

        Uri uri = new Uri(new Uri(baseUrl), path);
        byte[] bytes = MessagePackSerializer.Serialize(req);

        using ByteArrayContent content = new ByteArrayContent(bytes);
        content.Headers.Add("content-type", "application/json; charset=UTF-8");

        Debug.Log($"-> POST {uri}");
        using HttpResponseMessage respMsg = await httpClient.PostAsync(uri, content);

        if (respMsg.Headers.TryGetValues("orteganextaccesstoken", out IEnumerable<string> tokenHeaders))
        {
            string newToken = tokenHeaders.FirstOrDefault();
            if (!string.IsNullOrEmpty(newToken))
            {
                httpClient.DefaultRequestHeaders.Remove("ortegaaccesstoken");
                httpClient.DefaultRequestHeaders.Add("ortegaaccesstoken", newToken);
            }
        }

        if (!respMsg.IsSuccessStatusCode)
            throw new InvalidOperationException($"HTTP {(int)respMsg.StatusCode}: {respMsg.ReasonPhrase}");

        await using Stream stream = await respMsg.Content.ReadAsStreamAsync();

        if (respMsg.Headers.TryGetValues("ortegastatuscode", out IEnumerable<string> statusHeaders))
        {
            string statusCode = statusHeaders.FirstOrDefault() ?? "";
            if (statusCode != "0")
            {
                ApiErrorResponse err = MessagePackSerializer.Deserialize<ApiErrorResponse>(stream);
                throw new InvalidOperationException($"Error del servidor. Código: {err.ErrorCode}");
            }
        }

        return MessagePackSerializer.Deserialize<TResp>(stream);
    }

    private static void PrintAccountData(GetUserDataResponse userDataResp)
    {
        UserSyncData sync = userDataResp.UserSyncData;

        Debug.Log("===== DATOS DE LA CUENTA =====");
        Debug.Log($"Nombre: {sync.UserStatusDtoInfo?.Name}");
        Debug.Log($"Rank: {sync.UserStatusDtoInfo?.Rank}");
        Debug.Log($"Exp: {sync.UserStatusDtoInfo?.Exp}");
        Debug.Log($"VIP: {sync.UserStatusDtoInfo?.Vip} (Exp VIP: {sync.UserStatusDtoInfo?.VipExp})");
        Debug.Log($"Personajes en el roster: {sync.UserCharacterDtoInfos?.Count}");
        Debug.Log($"Equipos guardados (decks): {sync.UserDeckDtoInfos?.Count}");
        Debug.Log($"Objetos en inventario: {sync.UserItemDtoInfo?.Count}");
        Debug.Log("================================");
    }
}
