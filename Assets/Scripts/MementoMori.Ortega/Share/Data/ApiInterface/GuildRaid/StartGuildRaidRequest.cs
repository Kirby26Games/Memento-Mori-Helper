using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.GuildRaid
{
	[MessagePackObject(true)]
	[OrtegaApi("guildRaid/startGuildRaid", true, false)]
	public class StartGuildRaidRequest : ApiRequestBase
	{
		public long BelongGuildId { get; set; }

		public GuildRaidBossType GuildRaidBossType { get; set; }
	}
}
