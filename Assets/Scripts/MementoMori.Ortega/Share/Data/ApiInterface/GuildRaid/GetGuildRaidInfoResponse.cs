using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Data.GuildRaid;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.GuildRaid
{
	[MessagePackObject(true)]
	public class GetGuildRaidInfoResponse : ApiResponseBase
	{
		public List<GuildRaidInfo> GuildRaidInfos { get; set; }

		public long CanChallengeReleasableBossTimeStamp { get; set; }
	}
}
