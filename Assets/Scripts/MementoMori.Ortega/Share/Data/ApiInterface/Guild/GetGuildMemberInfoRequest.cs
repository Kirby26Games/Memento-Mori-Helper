using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Guild
{
	[MessagePackObject(true)]
	[OrtegaApi("guildInfo/getGuildMemberInfo", true, false)]
	public class GetGuildMemberInfoRequest : ApiRequestBase
	{
		public long GuildId { get; set; }
	}
}
