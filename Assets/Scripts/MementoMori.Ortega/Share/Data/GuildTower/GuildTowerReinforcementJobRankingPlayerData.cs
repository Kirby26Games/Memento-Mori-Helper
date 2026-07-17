using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Data.Player;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.GuildTower
{
	[MessagePackObject(true)]
	public class GuildTowerReinforcementJobRankingPlayerData
	{
		public PlayerInfo PlayerInfo { get; set; }

		public int Rank { get; set; }

		public long TotalConsumeItemCount { get; set; }
	}
}
