using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.Player;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.LocalRaid
{
	[MessagePackObject(true)]
	public class LocalRaidBattleLogPlayerInfo
	{
		public bool IsLeader { get; set; }

		public bool IsReady { get; set; }

		public bool IsInvite { get; set; }

		public PlayerInfo PlayerInfo { get; set; }
	}
}
