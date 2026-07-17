using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.ApiInterface.Character;
using MementoMori.Ortega.Share.Data.Character;
using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Awaken All (character/rankUp en bloque): calca AutoRankUpCharacter() del
// original exactamente. Solo sube de rango R->R+ (usando 3 copias del mismo
// personaje: 1 se conserva, 2 se consumen) y SR->SR+ (usando 2 copias: 1 se
// conserva, 1 se consume). Nunca toca ninguna otra rareza, ni personajes
// bloqueados: el original tampoco lo hace. Siempre conserva la copia de
// mayor nivel (mas invertida) y consume las de menor nivel como material.
public class ServicioAwakenAll
{
    private static readonly (CharacterRarityFlags Rareza, int CopiasNecesarias)[] RangosQueSubenAutomaticamente =
    {
        (CharacterRarityFlags.R, 3),
        (CharacterRarityFlags.SR, 2)
    };

    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioAwakenAll(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<int> SubirDeRangoTodoLoPosible(List<UserCharacterDtoInfo> personajes, Action<string> informar)
    {
        int totalDeSubidas = 0;

        foreach ((CharacterRarityFlags rareza, int copiasNecesarias) in RangosQueSubenAutomaticamente)
        {
            List<IGrouping<long, UserCharacterDtoInfo>> gruposConCopiasSuficientes = personajes
                .Where(personaje => !personaje.IsLocked && personaje.RarityFlags == rareza)
                .GroupBy(personaje => personaje.CharacterId)
                .Where(grupo => grupo.Count() >= copiasNecesarias)
                .ToList();

            foreach (IGrouping<long, UserCharacterDtoInfo> grupo in gruposConCopiasSuficientes)
            {
                List<UserCharacterDtoInfo> copias = grupo.OrderByDescending(personaje => personaje.Level).ToList();
                UserCharacterDtoInfo objetivo = copias[0];
                List<UserCharacterDtoInfo> materiales = copias.Skip(copias.Count - (copiasNecesarias - 1)).ToList();

                RankUpResponse respuesta = await clienteDeApi.Post<RankUpRequest, RankUpResponse>(
                    new RankUpRequest
                    {
                        RankUpList = new List<CharacterRankUpMaterialInfo>
                        {
                            new CharacterRankUpMaterialInfo
                            {
                                TargetGuid = objetivo.Guid,
                                MaterialGuid1 = materiales.ElementAtOrDefault(0)?.Guid,
                                MaterialGuid2 = materiales.ElementAtOrDefault(1)?.Guid
                            }
                        }
                    }, urlServidorDelMundo);

                string nombre = ObtenerNombreDePersonaje(objetivo.CharacterId);
                informar($"{nombre} x{copiasNecesarias}: {rareza} -> {rareza}+");
                totalDeSubidas++;
            }
        }

        return totalDeSubidas;
    }

    private static string ObtenerNombreDePersonaje(long characterId)
    {
        if (!ServicioDatosMaestros.Cargados)
            return $"Personaje #{characterId}";

        CharacterMB personaje = Masters.CharacterTable.GetById(characterId);
        return personaje != null ? Masters.TextResourceTable.Get(personaje.NameKey) : $"Personaje #{characterId}";
    }
}
