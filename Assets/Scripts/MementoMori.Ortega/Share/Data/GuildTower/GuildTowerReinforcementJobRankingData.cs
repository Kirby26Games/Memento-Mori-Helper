using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.GuildTower
{
	[MessagePackObject(true)]
	public class GuildTowerReinforcementJobRankingData
	{
		public int AfterJobLevel { get; set; }

		public List<GuildTowerReinforcementJobRankingPlayerData> RankingPlayerDataList { get; set; }
	}
}
