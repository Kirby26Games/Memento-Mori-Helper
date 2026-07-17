using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.GuildTower
{
	[MessagePackObject(true)]
	[OrtegaApi("guildTower/battle", true, false)]
	public class BattleRequest : ApiRequestBase
	{
		public List<string> CharacterGuidList { get; set; }

		public int Difficulty { get; set; }

		public int GuildTowerFloor { get; set; }
	}
}
