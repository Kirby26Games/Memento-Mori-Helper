using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.GuildTower
{
	[MessagePackObject(true)]
	public class GuildTowerBadgeInfo
	{
		public long CurrentFloorId { get; set; }

		public int TodayTotalGuildWinCount { get; set; }

		public int TodayWinCount { get; set; }
	}
}
