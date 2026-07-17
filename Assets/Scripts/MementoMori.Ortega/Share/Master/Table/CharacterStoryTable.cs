using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Master.Data;

namespace MementoMori.Ortega.Share.Master.Table
{
	public class CharacterStoryTable : TableBase<CharacterStoryMB>
	{
		public List<CharacterStoryMB> GetListByCharacterId(long characterId)
        {
            return _datas.Where(d => d.CharacterId == characterId).ToList();
        }

		public CharacterStoryMB GetListByCharacterIdAndEpisodeId(long characterId, long episodeId)
		{
			int num = 0;
			num++;
			throw new NullReferenceException();
		}

		public CharacterStoryTable()
		{
		}
	}
}
