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
	[OrtegaApi("guildRaid/getGuildRaidInfo", true, false)]
	public class GetGuildRaidInfoRequest : ApiRequestBase
	{
		public long BelongGuildId { get; set; }
	}
}
