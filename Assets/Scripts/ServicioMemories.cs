using MementoMori.Ortega.Share;
using MementoMori.Ortega.Share.Data.ApiInterface.Character;
using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Master.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

// Memories: recorre el libro de personajes (UserCharacterBookDtoInfos, que
// incluye tambien personajes que ya no se tienen pero se llegaron a ver) y
// reclama la recompensa de cada recuerdo (CharacterStoryMB) que el nivel
// maximo alcanzado ya desbloqueo y que todavia no se leyo, igual que
// ReadAllMemories() en el original.
public class ServicioMemories
{
    private readonly ApiCliente clienteDeApi;
    private readonly string urlServidorDelMundo;

    public ServicioMemories(ApiCliente clienteDeApi, string urlServidorDelMundo)
    {
        this.clienteDeApi = clienteDeApi;
        this.urlServidorDelMundo = urlServidorDelMundo;
    }

    public async Task<List<UserItem>> ReclamarRecuerdosPendientes(List<UserCharacterBookDtoInfo> libroDePersonajes)
    {
        List<UserItem> resultado = new List<UserItem>();
        if (!ServicioDatosMaestros.Cargados)
            return resultado;

        foreach (UserCharacterBookDtoInfo personaje in libroDePersonajes)
        {
            foreach (CharacterStoryMB recuerdo in Masters.CharacterStoryTable.GetListByCharacterId(personaje.CharacterId))
            {
                bool desbloqueadoPorNivel = recuerdo.Level <= personaje.MaxCharacterLevel;
                bool todaviaNoLeido = recuerdo.EpisodeId > personaje.MaxEpisodeId;
                if (!desbloqueadoPorNivel || !todaviaNoLeido)
                    continue;

                GetCharacterStoryRewardResponse recompensa = await clienteDeApi.Post<GetCharacterStoryRewardRequest, GetCharacterStoryRewardResponse>(
                    new GetCharacterStoryRewardRequest { IsSkip = true, CharacterStoryIdList = new List<long> { recuerdo.Id } }, urlServidorDelMundo);

                resultado.AddRange(recompensa.RewardItemList ?? new List<UserItem>());
            }
        }

        return resultado;
    }
}
