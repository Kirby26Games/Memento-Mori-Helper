using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.GuildRaid
{
	[MessagePackObject(true)]
	[OrtegaApi("guildRaid/getGuildRaidWorldRewardInfo", true, false)]
	public class GetGuildRaidWorldRewardInfoRequest : ApiRequestBase
	{
		public long GuildRaidBossId { get; set; }
	}
}
