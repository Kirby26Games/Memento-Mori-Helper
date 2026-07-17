using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Guild
{
	[MessagePackObject(true)]
	public class GuildEditInfo
	{
		public string GuildAnnouncement { get; set; }

		public GuildOverView GuildOverView{ get; set; }

		public List<GuildSystemChatOptionInfo> GuildSystemChatOptionInfos{ get; set; }
	}
}
