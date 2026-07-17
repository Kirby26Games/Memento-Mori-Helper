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

namespace MementoMori.Ortega.Share.Data.Guild
{
	[MessagePackObject(true)]
	public class SearchGuildResultInfo
	{
		public GuildInfo GuildInfo{ get; set; }

		public bool IsApplying { get; set; }

		public List<PlayerInfo> PlayerInfoList{ get; set; }
	}
}
